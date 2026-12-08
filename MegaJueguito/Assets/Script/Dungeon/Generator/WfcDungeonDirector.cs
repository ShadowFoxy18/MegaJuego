using System.Collections.Generic;
using UnityEngine;

/// <summary>Parámetros lógicos del piso que se va a resolver.</summary>
public struct WfcDungeonSettings
{
    public int Width { get; private set; }
    public int Height { get; private set; }
    public Vector2Int StartPosition { get; private set; }
    public int MinEndDistance { get; private set; }
    public int MaxEndDistance { get; private set; }
    public int MaxAttempts { get; private set; }

    public WfcDungeonSettings(int width, int height, Vector2Int startPosition,
        int minEndDistance, int maxEndDistance, int maxAttempts)
    {
        Width = width;
        Height = height;
        StartPosition = startPosition;
        MinEndDistance = minEndDistance;
        MaxEndDistance = maxEndDistance;
        MaxAttempts = maxAttempts;
    }
}

/// <summary>
/// Fase 2: convierte opciones reconocidas y parámetros del piso en una solución
/// lógica. No crea ni modifica objetos de la escena.
/// </summary>
public sealed class WfcDungeonDirector
{
    public bool TryCreateLayout(WfcDungeonSettings settings,
        IReadOnlyList<WfcRoomOption> roomOptions, int seed,
        out WfcSolution solution, out string error)
    {
        solution = null;
        error = null;

        if (roomOptions == null || roomOptions.Count == 0)
        {
            error = "El director necesita opciones válidas del catálogo.";
            return false;
        }

        WfcSolver solver = new WfcSolver(settings.Width, settings.Height, roomOptions,
            settings.StartPosition, seed, settings.MinEndDistance, settings.MaxEndDistance);
        return solver.TrySolve(settings.MaxAttempts, out solution, out error);
    }
}
