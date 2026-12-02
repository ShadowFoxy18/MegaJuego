using UnityEngine;

public class GenerateIcon : MonoBehaviour
{
    [SerializeField]
    private GameObject iconGameObject;

    [SerializeField]
    bool showIconOnStart = false;

    private void Awake()
    {
        if (iconGameObject == null)
        {
            // Some room prefabs intentionally remove the optional interaction icon.
            enabled = false;
            return;
        }

        if (!showIconOnStart)
        {
            HideIcon();
        }
    }

    public void ShowIcon()
    {
        if (iconGameObject != null)
            iconGameObject.SetActive(true);
    }

    public void HideIcon()
    {
        if (iconGameObject != null)
            iconGameObject.SetActive(false);
    }
}
