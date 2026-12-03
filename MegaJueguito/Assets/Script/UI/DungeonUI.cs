using TMPro;
using UnityEngine;

public class DungeonUI : MonoBehaviour
{
    [SerializeField] private TMP_Text textoPiso;
    [SerializeField, Min(1)] private int pisoActual = 1;

    private void Awake()
    {
        if (textoPiso == null)
            textoPiso = GetComponent<TMP_Text>();

        if (textoPiso == null)
        {
            Debug.LogError("DungeonUI necesita una referencia TMP_Text.", this);
            enabled = false;
            return;
        }

        ActualizarTextoPiso();
    }

    /// <summary>Call once after the next dungeon has been generated successfully.</summary>
    public void subidaPiso()
    {
        pisoActual++;
        ActualizarTextoPiso();
    }

    private void ActualizarTextoPiso()
    {
        if (textoPiso == null) return;

        // Keep any second line in the label (for example the biome name).
        string textoActual = textoPiso.text;
        int saltoLinea = textoActual.IndexOf('\n');
        string informacionExtra = saltoLinea >= 0 ? textoActual.Substring(saltoLinea) : string.Empty;
        textoPiso.text = "Piso " + pisoActual + informacionExtra;
    }
}
