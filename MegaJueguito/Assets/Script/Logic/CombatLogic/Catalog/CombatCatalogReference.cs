using UnityEngine;

/// <summary>
/// Referencia de escena al catálogo de encuentros compartido (ScriptableObject).
/// Se coloca en el GameObject CombatCatalog de la escena.
/// </summary>
[DisallowMultipleComponent]
public sealed class CombatCatalogReference : MonoBehaviour
{
    [SerializeField] private CombatCatalog catalog;

    public CombatCatalog Catalog => catalog;

    [ContextMenu("Validar referencia del catálogo")]
    private void ValidateCatalogReference()
    {
        if (catalog == null)
            Debug.LogError("Asigna el asset CombatCatalog en el Inspector.", this);
        else
            Debug.Log($"Catálogo '{catalog.name}' asignado a '{gameObject.name}'.", this);
    }
}
