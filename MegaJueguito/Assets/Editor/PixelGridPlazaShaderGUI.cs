using UnityEditor;
using UnityEngine;

namespace MegaJuego.Editor
{
    /// <summary>
    /// Inspector agrupado para la cuadrícula de Plaza y su contorno por profundidad.
    /// </summary>
    public sealed class PixelGridPlazaShaderGUI : ShaderGUI
    {
        public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
        {
            EditorGUILayout.LabelField("Cuadrícula de píxel", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            DrawProperty(materialEditor, properties, "_PixelBlockSize", "Tamaño del bloque",
                "Texeles de cámara agrupados para formar cada píxel del estilo.");
            EditorGUILayout.EndVertical();

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Contorno de profundidad", EditorStyles.boldLabel);
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            DrawProperty(materialEditor, properties, "_OutlineEnabled", "Activar contorno");

            MaterialProperty enabled = FindProperty("_OutlineEnabled", properties, false);
            bool outlineEnabled = enabled == null || enabled.floatValue > 0.5f;
            using (new EditorGUI.DisabledScope(!outlineEnabled))
            {
                DrawProperty(materialEditor, properties, "_OutlineColor", "Color");
                DrawProperty(materialEditor, properties, "_OutlineThreshold", "Sensibilidad",
                    "Diferencia de profundidad necesaria para dibujar un borde.");
                DrawProperty(materialEditor, properties, "_OutlineStrength", "Intensidad");
                DrawThickness(properties);
                EditorGUILayout.Space(2);
                EditorGUILayout.LabelField("Desvanecimiento por distancia", EditorStyles.miniBoldLabel);
                DrawProperty(materialEditor, properties, "_OutlineFadeStart", "Inicio (m)");
                DrawProperty(materialEditor, properties, "_OutlineFadeEnd", "Fin (m)");
            }
            EditorGUILayout.HelpBox(
                "El contorno se calcula sobre la misma cuadrícula para mantener los bordes alineados. " +
                "El shader detecta siluetas mediante la textura de profundidad de URP.",
                MessageType.Info);
            EditorGUILayout.EndVertical();
        }

        private static void DrawProperty(MaterialEditor editor, MaterialProperty[] properties,
            string propertyName, string label, string tooltip = null)
        {
            MaterialProperty property = FindProperty(propertyName, properties, false);
            if (property == null)
                return;

            editor.ShaderProperty(property, new GUIContent(label, tooltip ?? string.Empty));
        }

        private static void DrawThickness(MaterialProperty[] properties)
        {
            MaterialProperty property = FindProperty("_OutlineThickness", properties, false);
            if (property == null)
                return;

            EditorGUI.BeginChangeCheck();
            int current = Mathf.Clamp(Mathf.RoundToInt(property.floatValue), 1, 3);
            int next = EditorGUILayout.IntSlider(new GUIContent("Grosor (bloques)"), current, 1, 3);
            if (EditorGUI.EndChangeCheck())
                property.floatValue = next;
        }
    }
}
