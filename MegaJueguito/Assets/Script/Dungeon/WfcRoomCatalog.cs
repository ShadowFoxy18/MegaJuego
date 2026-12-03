using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WfcRoomPiece
{
    [SerializeField] private List<GameObject> prefabs = new List<GameObject>();
    [SerializeField] private bool canBeStart;
    [SerializeField] private bool canBeEnd;
    [SerializeField, Min(0.001f)] private float weight = 1f;

    public IReadOnlyList<GameObject> Prefabs { get { return prefabs; } }
    public bool CanBeStart { get { return canBeStart; } }
    public bool CanBeEnd { get { return canBeEnd; } }
    public float Weight { get { return Mathf.Max(0.001f, weight); } }
}

/// <summary>Una variante concreta; sus puertas se leen desde RoomTeleport.</summary>
public class WfcRoomOption
{
    public WfcRoomPiece Source { get; private set; }
    public GameObject Prefab { get; private set; }
    public string PieceName { get; private set; }
    public List<TeleportOrientation> OpenSides { get; private set; }
    public float Weight { get; private set; }
    public bool CanBeStart { get { return Source != null && Source.CanBeStart; } }
    public bool CanBeEnd { get { return Source != null && Source.CanBeEnd; } }
    public bool IsEmpty { get { return Prefab == null; } }

    public WfcRoomOption(WfcRoomPiece source, GameObject prefab, string pieceName,
        List<TeleportOrientation> openSides, float weight)
    {
        Source = source;
        Prefab = prefab;
        PieceName = pieceName;
        OpenSides = openSides;
        Weight = weight;
    }

    public static WfcRoomOption Empty
    {
        get { return new WfcRoomOption(null, null, "VACIO", new List<TeleportOrientation>(), 1f); }
    }
}

/// <summary>Familias de variantes con reglas compartidas para el solver WFC.</summary>
public class WfcRoomCatalog : MonoBehaviour
{
    [SerializeField] private List<WfcRoomPiece> roomPieces = new List<WfcRoomPiece>();

    public IReadOnlyList<WfcRoomPiece> RoomPieces { get { return roomPieces.AsReadOnly(); } }

    public List<WfcRoomOption> BuildOptions()
    {
        List<WfcRoomOption> options = new List<WfcRoomOption>();
        Dictionary<string, int> nameUseCounts = new Dictionary<string, int>();

        foreach (WfcRoomPiece piece in roomPieces)
        {
            if (piece == null) continue;
            List<GameObject> validPrefabs = GetValidPrefabs(piece);
            if (validPrefabs.Count == 0) continue;

            foreach (GameObject prefab in validPrefabs)
            {
                List<TeleportOrientation> doors = ReadOpenSides(prefab);
                string baseName = prefab.name;
                nameUseCounts.TryGetValue(baseName, out int nameIndex);
                nameUseCounts[baseName] = nameIndex + 1;
                string displayName = nameIndex == 0 ? baseName : baseName + "_" + nameIndex;

                // Weight representa el peso total de la familia, no el número de variantes.
                options.Add(new WfcRoomOption(piece, prefab, displayName, doors,
                    piece.Weight / validPrefabs.Count));
            }
        }

        return options;
    }

