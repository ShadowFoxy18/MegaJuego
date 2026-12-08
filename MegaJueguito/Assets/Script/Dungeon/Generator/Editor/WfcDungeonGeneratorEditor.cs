using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WfcDungeonGenerator))]
public class WfcDungeonGeneratorEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space();

        WfcDungeonGenerator generator = (WfcDungeonGenerator)target;
        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if (GUILayout.Button("Reiniciar dungeon"))
                generator.RestartDungeon();
        }

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox(
                "El botón se activa al iniciar Play Mode.",
                MessageType.Info);
        }
    }
}
