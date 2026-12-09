using UnityEngine;

public enum InteractionAreaShape
{
    [InspectorName("Círculo")]
    Circle,
    [InspectorName("Rectángulo")]
    Rectangle,
    [InspectorName("Cuadrado")]
    Square
}

public enum InteractionAreaPivot
{
    [InspectorName("Centro")]
    Center,
    [InspectorName("Arriba izquierda")]
    TopLeft,
    [InspectorName("Arriba")]
    Top,
    [InspectorName("Arriba derecha")]
    TopRight,
    [InspectorName("Derecha")]
    Right,
    [InspectorName("Abajo derecha")]
    BottomRight,
    [InspectorName("Abajo")]
    Bottom,
    [InspectorName("Abajo izquierda")]
    BottomLeft,
    [InspectorName("Izquierda")]
    Left
}

/// <summary>
/// Detector 2D: configura el área como círculo/elipse, cuadrado o rectángulo, dibuja sus
/// límites y reenvía los triggers 2D al InteractionSensor del mismo GameObject.
/// Sustituye a InteractionArea2D conservando sus campos serializados.
/// </summary>
[ExecuteAlways]
public class InteractionDetector2D : InteractionDetector
{
    private const int EllipseSegments = 48;

    // Permite crear el detector sobre un collider ya existente sin que Awake lo modifique.
    private static bool adoptNext;

    [Header("Forma")]
    [SerializeField] private InteractionAreaShape shape = InteractionAreaShape.Circle;
    [SerializeField] private InteractionAreaPivot pivot = InteractionAreaPivot.Center;
    [Tooltip("Desplazamiento del pivote respecto al Transform local.")]
    [SerializeField] private Vector2 localPosition;
    [Tooltip("Ancho y alto del rectángulo antes del estiramiento.")]
    [SerializeField] private Vector2 rectangleSize = new Vector2(3.28f, 3.28f);
    [Tooltip("Longitud de cada lado del cuadrado antes del estiramiento.")]
    [SerializeField, Min(0.01f)] private float squareSize = 3.28f;
    [Tooltip("Radio del círculo antes del estiramiento.")]
    [SerializeField, Min(0.01f)] private float circleRadius = 1.64f;
    [Tooltip("Estira o comprime la zona de forma independiente en X e Y. Valores 1,1 conservan la forma.")]
    [SerializeField] private Vector2 deformation = Vector2.one;

    [Header("Colliders")]
    [Tooltip("Si está activo, este componente crea y ajusta los colliders según la forma. " +
             "Desactívalo para usar un collider trigger propio sin tocarlo.")]
    [SerializeField] private bool manageColliders = true;

    [Header("Vista de edición")]
    [SerializeField] private bool showGizmo = true;
    [SerializeField] private Color gizmoColor = Color.cyan;

    private CircleCollider2D circleCollider;
    private BoxCollider2D boxCollider;
    private PolygonCollider2D polygonCollider;

    public InteractionAreaShape Shape { get { return shape; } }
    public InteractionAreaPivot Pivot { get { return pivot; } }
    public Vector2 LocalPosition { get { return localPosition; } }
    public Vector2 Deformation { get { return deformation; } }

    /// <summary>Añade un detector que respeta el collider existente (no crea ni cambia colliders).</summary>
    public static InteractionDetector2D AdoptExistingCollider(GameObject target)
    {
        adoptNext = true;
        InteractionDetector2D detector = target.AddComponent<InteractionDetector2D>();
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
        foreach (Collider2D area in GetComponents<Collider2D>())
            if (area.enabled && area.isTrigger) hasTrigger = true;

        if (!hasTrigger)
            Debug.LogWarning("InteractionDetector2D necesita un Collider2D con Is Trigger activado.", this);
    }

    private void OnValidate()
    {
        circleRadius = Mathf.Max(0.01f, circleRadius);
        squareSize = Mathf.Max(0.01f, squareSize);
        rectangleSize.x = Mathf.Max(0.01f, rectangleSize.x);
        rectangleSize.y = Mathf.Max(0.01f, rectangleSize.y);
        deformation.x = Mathf.Max(0.01f, deformation.x);
        deformation.y = Mathf.Max(0.01f, deformation.y);
        CacheColliders();
        ApplyShape();
    }

