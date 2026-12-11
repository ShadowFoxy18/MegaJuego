using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Requests a scene change from the global manager when the player presses the
/// configured Interact action while inside this sensor.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(InteractionSensor))]
public class SceneTransitionInteractor : MonoBehaviour
{
    [Header("Interacción")]
    [SerializeField] private InteractionSensor interactionSensor;
    [SerializeField] private InputActionAsset playerInputActions;
    [SerializeField] private string interactActionPath = "DungeonMovement/Interact";

    [Header("Destino")]
    [SerializeField] private string sceneName = "Dungeon";
    [Tooltip("Guarda la escena y la posición del jugador antes de cambiar. Otro sistema puede volver con GlobalSceneManager.")]
    [SerializeField] private bool savePosition;

    private InputAction interactAction;
    private GameObject actorInside;
    private bool loadingScene;

    private void Awake()
    {
        if (interactionSensor == null)
            interactionSensor = GetComponent<InteractionSensor>();
        if (interactionSensor == null)
            interactionSensor = GetComponentInChildren<InteractionSensor>(true);

        ResolveAction();
    }

    private void OnEnable()
    {
        if (interactionSensor != null)
        {
            interactionSensor.AddActorEnteredListener(OnActorEntered);
            interactionSensor.AddActorExitedListener(OnActorExited);

            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && interactionSensor.IsInside(player))
                actorInside = player;
        }

        interactAction?.Enable();
    }

    private void OnDisable()
    {
        if (interactionSensor != null)
        {
            interactionSensor.RemoveActorEnteredListener(OnActorEntered);
            interactionSensor.RemoveActorExitedListener(OnActorExited);
        }

        // Player.inputactions is shared with movement and other interaction
        // components. Do not disable the shared action when this portal exits.
        actorInside = null;
    }

    private void Update()
    {
        if (loadingScene || actorInside == null || interactAction == null ||
            !interactAction.WasPressedThisFrame())
            return;

        if (interactionSensor == null || !interactionSensor.IsInside(actorInside))
        {
            actorInside = null;
            return;
        }

        GlobalSceneManager manager = GlobalSceneManager.Instance;
        if (manager == null)
        {
            Debug.LogError("No existe una instancia de GlobalSceneManager.", this);
            return;
        }

        loadingScene = manager.RequestSceneLoad(sceneName, savePosition, actorInside.transform);
    }

    /// <summary>Configuration hook for portals created with a generated room.</summary>
    public void Configure(InteractionSensor sensor, InputActionAsset inputActions, string targetScene)
    {
        interactionSensor = sensor;
        playerInputActions = inputActions;
        sceneName = targetScene;
        ResolveAction();
    }

    private void ResolveAction()
    {
        interactAction = null;
        if (playerInputActions == null)
        {
            Debug.LogError("Asigna Player.inputactions a SceneTransitionInteractor.", this);
            return;
        }

        interactAction = playerInputActions.FindAction(interactActionPath, throwIfNotFound: false);
        if (interactAction == null)
            Debug.LogError("No se encontró la acción '" + interactActionPath + "'.", this);
    }

    private void OnActorEntered(GameObject actor)
    {
        if (actor != null && actor.CompareTag("Player"))
            actorInside = actor;
    }

    private void OnActorExited(GameObject actor)
    {
        if (actorInside == actor)
            actorInside = null;
    }
}
