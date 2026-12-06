using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public static class PlazaDepthOutlineSetup
{
    private const string PcRendererPath = "Assets/Settings/PC_Renderer.asset";
    private const string PlazaRendererPath = "Assets/Settings/Plaza_Renderer.asset";
    private const string PcPipelinePath = "Assets/Settings/PC_RPAsset.asset";
    private const string MaterialPath = "Assets/Render/PixelDepthOutline.mat";
    private const string ShaderName = "Hidden/MegaJuego/PixelDepthOutline";

    [MenuItem("Tools/MegaJuego/Configurar contorno de profundidad para la prueba de Plaza")]
    private static void Configure()
    {
        var pcRenderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(PcRendererPath);
        var pcPipeline = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(PcPipelinePath);
        var shader = Shader.Find(ShaderName);
        if (pcRenderer == null || pcPipeline == null || shader == null)
        {
            Debug.LogError("No se encontró PC_Renderer, PC_RPAsset o el shader PixelDepthOutline.");
            return;
        }

        var material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if (material == null)
        {
            material = new Material(shader) { name = "PixelDepthOutline" };
            AssetDatabase.CreateAsset(material, MaterialPath);
        }
        material.shader = shader;
        material.SetFloat("_DepthThreshold", 0.035f);
        material.SetFloat("_OutlineStrength", 0.7f);
        material.SetFloat("_OutlineThickness", 1f);
        EditorUtility.SetDirty(material);

        ConfigureFeature(pcRenderer, material);
        RemoveOutlineFeature(AssetDatabase.LoadAssetAtPath<UniversalRendererData>(PlazaRendererPath));
        RemovePlazaRendererFromPipeline(pcPipeline);
        if (AssetDatabase.LoadAssetAtPath<UniversalRendererData>(PlazaRendererPath) != null)
            AssetDatabase.DeleteAsset(PlazaRendererPath);
        AssignRendererToPlazaCamera(-1);

        EditorUtility.SetDirty(pcRenderer);
        EditorUtility.SetDirty(pcPipeline);
        AssetDatabase.SaveAssets();
        Debug.Log("Contorno activo en PC_Renderer para comprobarlo en Plaza. PC_Renderer también se usa en otras escenas de PC.");
    }

    private static void ConfigureFeature(UniversalRendererData renderer, Material material)
    {
        foreach (var existing in renderer.rendererFeatures)
        {
            if (existing is FullScreenPassRendererFeature fullscreen && existing.name == "Pixel Depth Outline")
            {
                SetFeature(fullscreen, material);
                renderer.SetDirty();
                return;
            }
        }

        var feature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
        feature.name = "Pixel Depth Outline";
        SetFeature(feature, material);
        renderer.rendererFeatures.Add(feature);
        AssetDatabase.AddObjectToAsset(feature, renderer);
        EditorUtility.SetDirty(feature);
        renderer.SetDirty();
    }

    private static void SetFeature(FullScreenPassRendererFeature feature, Material material)
    {
        feature.passMaterial = material;
        feature.fetchColorBuffer = true;
        feature.requirements = ScriptableRenderPassInput.Depth;
        feature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.AfterRenderingPostProcessing;
        EditorUtility.SetDirty(feature);
    }

    private static void RemoveOutlineFeature(UniversalRendererData renderer)
    {
        if (renderer == null) return;
        for (int i = renderer.rendererFeatures.Count - 1; i >= 0; i--)
        {
            var feature = renderer.rendererFeatures[i];
            if (feature is FullScreenPassRendererFeature && feature.name == "Pixel Depth Outline")
            {
                renderer.rendererFeatures.RemoveAt(i);
                AssetDatabase.RemoveObjectFromAsset(feature);
                Object.DestroyImmediate(feature);
            }
        }
        renderer.SetDirty();
    }

    private static void RemovePlazaRendererFromPipeline(UniversalRenderPipelineAsset pipeline)
    {
        var plazaRenderer = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(PlazaRendererPath);
        if (plazaRenderer == null) return;
        var serializedPipeline = new SerializedObject(pipeline);
        var renderers = serializedPipeline.FindProperty("m_RendererDataList");
        for (int i = renderers.arraySize - 1; i >= 0; i--)
        {
            if (renderers.GetArrayElementAtIndex(i).objectReferenceValue == plazaRenderer)
            {
                renderers.DeleteArrayElementAtIndex(i);
                if (i < renderers.arraySize && renderers.GetArrayElementAtIndex(i).objectReferenceValue == null)
                    renderers.DeleteArrayElementAtIndex(i);
            }
        }
        serializedPipeline.ApplyModifiedProperties();
        EditorUtility.SetDirty(pipeline);
    }

    private static void AssignRendererToPlazaCamera(int rendererIndex)
    {
        Scene scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || scene.name != "Plaza")
        {
            Debug.LogError("Abre la escena Plaza antes de ejecutar la configuración.");
            return;
        }

        foreach (var camera in Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
        {
            if (camera.targetTexture != null && camera.targetTexture.name == "Pixel3D")
            {
                var additionalData = camera.GetComponent<UniversalAdditionalCameraData>();
                if (additionalData != null) additionalData.SetRenderer(rendererIndex);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                return;
            }
        }
        Debug.LogError("No se encontró en Plaza la cámara que renderiza a Pixel3D.");
    }
}