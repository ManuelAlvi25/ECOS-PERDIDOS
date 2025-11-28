using UnityEngine;

public class moverArriba : MonoBehaviour
{
    public float velocidad = 2f;
    private Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.up * velocidad;
    }

}
