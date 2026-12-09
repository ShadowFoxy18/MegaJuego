using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public void StarButton(string sceneName)
    {
        GlobalSceneManager manager = GlobalSceneManager.Instance;
        if (manager == null)
        {
            Debug.LogError("No existe una instancia de GlobalSceneManager.", this);
            return;
        }

        manager.RequestSceneLoad(sceneName);
    }
}
