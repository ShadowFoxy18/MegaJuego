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

    public bool IsReady { get { return enabled && fadeCanvas != null && fadeGroup != null; } }
    public bool IsLoadingScene { get { return sceneLoadInProgress; } }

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

        sceneLoadInProgress = true;
        StartCoroutine(LoadSceneRoutine(sceneName));
        return true;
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
            yield return FadeAndWait(0f);
            FinishSceneLoad();
            yield break;
        }

        while (!loadOperation.isDone)
            yield return null;

        // Let scene Start methods finish before revealing the new scene.
        yield return null;
        yield return FadeAndWait(0f);
        FinishSceneLoad();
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
