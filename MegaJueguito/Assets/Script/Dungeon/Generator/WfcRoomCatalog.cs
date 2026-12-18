using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WfcRoomPiece
{
    [SerializeField] private List<GameObject> prefabs = new List<GameObject>();
    [SerializeField] private bool canBeStart;
    [SerializeField] private bool canBeEnd;
    [Tooltip("Máximo total de instancias de esta familia por piso. 0 significa sin límite.")]
    [SerializeField, Min(0)] private int maxInstances;
    [SerializeField, Min(1)] private float weight = 1f;

    public IReadOnlyList<GameObject> Prefabs { get { return prefabs; } }
    public bool CanBeStart { get { return canBeStart; } }
    public bool CanBeEnd { get { return canBeEnd; } }
    public int MaxInstances { get { return Mathf.Max(0, maxInstances); } }
    public float Weight { get { return Mathf.Max(0.001f, weight); } }
}

/// <summary>Máscara de puertas en orden fijo: Norte, Este, Sur, Oeste.</summary>
public struct WfcRoomOrientationMask
{
    public bool North { get; private set; }
    public bool East { get; private set; }
    public bool South { get; private set; }
    public bool West { get; private set; }

    public WfcRoomOrientationMask(IEnumerable<TeleportOrientation> openSides)
    {
        North = false;
        East = false;
        South = false;
        West = false;

        if (openSides == null) return;
        foreach (TeleportOrientation side in openSides)
        {
            switch (side)
            {
                case TeleportOrientation.North: North = true; break;
                case TeleportOrientation.East: East = true; break;
                case TeleportOrientation.South: South = true; break;
                case TeleportOrientation.West: West = true; break;
            }
        }
    }

    public bool HasDoor(TeleportOrientation side)
    {
        switch (side)
        {
            case TeleportOrientation.North: return North;
            case TeleportOrientation.East: return East;
            case TeleportOrientation.South: return South;
            case TeleportOrientation.West: return West;
            default: return false;
        }
    }

    public override string ToString()
    {
        return "N:" + North + " E:" + East + " S:" + South + " O:" + West;
    }
}

/// <summary>Variante reconocida y lista para el solver y el constructor.</summary>
public sealed class WfcRoomOption
{
    public WfcRoomPiece Source { get; private set; }
    public GameObject Prefab { get; private set; }
    public string PieceName { get; private set; }
    public WfcRoomOrientationMask OrientationMask { get; private set; }
    public WfcRoomEnemyRules EnemyRules { get; private set; }
    public float Weight { get; private set; }
    public bool CanBeStart { get { return Source != null && Source.CanBeStart; } }
    public bool CanBeEnd { get { return Source != null && Source.CanBeEnd; } }
    public int MaxInstances { get { return Source != null ? Source.MaxInstances : 0; } }
    public bool IsEmpty { get { return Prefab == null; } }

    public WfcRoomOption(WfcRoomPiece source, GameObject prefab, string pieceName,
        WfcRoomOrientationMask orientationMask, float weight, WfcRoomEnemyRules enemyRules)
    {
        Source = source;
        Prefab = prefab;
        PieceName = pieceName;
        OrientationMask = orientationMask;
        Weight = weight;
        EnemyRules = enemyRules != null ? enemyRules.CreateSnapshot() : new WfcRoomEnemyRules();
    }

    public static WfcRoomOption Empty
    {
        get { return new WfcRoomOption(null, null, "VACIO", default(WfcRoomOrientationMask), 1f, null); }
    }
}

/// <summary>Reconoce y valida las familias de salas configuradas en el Inspector.</summary>
public class WfcRoomCatalog : MonoBehaviour
{
    [SerializeField] private List<WfcRoomPiece> roomPieces = new List<WfcRoomPiece>();