    // ---------- Relé de física 2D ----------

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject actor = ResolveActor(other);
        if (actor != null) Sensor.ReportEnter(other, actor);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        GameObject actor = ResolveActor(other);
        if (actor != null) Sensor.ReportStay(other, actor);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        GameObject actor = ResolveActor(other);
        if (actor != null) Sensor.ReportExit(other, actor);
    }

    private GameObject ResolveActor(Collider2D other)
    {
        GameObject body = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : null;
        return Sensor.ResolveActor(body, other.transform);
    }

    // ---------- Forma ----------

    /// <summary>Sets this area to a centered rectangle sized for a doorway.</summary>
    public void ConfigureDoorway(TeleportOrientation orientation, float thickness, float openingLength)
    {
        shape = InteractionAreaShape.Rectangle;
        pivot = InteractionAreaPivot.Center;
        localPosition = Vector2.zero;
        deformation = Vector2.one;

        bool verticalDoorway = orientation == TeleportOrientation.East
            || orientation == TeleportOrientation.West;
        rectangleSize = verticalDoorway
            ? new Vector2(thickness, openingLength)
            : new Vector2(openingLength, thickness);

        EnsureColliders();
        ApplyShape();
    }

    /// <summary>Refreshes the collider after changing values from another component or editor tool.</summary>
    public void RefreshShape()
    {
        EnsureColliders();
        ApplyShape();
    }

    private void EnsureColliders()
    {
        if (!manageColliders) return;

        CacheColliders();
        if (circleCollider == null)
            circleCollider = gameObject.AddComponent<CircleCollider2D>();
        if (boxCollider == null)
            boxCollider = gameObject.AddComponent<BoxCollider2D>();
        if (polygonCollider == null)
            polygonCollider = gameObject.AddComponent<PolygonCollider2D>();
    }

    private void CacheColliders()
    {
        if (circleCollider == null) circleCollider = GetComponent<CircleCollider2D>();
        if (boxCollider == null) boxCollider = GetComponent<BoxCollider2D>();
        if (polygonCollider == null) polygonCollider = GetComponent<PolygonCollider2D>();
    }

    private void ApplyShape()
    {
        if (!manageColliders || circleCollider == null)
            return;

        Vector2 stretch = new Vector2(Mathf.Max(0.01f, deformation.x), Mathf.Max(0.01f, deformation.y));
        Vector2 bounds = GetShapeSize(stretch);
        Vector2 center = localPosition - Vector2.Scale(GetPivotVector(pivot), bounds * 0.5f);

        if (shape == InteractionAreaShape.Rectangle || shape == InteractionAreaShape.Square)
        {
            circleCollider.enabled = false;
            if (polygonCollider != null) polygonCollider.enabled = false;
            if (boxCollider != null)
            {
                boxCollider.enabled = true;
                boxCollider.isTrigger = true;
                boxCollider.offset = center;
                boxCollider.size = bounds;
            }
            return;
        }

        bool isEllipse = !Mathf.Approximately(stretch.x, stretch.y);
        circleCollider.enabled = !isEllipse;
        circleCollider.isTrigger = true;
        circleCollider.offset = center;
        circleCollider.radius = circleRadius * stretch.x;

        if (boxCollider != null) boxCollider.enabled = false;
        if (polygonCollider == null) return;

        polygonCollider.enabled = isEllipse;
        if (!isEllipse) return;

        polygonCollider.isTrigger = true;
        polygonCollider.offset = center;
        var points = new Vector2[EllipseSegments];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i * Mathf.PI * 2f / points.Length;
            points[i] = new Vector2(
                Mathf.Cos(angle) * circleRadius * stretch.x,
                Mathf.Sin(angle) * circleRadius * stretch.y);
        }
        polygonCollider.pathCount = 1;
        polygonCollider.SetPath(0, points);
    }

    private void OnDrawGizmos()
    {
        if (!showGizmo || !manageColliders) return;

        Vector2 stretch = new Vector2(Mathf.Max(0.01f, deformation.x), Mathf.Max(0.01f, deformation.y));
        Vector2 bounds = GetShapeSize(stretch);
        Vector2 center = localPosition - Vector2.Scale(GetPivotVector(pivot), bounds * 0.5f);
        Gizmos.color = gizmoColor;

        if (shape == InteractionAreaShape.Rectangle || shape == InteractionAreaShape.Square)
        {
            Vector3 bottomLeft = transform.TransformPoint(center + new Vector2(-bounds.x, -bounds.y) * 0.5f);
            Vector3 topLeft = transform.TransformPoint(center + new Vector2(-bounds.x, bounds.y) * 0.5f);
            Vector3 topRight = transform.TransformPoint(center + new Vector2(bounds.x, bounds.y) * 0.5f);
            Vector3 bottomRight = transform.TransformPoint(center + new Vector2(bounds.x, -bounds.y) * 0.5f);
            Gizmos.DrawLine(bottomLeft, topLeft);
            Gizmos.DrawLine(topLeft, topRight);
            Gizmos.DrawLine(topRight, bottomRight);
            Gizmos.DrawLine(bottomRight, bottomLeft);
            return;
        }

        Vector3 previous = transform.TransformPoint(center + new Vector2(circleRadius * stretch.x, 0f));
        for (int i = 1; i <= EllipseSegments; i++)
        {
            float angle = i * Mathf.PI * 2f / EllipseSegments;
            Vector2 point = center + new Vector2(
                Mathf.Cos(angle) * circleRadius * stretch.x,
                Mathf.Sin(angle) * circleRadius * stretch.y);
            Vector3 next = transform.TransformPoint(point);
            Gizmos.DrawLine(previous, next);
            previous = next;
        }
    }

    private Vector2 GetShapeSize(Vector2 stretch)
    {
        if (shape == InteractionAreaShape.Rectangle)
            return Vector2.Scale(rectangleSize, stretch);

        if (shape == InteractionAreaShape.Square)
            return Vector2.Scale(Vector2.one * squareSize, stretch);

        return Vector2.Scale(Vector2.one * (circleRadius * 2f), stretch);
    }

    private static Vector2 GetPivotVector(InteractionAreaPivot value)
    {
        switch (value)
        {
            case InteractionAreaPivot.TopLeft: return new Vector2(-1f, 1f);
            case InteractionAreaPivot.Top: return Vector2.up;
            case InteractionAreaPivot.TopRight: return Vector2.one;
            case InteractionAreaPivot.Right: return Vector2.right;
            case InteractionAreaPivot.BottomRight: return new Vector2(1f, -1f);
            case InteractionAreaPivot.Bottom: return Vector2.down;
            case InteractionAreaPivot.BottomLeft: return -Vector2.one;
            case InteractionAreaPivot.Left: return Vector2.left;
            default: return Vector2.zero;
        }
    }
}
