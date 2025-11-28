using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Configuración de ataque")]
    public float rangoAtaque = 1.2f;           // Qué tan cerca debe estar el jugador para atacar
    public float daño = 10f;                   // Cuánto daño hace por golpe
    public float tiempoEntreAtaques = 1.5f;    // Tiempo de espera entre ataques
    public LayerMask jugadorLayer;             // Capa del jugador
    public Transform puntoAtaque;              // Posición desde donde se lanza el ataque (un Empty)

    private float tiempoSiguienteAtaque = 0f;
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.time >= tiempoSiguienteAtaque)
        {
            // Detecta si hay un jugador en el rango de ataque
            Collider2D jugadorDetectado = Physics2D.OverlapCircle(puntoAtaque.position, rangoAtaque, jugadorLayer);

            if (jugadorDetectado != null)
            {
                // Ejecutar ataque
                Atacar(jugadorDetectado.gameObject);
                tiempoSiguienteAtaque = Time.time + tiempoEntreAtaques;
            }
        }
    }

    void Atacar(GameObject jugador)
    {
        Debug.Log("💥 Enemigo atacó a " + jugador.name);

        if (animator != null)
            animator.SetTrigger("Atacar"); // animación si existe

        PlayerVida vidaJugador = jugador.GetComponent<PlayerVida>();
        if (vidaJugador != null)
        {
            vidaJugador.RecibirDaño(daño);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (puntoAtaque == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(puntoAtaque.position, rangoAtaque);
    }
}
