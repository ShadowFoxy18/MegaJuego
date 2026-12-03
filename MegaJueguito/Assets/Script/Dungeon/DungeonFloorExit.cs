using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lets the player advance to a newly generated floor while inside this TP's
/// interaction sensor. Attach it beside InteractionSensor2D on the stair TP.
/// </summary>
[RequireComponent(typeof(InteractionSensor2D))]
public class DungeonFloorExit : MonoBehaviour
{
    [Header("Generación")]
    [SerializeField] private WfcDungeonGenerator dungeonGenerator;

    [Header("Interacción")]
    [SerializeField] private InputActionAsset playerInputActions;
    [SerializeField] private string interactActionPath = "DungeonMovement/Interact";

    [Header("Fundido")]
    [SerializeField, Min(0f)] private float blackHoldDuration = 0.15f;

    private InteractionSensor2D sensor;
    private InputAction interactAction;
    private GameObject actorInside;
    private bool transitionRunning;

    private void Awake()
    {
        sensor = GetComponent<InteractionSensor2D>();
        if (dungeonGenerator == null)
            dungeonGenerator = FindFirstObjectByType<WfcDungeonGenerator>();

        if (playerInputActions == null)
        {
            Debug.LogError("Asigna Player.inputactions a DungeonFloorExit.", this);
            enabled = false;
            return;
        }

        interactAction = playerInputActions.FindAction(interactActionPath, throwIfNotFound: false);
        if (interactAction == null)
        {
            Debug.LogError("No se encontró la acción '" + interactActionPath + "'.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (sensor != null)
        {
            sensor.AddActorEnteredListener(OnActorEntered);
            sensor.AddActorExitedListener(OnActorExited);
        }

        // The action belongs to a shared Player.inputactions asset. Keep it
        // enabled across room destruction so the next floor can use it too.
        interactAction?.Enable();
    }

    private void OnDisable()
    {
        if (sensor != null)
        {
            sensor.RemoveActorEnteredListener(OnActorEntered);
            sensor.RemoveActorExitedListener(OnActorExited);
        }

        actorInside = null;
    }

    private void Update()
    {
        if (transitionRunning || actorInside == null || interactAction == null ||
            !interactAction.WasPressedThisFrame())
            return;

        if (dungeonGenerator == null)
            dungeonGenerator = FindFirstObjectByType<WfcDungeonGenerator>();
        if (dungeonGenerator == null)
        {
            Debug.LogError("No se encontró WfcDungeonGenerator en la escena.", this);
            return;
        }

        transitionRunning = dungeonGenerator.BeginFloorTransition(actorInside, blackHoldDuration, this);
    }

    private void OnActorEntered(GameObject actor) { actorInside = actor; }

    private void OnActorExited(GameObject actor)
    {
        if (actorInside == actor) actorInside = null;
    }

    public void OnFloorTransitionFinished() { transitionRunning = false; }
}