    /// <summary>
    /// Hace una pasada por el catálogo: valida cada prefab y, si todo es correcto,
    /// devuelve las opciones que consumen el solver y el constructor.
    /// </summary>
    public bool TryBuildOptions(out List<WfcRoomOption> options, out List<string> errors)
    {
        options = new List<WfcRoomOption>();
        errors = new List<string>();
        bool foundStartPiece = false;
        bool foundEndPiece = false;
        HashSet<string> usedKeys = new HashSet<string>();

        if (roomPieces == null || roomPieces.Count == 0)
        {
            errors.Add("Añade familias de salas al catálogo.");
            return false;
        }

        for (int pieceIndex = 0; pieceIndex < roomPieces.Count; pieceIndex++)
        {
            WfcRoomPiece piece = roomPieces[pieceIndex];
            if (piece == null)
            {
                errors.Add("La familia " + (pieceIndex + 1) + " está vacía.");
                continue;
            }

            if (piece.Prefabs == null || piece.Prefabs.Count == 0)
            {
                errors.Add("La familia " + (pieceIndex + 1) + " no tiene prefabs.");
                continue;
            }

            List<GameObject> prefabs = GetUniquePrefabs(piece, errors);
            if (prefabs.Count == 0) continue;

            List<RecognizedPrefab> recognized = new List<RecognizedPrefab>();

            foreach (GameObject prefab in prefabs)
            {
                WfcRoomOrientationMask mask;
                WfcRoomEnemyRules enemyRules;
                if (!TryInspectPrefab(prefab, errors, out mask, out enemyRules))
                    continue;

                recognized.Add(new RecognizedPrefab(prefab, mask, enemyRules));
            }

            if (recognized.Count == 0) continue;
            // The solver reserves every end option for the final cell, so a
            // start family must not also be marked as an end family.
            if (piece.CanBeStart && !piece.CanBeEnd) foundStartPiece = true;
            if (piece.CanBeEnd) foundEndPiece = true;

            // Conserva el peso total de la familia aunque tenga varias variantes.
            float variantWeight = piece.Weight / recognized.Count;
            foreach (RecognizedPrefab item in recognized)
            {
                string key = CreateUniqueKey(item.Prefab.name, usedKeys);
                options.Add(new WfcRoomOption(piece, item.Prefab, key, item.OrientationMask,
                    variantWeight, item.EnemyRules));
            }
        }

        if (!foundStartPiece)
            errors.Add("Al menos una familia válida debe permitir ser inicio y no estar marcada como final.");
        if (!foundEndPiece) errors.Add("Al menos una familia válida debe permitir ser sala final.");
        return errors.Count == 0;
    }

    private static List<GameObject> GetUniquePrefabs(WfcRoomPiece piece, List<string> errors)
    {
        List<GameObject> prefabs = new List<GameObject>();
        HashSet<GameObject> seen = new HashSet<GameObject>();
        foreach (GameObject prefab in piece.Prefabs)
        {
            if (prefab == null || !seen.Add(prefab))
            {
                errors.Add("Una familia contiene un prefab vacío o repetido.");
                continue;
            }
            prefabs.Add(prefab);
        }
        return prefabs;
    }

    private static bool TryInspectPrefab(GameObject prefab, List<string> errors,
        out WfcRoomOrientationMask mask, out WfcRoomEnemyRules enemyRules)
    {
        mask = default(WfcRoomOrientationMask);
        enemyRules = new WfcRoomEnemyRules();
        WfcRoomOrientationMask inspectedMask = default(WfcRoomOrientationMask);
        WfcRoomEnemyRules inspectedEnemyRules = new WfcRoomEnemyRules();
        bool valid = false;

        InspectPrefabRoom(prefab, (roomInfo, controller, teleports) =>
        {
            int errorsBefore = errors.Count;
            if (roomInfo == null || controller == null)
            {
                errors.Add("'" + prefab.name + "' necesita RoomInfo y TpController.");
                return;
            }

            inspectedEnemyRules = roomInfo.EnemyRules.CreateSnapshot();
            if (inspectedEnemyRules.CanContainEnemies && !inspectedEnemyRules.HasValidEncounterOption)
                errors.Add("'" + prefab.name + "' permite encuentros, pero no tiene CombatEncounterDefinition asignados en RoomInfo.");

            HashSet<TeleportOrientation> checkedSides = new HashSet<TeleportOrientation>();
            foreach (RoomTeleport teleport in teleports)
            {
                if (teleport == null) continue;

                if (!checkedSides.Add(teleport.Orientation))
                    errors.Add("'" + prefab.name + "' tiene más de un TP en " + teleport.Orientation + ".");

                if (teleport.FindInteractionSensor() == null)
                    errors.Add("El TP " + teleport.Orientation + " de '" + prefab.name +
                               "' no tiene InteractionSensor.");
            }

            if (checkedSides.Count == 0)
                errors.Add("'" + prefab.name + "' no tiene teletransportes activos.");

            inspectedMask = new WfcRoomOrientationMask(checkedSides);
            valid = errors.Count == errorsBefore;
        });

        mask = inspectedMask;
        enemyRules = inspectedEnemyRules;
        return valid;
    }

