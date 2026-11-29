using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimiento 3D básico relativo a la orientación local del objeto objetivo.
/// El objeto y la velocidad se configuran en Inspector; la acción usa Player.inputactions.
/// </summary>
public class Movimiento3D : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private Transform movementTarget;
    [SerializeField, Min(0f)] private float moveSpeed = 4f;

    [Header("Controles")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField, Min(0f)] private float rotationSensitivity = 0.15f;
    private const string MoveActionPath = "DungeonMovement/Movement";
    private const string LookActionPath = "DungeonMovement/Look";

    private InputAction moveAction;
    private InputAction lookAction;
    private Rigidbody targetRigidbody;
    private Vector2 moveInput;
    private float pendingYaw;

    private void Awake()
    {
        if (movementTarget == null)
        {
            Debug.LogError("Asigna en el Inspector el objeto que debe moverse.", this);
            enabled = false;
            return;
        }

        targetRigidbody = movementTarget.GetComponent<Rigidbody>();

        if (inputActions == null)
        {
            Debug.LogError("Asigna el asset de controles en Input Actions.", this);
            enabled = false;
            return;
        }

        moveAction = inputActions.FindAction(MoveActionPath, throwIfNotFound: false);
        if (moveAction == null)
        {
            Debug.LogError("No se encontró la acción '" + MoveActionPath + "' en Input Actions.", this);
            enabled = false;
            return;
        }

        lookAction = inputActions.FindAction(LookActionPath, throwIfNotFound: false);
        if (lookAction == null)
        {
            Debug.LogError("No se encontró la acción '" + LookActionPath + "' en Input Actions.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        lookAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        lookAction?.Disable();
    }

    private void Update()
    {
        if (moveAction != null)
            moveInput = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);

        if (lookAction != null)
            pendingYaw += lookAction.ReadValue<Vector2>().x * rotationSensitivity;
    }

    private void FixedUpdate()
    {
        if (movementTarget == null)
            return;

        float yawThisStep = pendingYaw;
        pendingYaw = 0f;

        // En esta escena el avance del personaje es su eje X local: W/S avanzan,
        // mientras A/D se desplazan por el eje local Z, invertido para coincidir
        // con la derecha/izquierda visual de esta cámara.
        Vector3 localDirection = new Vector3(moveInput.y, 0f, -moveInput.x);
        Quaternion targetRotation = movementTarget.rotation;
        if (targetRigidbody != null)
        {
            targetRotation = targetRigidbody.rotation * Quaternion.Euler(0f, yawThisStep, 0f);
            targetRigidbody.MoveRotation(targetRotation);
        }
        else if (yawThisStep != 0f)
        {
            movementTarget.Rotate(0f, yawThisStep, 0f, Space.Self);
            targetRotation = movementTarget.rotation;
        }

        Vector3 direction = targetRotation * localDirection;
        direction = Vector3.ProjectOnPlane(direction, Vector3.up).normalized * moveInput.magnitude;
        Vector3 nextPosition = movementTarget.position + direction * moveSpeed * Time.fixedDeltaTime;

        if (targetRigidbody != null)
            targetRigidbody.MovePosition(nextPosition);
        else
            movementTarget.position = nextPosition;
    }
}
