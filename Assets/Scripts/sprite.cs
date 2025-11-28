using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class Sprite : MonoBehaviour
{
    [Header("Salto con Sensibilidad")]
    public float fuerzaSaltoMinima = 5f;    // Salto cuando sueltas rápido
    public float fuerzaSaltoMaxima = 15f;   // Salto cuando mantienes presionado
    public float tiempoMaximoCarga = 0.5f;  // Tiempo máximo para cargar el salto
    
    private Rigidbody2D rb;
    private Animator animator;
    private bool enSuelo = false;
    
    // Variables para el salto con sensibilidad
    private bool estaCargandoSalto = false;
    private float tiempoCargaSalto = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
         animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // Sistema de salto con sensibilidad
        ManejarSalto();

        //Actualizar parametros animator
        animator.SetFloat("Speed",Mathf.Abs(rb.linearVelocity.x));
        //animator.SetBool("IsGromd", enSuelo);
    }
    
    void ManejarSalto()
    {
        // Comenzar a cargar el salto cuando se presiona la tecla
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            estaCargandoSalto = true;
            tiempoCargaSalto = 0f;
        }
        
        // Mientras se mantiene presionada, aumentar la carga
        if (Input.GetKey(KeyCode.Space) && estaCargandoSalto)
        {
            tiempoCargaSalto += Time.deltaTime;
            tiempoCargaSalto = Mathf.Min(tiempoCargaSalto, tiempoMaximoCarga);
        }
        
        // Al soltar la tecla, ejecutar el salto
        if (Input.GetKeyUp(KeyCode.Space) && estaCargandoSalto)
        {
            EjecutarSalto();
            estaCargandoSalto = false;
            enSuelo = false;
        }
    }
    
    void EjecutarSalto()
    {
        // Calcular la fuerza del salto basada en el tiempo de carga
        float porcentajeCarga = tiempoCargaSalto / tiempoMaximoCarga;
        float fuerzaSalto = Mathf.Lerp(fuerzaSaltoMinima, fuerzaSaltoMaxima, porcentajeCarga);
        
        // Aplicar el salto
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, fuerzaSalto);
        
        Debug.Log($"🚀 Salto - Carga: {porcentajeCarga:P0} - Fuerza: {fuerzaSalto:F1}");
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Suelo"))
        {
            enSuelo = true;
        }
    }
}
    