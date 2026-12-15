using UnityEngine;

/// <summary>Moves an enemy toward its target and steers around solid obstacles.</summary>
public class MovementEnemy : MovementBehavior
{
    private static readonly float[] AvoidanceAngles = { 45f, -45f, 90f, -90f, 135f, -135f, 180f };

    [Header("Persecución")]
    [SerializeField, Min(0f)] private float moveSpeed = 3f;
    [SerializeField, Min(0f)] private float stoppingDistance = 0.2f;

    [Header("Raycast de obstáculos")]
    [Tooltip("Asigna aquí las capas de paredes y obstáculos sólidos.")]
    [SerializeField] private LayerMask obstacleLayers = ~0;
    [SerializeField, Min(0.05f)] private float lookAheadDistance = 0.8f;
    [SerializeField, Range(0f, 1f)] private float directionMemory = 0.2f;

    private readonly RaycastHit2D[] raycastHits = new RaycastHit2D[16];
    private Rigidbody2D body;
    private Transform target;
    private Vector2 lastAvoidanceDirection;

    private void Awake()
    {
        // MovementEnemy may live on a Logic child while the physical body stays
        // on the enemy root. GetComponentInParent includes this object itself.
        body = GetComponentInParent<Rigidbody2D>();
        if (body == null)
            Debug.LogError("MovementEnemy necesita un Rigidbody2D en este objeto o en uno de sus padres.", this);
    }

    /// <summary>Sets the player to pursue. Passing null stops movement.</summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target == null)
        {
            lastAvoidanceDirection = Vector2.zero;
            StopMotion();
        }
    }

    private void FixedUpdate()
    {
        if (body == null || target == null) return;

        Vector2 toTarget = (Vector2)target.position - body.position;
        float distanceToTarget = toTarget.magnitude;
        if (distanceToTarget <= stoppingDistance || distanceToTarget <= Mathf.Epsilon)
        {
            StopMotion();
            return;
        }

        Vector2 directDirection = toTarget / distanceToTarget;
        if (!IsPathBlocked(directDirection, distanceToTarget))
        {
            lastAvoidanceDirection = Vector2.zero;
            MoveInDirection(body, directDirection, moveSpeed);
            return;
        }

        Vector2 avoidanceDirection = ChooseAvoidanceDirection(directDirection);
        if (avoidanceDirection == Vector2.zero)
        {
            StopMotion();
            return;
        }

        lastAvoidanceDirection = avoidanceDirection;
        MoveInDirection(body, avoidanceDirection, moveSpeed);
    }

    private Vector2 ChooseAvoidanceDirection(Vector2 desiredDirection)
    {
        Vector2 bestDirection = Vector2.zero;
        float bestScore = float.NegativeInfinity;

        foreach (float angle in AvoidanceAngles)
        {
            Vector2 candidate = Rotate(desiredDirection, angle);
            if (IsPathBlocked(candidate, lookAheadDistance)) continue;

            float score = Vector2.Dot(candidate, desiredDirection);
            if (lastAvoidanceDirection != Vector2.zero)
                score += Vector2.Dot(candidate, lastAvoidanceDirection) * directionMemory;

            if (score > bestScore)
            {
                bestScore = score;
                bestDirection = candidate;
            }
        }

        return bestDirection;
    }

    private bool IsPathBlocked(Vector2 direction, float distance)
    {
        int hitCount = Physics2D.RaycastNonAlloc(body.position, direction, raycastHits,
            distance, obstacleLayers.value);

        for (int i = 0; i < hitCount; i++)
        {
            Collider2D hitCollider = raycastHits[i].collider;
            if (hitCollider == null || hitCollider.isTrigger)
                continue;

            Transform hitTransform = hitCollider.transform;
            // Ignore every collider belonging to the moving enemy body, even
            // when this script is attached to a child such as Logic.
            if (hitTransform == body.transform || hitTransform.IsChildOf(body.transform))
                continue;

            if (target != null && (hitTransform == target || hitTransform.IsChildOf(target)))
                continue;

            return true;
        }

        return false;
    }

    private static Vector2 Rotate(Vector2 direction, float angleDegrees)
    {
        float radians = angleDegrees * Mathf.Deg2Rad;
        float sin = Mathf.Sin(radians);
        float cos = Mathf.Cos(radians);
        return new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos).normalized;
    }

    private void StopMotion()
    {
        ResetMovementAcceleration();
        if (body == null) return;
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
    }
}
