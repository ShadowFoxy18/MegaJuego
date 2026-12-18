using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Índice de encuentros disponibles. La composición de cada encuentro y sus
/// enemigos por oleada se conserva en CombatEncounterDefinition.
/// </summary>
[CreateAssetMenu(menuName = "Combat/Catalog/Combat Catalog", fileName = "CombatCatalog")]
public sealed class CombatCatalog : ScriptableObject
{
    [Header("Encuentros comunes")]
    [SerializeField] private List<CombatEncounterDefinition> commonEncounters =
        new List<CombatEncounterDefinition>();

    [Header("World 1")]
    [SerializeField] private List<CombatEncounterDefinition> world1Encounters =
        new List<CombatEncounterDefinition>();

    [Header("World 2")]
    [SerializeField] private List<CombatEncounterDefinition> world2Encounters =
        new List<CombatEncounterDefinition>();

    [Header("World 3")]
    [SerializeField] private List<CombatEncounterDefinition> world3Encounters =
        new List<CombatEncounterDefinition>();

    [Header("Encuentros de prueba")]
    [SerializeField] private List<CombatEncounterDefinition> testEncounters =
        new List<CombatEncounterDefinition>();

    public IReadOnlyList<CombatEncounterDefinition> GetEncountersForWorld(
        EnemyWorld world, bool includeCommon = true)
    {
        List<CombatEncounterDefinition> result = new List<CombatEncounterDefinition>();
        HashSet<CombatEncounterDefinition> seen = new HashSet<CombatEncounterDefinition>();

        if (includeCommon)
            AppendUnique(commonEncounters, result, seen);

        AppendUnique(GetWorldEncounters(world), result, seen);
        return result;
    }

    public IReadOnlyList<CombatEncounterDefinition> GetAllEncounters(bool includeTests = false)
    {
        List<CombatEncounterDefinition> result = new List<CombatEncounterDefinition>();
        HashSet<CombatEncounterDefinition> seen = new HashSet<CombatEncounterDefinition>();
        AppendUnique(commonEncounters, result, seen);
        AppendUnique(world1Encounters, result, seen);
        AppendUnique(world2Encounters, result, seen);
        AppendUnique(world3Encounters, result, seen);
        if (includeTests)
            AppendUnique(testEncounters, result, seen);
        return result;
    }

    public bool TryGetEncounter(string encounterId, out CombatEncounterDefinition encounter)
    {
        encounter = null;
        if (string.IsNullOrWhiteSpace(encounterId))
            return false;

        foreach (CombatEncounterDefinition candidate in GetAllEncounters(includeTests: true))
        {
            if (candidate != null && string.Equals(candidate.EncounterId, encounterId.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                encounter = candidate;
                return true;
            }
        }

        return false;
    }

    /// <summary>Obtiene la secuencia de oleadas y sus NPCData sin crear unidades de combate.</summary>
    public bool TryGetWaves(string encounterId, out IReadOnlyList<CombatWaveDefinition> waves,
        out string error)
    {
        waves = Array.Empty<CombatWaveDefinition>();
        error = null;

        if (!TryGetEncounter(encounterId, out CombatEncounterDefinition encounter))
        {
            error = $"No existe el encuentro '{encounterId}' en el catálogo '{name}'.";
            return false;
        }

        waves = encounter.Waves;
        if (waves == null || waves.Count == 0)
        {
            error = $"El encuentro '{encounter.EncounterId}' no tiene oleadas.";
            return false;
        }

        return true;
    }

    /// <summary>Construye las unidades por oleada delegando validación y creación al encuentro.</summary>
    public bool TryBuildEnemyWaves(string encounterId,
        out List<Dictionary<string, CombatUnit>> enemyWaves, out string error)
    {
        enemyWaves = new List<Dictionary<string, CombatUnit>>();
        if (!TryGetEncounter(encounterId, out CombatEncounterDefinition encounter))
        {
            error = $"No existe el encuentro '{encounterId}' en el catálogo '{name}'.";
            return false;
        }

        return encounter.TryBuildEnemyWaves(out enemyWaves, out error);
    }

    [ContextMenu("Validar encuentros y oleadas")]
    private void ValidateCatalog()
    {
        List<string> errors = new List<string>();
        HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        HashSet<CombatEncounterDefinition> visited = new HashSet<CombatEncounterDefinition>();

        ValidateList("Comunes", commonEncounters, ids, visited, errors);
        ValidateList("World 1", world1Encounters, ids, visited, errors);
        ValidateList("World 2", world2Encounters, ids, visited, errors);
        ValidateList("World 3", world3Encounters, ids, visited, errors);
        ValidateList("Prueba", testEncounters, ids, visited, errors);

        if (errors.Count == 0)
        {
            Debug.Log($"CombatCatalog '{name}' válido: {visited.Count} encuentros y sus oleadas.", this);
            return;
        }

        foreach (string error in errors)
            Debug.LogError("CombatCatalog: " + error, this);
    }

    private static void ValidateList(string category, List<CombatEncounterDefinition> source,
        HashSet<string> ids, HashSet<CombatEncounterDefinition> visited, List<string> errors)
    {
        if (source == null) return;

        foreach (CombatEncounterDefinition encounter in source)
        {
            if (encounter == null)
            {
                errors.Add($"Hay una referencia vacía en la lista '{category}'.");
                continue;
            }

            if (!visited.Add(encounter))
            {
                errors.Add($"El encuentro '{encounter.name}' está repetido en el catálogo.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(encounter.EncounterId))
            {
                errors.Add($"El encuentro '{encounter.name}' no tiene identificador.");
                continue;
            }

            if (!ids.Add(encounter.EncounterId.Trim()))
                errors.Add($"El identificador '{encounter.EncounterId}' está duplicado.");

            if (!encounter.TryBuildEnemyWaves(out _, out string encounterError))
                errors.Add($"'{encounter.EncounterId}': {encounterError}");
        }
    }

    private List<CombatEncounterDefinition> GetWorldEncounters(EnemyWorld world)
    {
        switch (world)
        {
            case EnemyWorld.World1: return world1Encounters;
            case EnemyWorld.World2: return world2Encounters;
            case EnemyWorld.World3: return world3Encounters;
            default: return null;
        }
    }

    private static void AppendUnique(List<CombatEncounterDefinition> source,
        List<CombatEncounterDefinition> destination, HashSet<CombatEncounterDefinition> seen)
    {
        if (source == null) return;

        foreach (CombatEncounterDefinition encounter in source)
            if (encounter != null && seen.Add(encounter))
                destination.Add(encounter);
    }
}
