using UnityEngine;

/// <summary>
/// Emisor temporal para comprobar la comunicación con EventSystem desde el Inspector.
/// No crea unidades ni inicia el combate real.
/// </summary>
[DisallowMultipleComponent]
public sealed class CombatEncounterTestSender : MonoBehaviour
{
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private string encounterId = "PruebaFase1";
    [SerializeField] private CombatEncounterDefinition encounterDefinition;

    private void Reset()
    {
        if (eventSystem == null)
            eventSystem = FindFirstObjectByType<EventSystem>();
    }

    [ContextMenu("Fase 1/Enviar solicitud de encuentro")]
    public void SendTestRequest()
    {
        if (eventSystem == null)
        {
            Debug.LogError("Asigna el EventSystem de combate antes de enviar la solicitud.", this);
            return;
        }

        eventSystem.RequestEncounter(encounterId);
    }

    [ContextMenu("Fase 2/Preparar encuentro y entregar datos")]
    public void PrepareTestEncounter()
    {
        if (eventSystem == null)
        {
            Debug.LogError("Asigna el EventSystem antes de preparar el encuentro.", this);
            return;
        }

        if (encounterDefinition == null)
        {
            Debug.LogError("Asigna una CombatEncounterDefinition con NPCData y oleadas para probar la fase 2.", this);
            return;
        }

        eventSystem.StartCombat(encounterDefinition);
    }
}
