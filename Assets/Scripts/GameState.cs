/// <summary>
/// Estados de la escena ScapeRoom.
/// </summary>
public enum GameState
{
    /// <summary>Modo edición: se colocan los monumentos sobre los planos.</summary>
    Placing,

    /// <summary>Modo estudio: se toca un monumento y el caracol lo explica.</summary>
    Studying,

    /// <summary>Modo juego: preguntas que se responden tocando un monumento.</summary>
    Quiz,

    /// <summary>Ya no quedan preguntas.</summary>
    Finished
}