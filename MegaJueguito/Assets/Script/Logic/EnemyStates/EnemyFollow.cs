using UnityEngine;

/// <summary>
/// Starts pursuit when the player enters the enemy's interaction range and
/// stops it when the player leaves.
/// </summary>
public class EnemyFollow : MonoBehaviour
{
    [Header("Detección")]
    [SerializeField] private InteractionSensor detectionSensor;

    [Header("Movimiento")]
    [SerializeField] private MovementEnemy movement;

    private GameObject actorInRange;

    private void Awake()
    {
        if (detectionSensor == null)
        {
            detectionSensor = GetComponent<InteractionSensor>();
            if (detectionSensor == null)
                detectionSensor = GetComponentInChildren<InteractionSensor>(true);
        }

        if (movement == null)
        {
            // EnemyFollow can live on the InteractionSensor child while the
            // Rigidbody2D and MovementEnemy live on the enemy root.
            movement = GetComponentInParent<MovementEnemy>();
            if (movement == null)
                movement = GetComponentInChildren<MovementEnemy>(true);
        }

        if (detectionSensor == null)
            Debug.LogError("EnemyFollow necesita un InteractionSensor para detectar al jugador.", this);

        if (movement == null)
            Debug.LogError("EnemyFollow necesita una referencia a MovementEnemy del enemigo.", this);
    }

    private void OnEnable()
    {
        if (detectionSensor == null) return;

        detectionSensor.AddActorEnteredListener(OnActorEntered);
        detectionSensor.AddActorExitedListener(OnActorExited);

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && detectionSensor.IsInside(player))
            OnActorEntered(player);
    }

    private void OnDisable()
    {
        if (detectionSensor != null)
        {
            detectionSensor.RemoveActorEnteredListener(OnActorEntered);
            detectionSensor.RemoveActorExitedListener(OnActorExited);
        }

        actorInRange = null;
        if (movement != null) movement.SetTarget(null);
    }

    private void OnActorEntered(GameObject actor)
    {
        if (actor == null || !actor.CompareTag("Player")) return;

        actorInRange = actor;
        if (movement != null) movement.SetTarget(actor.transform);
    }

    private void OnActorExited(GameObject actor)
    {
        if (actorInRange != actor) return;

        actorInRange = null;
        if (movement != null) movement.SetTarget(null);
    }
}