    private static string CreateUniqueKey(string prefabName, HashSet<string> usedKeys)
    {
        string baseName = string.IsNullOrWhiteSpace(prefabName) ? "Room" : prefabName.Trim();
        if (usedKeys.Add(baseName)) return baseName;

        int suffix = 2;
        string candidate;
        do
        {
            candidate = baseName + "_" + suffix++;
        }
        while (!usedKeys.Add(candidate));

        return candidate;
    }

    // Prefab variants may not expose inherited components on the asset object.
    // Inspect a temporary instance only in that case, and always destroy it.
    private static void InspectPrefabRoom(GameObject prefab,
        Action<RoomInfo, TpController, List<RoomTeleport>> inspect)
    {
        if (prefab == null || inspect == null) return;

        RoomInfo roomInfo = prefab.GetComponentInChildren<RoomInfo>(true);
        TpController controller = prefab.GetComponentInChildren<TpController>(true);
        List<RoomTeleport> teleports = roomInfo != null ? roomInfo.GetActiveTeleports() : new List<RoomTeleport>();
        if (roomInfo != null && controller != null && teleports.Count > 0)
        {
            inspect(roomInfo, controller, teleports);
            return;
        }

        GameObject inspectionInstance = Instantiate(prefab);
        try
        {
            roomInfo = inspectionInstance.GetComponentInChildren<RoomInfo>(true);
            controller = inspectionInstance.GetComponentInChildren<TpController>(true);
            if (roomInfo != null) roomInfo.RefreshReferences();
            teleports = roomInfo != null ? roomInfo.GetActiveTeleports() : new List<RoomTeleport>();
            inspect(roomInfo, controller, teleports);
        }
        finally
        {
            if (Application.isPlaying) Destroy(inspectionInstance);
            else DestroyImmediate(inspectionInstance);
        }
    }

    [ContextMenu("Validate and log WFC options")]
    private void ValidateAndLogVariants()
    {
        List<WfcRoomOption> options;
        List<string> errors;
        if (!TryBuildOptions(out options, out errors))
        {
            foreach (string error in errors) Debug.LogError("WFC catalog: " + error, this);
            return;
        }

        Debug.Log("WFC catalog valid. Found " + options.Count + " prefab variants. " +
                  "Orientation masks use [North, East, South, West].", this);
        foreach (WfcRoomOption option in options)
            Debug.Log(option.PieceName + " | doors: " + option.OrientationMask +
                      " | max instances: " + (option.MaxInstances == 0 ? "unlimited" : option.MaxInstances.ToString()) +
                      " | weight: " + option.Weight + " | start: " + option.CanBeStart +
                      " | end: " + option.CanBeEnd + " | encounters: " +
                      (option.EnemyRules != null && option.EnemyRules.CanContainEnemies
                          ? option.EnemyRules.EncounterOptions.Count.ToString()
                          : "disabled"), this);
    }

    private sealed class RecognizedPrefab
    {
        public readonly GameObject Prefab;
        public readonly WfcRoomOrientationMask OrientationMask;
        public readonly WfcRoomEnemyRules EnemyRules;

        public RecognizedPrefab(GameObject prefab, WfcRoomOrientationMask orientationMask,
            WfcRoomEnemyRules enemyRules)
        {
            Prefab = prefab;
            OrientationMask = orientationMask;
            EnemyRules = enemyRules != null ? enemyRules.CreateSnapshot() : new WfcRoomEnemyRules();
        }
    }
}
