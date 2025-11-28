using UnityEngine;

public class PlayerSword : MonoBehaviour
{
    [Header("Combate")]
    public float attackRange = 1.2f;
    public Transform attackPoint;
    public LayerMask enemyLayer;
    
    [Header("Knockback (Empuje)")]
    public float fuerzaEmpuje = 5f;        // Fuerza del empuje
    public float duracionEmpuje = 0.2f;    // Duración del empuje
    
    // Referencias al sistema de stats
    private PlayerUpgrade playerUpgrade;
    private PlayerLevel playerLevel;
    private float cooldownAtaque = 0f;
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public AudioClip sonidoAtaque;
    // public ParticleSystem efectoAtaque;
    // public GameObject proyectil; // Para ataques a distancia
    // public float probabilidadCritico = 5f;
    // =====================================

    void Start()
    {
        // Obtener referencias a los sistemas
        playerUpgrade = GetComponent<PlayerUpgrade>();
        playerLevel = GetComponent<PlayerLevel>();
    }

    void Update()
    {
        // Reducir cooldown
        if (cooldownAtaque > 0)
            cooldownAtaque -= Time.deltaTime;
        
        if (Input.GetKeyDown(KeyCode.F) && cooldownAtaque <= 0)
        {
            //Attack();
            // Descomentar cuando tengas el Animator configurado
            // animator.SetTrigger("Attack");
        }
    }

    void Attack()
    {
        // Obtener stats actuales
        float rangoActual = playerUpgrade != null ? playerUpgrade.statsMejorados.rangoAtaque : attackRange;
        float fuerzaAtaque = playerUpgrade != null ? playerUpgrade.GetFuerzaAtaque() : 10f;
        float velocidadAtaque = playerUpgrade != null ? playerUpgrade.statsMejorados.velocidadAtaque : 1f;
        
        // Calcular cooldown basado en velocidad de ataque
        cooldownAtaque = 0.5f / velocidadAtaque;
        
        // Detectar enemigos en rango
        Collider2D[] enemigos = Physics2D.OverlapCircleAll(attackPoint.position, rangoActual, enemyLayer);
        
        if (enemigos.Length > 0)
        {
            foreach (Collider2D enemigo in enemigos)
            {
                Debug.Log("⚔️ Atacando a: " + enemigo.name);
                
                // ===== ÁREA PARA FUTURAS MEJORAS =====
                // Calcular daño crítico:
                // float dañoFinal = fuerzaAtaque;
                // if (Random.Range(0f, 100f) < probabilidadCritico)
                // {
                //     dañoFinal *= 2f;
                //     Debug.Log("💥 ¡CRÍTICO!");
                // }
                // =====================================
                
                // Buscar componente de vida del enemigo
                EnemyVida vidaEnemigo = enemigo.GetComponent<EnemyVida>();
                if (vidaEnemigo != null && vidaEnemigo.EstaVivo())
                {
                    // Infligir daño al enemigo
                    vidaEnemigo.RecibirDaño(fuerzaAtaque);
                    Debug.Log($"💀 Daño infligido: {fuerzaAtaque} a {enemigo.name}");
                    
                    // Aplicar empuje (knockback) al enemigo
                    AplicarEmpuje(enemigo.gameObject);
                    
                    // Dar experiencia por atacar (solo si el enemigo sigue vivo)
                    if (playerLevel != null)
                    {
                        playerLevel.GanarExperiencia(2); // 2 XP por ataque exitoso
                    }
                }
                else
                {
                    // Fallback para enemigos sin sistema de vida
                    Debug.Log($"💀 Atacando a {enemigo.name} (sin sistema de vida)");
                    if (playerLevel != null)
                    {
                        playerLevel.GanarExperiencia(1); // Menos XP para enemigos simples
                    }
                }
            }
        }
        else
        {
            Debug.Log("⚔️ Ataque al aire");
            
            // ===== ÁREA PARA FUTURAS MEJORAS =====
            // Penalización por atacar al aire:
            // if (stamina >= costoStaminaAtaque)
            //     stamina -= costoStaminaAtaque;
            // =====================================
        }
    }
    
    void AplicarEmpuje(GameObject enemigo)
    {
        // Calcular dirección del empuje (desde el jugador hacia el enemigo)
        Vector2 direccionEmpuje = (enemigo.transform.position - transform.position).normalized;
        
        // Buscar el Rigidbody2D del enemigo
        Rigidbody2D rbEnemigo = enemigo.GetComponent<Rigidbody2D>();
        if (rbEnemigo != null)
        {
            // Aplicar fuerza de empuje
            rbEnemigo.AddForce(direccionEmpuje * fuerzaEmpuje, ForceMode2D.Impulse);
            Debug.Log($"💥 Empuje aplicado a {enemigo.name} en dirección {direccionEmpuje}");
        }
        
        // Desactivar temporalmente el enemigo AI (opcional, para que no persiga inmediatamente)
        EnemyAI enemyAI = enemigo.GetComponent<EnemyAI>();
        if (enemyAI != null)
        {
            StartCoroutine(DesactivarAITemporalmente(enemyAI, duracionEmpuje));
        }
    }
    
    System.Collections.IEnumerator DesactivarAITemporalmente(EnemyAI enemyAI, float duracion)
    {
        // Desactivar el AI temporalmente
        bool estadoOriginal = enemyAI.enabled;
        enemyAI.enabled = false;
        
        // Esperar la duración del empuje
        yield return new WaitForSeconds(duracion);
        
        // Reactivar el AI
        enemyAI.enabled = estadoOriginal;
    }
    
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        
        // Mostrar rango actual (considerando mejoras)
        float rangoActual = playerUpgrade != null ? playerUpgrade.statsMejorados.rangoAtaque : attackRange;
        
        // Color según cooldown
        Gizmos.color = cooldownAtaque > 0 ? Color.red : Color.cyan;
        Gizmos.DrawWireSphere(attackPoint.position, rangoActual);
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Mostrar información adicional:
        // Gizmos.color = stamina < costoStaminaAtaque ? Color.yellow : Color.green;
        // Gizmos.DrawWireCube(transform.position + Vector3.up, Vector3.one * 0.3f);
        // =====================================
    }
}