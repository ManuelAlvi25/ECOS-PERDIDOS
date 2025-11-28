using UnityEngine;
using UnityEngine.UI;

public class Dialogo : MonoBehaviour
{
    [Header("Configuración del NPC")]
    public DialogoData dialogoPrincipal; // Datos del diálogo configurables desde el inspector
    
    [Header("Interacción")]
    public KeyCode teclaInteraccion = KeyCode.E;
    public float rangoInteraccion = 2f;
    public LayerMask jugadorLayer;
    
    [Header("Indicador Visual")]
    public GameObject indicadorInteraccion; // Icono "E" o "!" sobre el NPC
    public float alturaIndicador = 1.5f;
    public bool crearIndicadorAutomatico = true; // Crear uno si no hay asignado
    
    [Header("Audio")]
    public AudioClip sonidoInteraccion;
    public AudioClip sonidoDialogo;
    
    private bool jugadorEnRango = false;
    private Transform jugadorActual = null;
    private DialogoManager dialogoManager;
    private AudioSource audioSource;
    private TextMesh indicadorTexto; // Usar TextMesh en lugar de Canvas
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public DialogoData[] dialogosAdicionales; // Múltiples diálogos según progreso
    // public int indiceDialogoActual = 0;       // Qué diálogo mostrar
    // public bool dialogoCompletado = false;    // Si ya habló con el jugador
    // public Quest questAsociada;               // Quest relacionada con este NPC
    // public GameObject efectoInteraccion;      // Partículas al interactuar
    // public Animator npcAnimator;              // Animaciones del NPC
    // =====================================

    void Start()
    {
        // Obtener referencia al DialogoManager
        dialogoManager = FindFirstObjectByType<DialogoManager>();
        if (dialogoManager == null)
        {
            Debug.LogError("❌ No se encontró DialogoManager en la escena. Agrega uno para que los diálogos funcionen.");
        }
        
        // Configurar AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        // Configurar indicador
        if (indicadorInteraccion != null)
        {
            indicadorInteraccion.SetActive(false);
        }
        else if (crearIndicadorAutomatico)
        {
            // Crear indicador simple si no hay uno asignado
            CrearIndicadorSimple();
        }
        
        Debug.Log($"💬 NPC '{dialogoPrincipal.nombreNPC}' inicializado con {dialogoPrincipal.GetTotalLineas()} líneas de diálogo");
    }

    void Update()
    {
        // Detectar jugador en rango
        DetectarJugador();
        
        // Solo permitir iniciar diálogo si NO hay un diálogo activo
        if (jugadorEnRango && Input.GetKeyDown(teclaInteraccion))
        {
            // Verificar que no haya un diálogo activo
            if (dialogoManager != null && !dialogoManager.EstaEnDialogo())
            {
                IniciarDialogo();
            }
        }
        
        // Mantener el indicador mirando a la cámara (Billboard effect) SOLO si está visible
        if (indicadorInteraccion != null && indicadorInteraccion.activeSelf && Camera.main != null)
        {
            ActualizarBillboard();
        }
    }
    
    void LateUpdate()
    {
        // Actualizar billboard en LateUpdate también para mayor estabilidad
        if (indicadorInteraccion != null && indicadorInteraccion.activeSelf && Camera.main != null)
        {
            ActualizarBillboard();
        }
    }
    
    void ActualizarBillboard()
    {
        // Verificar que la cámara y el indicador existan
        if (Camera.main == null || indicadorInteraccion == null) return;
        
        try
        {
            // Hacer que el indicador siempre mire a la cámara
            Vector3 dirCamara = Camera.main.transform.position - indicadorInteraccion.transform.position;
            
            // Verificar que la distancia no sea cero
            if (dirCamara.sqrMagnitude > 0.001f)
            {
                indicadorInteraccion.transform.rotation = Quaternion.LookRotation(dirCamara);
            }
        }
        catch (System.Exception)
        {
            // Ignorar errores de frustum silenciosamente
        }
    }
    
