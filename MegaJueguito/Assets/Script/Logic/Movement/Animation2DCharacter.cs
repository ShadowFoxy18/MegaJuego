using UnityEngine;

/// <summary>
/// Changes a character's sprite to match its movement direction. Optional frame arrays
/// can be assigned for a looping walk cycle; with one sprite per direction it keeps
/// the directional pose supplied by the Maga sprite folder.
/// </summary>
[DisallowMultipleComponent]
public class Animation2DCharacter : MonoBehaviour
{
    public enum MovementPlane
    {
        XY,
        XZ
    }

    private enum FacingDirection
    {
        Front,
        Back,
        Left,
        Right
    }

    [Header("Referencias")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [Tooltip("Transform que se mueve. Si se deja vacío, se usa el padre directo o este objeto.")]
    [SerializeField] private Transform movementTarget;

    [Header("Sprites de la maga")]
    [SerializeField] private Sprite frontSprite;
    [SerializeField] private Sprite backSprite;
    [SerializeField] private Sprite leftSprite;
    [SerializeField] private Sprite rightSprite;

    [Header("Ciclos opcionales de caminar")]
    [Tooltip("Fotogramas en orden. Si un arreglo está vacío, se usa el sprite direccional correspondiente.")]
    [SerializeField] private Sprite[] frontWalkFrames;
    [SerializeField] private Sprite[] backWalkFrames;
    [SerializeField] private Sprite[] leftWalkFrames;
    [SerializeField] private Sprite[] rightWalkFrames;
    [SerializeField, Min(0.01f)] private float walkFramesPerSecond = 8f;

    [Header("Movimiento")]
    [SerializeField] private MovementPlane movementPlane = MovementPlane.XY;
    [Tooltip("Desplazamiento mínimo por segundo para considerar que el personaje camina.")]
    [SerializeField, Min(0f)] private float movementThreshold = 0.02f;
    [Tooltip("Prioriza el eje vertical cuando ambos ejes tienen una magnitud parecida.")]
    [SerializeField, Range(1f, 2f)] private float axisPriority = 1.15f;

    private Vector3 previousPosition;
    private Vector2 movement;
    private FacingDirection facing = FacingDirection.Front;
    private bool isWalking;
    private Sprite currentSprite;

    private void Reset()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (movementTarget == null)
            movementTarget = transform.parent != null ? transform.parent : transform;
    }

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
        if (movementTarget == null)
            movementTarget = transform.parent != null ? transform.parent : transform;

        if (spriteRenderer == null)
        {
            Debug.LogError("Animation2DCharacter necesita una referencia a SpriteRenderer.", this);
            enabled = false;
            return;
        }

        previousPosition = movementTarget.position;
        ApplySprite(false);
    }

    private void LateUpdate()
    {
        if (movementTarget == null || spriteRenderer == null)
            return;

        Vector3 position = movementTarget.position;
        Vector3 delta = position - previousPosition;
        previousPosition = position;

        Vector2 planarDelta = movementPlane == MovementPlane.XZ
            ? new Vector2(delta.x, delta.z)
            : new Vector2(delta.x, delta.y);

        float deltaTime = Mathf.Max(Time.deltaTime, 0.0001f);
        movement = planarDelta / deltaTime;
        isWalking = movement.sqrMagnitude > movementThreshold * movementThreshold;

        if (isWalking)
            UpdateFacing(movement);

        ApplySprite(isWalking);
    }

    private void UpdateFacing(Vector2 direction)
    {
        float absX = Mathf.Abs(direction.x);
        float absY = Mathf.Abs(direction.y);

        if (absY >= absX * axisPriority)
            facing = direction.y >= 0f ? FacingDirection.Back : FacingDirection.Front;
        else
            facing = direction.x >= 0f ? FacingDirection.Right : FacingDirection.Left;
    }

    private void ApplySprite(bool walking)
    {
        Sprite[] frames = GetWalkFrames(facing);
        Sprite selected = null;

        if (walking && frames != null && frames.Length > 0)
        {
            int frame = Mathf.FloorToInt(Time.time * walkFramesPerSecond) % frames.Length;
            selected = frames[frame];
        }

        if (selected == null)
            selected = GetDirectionalSprite(facing);

        if (selected != null && selected != currentSprite)
        {
            spriteRenderer.sprite = selected;
            currentSprite = selected;
        }
    }

    private Sprite GetDirectionalSprite(FacingDirection direction)
    {
        switch (direction)
        {
            case FacingDirection.Back: return backSprite;
            case FacingDirection.Left: return leftSprite;
            case FacingDirection.Right: return rightSprite;
            default: return frontSprite;
        }
    }

    private Sprite[] GetWalkFrames(FacingDirection direction)
    {
        switch (direction)
        {
            case FacingDirection.Back: return backWalkFrames;
            case FacingDirection.Left: return leftWalkFrames;
            case FacingDirection.Right: return rightWalkFrames;
            default: return frontWalkFrames;
        }
    }
}
