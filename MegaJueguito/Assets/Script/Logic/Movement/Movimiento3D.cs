using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimiento 3D relativo a la orientación del personaje.
/// La cámara controla el giro del personaje; este componente solo procesa movimiento.
/// </summary>
public class Movimiento3D : MovementBehavior
{
    [Header("Movimiento")]
    [SerializeField] private Transform movementTarget;
    [SerializeField, Min(0f)] private float moveSpeed = 4f;

    [Header("Controles")]
    [SerializeField] private InputActionAsset inputActions;
    private const string MoveActionPath = "DungeonMovement/Movement";

    private InputAction moveAction;
    private Rigidbody targetRigidbody;
    private Vector2 moveInput;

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

    }

    private void OnEnable()
    {
        moveAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
    }

    private void Update()
    {
        if (moveAction != null)
            moveInput = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
    }

    private void FixedUpdate()
    {
        if (movementTarget == null)
            return;

        // En esta escena el avance del personaje es su eje X local: W/S avanzan,
        // mientras A/D se desplazan por el eje local Z, invertido para coincidir
        // con la derecha/izquierda visual de esta cámara.
        Vector3 localDirection = new Vector3(moveInput.y, 0f, -moveInput.x);
        Quaternion targetRotation = movementTarget.rotation;
        if (targetRigidbody != null)
        {
            targetRotation = targetRigidbody.rotation;
        }

        Vector3 direction = targetRotation * localDirection;
        direction = Vector3.ProjectOnPlane(direction, Vector3.up).normalized;
        float currentSpeed = GetSpeedForMovement(moveSpeed, moveInput.magnitude, Time.fixedDeltaTime);
        Vector3 nextPosition = movementTarget.position + direction * currentSpeed * Time.fixedDeltaTime;

        if (targetRigidbody != null)
            targetRigidbody.MovePosition(nextPosition);
        else
            movementTarget.position = nextPosition;
    }
}
