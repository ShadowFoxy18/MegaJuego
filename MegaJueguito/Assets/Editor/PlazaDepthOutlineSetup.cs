using UnityEditor;
using UnityEngine;

/// <summary>
/// Conserva una entrada informativa para la antigua herramienta sin permitir
/// que modifique el renderer compartido o elimine assets de Plaza.
/// </summary>
public static class PlazaDepthOutlineSetup
{
    [MenuItem("Tools/MegaJuego/Configurar contorno de profundidad para la prueba de Plaza (OBSOLETO)")]
    private static void Configure()
    {
        Debug.LogWarning(
            "Esta herramienta está obsoleta y no modifica assets. La Plaza integra " +
            "la cuadrícula y el contorno en PixelGrid_Plaza.mat, mediante PC_Plaza_Renderer.");
    }
}