    void DetectarJugador()
    {
        // Buscar jugadores en rango
        Collider2D[] jugadores = Physics2D.OverlapCircleAll(transform.position, rangoInteraccion, jugadorLayer);
        
        bool jugadorCercaAhora = false;
        
        foreach (Collider2D jugador in jugadores)
        {
            if (jugador.gameObject.activeInHierarchy)
            {
                jugadorCercaAhora = true;
                jugadorActual = jugador.transform;
                break;
            }
        }
        
        // Actualizar estado
        if (jugadorCercaAhora && !jugadorEnRango)
        {
            // Jugador entró en rango
            jugadorEnRango = true;
            MostrarIndicador(true);
        }
        else if (!jugadorCercaAhora && jugadorEnRango)
        {
            // Jugador salió de rango
            jugadorEnRango = false;
            jugadorActual = null;
            MostrarIndicador(false);
        }
    }
    
    void IniciarDialogo()
    {
        if (dialogoManager == null) return;
        if (dialogoPrincipal == null || dialogoPrincipal.GetTotalLineas() == 0)
        {
            Debug.LogWarning("⚠️ Este NPC no tiene diálogos configurados");
            return;
        }
        
        // Reproducir sonido de interacción
        if (sonidoInteraccion != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoInteraccion);
        }
        
        // Iniciar diálogo en el manager
        dialogoManager.IniciarDialogo(dialogoPrincipal);
        
        // Ocultar indicador mientras habla
        MostrarIndicador(false);
        
        Debug.Log($"💬 Iniciando diálogo con {dialogoPrincipal.nombreNPC}");
    }
    
    void MostrarIndicador(bool mostrar)
    {
        if (indicadorInteraccion != null)
        {
            indicadorInteraccion.SetActive(mostrar && !dialogoManager.EstaEnDialogo());
        }
    }
    
    void CrearIndicadorSimple()
    {
        // Crear un indicador usando TextMesh (más simple y confiable)
        GameObject indicador = new GameObject("IndicadorInteraccion");
        indicador.transform.SetParent(transform);
        indicador.transform.localPosition = Vector3.up * alturaIndicador;
        indicador.transform.localScale = Vector3.one * 0.1f; // Escala pequeña para que se vea bien
        
        // Agregar TextMesh
        indicadorTexto = indicador.AddComponent<TextMesh>();
        indicadorTexto.text = $"[{teclaInteraccion}]";
        indicadorTexto.fontSize = 50;
        indicadorTexto.color = Color.yellow;
        indicadorTexto.anchor = TextAnchor.MiddleCenter;
        indicadorTexto.alignment = TextAlignment.Center;
        
        // Agregar MeshRenderer para que se vea
        MeshRenderer renderer = indicador.GetComponent<MeshRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 100; // Asegurar que se vea encima de todo
        }
        
        indicadorInteraccion = indicador;
        indicadorInteraccion.SetActive(false);
        
        Debug.Log($"✅ Indicador creado automáticamente para {dialogoPrincipal.nombreNPC}");
    }
    
    // Método público para cuando el diálogo termina
    public void OnDialogoTerminado()
    {
        // Volver a mostrar el indicador si el jugador sigue en rango
        if (jugadorEnRango)
        {
            MostrarIndicador(true);
        }
    }
    
    // Método público para obtener información
    public bool EstaJugadorEnRango()
    {
        return jugadorEnRango;
    }
    
    public string GetNombreNPC()
    {
        return dialogoPrincipal != null ? dialogoPrincipal.nombreNPC : "NPC";
    }
    
    // Limpiar cuando se desactiva
    void OnDisable()
    {
        if (indicadorInteraccion != null)
        {
            indicadorInteraccion.SetActive(false);
        }
    }
    
    // Gizmos para visualizar rango en el editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoInteraccion);
        
        // Mostrar posición del indicador
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * alturaIndicador, 0.2f);
    }
}
