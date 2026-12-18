using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores the identity and teleport references for one room.
/// Place this component on the room root or on a child named "RoomInfo".
/// </summary>
[DisallowMultipleComponent]
public class RoomInfo : MonoBehaviour
{
    private const string TpControllerObjectName = "TpController";

    [Header("Room")]
    [SerializeField] private string roomName;

    [Header("Teletransporte")]
    [Tooltip("Componente TpController de esta sala. Se busca automáticamente en el objeto TpController si está vacío.")]
    [SerializeField] private TpController tpController;

    [Tooltip("Distancia desde el punto del TP de llegada hacia el interior de esta sala. La orientación del TP determina la dirección.")]
    [SerializeField, Min(0f)] private float distanceFromTeleport = 1.5f;

    [Tooltip("Teletransportes RoomTeleport encontrados dentro de esta sala. Se actualiza al validar o refrescar referencias.")]
    [SerializeField] private List<RoomTeleport> roomTeleports = new List<RoomTeleport>();

    [Header("Enemigos / Encuentros")]
    [Tooltip("Reglas y encuentros permitidos para esta sala. El catálogo WFC los reconoce; la generación aún no los instancia.")]
    [SerializeField] private WfcRoomEnemyRules enemyRules = new WfcRoomEnemyRules();

    // Permite colocar el componente en la raíz de la sala o en un hijo llamado "RoomInfo".
    private Transform RoomRoot
    {
        get
        {
            if (transform.name == "RoomInfo" && transform.parent != null)
                return transform.parent;

            return transform;
        }
    }

    public string RoomName
    {
        get { return string.IsNullOrWhiteSpace(roomName) ? RoomRoot.name : roomName; }
    }

    /// <summary>Componente controlador de teletransportes perteneciente a esta sala.</summary>
    public TpController TpControllerComponent
    {
        get { return tpController; }
    }

    /// <summary>Transform del objeto controlador de teletransportes perteneciente a esta sala.</summary>
    public Transform TpControllerTransform
    {
        get { return tpController != null ? tpController.transform : null; }
    }

    public Transform RoomRootTransform
    {
        get { return RoomRoot; }
    }

    /// <summary>Arrival offset applied to portals belonging to this room.</summary>
    public float DistanceFromTeleport
    {
        get { return distanceFromTeleport; }
    }

    /// <summary>Teletransportes encontrados bajo la raíz de esta sala, en orden de jerarquía.</summary>
    public IReadOnlyList<RoomTeleport> RoomTeleports
    {
        get { return roomTeleports; }
    }

    /// <summary>Configuración de encuentros que el catálogo de salas reconoce para la generación futura.</summary>
    public WfcRoomEnemyRules EnemyRules
    {
        get { return enemyRules ?? (enemyRules = new WfcRoomEnemyRules()); }
    }

    /// <summary>Reads currently active portals from the hierarchy instead of the cached Inspector list.</summary>
    public List<RoomTeleport> GetActiveTeleports()
    {
        List<RoomTeleport> active = new List<RoomTeleport>();
        RoomTeleport[] found = RoomRoot.GetComponentsInChildren<RoomTeleport>(true);
        foreach (RoomTeleport teleport in found)
            if (teleport != null && teleport.enabled && IsSelfAndParentsActive(teleport.transform))
                active.Add(teleport);
        return active;
    }

    public int TeleportCount
    {
        get { return roomTeleports.Count; }
    }

    private void Reset()
    {
        if (string.IsNullOrWhiteSpace(roomName))
            roomName = RoomRoot.name;

        RefreshReferences();
    }

    private void Awake()
    {
        RefreshReferences();
    }

    private void OnValidate()
    {
        distanceFromTeleport = Mathf.Max(0f, distanceFromTeleport);

        if (string.IsNullOrWhiteSpace(roomName))
            roomName = RoomRoot.name;

        if (tpController == null)
            tpController = FindTpController(RoomRoot);

        RefreshTeleportList();
    }

    /// <summary>
    /// Updates the controller reference and the list of portals under this room.
    /// Call this after adding, removing, or moving portals in the hierarchy.
    /// </summary>
    public void RefreshReferences()
    {
        if (string.IsNullOrWhiteSpace(roomName))
            roomName = RoomRoot.name;

        if (tpController == null)
            tpController = FindTpController(RoomRoot);

        RefreshTeleportList();
    }

    /// <summary>Allows a room's display name to differ from its GameObject name.</summary>
    public void SetRoomName(string value)
    {
        roomName = string.IsNullOrWhiteSpace(value) ? RoomRoot.name : value.Trim();
    }

    /// <summary>Links this room to its own TpController object.</summary>
    public bool SetTpController(TpController controller)
    {
        if (controller != null && !controller.transform.IsChildOf(RoomRoot))
        {
            Debug.LogError("El TpController asignado debe ser hijo de esta sala.", this);
            return false;
        }

        tpController = controller;
        return true;
    }

    /// <summary>Returns the first portal on the requested side, if one exists.</summary>
    public bool TryGetTeleport(TeleportOrientation orientation, out RoomTeleport teleport)
    {
        for (int i = 0; i < roomTeleports.Count; i++)
        {
            RoomTeleport candidate = roomTeleports[i];
            if (candidate != null && candidate.enabled &&
                IsSelfAndParentsActive(candidate.transform) && candidate.Orientation == orientation)
            {
                teleport = candidate;
                return true;
            }
        }

        teleport = null;
        return false;
    }

    private void RefreshTeleportList()
    {
        roomTeleports.Clear();
        RoomTeleport[] found = RoomRoot.GetComponentsInChildren<RoomTeleport>(true);
        foreach (RoomTeleport teleport in found)
            if (teleport != null && teleport.enabled && IsSelfAndParentsActive(teleport.transform))
                roomTeleports.Add(teleport);
    }

    private static bool IsSelfAndParentsActive(Transform target)
    {
        Transform current = target;
        while (current != null)
        {
            if (!current.gameObject.activeSelf) return false;
            current = current.parent;
        }
        return true;
    }

    private static TpController FindTpController(Transform roomRoot)
    {
        Transform controllerTransform = FindDescendantByName(roomRoot, TpControllerObjectName);
        return controllerTransform != null ? controllerTransform.GetComponent<TpController>() : null;
    }

    private static Transform FindDescendantByName(Transform parent, string targetName)
    {
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.name == targetName)
                return child;

            Transform nestedResult = FindDescendantByName(child, targetName);
            if (nestedResult != null)
                return nestedResult;
        }

        return null;
    }
}
