using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyVida : MonoBehaviour
{
    [Header("Configuración de Vida")]
    public float vidaMaxima = 50f;
    public float vidaActual;
    
    [Header("UI de Vida (Opcional)")]
    public Slider barraDeVidaEnemigo;    // Barra de vida sobre el enemigo
    public Canvas canvasVida;            // Canvas para la barra de vida
    public float alturaBarraVida = 1.5f; // Altura sobre el enemigo
    
    [Header("Efectos Visuales")]
    public Color colorDañoNormal = Color.red;
    public Color colorDañoCritico = new Color(1f, 0.3f, 0f); // Rojo-naranja
    public float duracionEfectoDaño = 0.2f;
    
    [Header("Audio")]
    public AudioClip sonidoRecibeDaño;
    public AudioClip sonidoMuerte;
    public float volumenSonido = 1f;
    
    [Header("Drops/Recompensas")]
    public GameObject[] itemsDrop;       // Items que puede soltar al morir
    public int experienciaOtorgada = 10; // XP que da al jugador al morir
    public float probabilidadDrop = 60f; // Probabilidad de soltar algo (0-100)
    public int cantidadMinDrop = 1;
    public int cantidadMaxDrop = 2;
    
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;
    private AudioSource audioSource;
    private Collider2D col;
    private bool estaMuerto = false;
    
    // Referencias a otros componentes del enemigo
    private EnemyAttack enemyAttack;
    private MonoBehaviour enemyMovement; // Para desactivar movimiento
    
    // Eventos
    public System.Action<GameObject> OnEnemigoDañado;
    public System.Action<GameObject> OnEnemigoMuerto;
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public float defensaEnemigo = 0f;        // Reducción de daño
    // public bool esJefe = false;              // Comportamiento especial para jefes
    // public GameObject efectoMuerte;          // Partículas de muerte
    // public float tiempoInvulnerabilidad = 0f; // Frames de invulnerabilidad
    // public int nivelEnemigo = 1;             // Nivel del enemigo
    // =====================================

    void Start()
    {
        // Inicializar componentes
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        col = GetComponent<Collider2D>();
        enemyAttack = GetComponent<EnemyAttack>();
        
        // Buscar componente de movimiento (puede variar según tu sistema)
        enemyMovement = GetComponent<MonoBehaviour>(); // Cambia esto por tu script de movimiento
        
        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
        
        // Configurar AudioSource si no existe
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        // Inicializar vida
        vidaActual = vidaMaxima;
        
        // Configurar UI de vida si existe
        ConfigurarBarraVida();
        ActualizarUI();
        
        Debug.Log($"👹 Enemigo '{name}' inicializado - Vida: {vidaActual}/{vidaMaxima}");
    }
    
    void ConfigurarBarraVida()
    {
        if (barraDeVidaEnemigo != null)
        {
            // Si no tiene canvas, crear uno
            if (canvasVida == null)
            {
                GameObject canvasObj = new GameObject("CanvasVidaEnemigo");
                canvasObj.transform.SetParent(transform);
                canvasObj.transform.localPosition = Vector3.up * alturaBarraVida;
                
                canvasVida = canvasObj.AddComponent<Canvas>();
                canvasVida.renderMode = RenderMode.WorldSpace;
                canvasVida.worldCamera = Camera.main;
                
                RectTransform rectCanvas = canvasObj.GetComponent<RectTransform>();
                rectCanvas.sizeDelta = new Vector2(1f, 0.2f);
                rectCanvas.localScale = Vector3.one * 0.01f; // Escala pequeña
                
                // Mover la barra al canvas
                barraDeVidaEnemigo.transform.SetParent(canvasVida.transform, false);
            }
            
            // Configurar la barra
            barraDeVidaEnemigo.maxValue = 1f;
            barraDeVidaEnemigo.value = 1f;
        }
    }

    public void RecibirDaño(float cantidad)
    {
        if (estaMuerto) return;

        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Aplicar defensa:
        // cantidad = Mathf.Max(1f, cantidad - defensaEnemigo);
        // 
        // Verificar invulnerabilidad:
        // if (tiempoInvulnerabilidad > 0) return;
        // =====================================

        // Reducir vida
        vidaActual -= cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0f, vidaMaxima);
        
        Debug.Log($"💔 {name} recibió {cantidad} de daño. Vida restante: {vidaActual}/{vidaMaxima}");
        
        // Efectos visuales y sonoros
        MostrarEfectoDaño(cantidad);
        ReproducirSonidoDaño();
        
        // Activar animación de daño
        if (animator != null)
        {
            animator.SetTrigger("RecibirDaño");
            animator.SetBool("EstaDañado", true);
        }
        
        // Actualizar UI
        ActualizarUI();
        
        // Notificar daño
        OnEnemigoDañado?.Invoke(gameObject);
        
        // Verificar si murió
        if (vidaActual <= 0)
        {
            Morir();
        }
        else
        {
            // Resetear estado de daño después de un tiempo
            Invoke(nameof(ResetearEstadoDaño), 0.5f);
        }
    }
    
    void MostrarEfectoDaño(float daño)
    {
        if (spriteRenderer == null) return;
        
        // Cambiar color según la intensidad del daño
        Color colorDaño = daño >= vidaMaxima * 0.3f ? colorDañoCritico : colorDañoNormal;
        
        StartCoroutine(EfectoDaño(colorDaño));
    }
    
    System.Collections.IEnumerator EfectoDaño(Color colorDaño)
    {
        spriteRenderer.color = colorDaño;
        yield return new WaitForSeconds(duracionEfectoDaño);
        if (!estaMuerto) // Solo restaurar color si no está muerto
            spriteRenderer.color = colorOriginal;
    }
    
    void ReproducirSonidoDaño()
    {
        if (audioSource != null && sonidoRecibeDaño != null)
        {
            audioSource.PlayOneShot(sonidoRecibeDaño, volumenSonido);
        }
    }
    
    void ReproducirSonidoMuerte()
    {
        if (audioSource != null && sonidoMuerte != null)
        {
            audioSource.PlayOneShot(sonidoMuerte, volumenSonido);
        }
    }
    
    void ResetearEstadoDaño()
    {
        if (animator != null && !estaMuerto)
            animator.SetBool("EstaDañado", false);
    }
    
    void Morir()
    {
        if (estaMuerto) return;
        
        estaMuerto = true;
        Debug.Log($"💀 {name} ha muerto");
        
        // Reproducir sonido de muerte
        ReproducirSonidoMuerte();
        
        // Activar animación de muerte
        if (animator != null)
        {
            animator.SetBool("EstaMuerto", true);
            animator.SetTrigger("Morir");
        }
        
        // Desactivar componentes del enemigo
        if (col != null)
            col.enabled = false;
        
        if (enemyAttack != null)
            enemyAttack.enabled = false;
        
        if (enemyMovement != null)
            enemyMovement.enabled = false;
        
        // Ocultar barra de vida
        if (canvasVida != null)
            canvasVida.gameObject.SetActive(false);
        
        // Dar experiencia al jugador
        DarExperienciaAlJugador();
        
        // Generar drops/recompensas
        GenerarDrops();
        
        // Notificar muerte
        OnEnemigoMuerto?.Invoke(gameObject);
        
        // Destruir enemigo después de la animación
        float tiempoDestruccion = animator != null ? GetAnimationLength("Morir") : 2f;
        StartCoroutine(DestruirDespuesDeTiempo(tiempoDestruccion));
    }
    
    void DarExperienciaAlJugador()
    {
        // Buscar el jugador activo y darle experiencia
        CharacterSwitch characterSwitch = FindFirstObjectByType<CharacterSwitch>();
        if (characterSwitch != null)
        {
            GameObject jugadorActivo = null;
            if (characterSwitch.playerEspada.activeInHierarchy)
                jugadorActivo = characterSwitch.playerEspada;
            else if (characterSwitch.playerPico.activeInHierarchy)
                jugadorActivo = characterSwitch.playerPico;
            
            if (jugadorActivo != null)
            {
                PlayerLevel playerLevel = jugadorActivo.GetComponent<PlayerLevel>();
                if (playerLevel != null)
                {
                    playerLevel.GanarExperiencia(experienciaOtorgada);
                    Debug.Log($"✨ Jugador ganó {experienciaOtorgada} XP por derrotar a {name}");
                }
            }
        }
    }
    
    void GenerarDrops()
    {
        // Verificar probabilidad
        if (Random.Range(0f, 100f) > probabilidadDrop) return;
        
        if (itemsDrop.Length > 0)
        {
            int cantidad = Random.Range(cantidadMinDrop, cantidadMaxDrop + 1);
            
            for (int i = 0; i < cantidad; i++)
            {
                // Elegir item aleatorio
                GameObject itemAGenerar = itemsDrop[Random.Range(0, itemsDrop.Length)];
                
                // Posición con un poco de variación
                Vector3 posicion = transform.position + new Vector3(
                    Random.Range(-0.5f, 0.5f),
                    Random.Range(-0.3f, 0.3f),
                    0f
                );
                
                // Instanciar el item
                GameObject item = Instantiate(itemAGenerar, posicion, Quaternion.identity);
                
                // Agregar una pequeña fuerza si tiene Rigidbody2D
                Rigidbody2D rb = item.GetComponent<Rigidbody2D>();
                if (rb != null)
                {
                    Vector2 fuerza = new Vector2(
                        Random.Range(-3f, 3f),
                        Random.Range(2f, 5f)
                    );
                    rb.AddForce(fuerza, ForceMode2D.Impulse);
                }
            }
            
            Debug.Log($"💎 {name} soltó {cantidad} items");
        }
    }
    
    float GetAnimationLength(string animationName)
    {
        if (animator == null) return 2f;
        
        RuntimeAnimatorController ac = animator.runtimeAnimatorController;
        if (ac == null) return 2f;
        
        foreach (AnimationClip clip in ac.animationClips)
        {
            if (clip.name == animationName)
                return clip.length;
        }
        
        return 2f; // Valor por defecto
    }
    
    System.Collections.IEnumerator DestruirDespuesDeTiempo(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Efectos especiales antes de destruir:
        // if (efectoMuerte != null)
        //     Instantiate(efectoMuerte, transform.position, Quaternion.identity);
        // =====================================
        
        Destroy(gameObject);
    }
    
    void ActualizarUI()
    {
        // Actualizar barra de vida del enemigo
        if (barraDeVidaEnemigo != null)
        {
            barraDeVidaEnemigo.value = vidaActual / vidaMaxima;
            
            // Cambiar color según el porcentaje de vida
            Image fillImage = barraDeVidaEnemigo.fillRect.GetComponent<Image>();
            if (fillImage != null)
            {
                float porcentaje = GetPorcentajeVida();
                if (porcentaje > 0.6f)
                    fillImage.color = Color.green;
                else if (porcentaje > 0.3f)
                    fillImage.color = Color.yellow;
                else
                    fillImage.color = Color.red;
            }
        }
    }
    
    // Métodos públicos para obtener información
    public bool EstaVivo()
    {
        return !estaMuerto;
    }
    
    public float GetPorcentajeVida()
    {
        return vidaActual / vidaMaxima;
    }
    
    public bool EstaEnPeligro()
    {
        return GetPorcentajeVida() <= 0.25f; // 25% o menos
    }
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public void CurarEnemigo(float cantidad)
    // {
    //     if (!estaMuerto)
    //     {
    //         vidaActual = Mathf.Min(vidaActual + cantidad, vidaMaxima);
    //         ActualizarUI();
    //     }
    // }
    // 
    // public void AplicarEfectoEstado(string efecto, float duracion)
    // {
    //     // Veneno, aturdimiento, etc.
    // }
    // =====================================
    
    // Método para debug en el editor
    void OnDrawGizmosSelected()
    {
        // Mostrar información de vida sobre el enemigo
        if (Application.isPlaying)
        {
            Gizmos.color = estaMuerto ? Color.red : (EstaEnPeligro() ? Color.yellow : Color.green);
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.3f);
            
            // Mostrar rango de drops
            if (itemsDrop.Length > 0)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireCube(transform.position, Vector3.one);
            }
        }
    }
}