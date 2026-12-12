using UnityEngine;

public class ObstaculoMovil : MonoBehaviour
{
    public float velocidad = 2f;
    public float distancia = 3f;
    private Vector3 posicionInicial;

    void Start() => posicionInicial = transform.position;

    void Update()
    {
        float desplazamiento = Mathf.PingPong(Time.time * velocidad, distancia);
        transform.position = posicionInicial + new Vector3(desplazamiento, 0, 0);
    }
}