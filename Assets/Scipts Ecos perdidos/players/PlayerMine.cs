using UnityEngine;

public class PlayerMine : MonoBehaviour
{
    [Header("Minado")]
    public float mineRange = 0.8f;
    public Transform minePoint;
    public LayerMask blockLayer;
    
    [Header("Combate (Pico como Arma)")]
    public LayerMask enemyLayer;         // Capa de enemigos para atacar
    public float multiplicadorDañoEnemigo = 0.3f; // 70% menos daño (30% del daño normal)
    
    // Referencias al sistema de stats
    private PlayerUpgrade playerUpgrade;
    private PlayerLevel playerLevel;
    private float cooldownAtaque = 0f;
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public AudioClip sonidoMinado;
    // public AudioClip sonidoAtaqueEnemigo;
    // public ParticleSystem efectoMinado;
    // public ParticleSystem efectoAtaqueEnemigo;
    // public float stamina = 100f;
    // public float costoStamina = 10f;
    // public bool puedeAtacarEnemigos = true; // Toggle para habilitar/deshabilitar ataque
    // =====================================

    void Start()
    {
        // Obtener referencias a los sistemas
        playerUpgrade = GetComponent<PlayerUpgrade>();
        playerLevel = GetComponent<PlayerLevel>();
    }

    void Update()
    {
        // Reducir cooldown de ataque
        if (cooldownAtaque > 0)
            cooldownAtaque -= Time.deltaTime;
        
        if (Input.GetKeyDown(KeyCode.F) && cooldownAtaque <= 0)
        {
            //MineOrAttack(); // Función combinada que decide si minar o atacar
            // Descomentar cuando tengas el Animator configurado
            // animator.SetTrigger("Mine");
        }
    }

    void MineOrAttack()
    {
        // Obtener rango actualizado por stats
        float rangoActual = playerUpgrade != null ? playerUpgrade.statsMejorados.rangoAtaque : mineRange;
        
        // Primero buscar enemigos (prioridad en combate)
        Collider2D[] enemigos = Physics2D.OverlapCircleAll(minePoint.position, rangoActual, enemyLayer);
        
        if (enemigos.Length > 0)
        {
            // Hay enemigos cerca, atacar en lugar de minar
            AtacarEnemigos(enemigos, rangoActual);
        }
        else
        {
            // No hay enemigos, proceder con minado normal
            Mine();
        }
    }
    
    void AtacarEnemigos(Collider2D[] enemigos, float rango)
    {
        // Obtener stats de ataque
        float fuerzaAtaqueBase = playerUpgrade != null ? playerUpgrade.GetFuerzaAtaque() : 10f;
        float velocidadAtaque = playerUpgrade != null ? playerUpgrade.statsMejorados.velocidadAtaque : 1f;
        
        // Aplicar reducción de daño del 70% (solo 30% del daño normal)
        float fuerzaAtaquePico = fuerzaAtaqueBase * multiplicadorDañoEnemigo;
        
        // Calcular cooldown basado en velocidad de ataque
        cooldownAtaque = 1f / velocidadAtaque;
        
        Debug.Log($"⛏️ Atacando enemigos con pico - Daño reducido: {fuerzaAtaquePico:F1} (Base: {fuerzaAtaqueBase:F1})");
        
        foreach (Collider2D enemigo in enemigos)
        {
            Debug.Log($"⛏️ Golpeando a {enemigo.name} con el pico");
            
            // Buscar componente de vida del enemigo
            EnemyVida vidaEnemigo = enemigo.GetComponent<EnemyVida>();
            if (vidaEnemigo != null && vidaEnemigo.EstaVivo())
            {
                // Infligir daño reducido al enemigo
                vidaEnemigo.RecibirDaño(fuerzaAtaquePico);
                Debug.Log($"💔 Daño con pico: {fuerzaAtaquePico:F1} a {enemigo.name}");
                
                // ===== ÁREA PARA FUTURAS MEJORAS =====
                // Efectos especiales del pico:
                // - Posibilidad de aturdir al enemigo
                // - Daño extra contra enemigos de roca/mineral
                // - Knockback diferente al de la espada
                // if (sonidoAtaqueEnemigo != null)
                //     audioSource.PlayOneShot(sonidoAtaqueEnemigo);
                // =====================================
                
                // Dar menos experiencia que con espada (es menos eficiente)
                if (playerLevel != null)
                {
                    playerLevel.GanarExperiencia(1); // 1 XP vs 2 XP de la espada
                }
            }
            else
            {
                // Fallback para enemigos sin sistema de vida
                Debug.Log($"⛏️ Golpeando a {enemigo.name} (sin sistema de vida)");
                if (playerLevel != null)
                {
                    playerLevel.GanarExperiencia(1);
                }
            }
        }
    }

