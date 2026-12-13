using System;
using System.Collections.Generic;
using UnityEngine;

public class EventSystem : MonoBehaviour
{
    [SerializeField] private GameObject battleZonePrefab;
    [SerializeField, Tooltip("Muestra el recorrido del encuentro, participantes y decisiones propuestas en la consola.")]
    private bool debugMode = true;

    public CombatDirector ActiveCombatDirector { get; private set; }

    /// <summary>Se emite cuando un sistema solicita iniciar un encuentro.</summary>
    public event Action<string> EncounterRequested;

    /// <summary>Recibe el encuentro ya preparado, antes de que se procese ningún turno.</summary>
    public event Action<string, int, int> EncounterPrepared;

    /// <summary>
    /// Punto de entrada para sensores, encuentros de dungeon y herramientas de prueba.
    /// La solicitud identifica el encuentro; el overload con CombatEncounterDefinition
    /// prepara y entrega sus participantes.
    /// </summary>
    public void RequestEncounter(string encounterId)
    {
        if (string.IsNullOrWhiteSpace(encounterId))
        {
            Debug.LogWarning("Se ignoró una solicitud de encuentro sin identificador.", this);
            return;
        }

        if (debugMode)
            Debug.Log($"[Combate] EventSystem recibió la solicitud de encuentro '{encounterId}'.", this);
        EncounterRequested?.Invoke(encounterId);
    }

    public void StartCombat(List<Dictionary<string, CombatUnit>> enemyWaves)
    {
        if (PartyManager.Instance == null)
        {
            Debug.LogError("No existe un PartyManager activo para iniciar el combate.", this);
            return;
        }

        if (!PartyManager.Instance.TryGetCombatUnits(out Dictionary<string, CombatUnit> protagonists, out string partyError))
        {
            Debug.LogError(partyError, this);
            return;
        }

        StartCombat("EncuentroManual", protagonists, enemyWaves);
    }

    /// <summary>
    /// Construye las unidades enemigas desde datos de Inspector y entrega los dos equipos
    /// al director. La recepción inicializa sus datos, pero no procesa turnos.
    /// </summary>
    public bool StartCombat(CombatEncounterDefinition encounter)
    {
        if (encounter == null)
        {
            Debug.LogError("No se puede preparar el combate: falta la definición del encuentro.", this);
            return false;
        }

        RequestEncounter(encounter.EncounterId);

        if (PartyManager.Instance == null)
        {
            Debug.LogError("No existe un PartyManager activo para preparar la party.", this);
            return false;
        }

        if (!PartyManager.Instance.TryGetCombatUnits(out Dictionary<string, CombatUnit> protagonists, out string partyError))
        {
            Debug.LogError(partyError, this);
            return false;
        }

        if (!encounter.TryBuildEnemyWaves(out List<Dictionary<string, CombatUnit>> enemyWaves, out string encounterError))
        {
            Debug.LogError(encounterError, encounter);
            return false;
        }

        if (debugMode)
        {
            Debug.Log($"[Combate] Preparando '{encounter.EncounterId}'. Aliados: {string.Join(", ", protagonists.Keys)}.", this);
            for (int i = 0; i < enemyWaves.Count; i++)
                Debug.Log($"[Combate] Oleada {i + 1}: {string.Join(", ", enemyWaves[i].Keys)}.", this);
        }

        return StartCombat(encounter.EncounterId, protagonists, enemyWaves);
    }

    private bool StartCombat(string encounterId, Dictionary<string, CombatUnit> protagonists,
        List<Dictionary<string, CombatUnit>> enemyWaves)
    {
        if (battleZonePrefab == null)
        {
            Debug.LogError("EventSystem no tiene asignado el prefab de zona de combate.", this);
            return false;
        }

        if (protagonists == null || protagonists.Count == 0)
        {
            Debug.LogError("No hay aliados válidos para entregar a CombatDirector.", this);
            return false;
        }

        if (enemyWaves == null || enemyWaves.Count == 0)
        {
            Debug.LogError("No se puede iniciar el combate sin oleadas enemigas.", this);
            return false;
        }

        GameObject combatZone = Instantiate(battleZonePrefab);
        CombatDirector director = combatZone.GetComponentInChildren<CombatDirector>(true);
        if (director == null)
        {
            Debug.LogError("El prefab de zona de combate no contiene CombatDirector.", this);
            Destroy(combatZone);
            return false;
        }

        director.SetDebugMode(debugMode);
        if (!director.ReceiveEncounter(encounterId, protagonists, enemyWaves))
        {
            Debug.LogError("CombatDirector rechazó los datos del encuentro; se elimina la instancia incompleta.", director);
            Destroy(combatZone);
            return false;
        }

        ActiveCombatDirector = director;

        int enemyCount = 0;
        foreach (Dictionary<string, CombatUnit> wave in enemyWaves)
            enemyCount += wave.Count;

        if (debugMode)
            Debug.Log($"[Combate] '{encounterId}' entregado: {protagonists.Count} aliados, " +
                      $"{enemyCount} enemigos en {enemyWaves.Count} oleadas. Aún no se procesa ningún turno.", director);
        EncounterPrepared?.Invoke(encounterId, protagonists.Count, enemyCount);
        return true;
    }
}
