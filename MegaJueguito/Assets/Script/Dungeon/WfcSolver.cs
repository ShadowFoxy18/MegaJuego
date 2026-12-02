using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Resultado lógico del WFC: una opción fija por celda.</summary>
public class WfcSolution
{
    public WfcRoomOption[,] Cells { get; private set; }
    public Vector2Int StartPosition { get; private set; }
    public Vector2Int EndPosition { get; private set; }
    public int EndDistance { get; private set; }
    public int AttemptsUsed { get; private set; }
    public int DisconnectedRoomsRemoved { get; private set; }

    public WfcSolution(WfcRoomOption[,] cells, Vector2Int startPosition, Vector2Int endPosition,
        int endDistance, int attemptsUsed, int disconnectedRoomsRemoved)
    {
        Cells = cells;
        StartPosition = startPosition;
        EndPosition = endPosition;
        EndDistance = endDistance;
        AttemptsUsed = attemptsUsed;
        DisconnectedRoomsRemoved = disconnectedRoomsRemoved;
    }
}

/// <summary>
/// Solver del modelo tiled de WFC: observa una celda, colapsa sus opciones
/// y propaga restricciones de puertas y paredes a las celdas vecinas.
/// </summary>
public class WfcSolver
{
    private static readonly Vector2Int[] Directions =
    {
        Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left
    };

    private static readonly TeleportOrientation[] SideForDirection =
    {
        TeleportOrientation.North, TeleportOrientation.East,
        TeleportOrientation.South, TeleportOrientation.West
    };

    private static readonly TeleportOrientation[] OppositeSide =
    {
        TeleportOrientation.South, TeleportOrientation.West,
        TeleportOrientation.North, TeleportOrientation.East
    };

    private readonly int width;
    private readonly int height;
    private readonly List<WfcRoomOption> options;
    private readonly Vector2Int startPosition;
    private readonly int minDistanceFromStartToEnd;
    private readonly int maxDistanceFromStartToEnd;
    private readonly System.Random random;

    public WfcSolver(int width, int height, IReadOnlyList<WfcRoomOption> roomOptions,
        Vector2Int startPosition, int seed, int minDistanceFromStartToEnd,
        int maxDistanceFromStartToEnd)
    {
        this.width = width;
        this.height = height;
        this.startPosition = startPosition;
        this.minDistanceFromStartToEnd = minDistanceFromStartToEnd;
        this.maxDistanceFromStartToEnd = maxDistanceFromStartToEnd;
        random = new System.Random(seed);

        options = new List<WfcRoomOption>(roomOptions);
        options.Add(WfcRoomOption.Empty);
    }

    /// <summary>
    /// Intenta resolver el mapa varias veces. Una solución solo se acepta si
    /// no contiene contradicciones y todas sus salas se alcanzan desde inicio.
    /// </summary>
    public bool TrySolve(int maxAttempts, out WfcSolution solution, out string error)
    {
        solution = null;
        error = null;

        if (width <= 0 || height <= 0)
        {
            error = "El ancho y el alto de la cuadrícula deben ser mayores que cero.";
            return false;
        }

        if (maxAttempts <= 0)
        {
            error = "El número máximo de intentos debe ser mayor que cero.";
            return false;
        }

        if (minDistanceFromStartToEnd < 0 ||
            maxDistanceFromStartToEnd < minDistanceFromStartToEnd)
        {
            error = "La distancia máxima debe ser igual o mayor que la distancia mínima, y ambas deben ser cero o más.";
            return false;
        }

        if (!IsInside(startPosition))
        {
            error = "La posición inicial está fuera de la cuadrícula.";
            return false;
        }

        bool hasStartOption = options.Exists(option => !option.IsEmpty && option.CanBeStart);
        if (!hasStartOption)
        {
            error = "El catálogo no contiene ninguna pieza marcada como inicio.";
            return false;
        }

        string lastFailure = "No se encontró una solución.";
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            List<WfcRoomOption>[,] wave = CreateInitialWave();
            if (wave == null)
            {
                error = "No hay opciones compatibles con los bordes o la posición inicial.";
                return false;
            }

            if (!Propagate(wave, AllPositions()))
            {
                lastFailure = "Las reglas de puertas y paredes produjeron una contradicción.";
                continue;
            }

            bool contradiction = false;
            while (TryFindLowestEntropyCell(wave, out Vector2Int cell))
            {
                WfcRoomOption chosen = ChooseWeighted(wave[cell.x, cell.y]);
                wave[cell.x, cell.y] = new List<WfcRoomOption> { chosen };

                if (!Propagate(wave, new[] { cell }))
                {
                    contradiction = true;
                    lastFailure = "Las reglas de puertas y paredes produjeron una contradicción.";
                    break;
                }
            }

            if (contradiction) continue;

            WfcRoomOption[,] collapsed = CopyCollapsedWave(wave);
            int removedRooms = RemoveUnreachableRooms(collapsed);
            Vector2Int endPosition = FindFarthestRoom(collapsed, out int endDistance);

            if (endDistance < minDistanceFromStartToEnd || endDistance > maxDistanceFromStartToEnd)
            {
                lastFailure = "La sala más lejana quedó a " + endDistance +
                              " puerta(s) del inicio; se requiere una distancia entre " +
                              minDistanceFromStartToEnd + " y " + maxDistanceFromStartToEnd + ".";
                continue;
            }

            solution = new WfcSolution(collapsed, startPosition, endPosition, endDistance,
                attempt, removedRooms);
            return true;
        }

