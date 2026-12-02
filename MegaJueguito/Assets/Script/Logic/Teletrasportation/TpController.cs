using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Room-local access point for the teleporters registered by its RoomInfo.
/// This component belongs on the room's GameObject named "TpController".
/// </summary>
[DisallowMultipleComponent]
public class TpController : MonoBehaviour
{
    private static readonly RoomTeleport[] EmptyTeleportList = new RoomTeleport[0];

    [SerializeField] private RoomInfo roomInfo;

    public RoomInfo RoomInfo
    {
        get { return roomInfo; }
    }

    public int TeleportCount
    {
        get { return roomInfo != null ? roomInfo.GetActiveTeleports().Count : 0; }
    }

    public IReadOnlyList<RoomTeleport> Teleports
    {
        get { return roomInfo != null ? roomInfo.GetActiveTeleports() : EmptyTeleportList; }
    }

    private void Reset()
    {
        RefreshReferences();
    }

    private void Awake()
    {
        RefreshReferences();
    }

    private void OnValidate()
    {
        if (roomInfo == null)
            roomInfo = FindRoomInfo();

        if (roomInfo != null)
            roomInfo.SetTpController(this);
    }

    /// <summary>Refreshes this controller's link to the room and its portal list.</summary>
    public void RefreshReferences()
    {
        if (roomInfo == null)
            roomInfo = FindRoomInfo();

        if (roomInfo == null)
            return;

        roomInfo.SetTpController(this);
        roomInfo.RefreshReferences();
    }

    /// <summary>Finds the room's first portal with the requested orientation.</summary>
    public bool TryGetTeleport(TeleportOrientation orientation, out RoomTeleport teleport)
    {
        if (roomInfo != null)
            return roomInfo.TryGetTeleport(orientation, out teleport);

        teleport = null;
        return false;
    }

    private RoomInfo FindRoomInfo()
    {
        Transform current = transform;
        while (current != null)
        {
            RoomInfo directInfo = current.GetComponent<RoomInfo>();
            if (directInfo != null && directInfo.RoomRootTransform == current)
                return directInfo;

            RoomInfo[] childInfos = current.GetComponentsInChildren<RoomInfo>(true);
            for (int i = 0; i < childInfos.Length; i++)
            {
                if (childInfos[i] != null && childInfos[i].RoomRootTransform == current)
                    return childInfos[i];
            }

            current = current.parent;
        }

        return null;
    }
}