    public List<string> ValidateCatalog()
    {
        List<string> errors = new List<string>();
        bool foundStartPiece = false;
        bool foundEndPiece = false;
        if (roomPieces.Count == 0) errors.Add("Añade familias de salas al catálogo.");

        foreach (WfcRoomPiece piece in roomPieces)
        {
            if (piece == null || piece.Prefabs.Count == 0)
            {
                errors.Add("Hay una familia vacía; añade al menos un prefab.");
                continue;
            }

            List<GameObject> validPrefabs = GetValidPrefabs(piece);
            if (validPrefabs.Count != piece.Prefabs.Count)
                errors.Add("Una familia contiene referencias vacías o repetidas.");

            List<TeleportOrientation> expectedDoors = null;
            foreach (GameObject prefab in validPrefabs)
            {
                RoomInfo roomInfo = prefab.GetComponentInChildren<RoomInfo>(true);
                TpController controller = prefab.GetComponentInChildren<TpController>(true);
                if (roomInfo == null || controller == null)
                {
                    errors.Add("'" + prefab.name + "' necesita RoomInfo y TpController.");
                    continue;
                }

                List<TeleportOrientation> doors = ReadOpenSides(prefab);
                if (doors.Count == 0)
                    errors.Add("'" + prefab.name + "' no tiene componentes RoomTeleport.");

                HashSet<TeleportOrientation> checkedSides = new HashSet<TeleportOrientation>();
                foreach (RoomTeleport teleport in GetActiveTeleports(prefab))
                {
                    if (!checkedSides.Add(teleport.Orientation))
                        errors.Add("'" + prefab.name + "' tiene más de un TP en " + teleport.Orientation +
                                   "; cada orientación debe tener un único TP.");
                    if (teleport.FindInteractionSensor() == null)
                        errors.Add("El TP " + teleport.Orientation + " de '" + prefab.name +
                                   "' no tiene InteractionSensor2D.");
                }

                if (expectedDoors == null) expectedDoors = doors;
                else if (!SameDoors(expectedDoors, doors))
                    errors.Add("Las variantes de una familia deben tener las mismas orientaciones de TP.");

                if (piece.CanBeStart) foundStartPiece = true;
                if (piece.CanBeEnd) foundEndPiece = true;
            }
        }

        if (!foundStartPiece) errors.Add("Al menos una familia debe permitir ser sala inicial.");
        if (!foundEndPiece) errors.Add("Al menos una familia debe permitir ser sala final.");
        return errors;
    }

    private static List<GameObject> GetValidPrefabs(WfcRoomPiece piece)
    {
        List<GameObject> result = new List<GameObject>();
        foreach (GameObject prefab in piece.Prefabs)
            if (prefab != null && !result.Contains(prefab)) result.Add(prefab);
        return result;
    }

    private static List<TeleportOrientation> ReadOpenSides(GameObject prefab)
    {
        List<TeleportOrientation> sides = new List<TeleportOrientation>();
        foreach (RoomTeleport teleport in GetActiveTeleports(prefab))
        {
            if (!sides.Contains(teleport.Orientation)) sides.Add(teleport.Orientation);
        }
        sides.Sort();
        return sides;
    }

    // Read the prefab hierarchy directly. Do not go through TpController/RoomInfo:
    // prefab variants can override their serialized RoomInfo list to size zero,
    // even while the nested RoomTeleport components still exist in the prefab.
    private static List<RoomTeleport> GetActiveTeleports(GameObject prefab)
    {
        List<RoomTeleport> result = new List<RoomTeleport>();
        if (prefab == null) return result;

        CollectActiveTeleports(prefab.transform, result);

        // Unity does not always expose components inside nested prefab overrides
        // when querying the prefab asset itself. In that case inspect a temporary
        // instance, which resolves the full hierarchy exactly as generation does.
        if (result.Count == 0)
        {
            GameObject inspectionInstance = Instantiate(prefab);
            CollectActiveTeleports(inspectionInstance.transform, result);
            if (Application.isPlaying) Destroy(inspectionInstance);
            else DestroyImmediate(inspectionInstance);
        }

        return result;
    }

    private static void CollectActiveTeleports(Transform root, List<RoomTeleport> result)
    {
        foreach (RoomTeleport teleport in root.GetComponentsInChildren<RoomTeleport>(true))
            // Catalog validation describes the prefab's configured doors. Unity
            // may disable the whole door object for runtime transitions, so do not
            // use active/enabled state as a proxy for whether the piece has a door.
            if (teleport != null)
                result.Add(teleport);
    }

    private static bool SameDoors(List<TeleportOrientation> a, List<TeleportOrientation> b)
    {
        if (a.Count != b.Count) return false;
        for (int i = 0; i < a.Count; i++) if (a[i] != b[i]) return false;
        return true;
    }

    [ContextMenu("Validate and log WFC options")]
    private void ValidateAndLogVariants()
    {
        List<string> errors = ValidateCatalog();
        if (errors.Count > 0)
        {
            foreach (string error in errors) Debug.LogError("WFC catalog: " + error, this);
            return;
        }

        List<WfcRoomOption> options = BuildOptions();
        Debug.Log("WFC catalog valid. Found " + options.Count + " prefab variants:", this);
        foreach (WfcRoomOption option in options)
            Debug.Log(option.PieceName + " | doors: " + string.Join(", ", option.OpenSides) +
                      " | weight: " + option.Weight + " | start: " + option.CanBeStart +
                      " | end: " + option.CanBeEnd, this);
    }
}
