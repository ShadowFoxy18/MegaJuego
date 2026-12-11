using UnityEngine;

public class MovementBehavior : MonoBehaviour
{
    [Header("Aceleración")]
    [Tooltip("Tiempo necesario para alcanzar la velocidad máxima.")]
    [SerializeField, Min(0f)] private float timeToMaxSpeed = 0.35f;
    [Tooltip("La curva controla cómo progresa la velocidad durante el tiempo de aceleración.")]
    [SerializeField] private AnimationCurve accelerationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private float accelerationElapsed;

    protected void MoveInDirection(Rigidbody2D body, Vector2 direction, float speed)
    {
        if (body == null)
            return;

        Vector2 clampedDirection = Vector2.ClampMagnitude(direction, 1f);
        float currentSpeed = GetSpeedForMovement(speed, clampedDirection.magnitude, Time.fixedDeltaTime);
        Vector2 movement = clampedDirection.normalized * currentSpeed * Time.fixedDeltaTime;
        body.MovePosition(body.position + movement);
    }

    /// <summary>Returns the shared curve-based speed for a movement input amount in [0, 1].</summary>
    protected float GetSpeedForMovement(float maxSpeed, float movementAmount, float deltaTime)
    {
        movementAmount = Mathf.Clamp01(movementAmount);
        if (movementAmount <= Mathf.Epsilon)
        {
            ResetMovementAcceleration();
            return 0f;
        }

        float normalizedTime;
        if (timeToMaxSpeed <= Mathf.Epsilon)
        {
            normalizedTime = 1f;
        }
        else
        {
            accelerationElapsed = Mathf.Min(accelerationElapsed + Mathf.Max(0f, deltaTime), timeToMaxSpeed);
            normalizedTime = accelerationElapsed / timeToMaxSpeed;
        }

        float curveValue = accelerationCurve != null ? accelerationCurve.Evaluate(normalizedTime) : normalizedTime;
        return Mathf.Lerp(0f, maxSpeed, Mathf.Clamp01(curveValue)) * movementAmount;
    }

    protected void ResetMovementAcceleration()
    {
        accelerationElapsed = 0f;
    }
}