    void Mine()
    {
        // Obtener rango de minado actualizado por stats
        float rangoActual = playerUpgrade != null ? playerUpgrade.statsMejorados.rangoAtaque : mineRange;
        
        // Determinar la dirección basada en la escala del personaje
        Vector2 direccion = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
        
        // Calcular posición de destino
        Vector3 posicionDestino = minePoint.position + (Vector3)direccion * rangoActual;
        
        Debug.Log($"⛏️ Minando en dirección: {direccion} desde {minePoint.position} hasta {posicionDestino}");
        
        // Primero buscar TODOS los TilemapDestructible en la escena
        TilemapDestructible[] tilemaps = FindObjectsByType<TilemapDestructible>(FindObjectsSortMode.None);
        bool tilemapGolpeado = false;
        
        foreach (TilemapDestructible tilemap in tilemaps)
        {
            // Verificar si hay un tile en la posición de destino
            if (tilemap.TieneTileEnPosicion(posicionDestino))
            {
                Debug.Log($"✅ Tile encontrado en {posicionDestino} en tilemap: {tilemap.gameObject.name}");
                float fuerzaMinado = playerUpgrade != null ? playerUpgrade.GetFuerzaMinado() : 1f;
                tilemap.RecibirDañoEnPosicion(posicionDestino, fuerzaMinado);
                tilemapGolpeado = true;
                
                // Dar experiencia por minar tiles
                if (playerLevel != null)
                {
                    playerLevel.GanarExperiencia(3);
                }
                break; // Solo golpear un tilemap
            }
        }
        
        // Si no se golpeó un tilemap, usar el Raycast para objetos normales
        if (!tilemapGolpeado)
        {
            RaycastHit2D hit = Physics2D.Raycast(minePoint.position, direccion, rangoActual, blockLayer);

            if (hit.collider != null)
            {
                Debug.Log("Minando objeto: " + hit.collider.name);
                
                // Verificar si el objeto tiene el script BloqueDestructible
                BloqueDestructible bloque = hit.collider.GetComponent<BloqueDestructible>();
                if (bloque != null)
                {
                    // Usar la fuerza de minado mejorada por stats
                    float fuerzaMinado = playerUpgrade != null ? playerUpgrade.GetFuerzaMinado() : 1f;
                    bloque.SolicitarMinado(fuerzaMinado);
                    
                    // Dar experiencia básica por minar
                    if (playerLevel != null)
                    {
                        playerLevel.GanarExperiencia(3); // 3 XP por bloque minado
                    }
                }
                else
                {
                    // Comportamiento anterior para objetos sin el script
                    Debug.Log("Rompió: " + hit.collider.name);
                    Destroy(hit.collider.gameObject);
                    
                    // Dar menos experiencia por objetos simples
                    if (playerLevel != null)
                    {
                        playerLevel.GanarExperiencia(1); // 1 XP por objeto simple
                    }
                }
            }
            else
            {
                Debug.Log("❌ No se detectó ningún objeto o tile para minar");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (minePoint == null) return;
        
        // Mostrar rango actual (considerando mejoras)
        float rangoActual = playerUpgrade != null ? playerUpgrade.statsMejorados.rangoAtaque : mineRange;
        
        // Determinar dirección para el Gizmo
        Vector3 direccion = transform.localScale.x > 0 ? Vector3.right : Vector3.left;
        
        // Mostrar rango de minado (amarillo)
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(minePoint.position, minePoint.position + direccion * rangoActual);
        
        // Mostrar rango de ataque a enemigos (rojo/naranja)
        Gizmos.color = cooldownAtaque > 0 ? Color.red : new Color(1f, 0.5f, 0f); // Naranja
        Gizmos.DrawWireSphere(minePoint.position, rangoActual);
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Mostrar información adicional en Gizmos:
        // Gizmos.color = stamina < costoStamina ? Color.red : Color.green;
        // Gizmos.DrawWireSphere(transform.position + Vector3.up, 0.2f);
        // 
        // Mostrar diferentes colores según el modo:
        // if (Application.isPlaying)
        // {
        //     Collider2D[] enemigos = Physics2D.OverlapCircleAll(minePoint.position, rangoActual, enemyLayer);
        //     Gizmos.color = enemigos.Length > 0 ? Color.red : Color.cyan;
        // }
        // =====================================
    }
}
