using UnityEngine;

public class UpDownMovement : MonoBehaviour
{
    [SerializeField] private float desplazamiento = 10f;
    [SerializeField] private float intervalo = 2f;

    private Vector3 posicionAbajo;
    private Vector3 posicionArriba;

    void Start()
    {
        posicionAbajo = transform.localPosition;
        posicionArriba = posicionAbajo + new Vector3(0f, desplazamiento, 0f);
    }

    void Update()
    {
        // Cuenta cuántos intervalos han pasado; si es par, abajo; si es impar, arriba
        int paso = (int)(Time.unscaledTime / intervalo);
        bool arriba = paso % 2 == 1;

        transform.localPosition = arriba ? posicionArriba : posicionAbajo;
    }
}