using TMPro;
using UnityEngine;

public enum ExplorationUIContext
{
    Plaza,
    Dungeon
}

/// <summary>
/// Shared exploration HUD controller. Each scene uses the same component and
/// enables the UI parts that belong to its context.
/// </summary>
public class ExplorationUI : MonoBehaviour
{
    [SerializeField] private ExplorationUIContext context = ExplorationUIContext.Plaza;
    [SerializeField] private InteractionSensor interactionSensor;
    [SerializeField] private GameObject eButton;
    [SerializeField] private TMP_Text textoPiso;
    [SerializeField, Min(1)] private int pisoActual = 1;

    private bool subscribedToSensor;

    private void Awake()
    {
        if (context == ExplorationUIContext.Plaza)
        {
            if (interactionSensor == null)
                interactionSensor = GetComponentInChildren<InteractionSensor>(true);

            if (interactionSensor == null)
                Debug.LogWarning("ExplorationUI de Plaza no tiene InteractionSensor asignado.", this);
        }
        else
        {
            if (textoPiso == null)
                textoPiso = GetComponent<TMP_Text>();

            if (textoPiso == null)
                Debug.LogError("ExplorationUI de Dungeon necesita una referencia TMP_Text.", this);
        }
    }

    private void OnEnable()
    {
        SubscribeToSensor();
    }

    private void Start()
    {
        // The player can already be overlapping the sensor when this HUD starts
        // (for example after returning to Plaza or reloading the scene).
        SetPromptVisible(context == ExplorationUIContext.Plaza &&
            interactionSensor != null && interactionSensor.ActorCount > 0);
        ActualizarTextoPiso();
    }

    private void OnDisable()
    {
        UnsubscribeFromSensor();
        SetPromptVisible(false);
    }

    /// <summary>Lets a generated return portal provide its sensor to this HUD.</summary>
    public void BindInteractionSensor(InteractionSensor sensor)
    {
        UnsubscribeFromSensor();
        interactionSensor = sensor;
        SubscribeToSensor();
        SetPromptVisible(interactionSensor != null && interactionSensor.ActorCount > 0);
    }

    /// <summary>Call once after the next dungeon floor has been generated successfully.</summary>
    public void subidaPiso()
    {
        pisoActual++;
        ActualizarTextoPiso();
    }

    private void SubscribeToSensor()
    {
        if (!isActiveAndEnabled || interactionSensor == null || subscribedToSensor)
            return;

        interactionSensor.AddActorEnteredListener(OnActorEntered);
        interactionSensor.AddActorExitedListener(OnActorExited);
        subscribedToSensor = true;
    }

    private void UnsubscribeFromSensor()
    {
        if (interactionSensor == null || !subscribedToSensor)
            return;

        interactionSensor.RemoveActorEnteredListener(OnActorEntered);
        interactionSensor.RemoveActorExitedListener(OnActorExited);
        subscribedToSensor = false;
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

    private void ActualizarTextoPiso()
    {
        if (textoPiso == null)
            return;

        // Keep any second line in the label (for example the biome name).
        string currentText = textoPiso.text;
        int lineBreak = currentText.IndexOf('\n');
        string extraInformation = lineBreak >= 0 ? currentText.Substring(lineBreak) : string.Empty;
        textoPiso.text = "Piso " + pisoActual + extraInformation;
    }
}
