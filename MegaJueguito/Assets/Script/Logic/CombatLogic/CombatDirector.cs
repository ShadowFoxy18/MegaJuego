using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CombatDirector : MonoBehaviour
{
    private TurnQueue turnQueue = new TurnQueue();
    private Dictionary<string, CombatUnit> _units = new Dictionary<string, CombatUnit>();

    private List<Dictionary<string, CombatUnit>> _enemyWaves = new List<Dictionary<string, CombatUnit>>();
    private int _currentWaveIndex = 0;
    private bool _encounterReceived;
    private bool _encounterFinished;
    private bool debugMode;

    public string EncounterId { get; private set; }
    public int AllyCount { get; private set; }
    public int EnemyCount { get; private set; }
    public bool DebugMode => debugMode;

    public void SetDebugMode(bool enabled)
    {
        debugMode = enabled;
    }

    /// <summary>
    /// Valida ambos equipos antes de registrarlos en la cola y conserva las oleadas.
    /// No llama a ProcessTurn: la recepción de datos todavía no inicia el combate.
    /// </summary>
    public bool ReceiveEncounter(string encounterId, Dictionary<string, CombatUnit> allyUnits,
        List<Dictionary<string, CombatUnit>> enemyWaves)
    {
        if (_encounterReceived)
        {
            Debug.LogError("CombatDirector ya recibió un encuentro y no acepta una segunda inicialización.", this);
            return false;
        }

        if (string.IsNullOrWhiteSpace(encounterId) || allyUnits == null || allyUnits.Count == 0 ||
            enemyWaves == null || enemyWaves.Count == 0)
        {
            Debug.LogError("CombatDirector rechazó datos incompletos del encuentro.", this);
            return false;
        }

        if (!ValidateTeam(allyUnits, "aliados") || !ValidateWaves(enemyWaves))
            return false;

        EncounterId = encounterId;
        AllyCount = allyUnits.Count;
        EnemyCount = 0;
        foreach (Dictionary<string, CombatUnit> wave in enemyWaves)
            EnemyCount += wave.Count;

        _enemyWaves = enemyWaves;
        _currentWaveIndex = 0;
        RegisterTeam(Team.Protagonist, allyUnits);
        RegisterTeam(Team.Antagonist, _enemyWaves[0]);
        _encounterReceived = true;

        LogDebug($"CombatDirector recibió '{EncounterId}': {AllyCount} aliados, " +
                 $"{EnemyCount} enemigos totales; oleada 1/{_enemyWaves.Count} registrada.");
        return true;
    }

    private bool ValidateTeam(Dictionary<string, CombatUnit> units, string teamName)
    {
        foreach (var entry in units)
        {
            if (string.IsNullOrWhiteSpace(entry.Key) || entry.Value == null || entry.Value.Participant == null ||
                float.IsNaN(entry.Value.Participant.Speed) || float.IsInfinity(entry.Value.Participant.Speed) ||
                entry.Value.Participant.Speed <= 0f)
            {
                Debug.LogError($"CombatDirector rechazó {teamName}: hay un nombre, participante o velocidad inválida.", this);
                return false;
            }
        }

        return true;
    }

    private bool ValidateWaves(List<Dictionary<string, CombatUnit>> waves)
    {
        for (int i = 0; i < waves.Count; i++)
        {
            if (waves[i] == null || waves[i].Count == 0 || !ValidateTeam(waves[i], $"oleada {i + 1}"))
            {
                Debug.LogError($"CombatDirector rechazó el encuentro: la oleada {i + 1} está vacía o inválida.", this);
                return false;
            }
        }

        return true;
    }

    public void SetProtagonist(Dictionary<string, CombatUnit> allyUnits)
    {
        RegisterTeam(Team.Protagonist, allyUnits);
    }

    public void InitializeCombat(List<Dictionary<string, CombatUnit>> currentEnemyWaves)
    {
        _enemyWaves = currentEnemyWaves;
        _currentWaveIndex = 0;

        if (_enemyWaves.Count > 0)
        {
            RegisterTeam(Team.Antagonist, _enemyWaves[0]);
        }
    }

    private bool TryAdvanceWave(int waveIndex)
    {
        bool endWave = waveIndex >= _enemyWaves.Count;
        if (!endWave)
        {
            LogDebug($"Se registra la oleada {waveIndex + 1}/{_enemyWaves.Count}.");
            RegisterTeam(Team.Antagonist, _enemyWaves[waveIndex]);
        }

        return endWave;
    }

    private void RegisterTeam(Team team, Dictionary<string, CombatUnit> units)
    {
        foreach (var kvp in units)
        {
            string nickname = turnQueue.AddParticipant(team, kvp.Value.Participant.Speed, kvp.Key);

            kvp.Value.Team = team;
            _units.Add(nickname, kvp.Value);

            if (kvp.Value.Agent == null)
            {
                Debug.LogWarning($"{kvp.Key} no tiene un ITurnAgent asignado — no podrá decidir acciones.");
            }

            LogDebug($"Unidad registrada: {nickname} | equipo: {team} | velocidad: " +
                     $"{kvp.Value.Participant.Speed:0.##} | agente: {(kvp.Value.Agent == null ? "ninguno" : kvp.Value.Agent.GetType().Name)}.");
        }
    }

    public CombatUnit GetCombatUnit(string nickname)
    {
        return _units.ContainsKey(nickname) ? _units[nickname] : null;
    }

    private BattleContext BuildBattleContext(string selfNickname)
    {
        Team selfTeam = _units[selfNickname].Team;

        List<CombatUnit> allies = _units
            .Where(kvp => kvp.Value.Team == selfTeam)
            .Select(kvp => kvp.Value)
            .ToList();

        List<string> enemyNicknames = _units
            .Where(kvp => kvp.Value.Team != selfTeam)
            .Select(kvp => kvp.Key)
            .ToList();

        return new BattleContext
        {
            selfNickname = selfNickname,
            allies = allies,
            enemyNicknames = enemyNicknames,
            director = this
        };
    }

    public void ProcessTurn()
    {
        string nickname = turnQueue.ProcessNextTurn(debugMode);
        if (nickname == null)
        {
            LogDebug("La cola no devolvió un actor para este paso.");
            return;
        }

        CombatUnit unit = GetCombatUnit(nickname);
        if (unit == null)
        {
            LogDebug($"El actor '{nickname}' no tiene CombatUnit asociado.");
            return;
        }

        LogDebug($"Empieza el turno de '{nickname}' ({unit.Team}).");
        if (unit.Agent == null)
        {
            LogDebug($"'{nickname}' no tiene agente; no se ha generado una decisión.");
            return;
        }

        BattleContext context = BuildBattleContext(nickname);
        TurnAction decision = unit.Agent.DecideAction(context);

        LogDebug($"Decisión propuesta por '{nickname}': {decision.type} -> {decision.targetNickname}. " +
                 "La acción todavía no se ejecuta en esta fase.");
    }

    public void RemoveUnit(string nickname)
    {
        CombatUnit removedUnit = GetCombatUnit(nickname);
        Team wipedTeam = turnQueue.RemoveParticipant(nickname);
        _units.Remove(nickname);
        LogDebug($"Unidad retirada: '{nickname}' ({(removedUnit != null ? removedUnit.Team.ToString() : "desconocido")}).");

        if (wipedTeam == Team.Antagonist)
        {
            _currentWaveIndex++;
            if (TryAdvanceWave(_currentWaveIndex))
            {
                LogDebug("Victoria: no quedan más oleadas.");
                ReturnToSavedPositionIfAvailable();
            }
        }
        else if (wipedTeam == Team.Protagonist)
        {
            LogDebug("Derrota.");
            ReturnToSavedPositionIfAvailable();
        }
    }

    private void LogDebug(string message)
    {
        if (debugMode)
            Debug.Log($"[Combate] {message}", this);
    }

    private void ReturnToSavedPositionIfAvailable()
    {
        if (_encounterFinished)
            return;

        _encounterFinished = true;
        GlobalSceneManager sceneManager = GlobalSceneManager.Instance;
        if (sceneManager != null && sceneManager.HasSavedReturnPosition)
            sceneManager.RequestReturnToSavedPosition();
    }
}
