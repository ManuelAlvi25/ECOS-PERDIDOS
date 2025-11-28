using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Atributos del enemigo")]
    public float vida = 100f;
    public float velocidad = 2f;
    public float rangoDeteccion = 5f;
    //public float rangoAtaque = 1f;

    [Header("Área de patrullaje")]
    public Transform puntoIzquierdo;
    public Transform puntoDerecho;

    [Header("Animaciones (opcional)")]
    public Animator animator;
    
    [Header("Configuración de Escala")]
    public bool mantenerEscalaOriginal = true; // Protege la escala configurada en el inspector
    
    private Transform jugador;
    private bool moviendoDerecha = true;
    private Vector3 escalaOriginal; // Guardar la escala original del inspector
    
    void Start()
    {
        // Guardar la escala original configurada en el inspector
        escalaOriginal = transform.localScale;
        Debug.Log($"👹 {name} escala original guardada: {escalaOriginal}");
    }

    void Update()
{
    // Buscar el jugador activo si no está asignado o si cambió
    if (jugador == null || !jugador.gameObject.activeSelf)
    {
        GameObject[] posiblesJugadores = GameObject.FindGameObjectsWithTag("Player");
        foreach (var j in posiblesJugadores)
        {
            if (j.activeSelf)
            {
                jugador = j.transform;
                break;
            }
        }
    }

    if (jugador == null)
        return;

    // Detectar distancia al jugador activo
    float distancia = Vector2.Distance(transform.position, jugador.position);

    if (distancia < rangoDeteccion)
    {
        // Perseguir jugador
        transform.position = Vector2.MoveTowards(transform.position, jugador.position, velocidad * Time.deltaTime);
    }
    else
    {
        // Patrullar
        Patrullar();
    }
}


    void Patrullar()
    {
        if (animator != null) animator.SetBool("isAttacking", false);

        // Verificamos hacia qué punto debe moverse
        Transform destino = moviendoDerecha ? puntoDerecho : puntoIzquierdo;

        // Movimiento hacia el destino
        transform.position = Vector2.MoveTowards(transform.position, destino.position, velocidad * Time.deltaTime);

        // Voltear sprite según dirección RESPETANDO la escala original
        if (mantenerEscalaOriginal)
        {
            // CORRECCIÓN: Mantener escala original, solo cambiar la dirección X
            float direccionX = moviendoDerecha ? Mathf.Abs(escalaOriginal.x) : -Mathf.Abs(escalaOriginal.x);
            transform.localScale = new Vector3(direccionX, escalaOriginal.y, escalaOriginal.z);
        }
        else
        {
            // Comportamiento anterior (si quieres desactivar la protección)
            transform.localScale = new Vector3(moviendoDerecha ? 1 : -1, 1, 1);
        }

        // Si ya está cerca del punto, cambiar dirección
        if (Vector2.Distance(transform.position, destino.position) < 0.2f)
        {
            moviendoDerecha = !moviendoDerecha;
        }

        if (animator != null) animator.SetBool("isWalking", true);
    }


    void PerseguirJugador(float distancia)
    {
        if (animator != null) animator.SetBool("isWalking", true);

        if (jugador.position.x > transform.position.x)
            transform.Translate(Vector2.right * velocidad * Time.deltaTime);
        else
            transform.Translate(Vector2.left * velocidad * Time.deltaTime);

        // CORRECCIÓN: Voltear sprite RESPETANDO la escala original
        if (mantenerEscalaOriginal)
        {
            bool mirandoDerecha = jugador.position.x > transform.position.x;
            float direccionX = mirandoDerecha ? Mathf.Abs(escalaOriginal.x) : -Mathf.Abs(escalaOriginal.x);
            transform.localScale = new Vector3(direccionX, escalaOriginal.y, escalaOriginal.z);
        }
        else
        {
            // Comportamiento anterior (si quieres desactivar la protección)
            transform.localScale = new Vector3(jugador.position.x > transform.position.x ? 1 : -1, 1, 1);
        }

        //if (distancia <= rangoAtaque)
       // {
       //     Atacar();
       // }
    }

    //void Atacar()
   // {
    //    if (animator != null) animator.SetBool("isAttacking", true);
   //     Debug.Log("El enemigo está atacando al jugador.");
   // }

    public void RecibirDaño(float cantidad)
    {
        vida -= cantidad;
        if (vida <= 0)
        {
            Muerte();
        }
    }

    void Muerte()
    {
        if (animator != null) animator.SetTrigger("isDead");
        velocidad = 0;
        Destroy(gameObject, 1f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
       // Gizmos.color = Color.yellow;
      //  Gizmos.DrawWireSphere(transform.position, rangoAtaque);
    }
}
