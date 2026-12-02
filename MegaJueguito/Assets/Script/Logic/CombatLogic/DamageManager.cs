public class DamageManager
{
    public float CalculateDamage(AttackerStats atk, DefenderStats def)
    {
        float baseDamage = GetBaseDamage(atk);
        float resistenceMultiplier = GetResistenceMultiplier(atk, def);
        float elementalMultiplier = GetElementalFactor(atk);

        return (baseDamage * resistenceMultiplier * elementalMultiplier) + atk.additiveDamage + def.additiveDamage;
    }

    float GetBaseDamage(AttackerStats atk)
    {
        return atk.attackType * atk.baseEscalator * atk.atqMultiplier * atk.multiplierDamage;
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
        return (atk.level + 20) /
            ((def.level + 20) * (0.1f + def.defense - def.reduction) * (atk.level + 20));
    }

    float GetVulnerabilityFactor(AttackerStats atk, DefenderStats def)
    {
        return 1.0f - def.mitigation + atk.vulnerability;
    }

    float GetResistanceFactor(AttackerStats atk, DefenderStats def)
    {
        return 1.0f - def.elementalRes + atk.penetrationRes;
    }

    float GetElementalFactor(AttackerStats atk)
    {
        return 1.0f ;
    }
}