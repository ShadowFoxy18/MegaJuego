using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// Loads a configured scene when the Interact action is pressed while an actor is
/// inside the assigned universal interaction sensor.
/// </summary>
[DisallowMultipleComponent]
public class IrALaDungeon : MonoBehaviour
{
    [Header("Interacción")]
    [SerializeField] private InteractionSensor interactionSensor;
    [SerializeField] private InputActionAsset playerInputActions;
    [SerializeField] private string interactActionPath = "DungeonMovement/Interact";

    [Header("Destino")]
    [SerializeField] private string sceneName = "Dungeon";

    private InputAction interactAction;
    private bool loadingScene;

    private void Awake()
    {
        if (interactionSensor == null)
            interactionSensor = GetComponentInChildren<InteractionSensor>(true);

        if (interactionSensor == null)
        {
            Debug.LogError("IrALaDungeon necesita un InteractionSensor asignado.", this);
            enabled = false;
            return;
        }

        if (playerInputActions == null)
        {
            Debug.LogError("Asigna Player.inputactions a IrALaDungeon.", this);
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
        interactAction?.Enable();
    }

    private void OnDisable()
    {
        interactAction?.Disable();
    }

    private void Update()
    {
        if (loadingScene || interactionSensor == null || interactionSensor.ActorCount == 0 ||
            interactAction == null || !interactAction.WasPressedThisFrame())
            return;

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Asigna la escena de destino a IrALaDungeon.", this);
            return;
        }

        loadingScene = true;
        SceneManager.LoadScene(sceneName);
    }
}
