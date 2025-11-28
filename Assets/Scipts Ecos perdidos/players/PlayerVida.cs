using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerVida : MonoBehaviour
{
    [Header("Configuración de Vida")]
    public float vidaMaxima = 100f;
    public float vidaActual;
    
    [Header("UI de Vida")]
    public Slider barraDeVida;
    public TMP_Text textoVida; // Opcional: para mostrar números
    
    [Header("Efectos Visuales")]
    public Color colorDañoNormal = Color.red;
    public Color colorDañoCritico = new Color(1f, 0.5f, 0f); // Naranja
    public float duracionEfectoDaño = 0.2f;
    
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;
    private bool estaMuerto = false;
    
    // Eventos para notificar cambios de vida
    public System.Action<float> OnVidaCambiada;
    public System.Action OnJugadorMuerto;

    void Start()
    {
        // Inicializar componentes
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
        
        // Inicializar vida
        vidaActual = vidaMaxima;
        ActualizarUI();
        
        Debug.Log("🎮 Sistema de vida del jugador inicializado - Vida: " + vidaActual + "/" + vidaMaxima);
    }

    public void RecibirDaño(float cantidad)
    {
        if (estaMuerto) return;

        // Reducir vida
        vidaActual -= cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0f, vidaMaxima);
        
        Debug.Log("💔 Jugador recibió " + cantidad + " de daño. Vida restante: " + vidaActual + "/" + vidaMaxima);
        
        // Efectos visuales y sonoros
        MostrarEfectoDaño(cantidad);
        
        // Activar animación de daño
        if (animator != null)
        {
            animator.SetTrigger("RecibirDaño");
            animator.SetBool("EstaDañado", true);
        }
        
        // Actualizar UI
        ActualizarUI();
        
        // Notificar cambio de vida
        OnVidaCambiada?.Invoke(vidaActual);
        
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
    
    public void Curar(float cantidad)
    {
        if (estaMuerto) return;
        
        float vidaAnterior = vidaActual;
        vidaActual += cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0f, vidaMaxima);
        
        float cantidadCurada = vidaActual - vidaAnterior;
        
        if (cantidadCurada > 0)
        {
            Debug.Log("💚 Jugador se curó " + cantidadCurada + " puntos de vida. Vida actual: " + vidaActual + "/" + vidaMaxima);
            
            // Efecto visual de curación
            if (spriteRenderer != null)
                StartCoroutine(EfectoCuracion());
            
            ActualizarUI();
            OnVidaCambiada?.Invoke(vidaActual);
        }
    }
    
    void MostrarEfectoDaño(float daño)
    {
        if (spriteRenderer == null) return;
        
        // Cambiar color según la intensidad del daño
        Color colorDaño = daño >= 20f ? colorDañoCritico : colorDañoNormal;
        
        StartCoroutine(EfectoDaño(colorDaño));
    }
    
    System.Collections.IEnumerator EfectoDaño(Color colorDaño)
    {
        spriteRenderer.color = colorDaño;
        yield return new WaitForSeconds(duracionEfectoDaño);
        spriteRenderer.color = colorOriginal;
    }
    
    System.Collections.IEnumerator EfectoCuracion()
    {
        spriteRenderer.color = Color.green;
        yield return new WaitForSeconds(duracionEfectoDaño);
        spriteRenderer.color = colorOriginal;
    }
    
    void ResetearEstadoDaño()
    {
        if (animator != null)
            animator.SetBool("EstaDañado", false);
    }
    
    void Morir()
    {
        if (estaMuerto) return;
        
        estaMuerto = true;
        Debug.Log("💀 El jugador ha muerto");
        
        // Activar animación de muerte
        if (animator != null)
        {
            animator.SetBool("EstaMuerto", true);
            animator.SetTrigger("Morir");
        }
        
        // Notificar muerte
        OnJugadorMuerto?.Invoke();
        
        // Desactivar controles del jugador
        var movimiento = GetComponent<MonoBehaviour>(); // Cambiar por el script de movimiento específico
        if (movimiento != null)
            movimiento.enabled = false;
    }
    
    public void Revivir()
    {
        estaMuerto = false;
        vidaActual = vidaMaxima;
        
        if (animator != null)
        {
            animator.SetBool("EstaMuerto", false);
            animator.SetBool("EstaDañado", false);
        }
        
        // Reactivar controles
        var movimiento = GetComponent<MonoBehaviour>();
        if (movimiento != null)
            movimiento.enabled = true;
        
        ActualizarUI();
        OnVidaCambiada?.Invoke(vidaActual);
        
        Debug.Log("✨ El jugador ha revivido");
    }
    
    void ActualizarUI()
    {
        // Actualizar barra de vida
        if (barraDeVida != null)
        {
            barraDeVida.value = vidaActual / vidaMaxima;
        }
        
        // Actualizar texto de vida
        if (textoVida != null)
        {
            textoVida.text = vidaActual.ToString("F0") + " / " + vidaMaxima.ToString("F0");
        }
    }
    
    // Método público para actualizar la UI externamente
    public void ActualizarUIPublica()
    {
        ActualizarUI();
    }
    
    // Se llama cuando el GameObject se activa
    void OnEnable()
    {
        // Actualizar UI cuando se activa este personaje
        if (Application.isPlaying)
        {
            ActualizarUI();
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
    
    public bool EstaVidaCompleta()
    {
        return vidaActual >= vidaMaxima;
    }
    
    public bool EstaEnPeligro()
    {
        return GetPorcentajeVida() <= 0.25f; // 25% o menos
    }
    
    // Método para debug en el editor
    void OnDrawGizmosSelected()
    {
        // Mostrar información de vida sobre el jugador
        if (Application.isPlaying)
        {
            Gizmos.color = estaMuerto ? Color.red : Color.green;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 2f, 0.3f);
        }
    }
}
