using UnityEngine;

/// <summary>
/// Datos de un monumento. Se crea uno por monumento desde
/// Assets > Create > Learning AR > Monument.
/// </summary>
[CreateAssetMenu(fileName = "NewMonument", menuName = "Learning AR/Monument")]
public class MonumentData : ScriptableObject
{
    [Tooltip("Nombre en inglés, por ejemplo: Big Ben")]
    public string monumentName;

    [Tooltip("Prefab con el modelo 3D.")]
    public GameObject prefab;

    [TextArea(3, 6)]
    public string explanationEnglish;

    [TextArea(3, 6)]
    public string explanationSpanish;

    [Tooltip("Preguntas en inglés cuya respuesta correcta es ESTE monumento.")]
    public string[] questions;
}