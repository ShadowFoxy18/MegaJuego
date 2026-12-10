using System.Collections.Generic;
using UnityEngine;

/// <summary>Resultado físico de construir una solución WFC.</summary>
public sealed class WfcDungeonBuildResult
{
    public Transform Root { get; private set; }
    public RoomInfo[,] Rooms { get; private set; }
    public Vector3[,] RoomCenters { get; private set; }

    public WfcDungeonBuildResult(Transform root, RoomInfo[,] rooms, Vector3[,] roomCenters)
    {
        Root = root;
        Rooms = rooms;
        RoomCenters = roomCenters;
    }
}

/// <summary>
/// Fase 3: coloca las salas decididas por el solver y prepara sus RoomInfo.
/// No decide el mapa, conecta portales ni mueve al jugador.
/// </summary>
public sealed class WfcDungeonBuilder
{
    private const string StagingRootName = "Generated WFC Dungeon (Staging)";

    public bool TryBuild(WfcSolution solution, IReadOnlyList<WfcRoomOption> catalogOptions,
        Transform parent, Vector2 gaps, out WfcDungeonBuildResult result, out string error)
    {
        result = null;
        error = null;
        if (solution == null || solution.Cells == null)
        {
            error = "El constructor recibió una solución vacía.";
            return false;
        }
        if (catalogOptions == null || catalogOptions.Count == 0)
        {
            error = "El constructor necesita las opciones del catálogo para medir las salas.";
            return false;
        }
        if (parent == null)
        {
            error = "El constructor necesita un objeto padre para las salas.";
            return false;
        }

        Dictionary<GameObject, Bounds> boundsByPrefab = new Dictionary<GameObject, Bounds>();
        Vector2 maxRoomSize = Vector2.zero;
        foreach (WfcRoomOption option in catalogOptions)
        {
            if (option == null || option.Prefab == null || boundsByPrefab.ContainsKey(option.Prefab))
                continue;

            Bounds bounds;
            if (!TryGetPrefabLocalBounds(option.Prefab, out bounds))
            {
                error = "No se encontraron Renderer para medir el prefab '" + option.PieceName + "'.";
                return false;
            }

            boundsByPrefab.Add(option.Prefab, bounds);
            maxRoomSize.x = Mathf.Max(maxRoomSize.x, bounds.size.x);
            maxRoomSize.y = Mathf.Max(maxRoomSize.y, bounds.size.y);
        }

        float cellWidth = maxRoomSize.x + Mathf.Max(0f, gaps.x);
        float cellHeight = maxRoomSize.y + Mathf.Max(0f, gaps.y);
        RoomInfo[,] rooms = new RoomInfo[solution.Cells.GetLength(0), solution.Cells.GetLength(1)];
        Vector3[,] roomCenters = new Vector3[solution.Cells.GetLength(0), solution.Cells.GetLength(1)];
        HashSet<string> usedNames = new HashSet<string>();

        Transform stagingRoot = parent.Find(StagingRootName);
        if (stagingRoot != null)
            Object.Destroy(stagingRoot.gameObject);

        GameObject rootObject = new GameObject(StagingRootName);
        stagingRoot = rootObject.transform;
        stagingRoot.SetParent(parent, false);

        try
        {
            for (int x = 0; x < solution.Cells.GetLength(0); x++)
            for (int y = 0; y < solution.Cells.GetLength(1); y++)
            {
                WfcRoomOption option = solution.Cells[x, y];
                if (option == null || option.IsEmpty) continue;

                Bounds bounds;
                if (!boundsByPrefab.TryGetValue(option.Prefab, out bounds))
                {
                    error = "El prefab '" + option.PieceName + "' no está en las opciones medidas del catálogo.";
                    Object.Destroy(rootObject);
                    return false;
                }

                Vector3 cellCenter = parent.position + new Vector3(
                    x * cellWidth + cellWidth * 0.5f,
                    y * cellHeight + cellHeight * 0.5f,
                    0f);
                Vector3 position = cellCenter - bounds.center;
                position.z = parent.position.z;

                GameObject room = Object.Instantiate(option.Prefab, position,
                    Quaternion.identity, stagingRoot);
                string uniqueName = MakeUniqueName(option.PieceName, usedNames);
                room.name = uniqueName;

                RoomInfo info = room.GetComponentInChildren<RoomInfo>(true);
                if (info == null)
                {
                    error = "La sala instanciada '" + uniqueName + "' no contiene RoomInfo.";
                    Object.Destroy(rootObject);
                    return false;
                }

                info.RefreshReferences();
                info.SetRoomName(uniqueName);
                if (info.TpControllerComponent == null)
                {
                    error = "La sala instanciada '" + uniqueName + "' no contiene TpController.";
                    Object.Destroy(rootObject);
                    return false;
                }

                info.TpControllerComponent.RefreshReferences();
                info.RefreshReferences();
                foreach (RoomTeleport teleport in info.GetActiveTeleports())
                    teleport.SetDestination(null);

                rooms[x, y] = info;
                roomCenters[x, y] = cellCenter;
            }
        }
        catch (System.Exception exception)
        {
            error = "Falló la construcción de las salas: " + exception.Message;
            Object.Destroy(rootObject);
            return false;
        }

        result = new WfcDungeonBuildResult(stagingRoot, rooms, roomCenters);
        return true;
    }

    public static void Discard(WfcDungeonBuildResult result)
    {
        if (result != null && result.Root != null)
            Object.Destroy(result.Root.gameObject);
    }

    private static bool TryGetPrefabLocalBounds(GameObject prefab, out Bounds result)
    {
        Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
        result = new Bounds();
        bool initialized = false;

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null) continue;
            Bounds world = renderer.bounds;
            Vector3 min = world.min;
            Vector3 max = world.max;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = new Vector3((i & 1) == 0 ? min.x : max.x,
                    (i & 2) == 0 ? min.y : max.y,
                    (i & 4) == 0 ? min.z : max.z);
                Vector3 local = prefab.transform.InverseTransformPoint(corner);
                if (!initialized)
                {
                    result = new Bounds(local, Vector3.zero);
                    initialized = true;
                }
                else
                {
                    result.Encapsulate(local);
                }
            }
        }

        return initialized;
    }

    private static string MakeUniqueName(string baseName, HashSet<string> used)
    {
        string candidate = baseName;
        int suffix = 1;
        while (!used.Add(candidate))
            candidate = baseName + "_" + suffix++;
        return candidate;
    }
}
