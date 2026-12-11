using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Persistent service for scene changes and the shared screen fade used by scene
/// transitions, room teleports, and floor transitions.
/// </summary>
public sealed class GlobalSceneManager : MonoBehaviour
{
    public static GlobalSceneManager Instance { get; private set; }

    [Header("Transición global")]
    [SerializeField, Min(0f)] private float fadeDuration = 0.4f;

    private Canvas fadeCanvas;
    private CanvasGroup fadeGroup;
    private Coroutine activeFade;
    private bool sceneLoadInProgress;
    private bool returnPositionSaved;
    private bool restoreReturnPositionOnLoad;
    private string returnSceneName;
    private Vector3 returnPosition;
    private Quaternion returnRotation;

    public bool IsReady { get { return enabled && fadeCanvas != null && fadeGroup != null; } }
    public bool IsLoadingScene { get { return sceneLoadInProgress; } }
    public bool HasSavedReturnPosition { get { return returnPositionSaved; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
            return;

        new GameObject("Global Scene Manager", typeof(GlobalSceneManager));
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        EnsureFadeCanvas();
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    /// <summary>Requests a single-mode scene load, protected by the shared transition lock.</summary>
    public bool RequestSceneLoad(string sceneName)
    {
        return RequestSceneLoad(sceneName, false, null);
    }

    /// <summary>Loads a scene and optionally saves the actor's current point for a later return.</summary>
    public bool RequestSceneLoad(string sceneName, bool savePosition, Transform actorToSave = null)
    {
        if (sceneLoadInProgress || string.IsNullOrWhiteSpace(sceneName))
            return false;

        if (!IsSceneInBuildSettings(sceneName))
        {
            Debug.LogError("La escena '" + sceneName + "' no está habilitada en Build Settings.", this);
            return false;
        }

        if (SceneManager.GetActiveScene().name == sceneName)
            return false;

        if (!RoomTeleport.TryBeginExternalTransition())
            return false;

        if (savePosition && !SaveReturnPosition(actorToSave))
        {
            RoomTeleport.EndExternalTransition();
            return false;
        }

        sceneLoadInProgress = true;
        StartCoroutine(LoadSceneRoutine(sceneName));
        return true;
    }

    /// <summary>Saves the current scene and position for a later return from any system.</summary>
    public bool SaveReturnPosition(Transform actor = null)
    {
        if (actor == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
                actor = player.transform;
        }

        if (actor == null)
        {
            Debug.LogWarning("No se pudo guardar el retorno: no se encontró el actor ni un objeto con tag Player.", this);
            return false;
        }

        returnSceneName = SceneManager.GetActiveScene().name;
        returnPosition = actor.position;
        returnRotation = actor.rotation;
        returnPositionSaved = true;
        return true;
    }

    /// <summary>Returns to the scene and position saved by SaveReturnPosition.</summary>
    public bool RequestReturnToSavedPosition()
    {
        if (!returnPositionSaved)
        {
            Debug.LogWarning("No hay una posición guardada para volver.", this);
            return false;
        }

        if (sceneLoadInProgress)
            return false;

        if (SceneManager.GetActiveScene().name == returnSceneName)
        {
            if (!RoomTeleport.TryBeginExternalTransition())
                return false;

            sceneLoadInProgress = true;
            StartCoroutine(RestorePositionInCurrentSceneRoutine());
            return true;
        }

        restoreReturnPositionOnLoad = true;
        if (RequestSceneLoad(returnSceneName))
            return true;

        restoreReturnPositionOnLoad = false;
        return false;
    }

    /// <summary>Oscurece y espera a que termine el fundido.</summary>
    public IEnumerator OscurecerYEsperar()
    {
        yield return FadeAndWait(1f);
    }

    /// <summary>Aclara y espera a que termine el fundido.</summary>
    public IEnumerator AclararYEsperar()
    {
        yield return FadeAndWait(0f);
    }

    public void Oscurecer() { StartFade(1f); }
    public void Aclarar() { StartFade(0f); }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        yield return FadeAndWait(1f);

        AsyncOperation loadOperation = null;
        try
        {
            loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception, this);
        }

        if (loadOperation == null)
        {
            restoreReturnPositionOnLoad = false;
            yield return FadeAndWait(0f);
            FinishSceneLoad();
            yield break;
        }

        while (!loadOperation.isDone)
            yield return null;

        // Let scene Start methods finish before revealing the new scene.
        yield return null;
        if (restoreReturnPositionOnLoad && SceneManager.GetActiveScene().name == returnSceneName)
            yield return RestoreSavedPositionRoutine();
        yield return FadeAndWait(0f);
        FinishSceneLoad();
    }

