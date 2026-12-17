using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Utilidades de interfaz compartidas por los scripts de entrada.
/// </summary>
public static class UIHelper
{
    private static readonly List<RaycastResult> Results = new List<RaycastResult>();

    /// <summary>
    /// Devuelve true si la posición de pantalla está encima de algún elemento de UI
    /// (por ejemplo un botón), para no colocar modelos ni restar puntos por error.
    /// </summary>
    public static bool IsPointerOverUI(Vector2 screenPosition)
    {
        if (EventSystem.current == null) return false;

        var data = new PointerEventData(EventSystem.current) { position = screenPosition };
        Results.Clear();
        EventSystem.current.RaycastAll(data, Results);
        return Results.Count > 0;
    }
}
