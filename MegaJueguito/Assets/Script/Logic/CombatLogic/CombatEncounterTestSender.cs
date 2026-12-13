using UnityEngine;

/// <summary>
/// Emisor temporal para preparar un encuentro y avanzar turnos desde el Inspector.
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

    [ContextMenu("Fase 3/Avanzar siguiente turno")]
    public void ProcessNextCombatTurn()
    {
        if (eventSystem == null || eventSystem.ActiveCombatDirector == null)
        {
            Debug.LogError("Primero prepara un encuentro válido para poder avanzar un turno.", this);
            return;
        }

        eventSystem.ActiveCombatDirector.ProcessTurn();
    }
}
