using UnityEngine;
using System.Collections;

public class BloqueDestructible : MonoBehaviour
{
    [Header("Configuración del Bloque")]
    public float vidaBloque = 1f;              // Cuántos golpes necesita para romperse
    public float vidaActual;
    
    [Header("Efectos Visuales")]
    public ParticleSystem particulasDestruction; // Partículas al romperse
    public GameObject efectoGolpe;               // Efecto visual del golpe
    public Color colorDañoNormal = Color.white;
    public Color colorDañoCritico = Color.red;
    public float duracionEfectoDaño = 0.1f;
    
    [Header("Audio")]
    public AudioClip sonidoGolpe;
    public AudioClip sonidoRomperse;
    public float volumenSonido = 1f;
    
    [Header("Drops/Recompensas")]
    public GameObject[] itemsDrop;             // Items que puede soltar
    public float probabilidadDrop = 80f;       // Probabilidad de soltar algo (0-100)
    public int cantidadMinDrop = 1;
    public int cantidadMaxDrop = 3;
    
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Color colorOriginal;
    private AudioSource audioSource;
    private Collider2D col;
    private bool estaRoto = false;
    
    // Eventos
    public System.Action<GameObject> OnBloqueGolpeado;
    public System.Action<GameObject> OnBloqueDestruido;

    void Start()
    {
        // Inicializar componentes
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        col = GetComponent<Collider2D>();
        
        if (spriteRenderer != null)
            colorOriginal = spriteRenderer.color;
        
        // Configurar AudioSource si no existe
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        // Inicializar vida
        vidaActual = vidaBloque;
        
        Debug.Log("🧱 Bloque inicializado - Vida: " + vidaActual + "/" + vidaBloque);
    }
    
    public void RecibirDaño(float cantidad)
    {
        if (estaRoto) return;
        
        // Reducir vida del bloque
        vidaActual -= cantidad;
        vidaActual = Mathf.Clamp(vidaActual, 0f, vidaBloque);
        
        Debug.Log("⛏️ Bloque golpeado - Vida restante: " + vidaActual + "/" + vidaBloque);
        
        // Efectos del golpe
        MostrarEfectoGolpe(cantidad);
        ReproducirSonidoGolpe();
        
        // Activar animación de golpe
        if (animator != null)
        {
            animator.SetTrigger("Golpeado");
            animator.SetFloat("VidaPorcentaje", vidaActual / vidaBloque);
        }
        
        // Notificar golpe
        OnBloqueGolpeado?.Invoke(gameObject);
        
        // Verificar si se rompe
        if (vidaActual <= 0)
        {
            RomperBloque();
        }
    }
    
    void MostrarEfectoGolpe(float daño)
    {
        // Instanciar efecto de golpe si está asignado
        if (efectoGolpe != null)
        {
            GameObject efecto = Instantiate(efectoGolpe, transform.position, Quaternion.identity);
            Destroy(efecto, 1f);
        }
        
        // Cambiar color temporalmente
        if (spriteRenderer != null)
        {
            Color colorDaño = daño >= vidaBloque * 0.5f ? colorDañoCritico : colorDañoNormal;
            StartCoroutine(EfectoDaño(colorDaño));
        }
    }
    
    System.Collections.IEnumerator EfectoDaño(Color colorDaño)
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = colorDaño;
            yield return new WaitForSeconds(duracionEfectoDaño);
            spriteRenderer.color = colorOriginal;
        }
    }
    
    void ReproducirSonidoGolpe()
    {
        if (audioSource != null && sonidoGolpe != null)
        {
            audioSource.PlayOneShot(sonidoGolpe, volumenSonido);
        }
    }
    
    void ReproducirSonidoRomperse()
    {
        if (audioSource != null && sonidoRomperse != null)
        {
            audioSource.PlayOneShot(sonidoRomperse, volumenSonido);
        }
    }
    
    void RomperBloque()
    {
        if (estaRoto) return;
        
        estaRoto = true;
        Debug.Log("💥 Bloque destruido: " + gameObject.name);
        
        // Reproducir sonido de romperse
        ReproducirSonidoRomperse();
        
        // Activar animación de destrucción
        if (animator != null)
        {
            animator.SetBool("EstaDestruido", true);
            animator.SetTrigger("Destruir");
        }
        
        // Generar partículas de destrucción
        if (particulasDestruction != null)
        {
            particulasDestruction.Play();
        }
        
        // Desactivar colisión inmediatamente
        if (col != null)
            col.enabled = false;
        
        // Generar drops/recompensas
        GenerarDrops();
        
        // Notificar destrucción
        OnBloqueDestruido?.Invoke(gameObject);
        
        // Destruir el bloque después de la animación
        float tiempoDestruccion = animator != null ? GetAnimationLength("Destruir") : 0.5f;
        StartCoroutine(DestruirDespuesDeTiempo(tiempoDestruccion));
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
                    Random.Range(-0.3f, 0.3f),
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
                        Random.Range(-2f, 2f),
                        Random.Range(1f, 3f)
                    );
                    rb.AddForce(fuerza, ForceMode2D.Impulse);
                }
            }
            
            Debug.Log("💎 Generados " + cantidad + " items del bloque");
        }
    }
    
    float GetAnimationLength(string animationName)
    {
        if (animator == null) return 0.5f;
        
        RuntimeAnimatorController ac = animator.runtimeAnimatorController;
        if (ac == null) return 0.5f;
        
        foreach (AnimationClip clip in ac.animationClips)
        {
            if (clip.name == animationName)
                return clip.length;
        }
        
        return 0.5f; // Valor por defecto
    }
    
    System.Collections.IEnumerator DestruirDespuesDeTiempo(float tiempo)
    {
        yield return new WaitForSeconds(tiempo);
        
        // Asegurar que las partículas terminen
        if (particulasDestruction != null && particulasDestruction.isPlaying)
        {
            particulasDestruction.Stop();
            yield return new WaitForSeconds(0.5f);
        }
        
        Destroy(gameObject);
    }
    
    // Método para reparar el bloque (útil para testing o mecánicas especiales)
    public void RepararBloque()
    {
        estaRoto = false;
        vidaActual = vidaBloque;
        
        if (col != null)
            col.enabled = true;
        
        if (animator != null)
        {
            animator.SetBool("EstaDestruido", false);
            animator.SetFloat("VidaPorcentaje", 1f);
        }
        
        if (spriteRenderer != null)
            spriteRenderer.color = colorOriginal;
        
        Debug.Log("🔧 Bloque reparado");
    }
    
    // Métodos públicos para obtener información
    public bool EstaDestruido()
    {
        return estaRoto;
    }
    
    public float GetPorcentajeVida()
    {
        return vidaActual / vidaBloque;
    }
    
    public bool EstaEnPeligro()
    {
        return GetPorcentajeVida() <= 0.3f; // 30% o menos
    }
    
    // Método para debug en el editor
    void OnDrawGizmosSelected()
    {
        // Mostrar información del bloque
        if (Application.isPlaying)
        {
            Gizmos.color = estaRoto ? Color.red : (EstaEnPeligro() ? Color.yellow : Color.green);
            Gizmos.DrawWireCube(transform.position, transform.localScale);
        }
    }
    
    // Método llamado por el sistema de minado
    public void SolicitarMinado(float fuerzaMinado)
    {
        if (!estaRoto)
        {
            RecibirDaño(fuerzaMinado);
        }
    }
}