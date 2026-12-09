using UnityEngine;

public enum InteractionArea3DShape
{
    [InspectorName("Esfera")]
    Sphere,
    [InspectorName("Caja")]
    Box,
    [InspectorName("Cápsula")]
    Capsule
}

public enum InteractionCapsuleAxis
{
    [InspectorName("X")]
    X = 0,
    [InspectorName("Y")]
    Y = 1,
    [InspectorName("Z")]
    Z = 2
}

/// <summary>
/// Detector 3D: configura el área como esfera, caja o cápsula y reenvía los triggers 3D al
/// InteractionSensor del mismo GameObject. Unity solo envía triggers 3D si al menos uno de
/// los dos objetos tiene Rigidbody (o CharacterController).
/// </summary>
[ExecuteAlways]
public class InteractionDetector3D : InteractionDetector
{
    private static bool adoptNext;

    [Header("Forma")]
    [SerializeField] private InteractionArea3DShape shape = InteractionArea3DShape.Box;
    [Tooltip("Centro del área respecto al Transform local.")]
    [SerializeField] private Vector3 center;
    [SerializeField, Min(0.01f)] private float sphereRadius = 1.5f;
    [SerializeField] private Vector3 boxSize = new Vector3(3f, 3f, 3f);
    [SerializeField, Min(0.01f)] private float capsuleRadius = 0.75f;
    [SerializeField, Min(0.01f)] private float capsuleHeight = 2f;
    [SerializeField] private InteractionCapsuleAxis capsuleAxis = InteractionCapsuleAxis.Y;

    [Header("Colliders")]
    [Tooltip("Si está activo, este componente crea y ajusta los colliders según la forma. " +
             "Desactívalo para usar un collider trigger propio sin tocarlo.")]
    [SerializeField] private bool manageColliders = true;

    [Header("Vista de edición")]
    [SerializeField] private bool showGizmo = true;
    [SerializeField] private Color gizmoColor = Color.cyan;

    private SphereCollider sphereCollider;
    private BoxCollider boxCollider;
    private CapsuleCollider capsuleCollider;

    public InteractionArea3DShape Shape { get { return shape; } }

    /// <summary>Añade un detector que respeta el collider existente (no crea ni cambia colliders).</summary>
    public static InteractionDetector3D AdoptExistingCollider(GameObject target)
    {
        adoptNext = true;
        InteractionDetector3D detector = target.AddComponent<InteractionDetector3D>();
        adoptNext = false;
        return detector;
    }

    private void Reset()
    {
        EnsureColliders();
        ApplyShape();
    }

    private void Awake()
    {
        if (adoptNext)
        {
            manageColliders = false;
            adoptNext = false;
        }

        EnsureColliders();
        ApplyShape();
    }

    private void Start()
    {
        if (!Application.isPlaying || manageColliders) return;

        bool hasTrigger = false;
        foreach (Collider area in GetComponents<Collider>())
            if (area.enabled && area.isTrigger) hasTrigger = true;

        if (!hasTrigger)
            Debug.LogWarning("InteractionDetector3D necesita un Collider con Is Trigger activado.", this);
    }

    private void OnValidate()
    {
        sphereRadius = Mathf.Max(0.01f, sphereRadius);
        capsuleRadius = Mathf.Max(0.01f, capsuleRadius);
        capsuleHeight = Mathf.Max(0.01f, capsuleHeight);
        boxSize = Vector3.Max(boxSize, Vector3.one * 0.01f);
        CacheColliders();
        ApplyShape();
    }

    // ---------- Relé de física 3D ----------

    private void OnTriggerEnter(Collider other)
    {
        GameObject actor = ResolveActor(other);
        if (actor != null) Sensor.ReportEnter(other, actor);
    }

    private void OnTriggerStay(Collider other)
    {
        GameObject actor = ResolveActor(other);
        if (actor != null) Sensor.ReportStay(other, actor);
    }

    private void OnTriggerExit(Collider other)
    {
        GameObject actor = ResolveActor(other);
        if (actor != null) Sensor.ReportExit(other, actor);
    }

    private GameObject ResolveActor(Collider other)
    {
        GameObject body = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : null;
        return Sensor.ResolveActor(body, other.transform);
    }

    // ---------- Forma ----------

    /// <summary>Refresca los colliders tras cambiar valores desde otro componente o herramienta.</summary>
    public void RefreshShape()
    {
        EnsureColliders();
        ApplyShape();
    }

    private void EnsureColliders()
    {
        if (!manageColliders) return;

        CacheColliders();
        if (sphereCollider == null) sphereCollider = gameObject.AddComponent<SphereCollider>();
        if (boxCollider == null) boxCollider = gameObject.AddComponent<BoxCollider>();
        if (capsuleCollider == null) capsuleCollider = gameObject.AddComponent<CapsuleCollider>();
    }

    private void CacheColliders()
    {
        if (sphereCollider == null) sphereCollider = GetComponent<SphereCollider>();
        if (boxCollider == null) boxCollider = GetComponent<BoxCollider>();
        if (capsuleCollider == null) capsuleCollider = GetComponent<CapsuleCollider>();
    }

    private void ApplyShape()
    {
        if (!manageColliders) return;

        if (sphereCollider != null)
        {
            sphereCollider.enabled = shape == InteractionArea3DShape.Sphere;
            sphereCollider.isTrigger = true;
            sphereCollider.center = center;
            sphereCollider.radius = sphereRadius;
        }

        if (boxCollider != null)
        {
            boxCollider.enabled = shape == InteractionArea3DShape.Box;
            boxCollider.isTrigger = true;
            boxCollider.center = center;
            boxCollider.size = boxSize;
        }

        if (capsuleCollider != null)
        {
            capsuleCollider.enabled = shape == InteractionArea3DShape.Capsule;
            capsuleCollider.isTrigger = true;
            capsuleCollider.center = center;
            capsuleCollider.radius = capsuleRadius;
            capsuleCollider.height = capsuleHeight;
            capsuleCollider.direction = (int)capsuleAxis;
        }
    }

    private void OnDrawGizmos()
    {
        if (!showGizmo || !manageColliders) return;

        Gizmos.color = gizmoColor;
        Gizmos.matrix = transform.localToWorldMatrix;

        switch (shape)
        {
            case InteractionArea3DShape.Sphere:
                Gizmos.DrawWireSphere(center, sphereRadius);
                break;
            case InteractionArea3DShape.Box:
                Gizmos.DrawWireCube(center, boxSize);
                break;
            default:
                DrawCapsuleGizmo();
                break;
        }

        Gizmos.matrix = Matrix4x4.identity;
    }

    private void DrawCapsuleGizmo()
    {
        Vector3 axis = capsuleAxis == InteractionCapsuleAxis.X ? Vector3.right
            : capsuleAxis == InteractionCapsuleAxis.Z ? Vector3.forward
            : Vector3.up;

        float half = Mathf.Max(0f, capsuleHeight * 0.5f - capsuleRadius);
        Gizmos.DrawWireSphere(center + axis * half, capsuleRadius);
        Gizmos.DrawWireSphere(center - axis * half, capsuleRadius);
        Gizmos.DrawLine(center + axis * (half + capsuleRadius), center - axis * (half + capsuleRadius));
    }
}
