using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Registers the rooms in this map and applies manually authored room-to-room links.
/// Place one supervisor in the scene, then add one connection per adjacent room pair.
/// </summary>
[DisallowMultipleComponent]
public class RoomConnectionSupervisor : MonoBehaviour
{
    [Serializable]
    public class RoomConnection
    {
        [Tooltip("Primera sala y orientación de su salida.")]
        public RoomInfo roomA;
        public TeleportOrientation exitA;

        [Tooltip("Sala adyacente y orientación de la salida que la conecta con la primera.")]
        public RoomInfo roomB;
        public TeleportOrientation exitB;

        [Tooltip("Enlaza también el portal de B de vuelta al portal de A.")]
        public bool twoWay = true;
    }

    [Header("Salas del mapa")]
    [SerializeField] private List<RoomInfo> rooms = new List<RoomInfo>();

    [Header("Conexiones manuales")]
    [SerializeField] private List<RoomConnection> connections = new List<RoomConnection>();

    public IReadOnlyList<RoomInfo> Rooms { get { return rooms; } }
    public IReadOnlyList<RoomConnection> Connections { get { return connections; } }

    /// <summary>Links active doorway TPs between occupied neighboring WFC cells.</summary>
    public static void ConnectGeneratedGrid(RoomInfo[,] generatedRooms, UnityEngine.Object logContext = null)
    {
        List<string> errors;
        int linkedPairs;
        if (!TryConnectGeneratedGrid(generatedRooms, out errors, out linkedPairs, logContext))
        {
            foreach (string error in errors) Debug.LogError("WFC: " + error, logContext);
            return;
        }

        Debug.Log("Conexiones WFC bidireccionales aplicadas: " + linkedPairs + ".", logContext);
    }

    /// <summary>
    /// Validates every required adjacent link before assigning any destinations.
    /// Returns false without partial links when the room grid is inconsistent.
    /// </summary>
    public static bool TryConnectGeneratedGrid(RoomInfo[,] generatedRooms,
        out List<string> errors, out int linkedPairs, UnityEngine.Object logContext = null)
    {
        errors = new List<string>();
        linkedPairs = 0;
        if (generatedRooms == null)
        {
            errors.Add("No se recibió la cuadrícula de salas construidas.");
            return false;
        }

        List<GeneratedConnection> connections = new List<GeneratedConnection>();
        int width = generatedRooms.GetLength(0);
        int height = generatedRooms.GetLength(1);

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            RoomInfo room = generatedRooms[x, y];
            if (room == null) continue;
            if (x + 1 < width && generatedRooms[x + 1, y] != null)
                ValidateGeneratedPair(room, TeleportOrientation.East,
                    generatedRooms[x + 1, y], TeleportOrientation.West, connections, errors);
            if (y + 1 < height && generatedRooms[x, y + 1] != null)
                ValidateGeneratedPair(room, TeleportOrientation.North,
                    generatedRooms[x, y + 1], TeleportOrientation.South, connections, errors);
        }

        if (errors.Count > 0) return false;

        foreach (GeneratedConnection connection in connections)
        {
            connection.PortalA.SetDestination(connection.PortalB.transform, connection.SensorB);
            connection.PortalB.SetDestination(connection.PortalA.transform, connection.SensorA);
        }

