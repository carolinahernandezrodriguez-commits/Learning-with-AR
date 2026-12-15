using UnityEngine;

/// <summary>
/// Marca un modelo colocado como "clickeable" durante el estado Jugando.
/// Se añade automáticamente al instanciar el modelo (ver el script de colocación).
/// </summary>
public class ClickableModel : MonoBehaviour
{
    [SerializeField]
    [Tooltip("Puntos que se ganan al tocar este modelo.")]
    private int points = 1;

    /// <summary>Puntos que otorga este modelo.</summary>
    public int Points => points;

    /// <summary>Llamado cuando el jugador toca el modelo.</summary>
    public void OnHit()
    {
        // De momento el modelo desaparece para no poder repetir puntos sobre él.
        Destroy(gameObject);
    }

    /// <summary>
    /// Asegura que el objeto tenga ClickableModel y un Collider para poder tocarlo.
    /// Si el modelo no trae collider, crea un BoxCollider que lo envuelve.
    /// </summary>
    public static ClickableModel EnsureOn(GameObject target)
    {
        var clickable = target.GetComponent<ClickableModel>();
        if (clickable == null) clickable = target.AddComponent<ClickableModel>();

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
