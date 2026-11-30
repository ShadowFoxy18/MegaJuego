using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Configura la cuadrícula, pide una solución al solver y coloca las salas.
/// </summary>
public class WfcDungeonGenerator : MonoBehaviour
{
    [Header("Catálogo")]
    [SerializeField] private WfcRoomCatalog roomCatalog;

    [Header("Tamaño de la cuadrícula")]
    [Min(1)]
    [SerializeField] private int width = 5;

    [Min(1)]
    [SerializeField] private int height = 5;

    [Header("Colocación en el mundo")]
    [SerializeField] private Vector2 roomSize = new Vector2(16f, 16f);
    [Min(0f)]
    [SerializeField] private Vector2 gapBetweenRooms = new Vector2(16f, 16f);

    [Header("Prueba del solver")]
    [Min(1)]
    [SerializeField] private int maxAttempts = 100;
    [SerializeField] private int seed = 12345;

    [ContextMenu("WFC / Generate logical layout")]
    private void GenerateLogicalLayout()
    {
        if (!TrySolve(out WfcSolution solution)) return;

        Debug.Log("WFC encontró una distribución en " + solution.AttemptsUsed + " intento(s). " +
                  "Salas aisladas convertidas en vacío: " + solution.DisconnectedRoomsRemoved + ".\n" +
                  FormatLayout(solution), this);
    }

    [ContextMenu("WFC / Generate prefab rooms (Play Mode)")]
    private void GeneratePrefabRooms()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("WFC: entra en Play Mode antes de instanciar las salas.", this);
            return;
        }

        if (!TrySolve(out WfcSolution solution)) return;

        Transform generatedRoot = transform.Find("Generated WFC Dungeon");
        if (generatedRoot == null)
        {
            GameObject rootObject = new GameObject("Generated WFC Dungeon");
            generatedRoot = rootObject.transform;
            generatedRoot.SetParent(transform, false);
        }

        // Solo limpiamos el contenedor que pertenece a este generador.
        for (int i = generatedRoot.childCount - 1; i >= 0; i--)
            Destroy(generatedRoot.GetChild(i).gameObject);

        int spawnedCount = 0;
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                WfcRoomOption option = solution.Cells[x, y];
                if (option.IsEmpty) continue;

                // Cada celda lógica avanza el tamaño de una sala más el hueco deseado.
                Vector3 position = transform.position + new Vector3(
                    x * (roomSize.x + gapBetweenRooms.x),
                    y * (roomSize.y + gapBetweenRooms.y),
                    0f);

                // La rotación identidad conserva la orientación creada en el prefab.
                GameObject room = Instantiate(option.Source.Prefab, position,
                    Quaternion.identity, generatedRoot);
                room.name = option.Source.PieceName + " [" + x + ", " + y + "]";
                spawnedCount++;
            }
        }

        Debug.Log("WFC colocó " + spawnedCount + " salas. Hueco entre salas: " +
                  gapBetweenRooms + " unidades.", this);
    }

    private bool TrySolve(out WfcSolution solution)
    {
        solution = null;

        if (roomCatalog == null)
        {
            Debug.LogError("WFC: asigna un catálogo de salas en el Inspector.", this);
            return false;
        }

        List<string> catalogErrors = roomCatalog.ValidateCatalog();
        if (catalogErrors.Count > 0)
        {
            foreach (string catalogError in catalogErrors)
                Debug.LogError("WFC: " + catalogError, this);
            return false;
        }

        Vector2Int startPosition = new Vector2Int(width / 2, height / 2);
        WfcSolver solver = new WfcSolver(
            width,
            height,
            roomCatalog.BuildOptions(),
            startPosition,
            seed);

        if (solver.TrySolve(maxAttempts, out solution, out string error))
            return true;

        Debug.LogError("WFC: " + error, this);
        return false;
    }

    private string FormatLayout(WfcSolution solution)
    {
        System.Text.StringBuilder output = new System.Text.StringBuilder();

        // Se imprime desde la fila norte hacia la sur para leer la matriz como un mapa.
        for (int y = height - 1; y >= 0; y--)
        {
            for (int x = 0; x < width; x++)
            {
                WfcRoomOption option = solution.Cells[x, y];
                string cellName = option.IsEmpty ? "VACIO" : option.Source.PieceName;
                output.Append("[").Append(cellName).Append("] ");
            }

            output.AppendLine();
        }

        output.Append("Inicio: ").Append(solution.StartPosition);
        return output.ToString();
    }
}
