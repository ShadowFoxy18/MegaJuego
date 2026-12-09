using System.Collections;
using UnityEngine;

/// <summary>Side of a teleport within its room's local cardinal orientation.</summary>
public enum TeleportOrientation
{
    North,
    East,
    South,
    West
}

/// <summary>
/// Teleports an actor to a room marker while the screen is covered in black.
/// Call Teleport(GameObject) from the interaction event.
/// </summary>
public class RoomTeleport : MonoBehaviour
{
    [Header("Orientación")]
    [Tooltip("Lado de la sala en el que está este acceso. Es una etiqueta lógica; no rota el objeto.")]
    [SerializeField] private TeleportOrientation orientation = TeleportOrientation.North;

    [Header("Destino")]
    [SerializeField] private Transform destination;
    [SerializeField] private InteractionSensor destinationInteractionSensor;

    [Header("Fundido")]
    [SerializeField, Min(0f)] private float blackHoldDuration = 0.15f;

    private static bool transitionInProgress;
    private bool isTeleporting;

    public TeleportOrientation Orientation { get { return orientation; } }
    public Transform Destination { get { return destination; } }

    /// <summary>Shares the transition lock with non-room teleports such as stairs.</summary>
    public static bool TryBeginExternalTransition()
    {
        if (transitionInProgress) return false;
        transitionInProgress = true;
        return true;
    }

    public static void EndExternalTransition() { transitionInProgress = false; }

    /// <summary>
    /// Finds the interaction sensor paired with this TP. In the shared TP prefab,
    /// the sensor and teleport are siblings under the same interaction container.
    /// </summary>
    public InteractionSensor FindInteractionSensor()
    {
        Transform current = transform;
        while (current != null)
        {
            // Stop before scanning the whole room, which could return another door's sensor.
            if (current.GetComponentInChildren<RoomInfo>(true) != null) break;

            InteractionSensor sensor = current.GetComponentInChildren<InteractionSensor>(true);
            if (sensor != null) return sensor;
            current = current.parent;
        }

        return null;
    }

    /// <summary>Assigns the destination used by this portal.</summary>
    public void SetDestination(Transform target, InteractionSensor targetSensor = null)
    {
        destination = target;
        destinationInteractionSensor = targetSensor;
    }

    /// <summary>Connect this to the interaction event that runs when the player presses Interact.</summary>
    public void Teleport(GameObject actor)
    {
        if (isTeleporting || transitionInProgress)
            return;

        if (actor == null)
        {
            Debug.LogWarning("RoomTeleport necesita recibir el GameObject del actor.", this);
            return;
        }

        InteractionSensor sourceSensor = FindInteractionSensor();
        if (sourceSensor == null || !sourceSensor.IsInside(actor))
            return;

        if (destination == null)
        {
            Debug.LogWarning("Asigna el punto de destino en el Inspector.", this);
            return;
        }

        if (GlobalSceneManager.Instance == null || !GlobalSceneManager.Instance.IsReady)
        {
            Debug.LogWarning("No se encontró un GlobalSceneManager activo.", this);
            return;
        }

        StartCoroutine(TeleportRoutine(actor));
    }

