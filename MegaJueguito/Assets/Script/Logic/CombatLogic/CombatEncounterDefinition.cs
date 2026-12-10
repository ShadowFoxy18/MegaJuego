using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Definición editable de un encuentro: identificador y lista ordenada de oleadas.</summary>
[CreateAssetMenu(menuName = "Combat/Encounter Definition", fileName = "Encounter_")]
public sealed class CombatEncounterDefinition : ScriptableObject
{
    [SerializeField] private string encounterId = "EncuentroNuevo";
    [SerializeField] private List<CombatWaveDefinition> waves = new List<CombatWaveDefinition>();

    public string EncounterId => encounterId;
    public IReadOnlyList<CombatWaveDefinition> Waves => waves;

    public bool TryBuildEnemyWaves(out List<Dictionary<string, CombatUnit>> enemyWaves, out string error)
    {
        enemyWaves = new List<Dictionary<string, CombatUnit>>();
        error = null;

        if (string.IsNullOrWhiteSpace(encounterId))
        {
            error = $"La definición '{name}' no tiene identificador de encuentro.";
            return false;
        }

        if (waves == null || waves.Count == 0)
        {
            error = $"El encuentro '{encounterId}' no tiene oleadas.";
            return false;
        }

        for (int waveIndex = 0; waveIndex < waves.Count; waveIndex++)
        {
            CombatWaveDefinition wave = waves[waveIndex];
            if (wave == null || wave.Enemies == null || wave.Enemies.Count == 0)
            {
                error = $"La oleada {waveIndex + 1} de '{encounterId}' está vacía.";
                enemyWaves.Clear();
                return false;
            }

            Dictionary<string, CombatUnit> units = new Dictionary<string, CombatUnit>();
            foreach (NPCData npc in wave.Enemies)
            {
                if (npc == null || npc.raceData == null || npc.classData == null || string.IsNullOrWhiteSpace(npc.npcName))
                {
                    error = $"Hay un NPC incompleto en la oleada {waveIndex + 1} de '{encounterId}'. " +
                            "Asigna nombre, raza y clase.";
                    enemyWaves.Clear();
                    return false;
                }

                string unitName = MakeUniqueName(npc.npcName, units);
                CombatUnit unit = EnemyFactory.CreateCombatUnit(npc, Team.Antagonist);
                if (unit == null || unit.Participant == null || unit.Agent == null)
                {
                    error = $"No se pudo construir la unidad enemiga '{npc.npcName}' en la oleada {waveIndex + 1}.";
                    enemyWaves.Clear();
                    return false;
                }

                units.Add(unitName, unit);
            }

            enemyWaves.Add(units);
        }

        return true;
    }

    private static string MakeUniqueName(string baseName, Dictionary<string, CombatUnit> existing)
    {
        string candidate = baseName.Trim();
        int suffix = 2;
        while (existing.ContainsKey(candidate))
        {
            candidate = $"{baseName.Trim()}_{suffix}";
            suffix++;
        }

        return candidate;
    }
}

[Serializable]
public sealed class CombatWaveDefinition
{
    [SerializeField] private string waveName = "Oleada";
    [SerializeField] private List<NPCData> enemies = new List<NPCData>();

    public string WaveName => waveName;
    public IReadOnlyList<NPCData> Enemies => enemies;
}
