using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Resuelve WFC, coloca las variantes y enlaza sus portales.</summary>
public class WfcDungeonGenerator : MonoBehaviour
{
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

    private void Start()
    {
        // Generate the first dungeon automatically when Play Mode starts.
        RestartDungeon();
    }

    [ContextMenu("WFC / Generate logical layout")]
    private void GenerateLogicalLayout()
    {
        if (!TrySolve(seed, out WfcSolution solution)) return;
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
        if (!TrySolve(currentSeed, out WfcSolution solution)) return false;

        List<Bounds> prefabBounds = new List<Bounds>();
        Vector2 maxRoomSize = Vector2.zero;
        foreach (WfcRoomOption option in roomCatalog.BuildOptions())
        {
            Bounds bounds = GetPrefabLocalBounds(option.Prefab);
            prefabBounds.Add(bounds);
            maxRoomSize.x = Mathf.Max(maxRoomSize.x, bounds.size.x);
            maxRoomSize.y = Mathf.Max(maxRoomSize.y, bounds.size.y);
        }

        Transform generatedRoot = transform.Find("Generated WFC Dungeon");
        if (generatedRoot == null)
        {
            GameObject root = new GameObject("Generated WFC Dungeon");
            generatedRoot = root.transform;
            generatedRoot.SetParent(transform, false);
        }
        for (int i = generatedRoot.childCount - 1; i >= 0; i--)
            Destroy(generatedRoot.GetChild(i).gameObject);

        float cellWidth = maxRoomSize.x + gapBetweenRooms.x;
        float cellHeight = maxRoomSize.y + gapBetweenRooms.y;
        RoomInfo[,] rooms = new RoomInfo[width, height];
        Vector3[,] roomCenters = new Vector3[width, height];
        HashSet<string> usedNames = new HashSet<string>();
        int optionIndex = 0;
        Dictionary<GameObject, Bounds> boundsByPrefab = new Dictionary<GameObject, Bounds>();
        foreach (WfcRoomOption option in roomCatalog.BuildOptions())
            boundsByPrefab[option.Prefab] = prefabBounds[optionIndex++];

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
        {
            WfcRoomOption option = solution.Cells[x, y];
            if (option.IsEmpty) continue;

            Bounds bounds = boundsByPrefab[option.Prefab];
            Vector3 cellCenter = transform.position + new Vector3(
                x * cellWidth + cellWidth * 0.5f,
                y * cellHeight + cellHeight * 0.5f, 0f);
            Vector3 position = cellCenter - bounds.center;
            position.z = transform.position.z;

            GameObject room = Instantiate(option.Prefab, position, Quaternion.identity, generatedRoot);
            string uniqueName = MakeUniqueName(option.PieceName, 0, usedNames);
            room.name = uniqueName;

            RoomInfo info = room.GetComponentInChildren<RoomInfo>(true);
            if (info == null)
                Debug.LogError("WFC: " + uniqueName + " no contiene RoomInfo.", room);
            else
            {
                info.RefreshReferences();
                info.SetRoomName(uniqueName);
                rooms[x, y] = info;
                roomCenters[x, y] = cellCenter;
            }
        }

        RoomConnectionSupervisor.ConnectGeneratedGrid(rooms, this);
        MovePlayerToStart(solution.StartPosition, roomCenters, playerForThisGeneration);
        Debug.Log("WFC generó " + solution.Cells.Length + " celdas; sala final '" +
                  solution.Cells[solution.EndPosition.x, solution.EndPosition.y].PieceName +
                  "' en " + solution.EndPosition + ", a " + solution.EndDistance +
                  " puertas del inicio. Semilla: " + currentSeed + ".", this);
        return true;
    }

    private bool TrySolve(int generationSeed, out WfcSolution solution)
    {
        solution = null;
        if (roomCatalog == null)
        {
            Debug.LogError("WFC: asigna el catálogo de variantes.", this);
            return false;
        }
        List<string> errors = roomCatalog.ValidateCatalog();
        if (errors.Count > 0)
        {
            foreach (string error in errors) Debug.LogError("WFC: " + error, this);
            return false;
        }
        WfcSolver solver = new WfcSolver(width, height, roomCatalog.BuildOptions(),
            new Vector2Int(width / 2, height / 2), generationSeed,
            minDistanceFromStartToEnd, maxDistanceFromStartToEnd);
        if (solver.TrySolve(maxAttempts, out solution, out string solverError)) return true;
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

    private static Bounds GetPrefabLocalBounds(GameObject prefab)
    {
        Renderer[] renderers = prefab.GetComponentsInChildren<Renderer>(true);
        Bounds result = new Bounds();
        bool initialized = false;
        foreach (Renderer renderer in renderers)
        {
            Bounds world = renderer.bounds;
            Vector3 min = world.min, max = world.max;
            for (int i = 0; i < 8; i++)
            {
                Vector3 corner = new Vector3((i & 1) == 0 ? min.x : max.x,
                    (i & 2) == 0 ? min.y : max.y, (i & 4) == 0 ? min.z : max.z);
                Vector3 local = prefab.transform.InverseTransformPoint(corner);
                if (!initialized) { result = new Bounds(local, Vector3.zero); initialized = true; }
                else result.Encapsulate(local);
            }
        }
        if (!initialized)
        {
            Debug.LogError("WFC: no se pudieron medir los Renderer de " + prefab.name + ".");
            return new Bounds(Vector3.zero, Vector3.one);
        }
        return result;
    }

    private static string MakeUniqueName(string baseName, int index, HashSet<string> used)
    {
        string candidate = index == 0 ? baseName : baseName + "_" + index;
        return used.Add(candidate) ? candidate : MakeUniqueName(baseName, index + 1, used);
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