        error = "No se encontró una mazmorra válida en " + maxAttempts +
                " intentos. Último motivo: " + lastFailure;
        return false;
    }

    private List<WfcRoomOption>[,] CreateInitialWave()
    {
        List<WfcRoomOption>[,] wave = new List<WfcRoomOption>[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int position = new Vector2Int(x, y);
                List<WfcRoomOption> domain = new List<WfcRoomOption>();
                foreach (WfcRoomOption option in options)
                {
                    if (CanFaceOutside(position, option.OpenSides)) continue;
                    if (position == startPosition && (option.IsEmpty || !option.CanBeStart)) continue;
                    domain.Add(option);
                }

                if (domain.Count == 0) return null;
                wave[x, y] = domain;
            }
        }

        return wave;
    }

    private bool Propagate(List<WfcRoomOption>[,] wave, IEnumerable<Vector2Int> changedCells)
    {
        Queue<Vector2Int> pending = new Queue<Vector2Int>();
        bool[,] queued = new bool[width, height];

        foreach (Vector2Int cell in changedCells)
            Enqueue(cell, pending, queued);

        while (pending.Count > 0)
        {
            Vector2Int current = pending.Dequeue();
            queued[current.x, current.y] = false;

            for (int direction = 0; direction < Directions.Length; direction++)
            {
                Vector2Int neighbor = current + Directions[direction];
                if (!IsInside(neighbor)) continue;

                List<WfcRoomOption> neighborDomain = wave[neighbor.x, neighbor.y];
                bool removedOption = neighborDomain.RemoveAll(candidate =>
                    !HasCompatibleSupport(wave[current.x, current.y], candidate,
                        SideForDirection[direction], OppositeSide[direction])) > 0;

                if (neighborDomain.Count == 0) return false;
                if (removedOption) Enqueue(neighbor, pending, queued);
            }
        }

        return true;
    }

    private static bool HasCompatibleSupport(List<WfcRoomOption> sourceDomain,
        WfcRoomOption neighborOption, TeleportOrientation sourceSide, TeleportOrientation neighborSide)
    {
        bool neighborHasDoor = HasDoor(neighborOption.OpenSides, neighborSide);
        foreach (WfcRoomOption sourceOption in sourceDomain)
            if (HasDoor(sourceOption.OpenSides, sourceSide) == neighborHasDoor)
                return true;

        return false;
    }

    private bool TryFindLowestEntropyCell(List<WfcRoomOption>[,] wave, out Vector2Int result)
    {
        result = Vector2Int.zero;
        double lowestEntropy = double.PositiveInfinity;
        bool found = false;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                List<WfcRoomOption> domain = wave[x, y];
                if (domain.Count <= 1) continue;

                double entropy = CalculateEntropy(domain);
                // Rompe empates para evitar que WFC favorezca siempre el mismo orden.
                entropy += random.NextDouble() * 0.000001;
                if (entropy < lowestEntropy)
                {
                    lowestEntropy = entropy;
                    result = new Vector2Int(x, y);
                    found = true;
                }
            }
        }

        return found;
    }

    private static double CalculateEntropy(List<WfcRoomOption> domain)
    {
        double sumWeights = 0;
        double sumWeightLogs = 0;
        foreach (WfcRoomOption option in domain)
        {
            double weight = Math.Max(0.001, option.Weight);
            sumWeights += weight;
            sumWeightLogs += weight * Math.Log(weight);
        }

        return Math.Log(sumWeights) - sumWeightLogs / sumWeights;
    }

    private WfcRoomOption ChooseWeighted(List<WfcRoomOption> domain)
    {
        double totalWeight = 0;
        foreach (WfcRoomOption option in domain)
            totalWeight += Math.Max(0.001, option.Weight);

        double roll = random.NextDouble() * totalWeight;
        foreach (WfcRoomOption option in domain)
        {
            roll -= Math.Max(0.001, option.Weight);
            if (roll < 0) return option;
        }

        return domain[domain.Count - 1];
    }

    /// <summary>
    /// Conserva solo el componente de salas conectado al inicio. Los grupos
    /// aislados se convierten en vacío para que el resultado final sea jugable.
    /// </summary>
    private int RemoveUnreachableRooms(WfcRoomOption[,] cells)
    {
        bool[,] visited = new bool[width, height];
        Queue<Vector2Int> pending = new Queue<Vector2Int>();
        pending.Enqueue(startPosition);
        visited[startPosition.x, startPosition.y] = true;

        while (pending.Count > 0)
        {
            Vector2Int current = pending.Dequeue();
            for (int direction = 0; direction < Directions.Length; direction++)
            {
                Vector2Int neighbor = current + Directions[direction];
                if (!IsInside(neighbor) || visited[neighbor.x, neighbor.y]) continue;

                bool currentHasDoor = HasDoor(cells[current.x, current.y].OpenSides, SideForDirection[direction]);
                bool neighborHasDoor = HasDoor(cells[neighbor.x, neighbor.y].OpenSides, OppositeSide[direction]);
                if (currentHasDoor && neighborHasDoor)
                {
                    visited[neighbor.x, neighbor.y] = true;
                    pending.Enqueue(neighbor);
                }
            }
        }

        int removedCount = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (cells[x, y].IsEmpty || visited[x, y]) continue;

                cells[x, y] = WfcRoomOption.Empty;
                removedCount++;
            }
        }

        return removedCount;
    }

    /// <summary>
    /// Busca la sala con mayor distancia de puertas desde el inicio. Esa celda
    /// se considera el final lógico de la mazmorra, aunque no use un prefab especial.
    /// </summary>
    private Vector2Int FindFarthestRoom(WfcRoomOption[,] cells, out int farthestDistance)
    {
        int[,] distances = new int[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                distances[x, y] = -1;

        Queue<Vector2Int> pending = new Queue<Vector2Int>();
        pending.Enqueue(startPosition);
        distances[startPosition.x, startPosition.y] = 0;

        while (pending.Count > 0)
        {
            Vector2Int current = pending.Dequeue();
            for (int direction = 0; direction < Directions.Length; direction++)
            {
                Vector2Int neighbor = current + Directions[direction];
                if (!IsInside(neighbor) || distances[neighbor.x, neighbor.y] >= 0) continue;

                bool currentHasDoor = HasDoor(cells[current.x, current.y].OpenSides, SideForDirection[direction]);
                bool neighborHasDoor = HasDoor(cells[neighbor.x, neighbor.y].OpenSides, OppositeSide[direction]);
                if (!currentHasDoor || !neighborHasDoor) continue;

                distances[neighbor.x, neighbor.y] = distances[current.x, current.y] + 1;
                pending.Enqueue(neighbor);
            }
        }

        Vector2Int farthestRoom = startPosition;
        farthestDistance = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (distances[x, y] <= farthestDistance) continue;
                farthestDistance = distances[x, y];
                farthestRoom = new Vector2Int(x, y);
            }
        }

        return farthestRoom;
    }

    private bool CanFaceOutside(Vector2Int position, List<TeleportOrientation> sides)
    {
        return (position.y == height - 1 && HasDoor(sides, TeleportOrientation.North)) ||
               (position.x == width - 1 && HasDoor(sides, TeleportOrientation.East)) ||
               (position.y == 0 && HasDoor(sides, TeleportOrientation.South)) ||
               (position.x == 0 && HasDoor(sides, TeleportOrientation.West));
    }

    private IEnumerable<Vector2Int> AllPositions()
    {
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                yield return new Vector2Int(x, y);
    }

    private void Enqueue(Vector2Int position, Queue<Vector2Int> pending, bool[,] queued)
    {
        if (!queued[position.x, position.y])
        {
            pending.Enqueue(position);
            queued[position.x, position.y] = true;
        }
    }

    private bool IsInside(Vector2Int position)
    {
        return position.x >= 0 && position.y >= 0 && position.x < width && position.y < height;
    }

    private static bool HasDoor(List<TeleportOrientation> sides, TeleportOrientation side)
    {
        return sides != null && sides.Contains(side);
    }

    private WfcRoomOption[,] CopyCollapsedWave(List<WfcRoomOption>[,] wave)
    {
        WfcRoomOption[,] result = new WfcRoomOption[width, height];
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
                result[x, y] = wave[x, y][0];

        return result;
    }
}
