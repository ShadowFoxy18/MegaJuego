using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class Character : ITurnParticipant
{
    protected string _name;
    public string Name => _name;
    protected RaceData _raceData;
    protected ClassData _classData;
    protected int _characterLevel = 1;

    protected List<ElementType> _raceAfinityType;
    protected List<ElementType> _classAfinityType;
    protected RaceData.ResistenceElement[] _raceResistenceElements;
    protected ClassData.ResistenceElement[] _classResistenceElements;
    protected Dictionary<ElementType, float> _resistances;

    protected float _attack;
    protected float _defense;
    protected int _health;
    protected int _maxHealth;
    protected float _speed;
    protected float _mitigation;
    protected float _anomaly;
    protected float _maestry;

    public float Speed => _speed;
    public int CurrentHealth => _health;
    public int MaxHealth => _maxHealth;
    public bool IsDefeated => _health <= 0;

    protected int _equippedWeaponId = -1; // -1 = sin arma equipada
    public int EquippedWeaponId => _equippedWeaponId;

    protected Character(string name, int characterLevel, RaceData raceData, ClassData classData)
    {
        _name = name;
        _raceData = raceData;
        _classData = classData;
        _characterLevel = characterLevel;

        _raceAfinityType = raceData.afinityType;
        _classAfinityType = classData.afinityType;

        _raceResistenceElements = raceData.resistenceElements;
        _classResistenceElements = classData.resistenceElements;

        _attack = raceData.baseAttack * classData.baseAttackMultiplier;
        _defense = raceData.baseDefense * classData.baseDefenseMultiplier;
        _maxHealth = Mathf.Max(1, Mathf.RoundToInt(raceData.baseHealth * classData.baseHealthMultiplier));
        _health = _maxHealth;
        _speed = raceData.baseSpeed * classData.baseSpeedMultiplier;

        _mitigation = raceData.baseMitigation + classData.baseMitigation;
        _anomaly = raceData.baseAnomaly * classData.baseAnomalyMultiplier;

        _maestry = classData.baseMaestry;

        GenerateResistances();
    }

    void GenerateResistances()
    {
        Dictionary<ElementType, float> newResistences = new Dictionary<ElementType, float>();

        foreach (ElementType element in Enum.GetValues(typeof(ElementType)))
        {
            // Una resistencia vacía significa neutralidad, no inmunidad.
            float resistence = 0.0f;

            if (_raceResistenceElements != null)
            {
                foreach (RaceData.ResistenceElement raceResistence in _raceResistenceElements)
                {
                    ElementType[] elementsType = raceResistence.elementsType;
                    if (elementsType.Contains(element))
                    {
                        resistence *= raceResistence.resistanceValue;
                        break;
                    }
                }
            }
            if (_classResistenceElements != null)
            {
                foreach (ClassData.ResistenceElement classResistence in _classResistenceElements)
                {
                    ElementType[] elementsType = classResistence.elementsType;
                    if (elementsType.Contains(element))
                    {
                        resistence *= classResistence.resistanceValue;
                        break;
                    }
                }
            }


            if (!newResistences.ContainsKey(element))
            {
                newResistences[element] = resistence;
            }
        }
        _resistances = newResistences;
    }

    public AttackerStats GetAttackStats()
    {
        return new AttackerStats
        {
            level = _characterLevel,
            attackType = _attack,
            baseEscalator = 1.0f, // Placeholder for skill data

            maestry = _maestry,
            anomaly = _anomaly,

            atqMultiplier = 1.0f, // Placeholder for skill data

            vulnerability = 0f, // Placeholder for active status effects
            penetrationRes = 0f, // Placeholder for active status effects

            multiplierDamage = 1.0f, // Placeholder for skill data
            additiveDamage = 0f // Placeholder for weapon and active reactions
        };
    }

    public DefenderStats GetDefenseStats(ElementType element)
    {
        return new DefenderStats
        {
            level = _characterLevel,
            // DamageManager usa Defensa como fracción: 60 puntos = 60% = 0.60.
            defense = _defense / 100f,
            mitigation = _mitigation,
            reduction = 0f, // Placeholder for active status effects
            elementalRes = _resistances.ContainsKey(element) ? _resistances[element] : 1.0f,
            additiveDamage = 0f // Placeholder for active status effects that increase damage taken
        };
    }

    public void EquipWeapon(int weaponItemId)
    {
        _equippedWeaponId = weaponItemId;
    }

    /// <summary>Aplica daño entero y devuelve la vida realmente perdida.</summary>
    public int TakeDamage(float amount)
    {
        if (IsDefeated || float.IsNaN(amount) || float.IsInfinity(amount) || amount <= 0f)
            return 0;

        int requestedDamage = Mathf.Max(1, Mathf.CeilToInt(amount));
        int appliedDamage = Mathf.Min(_health, requestedDamage);
        _health -= appliedDamage;
        return appliedDamage;
    }
}
