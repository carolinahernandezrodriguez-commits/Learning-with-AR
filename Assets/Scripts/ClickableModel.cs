using UnityEngine;

/// <summary>
/// Identifica un monumento colocado en la escena y permite tocarlo.
/// Se añade automáticamente al instanciarlo.
/// </summary>
public class ClickableModel : MonoBehaviour
{
    /// <summary>Datos del monumento que representa este objeto.</summary>
    public MonumentData Data { get; private set; }

    /// <summary>
    /// Añade ClickableModel y, si el modelo no tiene collider, un BoxCollider que lo envuelve.
    /// Llamar antes de girar el objeto, para que la caja se ajuste bien.
    /// </summary>
    public static ClickableModel EnsureOn(GameObject target, MonumentData data)
    {
        var clickable = target.GetComponent<ClickableModel>();
        if (clickable == null) clickable = target.AddComponent<ClickableModel>();
        clickable.Data = data;

        if (target.GetComponentInChildren<Collider>() == null)
            AddBoundsCollider(target);

        return clickable;
    }

    private static void AddBoundsCollider(GameObject target)
    {
        var renderers = target.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;

        // Caja en espacio mundo que contiene todos los renderers.
        Bounds worldBounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            worldBounds.Encapsulate(renderers[i].bounds);

        // Pasamos la caja a espacio local del objeto raíz.
        Vector3 scale = target.transform.lossyScale;
        var box = target.AddComponent<BoxCollider>();
        box.center = target.transform.InverseTransformPoint(worldBounds.center);
        box.size = new Vector3(
            scale.x != 0f ? worldBounds.size.x / Mathf.Abs(scale.x) : worldBounds.size.x,
            scale.y != 0f ? worldBounds.size.y / Mathf.Abs(scale.y) : worldBounds.size.y,
            scale.z != 0f ? worldBounds.size.z / Mathf.Abs(scale.z) : worldBounds.size.z);
    }
}