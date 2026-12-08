using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Coordina el catálogo, la resolución, la construcción y las transiciones de piso.</summary>
public class WfcDungeonGenerator : MonoBehaviour
{
    private const string GeneratedRootName = "Generated WFC Dungeon";

    [Header("Catálogo y personaje")]
    [SerializeField] private WfcRoomCatalog roomCatalog;
    [SerializeField] private Transform playerTransform;

    [Header("Cuadrícula")]
    [Min(1)] [SerializeField] private int width = 5;
    [Min(1)] [SerializeField] private int height = 5;
    [Min(0)] [SerializeField] private int minDistanceFromStartToEnd = 3;
    [Min(0)] [SerializeField] private int maxDistanceFromStartToEnd = 12;

    [Header("Separación física")]
    [Min(0f)] [SerializeField] private Vector2 gapBetweenRooms = new Vector2(32f, 32f);

    [Header("WFC")]
    [Min(1)] [SerializeField] private int maxAttempts = 100;
    [SerializeField] private int seed = 12345;
    private int generationIndex;
    private bool floorTransitionInProgress;
    private readonly WfcDungeonDirector director = new WfcDungeonDirector();
    private readonly WfcDungeonBuilder builder = new WfcDungeonBuilder();

    private void Start()
    {
        // Generate the first dungeon automatically when Play Mode starts.
        RestartDungeon();
    }

    [ContextMenu("WFC / Generate logical layout")]
    private void GenerateLogicalLayout()
    {
        if (!TrySolve(seed, out WfcSolution solution, out _)) return;
        Debug.Log(FormatLayout(solution), this);
    }

    [ContextMenu("WFC / Generate prefab rooms (Play Mode)")]
    private void GeneratePrefabRooms() { RestartDungeon(); }

    public void RestartDungeon()
    {
        RestartDungeonInternal(null);
    }

    /// <summary>Generates the next floor and moves this actor to its start room.</summary>
    public bool RestartDungeonForPlayer(GameObject actor)
    {
        if (actor == null)
        {
            Debug.LogWarning("WFC: no se puede generar el piso siguiente sin un personaje.", this);
            return false;
        }

        return RestartDungeonInternal(actor.transform);
    }

    /// <summary>Starts the next-floor transition on this persistent generator.</summary>
    public bool BeginFloorTransition(GameObject actor, float blackHoldDuration, DungeonFloorExit source)
    {
        if (actor == null)
        {
            Debug.LogWarning("WFC: no se puede subir de piso sin un personaje.", this);
            return false;
        }
        if (floorTransitionInProgress) return false;
        if (GlobalTpObjs.Instance == null || !GlobalTpObjs.Instance.IsReady)
        {
            Debug.LogError("La subida de piso necesita un GlobalTpObjs activo con Canvas asignado.", this);
            return false;
        }
        if (!RoomTeleport.TryBeginExternalTransition()) return false;

        floorTransitionInProgress = true;
        StartCoroutine(AdvanceFloorRoutine(actor, blackHoldDuration, source));
        return true;
    }

    private IEnumerator AdvanceFloorRoutine(GameObject actor, float blackHoldDuration, DungeonFloorExit source)
    {
        MovementBehavior[] movementScripts = actor.GetComponentsInChildren<MovementBehavior>(true);
        bool[] wasEnabled = new bool[movementScripts.Length];
        for (int i = 0; i < movementScripts.Length; i++)
        {
            wasEnabled[i] = movementScripts[i].enabled;
            movementScripts[i].enabled = false;
        }

        GlobalTpObjs fade = GlobalTpObjs.Instance;
        yield return fade.OscurecerYEsperar();

        bool generated = RestartDungeonForPlayer(actor);
        if (generated)
        {
            DungeonUI dungeonUI = FindFirstObjectByType<DungeonUI>();
            if (dungeonUI != null)
                dungeonUI.subidaPiso();
            else
                Debug.LogWarning("WFC: no se encontró DungeonUI; el piso se generó, pero el texto no se actualizó.", this);

            if (blackHoldDuration > 0f)
                yield return new WaitForSecondsRealtime(blackHoldDuration);
        }

        yield return fade.AclararYEsperar();

        for (int i = 0; i < movementScripts.Length; i++)
            if (movementScripts[i] != null) movementScripts[i].enabled = wasEnabled[i];

        floorTransitionInProgress = false;
        RoomTeleport.EndExternalTransition();
        if (source != null) source.OnFloorTransitionFinished();
    }

