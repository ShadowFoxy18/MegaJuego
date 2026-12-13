using System;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyWorld
{
    World1,
    World2,
    World3
}

public enum EnemyRegion
{
    Unassigned,
    Forest,
    Frozen,
    Castle,
    Slimes
}

/// <summary>Ficha de catálogo. Los campos conservan los datos de diseño de la tabla.</summary>
[Serializable]
public sealed class EnemyCatalogEntry
{
    [SerializeField] private string enemyName;
    [SerializeField] private EnemyRegion region;
    [SerializeField] private NPCData combatData;
    [SerializeField, TextArea(1, 2)] private string objects;
    [SerializeField, Tooltip("Valor de la hoja conservado como texto hasta definir qué significa CD.")]
    private string cd;
    [SerializeField] private List<string> obj = new List<string>();

    public string EnemyName => enemyName;
    public EnemyRegion Region => region;
    public NPCData CombatData => combatData;
    public string Objects => objects;
    public string CD => cd;
    public IReadOnlyList<string> Obj => obj;
}

/// <summary>Catálogo central del que los encuentros pueden consultar enemigos por mundo o región.</summary>
[CreateAssetMenu(menuName = "Combat/Catalog/Enemy Catalog", fileName = "EnemyCatalog")]
public sealed class EnemyCatalog : ScriptableObject
{
    [Header("Comunes")]
    [SerializeField] private List<EnemyCatalogEntry> commonEnemies = new List<EnemyCatalogEntry>();

    [Header("World 1 — asignación provisional: Forest")]
    [SerializeField] private List<EnemyCatalogEntry> world1Enemies = new List<EnemyCatalogEntry>();

    [Header("World 2 — asignación provisional: Frozen")]
    [SerializeField] private List<EnemyCatalogEntry> world2Enemies = new List<EnemyCatalogEntry>();

    [Header("World 3 — asignación provisional: Castle")]
    [SerializeField] private List<EnemyCatalogEntry> world3Enemies = new List<EnemyCatalogEntry>();

    /// <summary>Combina los comunes con el mundo elegido, evitando duplicados.</summary>
    public IReadOnlyList<EnemyCatalogEntry> GetEnemiesForWorld(EnemyWorld world, bool includeCommon = true)
    {
        List<EnemyCatalogEntry> result = new List<EnemyCatalogEntry>();
        HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (includeCommon)
            AppendUnique(commonEnemies, result, seen);

        AppendUnique(GetWorldList(world), result, seen);
        return result;
    }

    public IReadOnlyList<EnemyCatalogEntry> GetEnemiesByRegion(EnemyRegion region)
    {
        List<EnemyCatalogEntry> result = new List<EnemyCatalogEntry>();
        foreach (EnemyCatalogEntry entry in GetAllEnemies())
        {
            if (entry.Region == region)
                result.Add(entry);
        }

        return result;
    }

    public IReadOnlyList<EnemyCatalogEntry> GetAllEnemies()
    {
        List<EnemyCatalogEntry> result = new List<EnemyCatalogEntry>();
        HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        AppendUnique(commonEnemies, result, seen);
        AppendUnique(world1Enemies, result, seen);
        AppendUnique(world2Enemies, result, seen);
        AppendUnique(world3Enemies, result, seen);
        return result;
    }

    /// <summary>Devuelve solo NPCData completos que ya pueden entrar en la fábrica actual de encuentros.</summary>
    public IReadOnlyList<NPCData> GetCombatDataForWorld(EnemyWorld world, bool includeCommon = true)
    {
        List<NPCData> result = new List<NPCData>();
        foreach (EnemyCatalogEntry entry in GetEnemiesForWorld(world, includeCommon))
        {
            if (entry.CombatData != null &&
                !string.IsNullOrWhiteSpace(entry.CombatData.npcName) &&
                entry.CombatData.raceData != null &&
                entry.CombatData.classData != null &&
                !result.Contains(entry.CombatData))
                result.Add(entry.CombatData);
        }

        return result;
    }

    private List<EnemyCatalogEntry> GetWorldList(EnemyWorld world)
    {
        switch (world)
        {
            case EnemyWorld.World1:
                return world1Enemies;
            case EnemyWorld.World2:
                return world2Enemies;
            case EnemyWorld.World3:
                return world3Enemies;
            default:
                return null;
        }
    }

    private static void AppendUnique(List<EnemyCatalogEntry> source, List<EnemyCatalogEntry> destination,
        HashSet<string> seen)
    {
        if (source == null)
            return;

        foreach (EnemyCatalogEntry entry in source)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.EnemyName))
                continue;

            string key = entry.CombatData != null
                ? $"npc:{entry.CombatData.GetInstanceID()}"
                : $"name:{entry.Region}:{entry.EnemyName.Trim()}";

            if (seen.Add(key))
                destination.Add(entry);
        }
    }
}