        linkedPairs = connections.Count;
        return true;
    }

    private static void ValidateGeneratedPair(RoomInfo a, TeleportOrientation sideA,
        RoomInfo b, TeleportOrientation sideB, List<GeneratedConnection> connections, List<string> errors)
    {
        bool hasA = a.TryGetTeleport(sideA, out RoomTeleport portalA);
        bool hasB = b.TryGetTeleport(sideB, out RoomTeleport portalB);
        if (!hasA && !hasB) return;
        if (!hasA || !hasB)
        {
            errors.Add("Puertas incompatibles entre " + a.RoomName + " (" + sideA + ") y " +
                       b.RoomName + " (" + sideB + ").");
            return;
        }

        InteractionSensor2D sensorA = portalA.FindInteractionSensor();
        InteractionSensor2D sensorB = portalB.FindInteractionSensor();
        if (sensorA == null || sensorB == null)
        {
            errors.Add("Falta InteractionSensor2D en la conexión entre " + a.RoomName + " y " + b.RoomName + ".");
            return;
        }

        connections.Add(new GeneratedConnection(portalA, sensorA, portalB, sensorB));
    }

    private sealed class GeneratedConnection
    {
        public readonly RoomTeleport PortalA;
        public readonly InteractionSensor2D SensorA;
        public readonly RoomTeleport PortalB;
        public readonly InteractionSensor2D SensorB;

        public GeneratedConnection(RoomTeleport portalA, InteractionSensor2D sensorA,
            RoomTeleport portalB, InteractionSensor2D sensorB)
        {
            PortalA = portalA;
            SensorA = sensorA;
            PortalB = portalB;
            SensorB = sensorB;
        }
    }

    private void Awake()
    {
        RefreshRoomList();
        ApplyConnections();
    }

    private void OnValidate()
    {
        RemoveNullRooms();
    }

    /// <summary>Finds RoomInfo objects in the same scene and registers them.</summary>
    [ContextMenu("Actualizar lista de salas")]
    public void RefreshRoomList()
    {
        rooms.Clear();
        RoomInfo[] foundRooms = FindObjectsByType<RoomInfo>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        Array.Sort(foundRooms, CompareRoomOrder);

        for (int i = 0; i < foundRooms.Length; i++)
        {
            RoomInfo room = foundRooms[i];
            if (room == null || room.gameObject.scene != gameObject.scene)
                continue;

            room.RefreshReferences();
            if (!rooms.Contains(room))
                rooms.Add(room);
        }
    }

    /// <summary>Applies the manual connections configured above.</summary>
    [ContextMenu("Aplicar conexiones manuales")]
    public void ApplyConnections()
    {
        RemoveNullRooms();
        if (rooms.Count == 0)
            RefreshRoomList();

        var claimedPortals = new HashSet<RoomTeleport>();
        var resolved = new List<(RoomConnection connection, RoomTeleport portalA, RoomTeleport portalB)>();

        for (int i = 0; i < connections.Count; i++)
        {
            RoomConnection connection = connections[i];
            if (connection == null)
                continue;
            if (connection.roomA == null && connection.roomB == null)
                continue;
            if (connection.roomA == null || connection.roomB == null)
            {
                Debug.LogError($"Conexión {i + 1}: asigna las dos salas.", this);
                return;
            }
            if (connection.roomA == connection.roomB)
            {
                Debug.LogError($"Conexión {i + 1}: una sala no puede ser adyacente a sí misma.", this);
                return;
            }
            if (!rooms.Contains(connection.roomA) || !rooms.Contains(connection.roomB))
            {
                Debug.LogError($"Conexión {i + 1}: ambas salas deben estar registradas en este supervisor.", this);
                return;
            }
            if (!AreOpposite(connection.exitA, connection.exitB))
            {
                Debug.LogError($"Conexión {i + 1}: las orientaciones deben ser opuestas (Norte-Sur o Este-Oeste).", this);
                return;
            }
            if (!connection.roomA.TryGetTeleport(connection.exitA, out RoomTeleport portalA))
            {
                Debug.LogError($"Conexión {i + 1}: {connection.roomA.RoomName} no tiene portal {connection.exitA}.", this);
                return;
            }
            if (!connection.roomB.TryGetTeleport(connection.exitB, out RoomTeleport portalB))
            {
                Debug.LogError($"Conexión {i + 1}: {connection.roomB.RoomName} no tiene portal {connection.exitB}.", this);
                return;
            }
            if (claimedPortals.Contains(portalA) || (connection.twoWay && claimedPortals.Contains(portalB)))
            {
                Debug.LogError($"Conexión {i + 1}: un portal ya está asignado a otra conexión.", this);
                return;
            }

            claimedPortals.Add(portalA);
            if (connection.twoWay)
                claimedPortals.Add(portalB);
            resolved.Add((connection, portalA, portalB));
        }

        for (int i = 0; i < resolved.Count; i++)
        {
            var item = resolved[i];
            InteractionSensor2D sensorA = item.portalA.FindInteractionSensor();
            InteractionSensor2D sensorB = item.portalB.FindInteractionSensor();

            item.portalA.SetDestination(item.portalB.transform, sensorB);
            if (item.connection.twoWay)
                item.portalB.SetDestination(item.portalA.transform, sensorA);
        }

        Debug.Log($"{resolved.Count} conexiones manuales aplicadas.", this);
    }

    private void RemoveNullRooms()
    {
        for (int i = rooms.Count - 1; i >= 0; i--)
            if (rooms[i] == null)
                rooms.RemoveAt(i);
    }

    private static bool AreOpposite(TeleportOrientation a, TeleportOrientation b)
    {
        return (a == TeleportOrientation.North && b == TeleportOrientation.South)
            || (a == TeleportOrientation.South && b == TeleportOrientation.North)
            || (a == TeleportOrientation.East && b == TeleportOrientation.West)
            || (a == TeleportOrientation.West && b == TeleportOrientation.East);
    }

    private static int CompareRoomOrder(RoomInfo a, RoomInfo b)
    {
        if (a == null) return b == null ? 0 : 1;
        if (b == null) return -1;
        return string.Compare(a.RoomName, b.RoomName, StringComparison.Ordinal);
    }
}
