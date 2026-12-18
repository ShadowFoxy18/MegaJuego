using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Enemy encounter data stored by RoomInfo and copied into the recognized WFC
/// room option. This metadata is retained for the future content-generation phase.
/// </summary>
[Serializable]
public sealed class WfcRoomEnemyRules
{
    [SerializeField] private bool canContainEnemies;
    [SerializeField] private List<CombatEncounterDefinition> encounterOptions =
        new List<CombatEncounterDefinition>();

    public bool CanContainEnemies { get { return canContainEnemies; } }
    public IReadOnlyList<CombatEncounterDefinition> EncounterOptions
    {
        get
        {
            return encounterOptions != null
                ? (IReadOnlyList<CombatEncounterDefinition>)encounterOptions
                : Array.Empty<CombatEncounterDefinition>();
        }
    }

    public bool HasValidEncounterOption
    {
        get
        {
            if (encounterOptions == null) return false;
            foreach (CombatEncounterDefinition option in encounterOptions)
                if (option != null) return true;
            return false;
        }
    }

    /// <summary>Returns a detached copy safe to keep after inspecting a temporary prefab instance.</summary>
    public WfcRoomEnemyRules CreateSnapshot()
    {
        WfcRoomEnemyRules snapshot = new WfcRoomEnemyRules();
        snapshot.canContainEnemies = canContainEnemies;
        if (encounterOptions != null)
            snapshot.encounterOptions = new List<CombatEncounterDefinition>(encounterOptions);
        return snapshot;
    }
}
