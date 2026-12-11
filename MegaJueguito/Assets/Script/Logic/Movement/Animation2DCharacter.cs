using UnityEngine;

/// <summary>
/// Sends the directional and idle triggers expected by the character's Animator.
/// A trigger is sent only when the input state changes, so held keys do not restart clips.
/// </summary>
[DisallowMultipleComponent]
public class Animation2DCharacter : MonoBehaviour
{
    private const string FrontTrigger = "Frente";
    private const string BackTrigger = "Espalda";
    private const string RightTrigger = "LadoD";
    private const string LeftTrigger = "LadoI";
    private const string IdleTrigger = "Idle";
    private const float InputThreshold = 0.1f;
    private const float VerticalAxisPriority = 1.15f;

    [Header("Referencias")]
    [Tooltip("Componente que lee el input de movimiento.")]
    [SerializeField] private MovementPlayer movementScript;
    [Tooltip("Controller que contiene los triggers Frente, Espalda, LadoD, LadoI e Idle.")]
    [SerializeField] private RuntimeAnimatorController animatorController;

    [Tooltip("Usa un único set de animaciones laterales. El generador crea la dirección opuesta con Flip X.")]
    [SerializeField] private bool oneSide;

    [Header("Animaciones Idle")]
    [SerializeField] private AnimationClip frontIdleAnimation;
    [SerializeField] private AnimationClip rightIdleAnimation;
    [SerializeField] private AnimationClip leftIdleAnimation;
    [SerializeField] private AnimationClip backIdleAnimation;

    [Header("Animaciones de movimiento")]
    [SerializeField] private AnimationClip frontMovementAnimation;
    [SerializeField] private AnimationClip rightMovementAnimation;
    [SerializeField] private AnimationClip leftMovementAnimation;
    [SerializeField] private AnimationClip backMovementAnimation;

    private bool wasMoving;
    private string activeDirectionTrigger;
    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
            animator = GetComponentInParent<Animator>();

        if (movementScript == null)
            movementScript = transform.root.GetComponentInChildren<MovementPlayer>(true);

        if (animator != null && animatorController != null && animator.runtimeAnimatorController != animatorController)
            animator.runtimeAnimatorController = animatorController;

        if (animator == null)
            Debug.LogWarning("Animation2DCharacter necesita un Animator con los triggers de dirección e Idle.", this);
        if (movementScript == null)
            Debug.LogWarning("Animation2DCharacter necesita una referencia a MovementPlayer para leer las teclas.", this);
    }

    private void LateUpdate()
    {
        if (animator == null || movementScript == null)
            return;

        Vector2 input = movementScript.CurrentMoveInput;
        if (input.sqrMagnitude <= InputThreshold * InputThreshold)
        {
            if (!wasMoving)
                return;

            ResetAllTriggers();
            animator.SetTrigger(IdleTrigger);
            wasMoving = false;
            activeDirectionTrigger = null;
            return;
        }

        string directionTrigger = GetDirectionTrigger(input);
        if (wasMoving && directionTrigger == activeDirectionTrigger)
            return;

        ResetAllTriggers();
        animator.SetTrigger(directionTrigger);
        activeDirectionTrigger = directionTrigger;
        wasMoving = true;
    }

    private string GetDirectionTrigger(Vector2 input)
    {
        float absX = Mathf.Abs(input.x);
        float absY = Mathf.Abs(input.y);

        if (absY >= absX * VerticalAxisPriority)
            return input.y >= 0f ? BackTrigger : FrontTrigger;

        return input.x >= 0f ? RightTrigger : LeftTrigger;
    }

    private void ResetAllTriggers()
    {
        animator.ResetTrigger(FrontTrigger);
        animator.ResetTrigger(BackTrigger);
        animator.ResetTrigger(RightTrigger);
        animator.ResetTrigger(LeftTrigger);
        animator.ResetTrigger(IdleTrigger);
    }
}
