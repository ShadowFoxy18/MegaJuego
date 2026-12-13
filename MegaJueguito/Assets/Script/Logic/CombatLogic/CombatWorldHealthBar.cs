using System.Linq;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Barra world-space sobre un modelo de combate, actualizada desde sus PV.</summary>
[DisallowMultipleComponent]
public sealed class CombatWorldHealthBar : MonoBehaviour
{
    private Character target;
    private Canvas worldCanvas;
    private Image fillImage;

    public void Bind(Character character, GameObject barPrefab, Vector3 localOffset, Vector2 size, float worldScale)
    {
        target = character;
        if (target == null || barPrefab == null)
            return;

        if (worldCanvas != null)
            Destroy(worldCanvas.gameObject);

        GameObject canvasObject = new GameObject("HealthBarCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform, false);

        RectTransform canvasRect = canvasObject.GetComponent<RectTransform>();
        canvasRect.localPosition = localOffset;
        canvasRect.localRotation = Quaternion.identity;
        canvasRect.localScale = Vector3.one * Mathf.Max(0.001f, worldScale);
        canvasRect.sizeDelta = size;

        worldCanvas = canvasObject.GetComponent<Canvas>();
        worldCanvas.renderMode = RenderMode.WorldSpace;
        worldCanvas.worldCamera = Camera.main;
        worldCanvas.overrideSorting = true;
        worldCanvas.sortingOrder = 20;

        GameObject barObject = Instantiate(barPrefab, canvasRect, false);
        barObject.name = "LiveBarr";
        RectTransform barRect = barObject.GetComponent<RectTransform>();
        if (barRect != null)
        {
            barRect.anchorMin = Vector2.zero;
            barRect.anchorMax = Vector2.one;
            barRect.offsetMin = Vector2.zero;
            barRect.offsetMax = Vector2.zero;
            barRect.localScale = Vector3.one;
        }

        fillImage = barObject.GetComponentsInChildren<Image>(true)
            .OrderByDescending(image => image.color.r > 0.6f && image.color.g < 0.3f && image.color.b < 0.3f)
            .FirstOrDefault();

        if (fillImage == null)
        {
            Debug.LogWarning($"El prefab '{barPrefab.name}' no contiene una Image para el relleno de vida.", barPrefab);
            return;
        }

        fillImage.type = Image.Type.Filled;
        fillImage.fillMethod = Image.FillMethod.Horizontal;
        fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
        fillImage.raycastTarget = false;
        RefreshFill();
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        RefreshFill();

        Camera cameraToFace = worldCanvas != null && worldCanvas.worldCamera != null
            ? worldCanvas.worldCamera
            : Camera.main;
        if (worldCanvas != null && cameraToFace != null)
        {
            // A world-space Canvas shows its front face toward the camera. Looking
            // from the bar toward the camera keeps the UI from being back-face culled.
            Vector3 direction = cameraToFace.transform.position - worldCanvas.transform.position;
            if (direction.sqrMagnitude > 0.0001f)
                worldCanvas.transform.rotation = Quaternion.LookRotation(direction, cameraToFace.transform.up);
        }
    }

    private void RefreshFill()
    {
        if (fillImage == null || target == null)
            return;

        fillImage.fillAmount = target.MaxHealth > 0
            ? Mathf.Clamp01((float)target.CurrentHealth / target.MaxHealth)
            : 0f;
    }
}
