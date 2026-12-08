using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Mouse look and delayed third-person follow for the Plaza camera.
/// Horizontal mouse movement turns the character; vertical movement pitches the camera.
/// </summary>
public sealed class CameraFollow3D : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private Transform target;
    [SerializeField] private bool captureOffsetFromCurrentCamera = true;
    [SerializeField] private Vector3 followOffset = new Vector3(-5.62f, 3.22f, 0f);

    [Header("Input del ratón")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string lookActionPath = "DungeonMovement/Look";
    [SerializeField, Min(0f), Tooltip("Grados de giro por cada unidad de delta horizontal del ratón.")]
    private float horizontalSensitivity = 0.15f;
    [SerializeField, Min(0f), Tooltip("Grados de inclinación por cada unidad de delta vertical del ratón.")]
    private float verticalSensitivity = 0.15f;
    [SerializeField] private float minimumVerticalAngle = -15f;
    [SerializeField] private float maximumVerticalAngle = 50f;

    [Header("Seguimiento")]
    [SerializeField, Min(0f), Tooltip("Tiempo aproximado de respuesta: cuanto mayor sea, más tarda la cámara en alcanzar al personaje.")]
    private float followDelay = 0.22f;
    [SerializeField, Tooltip("La curva remapea el alpha de Lerp por frame. X = deltaTime / tiempo de respuesta; Y = proporción de seguimiento.")]
    private AnimationCurve followCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    private InputAction lookAction;
    private Rigidbody targetRigidbody;
    private Vector3 filteredPosition;
    private Quaternion filteredRotation;
    private float cameraPitch;
    private float relativeYaw;
    private float relativeRoll;
    private float pendingYaw;
    private bool initialized;

    private void Awake()
    {
        if (target == null)
        {
            Debug.LogError("Asigna el personaje objetivo de CameraFollow3D.", this);
            enabled = false;
            return;
        }

        if (inputActions == null)
        {
            Debug.LogError("Asigna Player.inputactions a CameraFollow3D.", this);
            enabled = false;
            return;
        }

        lookAction = inputActions.FindAction(lookActionPath, throwIfNotFound: false);
        if (lookAction == null)
        {
            Debug.LogError("No se encontró la acción '" + lookActionPath + "'.", this);
            enabled = false;
            return;
        }

        targetRigidbody = target.GetComponent<Rigidbody>();
        if (captureOffsetFromCurrentCamera)
            followOffset = target.InverseTransformPoint(transform.position);

        Vector3 relativeEuler = (Quaternion.Inverse(target.rotation) * transform.rotation).eulerAngles;
        cameraPitch = Mathf.DeltaAngle(0f, relativeEuler.x);
        relativeYaw = relativeEuler.y;
        relativeRoll = Mathf.DeltaAngle(0f, relativeEuler.z);
        cameraPitch = Mathf.Clamp(cameraPitch, minimumVerticalAngle, maximumVerticalAngle);

        filteredPosition = transform.position;
        filteredRotation = transform.rotation;
        if (followCurve == null || followCurve.length < 2)
            followCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        initialized = true;
    }

    private void OnValidate()
    {
        followDelay = Mathf.Max(0f, followDelay);
        if (minimumVerticalAngle > maximumVerticalAngle)
        {
            float previousMinimum = minimumVerticalAngle;
            minimumVerticalAngle = maximumVerticalAngle;
            maximumVerticalAngle = previousMinimum;
        }

        if (followCurve == null || followCurve.length < 2)
            followCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
    }

    private void OnEnable()
    {
        lookAction?.Enable();
    }

    private void OnDisable()
    {
        lookAction?.Disable();
    }

    private void Update()
    {
        if (!initialized || lookAction == null)
            return;

        Vector2 mouseDelta = lookAction.ReadValue<Vector2>();
        pendingYaw += mouseDelta.x * horizontalSensitivity;
        cameraPitch = Mathf.Clamp(
            cameraPitch - mouseDelta.y * verticalSensitivity,
            minimumVerticalAngle,
            maximumVerticalAngle);
    }

    private void FixedUpdate()
    {
        if (!initialized || Mathf.Abs(pendingYaw) < 0.0001f)
            return;

        Quaternion currentRotation = targetRigidbody != null ? targetRigidbody.rotation : target.rotation;
        Quaternion newRotation = Quaternion.AngleAxis(pendingYaw, Vector3.up) * currentRotation;
        if (targetRigidbody != null)
            targetRigidbody.MoveRotation(newRotation);
        else
            target.rotation = newRotation;

        pendingYaw = 0f;
    }

    private void LateUpdate()
    {
        if (!initialized || target == null)
            return;

        float deltaTime = Time.deltaTime;
        float normalizedStep = followDelay <= 0f ? 1f : Mathf.Clamp01(deltaTime / followDelay);
        float blend = followCurve != null && followCurve.length > 0
            ? followCurve.Evaluate(normalizedStep)
            : normalizedStep;
        blend = Mathf.Clamp01(blend);

        Vector3 desiredPosition = target.TransformPoint(followOffset);
        float desiredYaw = target.eulerAngles.y + relativeYaw;
        Quaternion desiredRotation = Quaternion.Euler(cameraPitch, desiredYaw, relativeRoll);

        filteredPosition = Vector3.Lerp(filteredPosition, desiredPosition, blend);
        filteredRotation = Quaternion.Slerp(filteredRotation, desiredRotation, blend);
        transform.SetPositionAndRotation(filteredPosition, filteredRotation);
    }
}
