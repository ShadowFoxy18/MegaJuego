/// <summary>Implementación genérica de un personaje etéreo construida desde NPCData.</summary>
public sealed class EtherealCharacter : Ethereal
{
    public EtherealCharacter(string name, int level, RaceData raceData, ClassData classData, int etherealPower)
        : base(name, level, raceData, classData, etherealPower)
    {
    }
}
