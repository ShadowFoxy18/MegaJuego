using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Separate configurable destinations for victory and defeat in CombatZone.</summary>
public sealed class CombatZoneSceneActions : MonoBehaviour
{
    public enum DestinationMode
    {
        SavedPosition,
        SpecificScene
    }

    [Header("Al ganar")]
    [SerializeField] private DestinationMode victoryDestination = DestinationMode.SavedPosition;
    [SerializeField] private string victorySceneName = "Dungeon";

    [Header("Al perder")]
    [SerializeField] private DestinationMode defeatDestination = DestinationMode.SpecificScene;
    [SerializeField] private string defeatSceneName = "Plaza";

    public void ReturnAfterVictory()
    {
        GoToDestination(victoryDestination, victorySceneName);
    }

    public void ReturnAfterDefeat()
    {
        GoToDestination(defeatDestination, defeatSceneName);
    }

    private void GoToDestination(DestinationMode mode, string sceneName)
    {
        GlobalSceneManager sceneManager = GlobalSceneManager.Instance;
        if (sceneManager == null)
        {
            Debug.LogError("No existe una instancia de GlobalSceneManager.", this);
            return;
        }

        if (mode == DestinationMode.SavedPosition)
        {
            sceneManager.RequestReturnToSavedPosition();
            return;
        }

        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("Indica una escena de destino en Logic/SceneManager.", this);
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("La escena '" + sceneName + "' no está habilitada en Build Settings.", this);
            return;
        }

        if (SceneManager.GetActiveScene().name == sceneName)
            return;

        sceneManager.RequestSceneLoad(sceneName);
    }
}
