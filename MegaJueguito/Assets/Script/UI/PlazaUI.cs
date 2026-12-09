using UnityEngine;

public class PlazaUI : MonoBehaviour
{
    [SerializeField]
    GameObject eButton;

    private InteractionSensor interactionSensor;

    private void Awake()
    {
        interactionSensor = GetComponentInChildren<InteractionSensor>(true);
        if (interactionSensor == null)
        {
            Debug.LogError("PlazaUI necesita un InteractionSensor en el mismo objeto o en un hijo.", this);
            enabled = false;
            return;
        }

    }

    private void OnEnable()
    {
        if (interactionSensor != null)
        {
            interactionSensor.AddActorEnteredListener(OnActorEntered);
            interactionSensor.AddActorExitedListener(OnActorExited);
        }
    }

    private void Start()
    {
        SetPromptVisible(false);
    }

    private void OnDisable()
    {
        if (interactionSensor != null)
        {
            interactionSensor.RemoveActorEnteredListener(OnActorEntered);
            interactionSensor.RemoveActorExitedListener(OnActorExited);
        }
        SetPromptVisible(false);
    }

    private void OnActorEntered(GameObject actor)
    {
        SetPromptVisible(interactionSensor != null && interactionSensor.ActorCount > 0);
    }

    private void OnActorExited(GameObject actor)
    {
        SetPromptVisible(interactionSensor != null && interactionSensor.ActorCount > 0);
    }

    private void SetPromptVisible(bool visible)
    {
        if (eButton != null && eButton.activeSelf != visible)
            eButton.SetActive(visible);
    }
}