    /// <summary>Convenience method for events without a GameObject argument.</summary>
    public void TeleportPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogWarning("No se encontró ningún GameObject con el tag Player.", this);
            return;
        }

        Teleport(player);
    }

    private IEnumerator TeleportRoutine(GameObject actor)
    {
        isTeleporting = true;
        transitionInProgress = true;

        MovementBehavior[] movementScripts = actor != null
            ? actor.GetComponentsInChildren<MovementBehavior>(true)
            : System.Array.Empty<MovementBehavior>();
        bool[] wasEnabled = new bool[movementScripts.Length];
        try
        {
            for (int i = 0; i < movementScripts.Length; i++)
            {
                if (movementScripts[i] == null) continue;
                wasEnabled[i] = movementScripts[i].enabled;
                movementScripts[i].enabled = false;
            }

            GlobalSceneManager fade = GlobalSceneManager.Instance;
            if (fade == null || !fade.IsReady || actor == null || destination == null)
                yield break;

            yield return fade.OscurecerYEsperar();

            if (actor == null || destination == null)
            {
                yield return fade.AclararYEsperar();
                yield break;
            }

            // Evita que el sensor de llegada ofrezca inmediatamente el teletransporte de vuelta.
            InteractionSensor arrivalSensor = destinationInteractionSensor;
            if (arrivalSensor == null)
            {
                RoomTeleport arrivalTeleport = FindDestinationTeleport();
                if (arrivalTeleport != null)
                    arrivalSensor = arrivalTeleport.FindInteractionSensor();
            }

            if (arrivalSensor != null)
                arrivalSensor.BlockActorUntilExit(actor);

            Rigidbody2D body = actor.GetComponent<Rigidbody2D>();
            Vector3 destinationPosition = GetArrivalPosition();
            if (body != null)
            {
                body.position = destinationPosition;
                body.linearVelocity = Vector2.zero;
                body.angularVelocity = 0f;
            }
            else
            {
                actor.transform.position = destinationPosition;
            }

            actor.transform.rotation = destination.rotation;
            Physics2D.SyncTransforms();

            if (blackHoldDuration > 0f)
                yield return new WaitForSecondsRealtime(blackHoldDuration);

            fade = GlobalSceneManager.Instance;
            if (fade != null && fade.IsReady)
                yield return fade.AclararYEsperar();
        }
        finally
        {
            // Las corrutinas pueden terminar antes de tiempo si se destruye el actor,
            // el destino o el objeto que inició la transición.
            for (int i = 0; i < movementScripts.Length; i++)
                if (movementScripts[i] != null)
                    movementScripts[i].enabled = wasEnabled[i];

            isTeleporting = false;
            transitionInProgress = false;
        }
    }

    private Vector3 GetArrivalPosition()
    {
        Vector3 position = destination.position;
        RoomTeleport destinationTeleport = FindDestinationTeleport();
        if (destinationTeleport == null)
            return position;

        RoomInfo destinationRoom = FindDestinationRoom(destinationTeleport);
        if (destinationRoom == null)
            return position;

        return position + GetInwardDirection(destinationTeleport, destinationRoom) * destinationRoom.DistanceFromTeleport;
    }

    private RoomTeleport FindDestinationTeleport()
    {
        RoomTeleport teleport = destination.GetComponent<RoomTeleport>();
        if (teleport != null) return teleport;

        teleport = destination.GetComponentInParent<RoomTeleport>();
        if (teleport != null) return teleport;

        return destination.GetComponentInChildren<RoomTeleport>(true);
    }

    private static RoomInfo FindDestinationRoom(RoomTeleport teleport)
    {
        Transform current = teleport.transform;
        while (current != null)
        {
            RoomInfo directInfo = current.GetComponent<RoomInfo>();
            if (directInfo != null && directInfo.RoomRootTransform == current)
                return directInfo;

            RoomInfo[] childInfos = current.GetComponentsInChildren<RoomInfo>(true);
            for (int i = 0; i < childInfos.Length; i++)
                if (childInfos[i] != null && childInfos[i].RoomRootTransform == current)
                    return childInfos[i];

            current = current.parent;
        }

        return null;
    }

    private static Vector3 GetInwardDirection(RoomTeleport teleport, RoomInfo room)
    {
        Vector3 localOutward;
        switch (teleport.Orientation)
        {
            case TeleportOrientation.North: localOutward = Vector3.up; break;
            case TeleportOrientation.East: localOutward = Vector3.right; break;
            case TeleportOrientation.South: localOutward = Vector3.down; break;
            case TeleportOrientation.West: localOutward = Vector3.left; break;
            default: localOutward = Vector3.zero; break;
        }

        Vector3 outward = room.RoomRootTransform.TransformDirection(localOutward).normalized;
        return -outward;
    }

}
