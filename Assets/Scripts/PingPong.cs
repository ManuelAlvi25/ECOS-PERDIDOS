using UnityEngine;

public class PingPong : MonoBehaviour
{
    public float distancia = 3f; // Distancia total del movimiento
    public float velocidad = 2f; // Velocidad del movimiento
    private Vector2 posicionInicial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posicionInicial = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float nuevoY = posicionInicial.y + Mathf.PingPong(Time.time * velocidad, distancia);
        transform.position = new Vector2(transform.position.x, nuevoY);
    }
}