    private IEnumerator RestorePositionInCurrentSceneRoutine()
    {
        yield return FadeAndWait(1f);
        yield return RestoreSavedPositionRoutine();
        yield return FadeAndWait(0f);
        FinishSceneLoad();
    }

    private IEnumerator RestoreSavedPositionRoutine()
    {
        GameObject player = null;
        const int maxWaitFrames = 120;
        for (int frame = 0; frame < maxWaitFrames && player == null; frame++)
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
                yield return null;
        }

        if (player == null)
        {
            Debug.LogWarning("No se pudo restaurar la posición: no apareció ningún objeto con tag Player.", this);
            restoreReturnPositionOnLoad = false;
            yield break;
        }

        Transform playerTransform = player.transform;
        playerTransform.SetPositionAndRotation(returnPosition, returnRotation);

        Rigidbody2D[] bodies2D = player.GetComponentsInChildren<Rigidbody2D>(true);
        for (int i = 0; i < bodies2D.Length; i++)
        {
            bodies2D[i].linearVelocity = Vector2.zero;
            bodies2D[i].angularVelocity = 0f;
        }

        Rigidbody[] bodies3D = player.GetComponentsInChildren<Rigidbody>(true);
        for (int i = 0; i < bodies3D.Length; i++)
        {
            bodies3D[i].linearVelocity = Vector3.zero;
            bodies3D[i].angularVelocity = Vector3.zero;
        }

        Physics2D.SyncTransforms();
        Physics.SyncTransforms();
        returnPositionSaved = false;
        restoreReturnPositionOnLoad = false;
    }

    private void FinishSceneLoad()
    {
        sceneLoadInProgress = false;
        RoomTeleport.EndExternalTransition();
    }

    private static bool IsSceneInBuildSettings(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            if (string.Equals(Path.GetFileNameWithoutExtension(path), sceneName,
                    StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private void EnsureFadeCanvas()
    {
        if (fadeCanvas == null)
        {
            GameObject canvasObject = new GameObject("Global Transition Fade",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler),
                typeof(GraphicRaycaster), typeof(CanvasGroup));
            canvasObject.transform.SetParent(transform, false);

            fadeCanvas = canvasObject.GetComponent<Canvas>();
            fadeCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            fadeCanvas.overrideSorting = true;
            fadeCanvas.sortingOrder = short.MaxValue;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        fadeGroup = fadeCanvas.GetComponent<CanvasGroup>();
        if (fadeGroup == null)
            fadeGroup = fadeCanvas.gameObject.AddComponent<CanvasGroup>();

        fadeGroup.alpha = 0f;
        fadeGroup.blocksRaycasts = false;
        fadeGroup.interactable = false;
        EnsureBlackPanel();
    }

    private void EnsureBlackPanel()
    {
        if (fadeCanvas.GetComponentInChildren<Image>(true) != null)
            return;

        GameObject panel = new GameObject("Black Fade Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(fadeCanvas.transform, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = panel.GetComponent<Image>();
        image.color = Color.black;
        image.raycastTarget = false;
    }

    private void StartFade(float targetAlpha)
    {
        if (!IsReady)
            return;

        if (activeFade != null)
            StopCoroutine(activeFade);

        activeFade = StartCoroutine(FadeTo(targetAlpha));
    }

    private IEnumerator FadeAndWait(float targetAlpha)
    {
        if (!IsReady)
            yield break;

        if (activeFade != null)
            StopCoroutine(activeFade);

        activeFade = StartCoroutine(FadeTo(targetAlpha));
        yield return activeFade;
        activeFade = null;
    }

    private IEnumerator FadeTo(float targetAlpha)
    {
        fadeCanvas.gameObject.SetActive(true);
        fadeCanvas.enabled = true;
        fadeGroup.blocksRaycasts = true;

        float startAlpha = fadeGroup.alpha;
        if (fadeDuration <= 0f)
        {
            fadeGroup.alpha = targetAlpha;
        }
        else
        {
            float elapsed = 0f;
            while (elapsed < fadeDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                fadeGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / fadeDuration);
                yield return null;
            }

            fadeGroup.alpha = targetAlpha;
        }

        fadeGroup.blocksRaycasts = targetAlpha > 0f;
    }
}
