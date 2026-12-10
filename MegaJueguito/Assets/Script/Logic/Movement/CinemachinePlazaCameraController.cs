using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Reads Plaza camera input from 3DMovement, turns the character, and configures
/// Cinemachine to orbit around and keep the character framed.
/// </summary>
[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public sealed class CinemachinePlazaCameraController : MonoBehaviour
{
    [Header("Cinemachine")]
    [SerializeField] private CinemachineOrbitalFollow orbitalFollow;
    [SerializeField] private CinemachineRotationComposer rotationComposer;

    [Header("Objetivo")]
    [SerializeField] private Transform target;

    [Header("Encuadre de cámara")]
    [SerializeField] private Vector3 cameraOffset = new Vector3(-3.5968f, 2.0608f, 0f);
    [SerializeField, Min(0f)] private float targetHeight = 0.8f;
    [SerializeField] private float minimumVerticalAngle = -15f;
    [SerializeField] private float maximumVerticalAngle = 50f;

    [Header("Giro del personaje hacia la cámara")]
    [SerializeField, Min(0f), Tooltip("Tiempo aproximado que tarda el personaje en alcanzar la orientación de la cámara.")]
    private float characterRotationDelay = 0.25f;
    [SerializeField, Tooltip("Curva de interpolación del giro. X = tiempo normalizado; Y = proporción del giro completada.")]
    private AnimationCurve characterRotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Input del ratón")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string lookActionPath = "DungeonMovement/Look";
    [SerializeField, Min(0f)] private float horizontalSensitivity = 0.15f;
    [SerializeField, Min(0f)] private float verticalSensitivity = 0.15f;

    [Header("Respuesta de Cinemachine")]
    [SerializeField, Min(0f), Tooltip("Tiempo aproximado de respuesta de la posición orbital.")]
    private float followDelay = 0.22f;
    [SerializeField, Tooltip("Curva de respuesta heredada. X = deltaTime / tiempo; Y = proporción de seguimiento.")]
    private AnimationCurve followCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

    private InputAction lookAction;
    private Rigidbody targetRigidbody;
    private float targetPitch;
    private float currentPitch;
    private float desiredCameraYaw;
    private float orbitYawOffset;
    private bool initialized;

    private void Awake()
    {
        if (target == null || orbitalFollow == null || rotationComposer == null)
        {
            Debug.LogError("Asigna el objetivo, CinemachineOrbitalFollow y CinemachineRotationComposer de Plaza.", this);
            enabled = false;
            return;
        }

        if (inputActions == null)
        {
            Debug.LogError("Asigna Player.inputactions al controlador de cámara de Plaza.", this);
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
        ConfigureOrbitRig();
        orbitYawOffset = Mathf.Atan2(
            -(cameraOffset - Vector3.up * targetHeight).x,
            -(cameraOffset - Vector3.up * targetHeight).z) * Mathf.Rad2Deg;
        desiredCameraYaw = target.eulerAngles.y + orbitYawOffset;
        targetPitch = orbitalFollow.VerticalAxis.Value;
        currentPitch = targetPitch;

        if (followCurve == null || followCurve.length < 2)
            followCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        if (characterRotationCurve == null || characterRotationCurve.length < 2)
            characterRotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        initialized = true;
    }

    private void ConfigureOrbitRig()
    {
        Vector3 orbitOffset = cameraOffset - Vector3.up * targetHeight;
        float radius = Mathf.Max(0.1f, orbitOffset.magnitude);
        float horizontalDistance = new Vector2(orbitOffset.x, orbitOffset.z).magnitude;
        float startingPitch = Mathf.Atan2(orbitOffset.y, horizontalDistance) * Mathf.Rad2Deg;
        float startingYaw = Mathf.Atan2(-orbitOffset.x, -orbitOffset.z) * Mathf.Rad2Deg;

        orbitalFollow.TargetOffset = Vector3.up * targetHeight;
        orbitalFollow.Radius = radius;
        orbitalFollow.RecenteringTarget = CinemachineOrbitalFollow.ReferenceFrames.TrackingTarget;

        Unity.Cinemachine.InputAxis horizontalAxis = orbitalFollow.HorizontalAxis;
        horizontalAxis.Value = startingYaw;
        horizontalAxis.Range = new Vector2(-180f, 180f);
        horizontalAxis.Wrap = true;
        horizontalAxis.Recentering.Enabled = false;
        orbitalFollow.HorizontalAxis = horizontalAxis;

        Unity.Cinemachine.InputAxis verticalAxis = orbitalFollow.VerticalAxis;
        verticalAxis.Range = new Vector2(minimumVerticalAngle, maximumVerticalAngle);
        verticalAxis.Wrap = false;
        verticalAxis.Value = Mathf.Clamp(startingPitch, minimumVerticalAngle, maximumVerticalAngle);
        verticalAxis.Recentering.Enabled = false;
        orbitalFollow.VerticalAxis = verticalAxis;

        Unity.Cinemachine.TargetTracking.TrackerSettings tracking = orbitalFollow.TrackerSettings;
        tracking.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.LockToTargetWithWorldUp;
        tracking.PositionDamping = Vector3.one * followDelay;
        tracking.AngularDampingMode = Unity.Cinemachine.TargetTracking.AngularDampingMode.Euler;
        tracking.RotationDamping = Vector3.zero;
        tracking.QuaternionDamping = 0f;
        orbitalFollow.TrackerSettings = tracking;

        rotationComposer.TargetOffset = Vector3.up * targetHeight;
        rotationComposer.CenterOnActivate = true;
        rotationComposer.Damping = Vector2.zero;
    }

    private void OnEnable() => lookAction?.Enable();
    private void OnDisable() => lookAction?.Disable();

    private void OnValidate()
    {
        followDelay = Mathf.Max(0f, followDelay);
        characterRotationDelay = Mathf.Max(0f, characterRotationDelay);
        targetHeight = Mathf.Max(0f, targetHeight);
        if (minimumVerticalAngle > maximumVerticalAngle)
        {
            float oldMinimum = minimumVerticalAngle;
            minimumVerticalAngle = maximumVerticalAngle;
            maximumVerticalAngle = oldMinimum;
        }
        if (followCurve == null || followCurve.length < 2)
            followCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);
        if (characterRotationCurve == null || characterRotationCurve.length < 2)
            characterRotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    }

    private void Update()
    {
        if (!initialized || lookAction == null)
            return;

        Vector2 mouseDelta = lookAction.ReadValue<Vector2>();
        desiredCameraYaw += mouseDelta.x * horizontalSensitivity;
        targetPitch = Mathf.Clamp(targetPitch - mouseDelta.y * verticalSensitivity,
            minimumVerticalAngle, maximumVerticalAngle);
    }

    private void FixedUpdate()
    {
        if (!initialized)
            return;

        Quaternion currentRotation = targetRigidbody != null ? targetRigidbody.rotation : target.rotation;
        float currentYaw = currentRotation.eulerAngles.y;
        float desiredCharacterYaw = desiredCameraYaw - orbitYawOffset;
        float normalizedStep = characterRotationDelay <= 0f
            ? 1f
            : Mathf.Clamp01(Time.fixedDeltaTime / characterRotationDelay);
        float blend = Mathf.Clamp01(characterRotationCurve.Evaluate(normalizedStep));
        float yawStep = Mathf.DeltaAngle(currentYaw, desiredCharacterYaw) * blend;
        if (Mathf.Abs(yawStep) < 0.0001f)
            return;

        Quaternion newRotation = Quaternion.AngleAxis(yawStep, Vector3.up) * currentRotation;
        if (targetRigidbody != null)
            targetRigidbody.MoveRotation(newRotation);
        else
            target.rotation = newRotation;
    }

    private void LateUpdate()
    {
        if (!initialized || target == null)
            return;

        float dt = Time.deltaTime;
        float normalizedStep = followDelay <= 0f ? 1f : Mathf.Clamp01(dt / followDelay);
        float blend = Mathf.Clamp01(followCurve.Evaluate(normalizedStep));
        currentPitch = Mathf.Lerp(currentPitch, targetPitch, blend);

        Unity.Cinemachine.InputAxis horizontalAxis = orbitalFollow.HorizontalAxis;
        horizontalAxis.Value = Mathf.DeltaAngle(target.eulerAngles.y, desiredCameraYaw);
        orbitalFollow.HorizontalAxis = horizontalAxis;

        Unity.Cinemachine.InputAxis verticalAxis = orbitalFollow.VerticalAxis;
        verticalAxis.Value = currentPitch;
        orbitalFollow.VerticalAxis = verticalAxis;

        // The rotation composer aims at the player immediately so fast orbits cannot lose them.
        // Damping is kept at zero for framing; only orbital position uses the response curve.
        float dampingTime = blend >= 0.9999f || dt <= 0f
            ? 0f
            : blend <= 0.0001f
                ? 20f
                : Mathf.Clamp(-dt / Mathf.Log(1f - blend), 0f, 20f);
        Unity.Cinemachine.TargetTracking.TrackerSettings tracking = orbitalFollow.TrackerSettings;
        tracking.PositionDamping = Vector3.one * dampingTime;
        orbitalFollow.TrackerSettings = tracking;
    }
}