    private bool RestartDungeonInternal(Transform playerForThisGeneration)
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("WFC: inicia Play Mode para generar la dungeon.", this);
            return false;
        }

        int currentSeed = seed + generationIndex++;
        if (!TrySolve(currentSeed, out WfcSolution solution, out List<WfcRoomOption> options)) return false;

        WfcDungeonBuildResult build;
        if (!builder.TryBuild(solution, options, transform, gapBetweenRooms, out build, out string buildError))
        {
            Debug.LogError("WFC: " + buildError, this);
            return false;
        }

        if (!RoomConnectionSupervisor.TryConnectGeneratedGrid(build.Rooms,
                out List<string> connectionErrors, out int linkedPairs, this))
        {
            foreach (string error in connectionErrors) Debug.LogError("WFC: " + error, this);
            WfcDungeonBuilder.Discard(build);
            return false;
        }

        Transform previousRoot = transform.Find(GeneratedRootName);
        if (previousRoot != null)
            Destroy(previousRoot.gameObject);
        build.Root.name = GeneratedRootName;

        MovePlayerToStart(solution.StartPosition, build.RoomCenters, playerForThisGeneration);
        int generatedRoomCount = CountGeneratedRooms(solution.Cells);
        Debug.Log("WFC generó " + generatedRoomCount + " salas ocupadas en una cuadrícula de " +
                  solution.Cells.GetLength(0) + "x" + solution.Cells.GetLength(1) +
                  "; sala final '" +
                  solution.Cells[solution.EndPosition.x, solution.EndPosition.y].PieceName +
                  "' en " + solution.EndPosition + ", a " + solution.EndDistance +
                  " puertas del inicio. Conexiones: " + linkedPairs +
                  ". Semilla: " + currentSeed + ".", this);
        return true;
    }

    private static int CountGeneratedRooms(WfcRoomOption[,] cells)
    {
        int count = 0;
        if (cells == null) return count;

        foreach (WfcRoomOption option in cells)
            if (option != null && !option.IsEmpty)
                count++;

        return count;
    }

    private bool TrySolve(int generationSeed, out WfcSolution solution, out List<WfcRoomOption> options)
    {
        solution = null;
        options = new List<WfcRoomOption>();
        if (roomCatalog == null)
        {
            Debug.LogError("WFC: asigna el catálogo de variantes.", this);
            return false;
        }
        if (!roomCatalog.TryBuildOptions(out options, out List<string> errors))
        {
            foreach (string error in errors) Debug.LogError("WFC: " + error, this);
            return false;
        }
        WfcDungeonSettings settings = new WfcDungeonSettings(width, height,
            new Vector2Int(width / 2, height / 2),
            minDistanceFromStartToEnd, maxDistanceFromStartToEnd, maxAttempts);
        if (director.TryCreateLayout(settings, options, generationSeed, out solution, out string solverError))
            return true;
        Debug.LogError("WFC: " + solverError, this);
        return false;
    }

    private void MovePlayerToStart(Vector2Int start, Vector3[,] roomCenters, Transform playerForThisGeneration)
    {
        Transform player = playerForThisGeneration != null ? playerForThisGeneration : playerTransform;
        if (player == null)
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
            if (foundPlayer != null) playerForThisGeneration = foundPlayer.transform;
        }
        if (player == null) player = playerForThisGeneration;
        if (player == null)
        {
            Debug.LogWarning("WFC: no se encontró el personaje con tag Player.", this);
            return;
        }
        Vector3 target = roomCenters[start.x, start.y];
        target.z = player.position.z;
        Rigidbody2D body = player.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.position = target;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
        }

        // The serialized player reference points to the character root. Moving it
        // as well keeps child visuals/colliders aligned when the Rigidbody is nested.
        player.position = target;
        foreach (Rigidbody2D childBody in player.GetComponentsInChildren<Rigidbody2D>(true))
        {
            childBody.linearVelocity = Vector2.zero;
            childBody.angularVelocity = 0f;
        }
        Physics2D.SyncTransforms();
    }

    private string FormatLayout(WfcSolution solution)
    {
        System.Text.StringBuilder output = new System.Text.StringBuilder();
        for (int y = height - 1; y >= 0; y--)
        {
            for (int x = 0; x < width; x++)
            {
                WfcRoomOption option = solution.Cells[x, y];
                output.Append("[").Append(option.IsEmpty ? "VACIO" : option.PieceName).Append("] ");
            }
            output.AppendLine();
        }
        return output.Append("Inicio: ").Append(solution.StartPosition)
            .Append(" | Final: ").Append(solution.EndPosition)
            .Append(" | Distancia: ").Append(solution.EndDistance).Append(" puertas").ToString();
    }
}
