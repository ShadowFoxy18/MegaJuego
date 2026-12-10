using System.Collections.Generic;
using UnityEngine;

public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Permite preparar la party desde el Inspector mientras todavía no existe
        // un sistema de selección/guardado que llame a ChangeParty en tiempo de juego.
        if (actualParty != null && actualParty.Length > 0)
            ChangeParty(actualParty);
    }

    private Dictionary<string, CharacterView> _partyMembers = new Dictionary<string, CharacterView>();

    public GameObject[] actualParty;

    private string GenerateUniqueNickname(string baseName)
    {
        int counter = 1;
        string uniqueName = baseName;
        while (_partyMembers.ContainsKey(uniqueName))
        {
            uniqueName = $"{baseName}_{counter}";
            counter++;
        }
        return uniqueName;
    }

    public void ChangeParty(GameObject[] newParty)
    {
        actualParty = newParty ?? new GameObject[0];
        _partyMembers.Clear();

        foreach (var member in actualParty)
        {
            if (member == null)
            {
                Debug.LogWarning("La party contiene una referencia vacía; se omitió.", this);
                continue;
            }

            var characterView = member.GetComponent<CharacterView>();

            if (characterView != null && characterView.Character != null)
            {
                string nickname = GenerateUniqueNickname(characterView.Character.Name);
                _partyMembers.Add(nickname, characterView);
            }
            else
            {
                Debug.LogWarning($"GameObject {member.name} does not have a CharacterView with a valid Character.");
            }
        }
    }


    public Dictionary<string, CombatUnit> GetCombatUnits()
    {
        Dictionary<string, CombatUnit> units = new Dictionary<string, CombatUnit>();

        foreach (var kvp in _partyMembers)
        {
            CharacterView view = kvp.Value;
            if (view == null || view.Character == null)
                continue;

            ITurnAgent agent = view.GetComponent<ITurnAgent>();

            units.Add(kvp.Key, new CombatUnit
            {
                Participant = view.Character,
                Agent = agent,
                Team = Team.Protagonist
            });
        }

        return units;
    }

    public bool TryGetCombatUnits(out Dictionary<string, CombatUnit> units, out string error)
    {
        units = GetCombatUnits();
        error = null;

        if (units.Count == 0)
        {
            error = "PartyManager no tiene aliados preparados. Asigna personajes en Actual Party " +
                    "y asegúrate de que cada uno tenga CharacterView con un Character válido.";
            return false;
        }

        foreach (var entry in units)
        {
            if (entry.Value == null || entry.Value.Participant == null)
            {
                error = $"El aliado '{entry.Key}' no tiene un participante de combate válido.";
                return false;
            }
        }

        return true;
    }

    public void DebugPrintParty()
    {
        foreach (var kvp in _partyMembers)
        {
            Debug.Log($"{kvp.Key} -> {kvp.Value.Character.Name}");
        }
    }
}
