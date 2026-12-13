using UnityEngine;

/// <summary>
/// Prepara un aliado temporal para validar el flujo de combate en CombatZone.
/// Usa los RaceData y ClassData asignados; no define estadísticas nuevas.
/// </summary>
[DisallowMultipleComponent]
public sealed class CombatDebugPartyBootstrap : MonoBehaviour
{
    [SerializeField] private string characterName = "CombatTestAlly";
    [SerializeField] private RaceData raceData;
    [SerializeField] private ClassData classData;
    [SerializeField, Min(1)] private int level = 1;

    private void Start()
    {
        if (raceData == null || classData == null)
        {
            Debug.LogError("Asigna RaceData y ClassData al aliado de depuración.", this);
            return;
        }

        if (PartyManager.Instance == null)
        {
            Debug.LogError("No se encontró PartyManager al preparar la party de depuración.", this);
            return;
        }

        CharacterView characterView = GetComponent<CharacterView>();
        if (characterView == null)
            characterView = gameObject.AddComponent<CharacterView>();

        characterView.SetCharacter(new Human(characterName, Mathf.Max(1, level), raceData, classData));
        PartyManager.Instance.ChangeParty(new[] { gameObject });
        Debug.Log($"Party de depuración preparada: {characterName}, nivel {level}.", this);
    }
}
