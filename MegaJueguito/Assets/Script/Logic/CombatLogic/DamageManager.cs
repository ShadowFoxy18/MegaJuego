using UnityEngine;

public class DamageManager
{
    public float CalculateDamage(AttackerStats atk, DefenderStats def)
    {
        float baseDamage = GetBaseDamage(atk, def);
        float resistenceMultiplier = GetResistenceMultiplier(atk, def);
        float elementalMultiplier = GetElementalFactor(atk);

        return Mathf.Max(0f, baseDamage * resistenceMultiplier * elementalMultiplier);
    }

    float GetBaseDamage(AttackerStats atk, DefenderStats def)
    {
        return (atk.attackType * atk.baseEscalator * atk.atqMultiplier * atk.multiplierDamage) +
               atk.additiveDamage + def.additiveDamage;
    }

    float GetResistenceMultiplier(AttackerStats atk, DefenderStats def)
    {
        float defenseFactor = GetDefenseFactor(atk, def);
        float vulnerabilityFactor = GetVulnerabilityFactor(atk, def);
        float resistanceFactor = GetResistanceFactor(atk, def);

        return defenseFactor * vulnerabilityFactor * resistanceFactor;
    }

    float GetDefenseFactor(AttackerStats atk, DefenderStats def)
    {
        float defenseValue = def.defense - def.reduction;
        float denominator = (def.level + 20f) * defenseValue + (atk.level + 20f);
        return (atk.level + 20f) / Mathf.Max(0.0001f, denominator);
    }

    float GetVulnerabilityFactor(AttackerStats atk, DefenderStats def)
    {
        return Mathf.Max(0f, 1.0f - def.mitigation + atk.vulnerability);
    }

    float GetResistanceFactor(AttackerStats atk, DefenderStats def)
    {
        return Mathf.Max(0f, 1.0f - def.elementalRes + atk.penetrationRes);
    }

    float GetElementalFactor(AttackerStats atk)
    {
        return 1.0f ;
    }
}
