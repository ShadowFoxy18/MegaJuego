using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Interfaz temporal para probar el combate físico básico dentro de CombatZone.
/// Añade el botón de ataque al grupo existente y enlaza las barras de vida con los
/// modelos de prueba colocados bajo Enemy/Party.
/// </summary>
[DisallowMultipleComponent]
public sealed class CombatMvpController : MonoBehaviour
{
    [Header("Encuentro")]
    [SerializeField] private EventSystem eventSystem;
    [SerializeField] private CombatEncounterDefinition encounter;
    [SerializeField] private bool startEncounterOnPlay = true;

    [Header("Interfaz")]
    [SerializeField] private Transform actionButtonsRoot;

    [Header("Modelos enemigos de prueba")]
    [SerializeField] private Transform enemyVisualRoot;
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField] private Vector3 healthBarLocalOffset = new Vector3(0f, 2f, 0f);
    [SerializeField] private Vector2 healthBarSize = new Vector2(100f, 14f);
    [SerializeField, Min(0.001f)] private float healthBarWorldScale = 0.01f;

    private Button attackButton;
    private TMP_Text attackButtonLabel;
    private string statusMessage = "Preparando combate...";
    private bool encounterStartAttempted;

    private void Awake()
    {
        CreateAttackButton();
    }

    private IEnumerator Start()
    {
        // Deja que CombatDebugPartyBootstrap inicialice CharacterView y PartyManager.
        yield return null;

        if (!startEncounterOnPlay || encounterStartAttempted)
            yield break;

        encounterStartAttempted = true;
        if (eventSystem == null || encounter == null)
        {
            statusMessage = "Falta EventSystem o la definición del encuentro en el Inspector.";
            yield break;
        }

        if (eventSystem.StartCombat(encounter))
        {
            statusMessage = "Combate iniciado.";
            BindEnemyVisuals(eventSystem.ActiveCombatDirector);
            eventSystem.ActiveCombatDirector.AdvanceUntilPlayerAction();
            RefreshAttackButton();
        }
        else
        {
            statusMessage = "No se pudo iniciar el encuentro. Revisa la consola.";
        }
    }

    private void Update()
    {
        RefreshAttackButton();
    }

    private void CreateAttackButton()
    {
        if (actionButtonsRoot == null)
            return;

        Transform existing = actionButtonsRoot.Find("Button_Atacar");
        if (existing != null)
        {
            attackButton = existing.GetComponent<Button>();
            attackButtonLabel = existing.GetComponentInChildren<TMP_Text>(true);
            return;
        }

        Button template = actionButtonsRoot.GetComponentsInChildren<Button>(true)
            .FirstOrDefault(button => button.transform != actionButtonsRoot);
        if (template == null)
        {
            Debug.LogWarning("No se encontró un botón plantilla bajo el contenedor de navegación.", this);
            return;
        }

        attackButton = Instantiate(template, actionButtonsRoot, false);
        attackButton.name = "Button_Atacar";
        attackButton.onClick.RemoveAllListeners();
        attackButton.onClick.AddListener(AttackSelectedEnemy);
        attackButton.interactable = false;

        attackButtonLabel = attackButton.GetComponentInChildren<TMP_Text>(true);
        if (attackButtonLabel != null)
            attackButtonLabel.text = "Atacar";

        attackButton.transform.SetAsLastSibling();
    }

    private void RefreshAttackButton()
    {
        if (attackButton == null)
            return;

        CombatDirector director = eventSystem != null ? eventSystem.ActiveCombatDirector : null;
        bool hasTarget = TryGetFirstEnemy(director, out string targetNickname, out _);
        bool playerTurn = director != null && !director.IsEncounterFinished &&
                          !string.IsNullOrEmpty(director.AwaitingPlayerNickname);

        attackButton.interactable = playerTurn && hasTarget;
        if (attackButtonLabel != null)
            attackButtonLabel.text = playerTurn && hasTarget ? $"Atacar: {targetNickname}" : "Atacar";
    }

    private void AttackSelectedEnemy()
    {
        CombatDirector director = eventSystem != null ? eventSystem.ActiveCombatDirector : null;
        if (!TryGetFirstEnemy(director, out string targetNickname, out _))
            return;

        if (!director.TryPlayerBasicAttack(targetNickname, out string error))
        {
            statusMessage = error;
            return;
        }

        statusMessage = "Ataque realizado; los enemigos responden según la cola de turnos.";
        RefreshAttackButton();
    }

    private static bool TryGetFirstEnemy(CombatDirector director, out string nickname, out Character character)
    {
        nickname = null;
        character = null;
        if (director == null)
            return false;

        foreach (KeyValuePair<string, CombatUnit> entry in director.Units.OrderBy(entry => entry.Key))
        {
            if (entry.Value == null || entry.Value.Team != Team.Antagonist)
                continue;

            Character candidate = entry.Value.Participant as Character;
            if (candidate == null || candidate.IsDefeated)
                continue;

            nickname = entry.Key;
            character = candidate;
            return true;
        }

        return false;
    }

    private void BindEnemyVisuals(CombatDirector director)
    {
        if (director == null || enemyVisualRoot == null)
            return;

        List<Transform> visuals = new List<Transform>();
        for (int i = 0; i < enemyVisualRoot.childCount; i++)
            visuals.Add(enemyVisualRoot.GetChild(i));

        List<KeyValuePair<string, CombatUnit>> enemies = director.Units
            .Where(entry => entry.Value != null && entry.Value.Team == Team.Antagonist)
            .OrderBy(entry => entry.Key)
            .ToList();

        int count = Mathf.Min(visuals.Count, enemies.Count);
        for (int i = 0; i < count; i++)
        {
            Character character = enemies[i].Value.Participant as Character;
            if (character == null)
                continue;

            Transform visual = visuals[i];
            enemies[i].Value.VisualRepresentation = visual.gameObject;

            CombatWorldHealthBar healthBar = visual.GetComponent<CombatWorldHealthBar>();
            if (healthBar == null)
                healthBar = visual.gameObject.AddComponent<CombatWorldHealthBar>();

            healthBar.Bind(character, healthBarPrefab, healthBarLocalOffset, healthBarSize, healthBarWorldScale);
        }

        if (enemies.Count > visuals.Count)
        {
            Debug.LogWarning($"Hay {enemies.Count} enemigos y solo {visuals.Count} modelos asignados en Enemy/Party.", this);
        }

        if (healthBarPrefab == null)
            Debug.LogWarning("Asigna el prefab LiveBarr para crear las barras de vida sobre los enemigos.", this);
    }

    private void OnGUI()
    {
        CombatDirector director = eventSystem != null ? eventSystem.ActiveCombatDirector : null;
        GUILayout.BeginArea(new Rect(18f, 18f, 370f, 370f), GUI.skin.window);
        GUILayout.Label("COMBATE — PRUEBA JUGABLE");
        GUILayout.Space(6f);

        if (director == null)
        {
            GUILayout.Label(statusMessage);
            GUILayout.EndArea();
            return;
        }

        foreach (var entry in director.Units)
        {
            Character character = entry.Value?.Participant as Character;
            if (character == null)
                continue;

            string teamName = entry.Value.Team == Team.Protagonist ? "Aliado" : "Enemigo";
            GUILayout.Label($"{teamName}: {entry.Key} — {character.CurrentHealth}/{character.MaxHealth} PV");
        }

        GUILayout.Space(10f);
        if (director.IsEncounterFinished)
        {
            GUILayout.Label($"Combate terminado: {director.EncounterResult}");
        }
        else if (!string.IsNullOrEmpty(director.AwaitingPlayerNickname))
        {
            GUILayout.Label($"Tu turno: {director.AwaitingPlayerNickname}. Usa el botón Atacar.");
        }
        else
        {
            GUILayout.Label(statusMessage);
        }

        GUILayout.Space(6f);
        GUILayout.Label(statusMessage);
        GUILayout.EndArea();
    }
}
