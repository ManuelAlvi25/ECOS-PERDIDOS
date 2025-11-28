using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class DialogoManager : MonoBehaviour
{
    [Header("Referencias UI")]
    public GameObject panelDialogo;          // Panel que contiene todo el diálogo
    public TextMeshProUGUI textoNombreNPC;              // Texto del nombre del NPC
    public TextMeshProUGUI textoDialogo;                // Texto del diálogo
    public Image iconoNPC;                   // Imagen del NPC (opcional)
    public GameObject indicadorContinuar;    // Indicador de "presiona para continuar"
    
    [Header("Configuración")]
    public KeyCode teclaContinuar = KeyCode.E;
    public KeyCode teclaSaltar = KeyCode.Space;
    public float velocidadTexto = 0.05f;     // Velocidad del efecto typewriter
    public bool usarEfectoTypewriter = true;
    
    [Header("Control del Jugador")]
    public bool congelarJugadorDuranteDialogo = true; // Desactiva movimiento del jugador durante diálogo
    
    [Header("Audio")]
    public AudioClip sonidoTexto;            // Sonido por cada letra (opcional)
    public AudioClip sonidoCambioLinea;
    
    private DialogoData dialogoActual;
    private int indiceLineaActual = 0;
    private bool estaEscribiendoTexto = false;
    private bool dialogoActivo = false;
    private AudioSource audioSource;
    private Coroutine coroutinaEscribir;
    private GameObject jugadorActual;
    private MonoBehaviour[] scriptsJugadorDesactivados; // Scripts desactivados temporalmente
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public Animator panelAnimator;           // Animaciones del panel
    // public Button[] botonesRespuesta;        // Botones para opciones de respuesta
    // public GameObject panelOpciones;         // Panel de opciones del jugador
    // public Text textoHistorial;              // Historial de conversación
    // public Slider sliderVelocidad;           // Control de velocidad de texto
    // public bool pausarJuego = true;          // Pausar el juego durante diálogo
    // =====================================

    void Start()
    {
        // Configurar AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        // Ocultar panel al inicio
        if (panelDialogo != null)
            panelDialogo.SetActive(false);
        
        if (indicadorContinuar != null)
            indicadorContinuar.SetActive(false);
        
        Debug.Log("💬 DialogoManager inicializado");
    }

    void Update()
    {
        if (!dialogoActivo) return;
        
        // Si está escribiendo y presiona espacio, completar texto inmediatamente
        if (estaEscribiendoTexto && Input.GetKeyDown(teclaSaltar))
        {
            CompletarTextoInmediato();
        }
        // Si terminó de escribir y presiona E, continuar al siguiente diálogo
        else if (!estaEscribiendoTexto && Input.GetKeyDown(teclaContinuar))
        {
            MostrarSiguienteLinea();
        }
    }
    
    public void IniciarDialogo(DialogoData dialogo)
    {
        if (dialogo == null || dialogo.GetTotalLineas() == 0)
        {
            Debug.LogWarning("⚠️ Intento de iniciar diálogo vacío o nulo");
            return;
        }
        
        dialogoActual = dialogo;
        indiceLineaActual = 0;
        dialogoActivo = true;
        
        // Congelar jugador si está habilitado
        if (congelarJugadorDuranteDialogo)
        {
            CongelarJugador();
        }
        
        // Mostrar panel
        if (panelDialogo != null)
            panelDialogo.SetActive(true);
        
        // Configurar nombre del NPC
        if (textoNombreNPC != null)
        {
            textoNombreNPC.text = dialogo.nombreNPC;
            textoNombreNPC.color = dialogo.colorNombreNPC;
        }
        
        // Configurar icono del NPC
        if (iconoNPC != null && dialogo.iconoNPC != null)
        {
            iconoNPC.sprite = dialogo.iconoNPC;
            iconoNPC.enabled = true;
        }
        else if (iconoNPC != null)
        {
            iconoNPC.enabled = false;
        }
        
        // Mostrar primera línea
        MostrarLinea(dialogoActual.GetLinea(0));
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Pausar el juego:
        // if (pausarJuego)
        //     Time.timeScale = 0f;
        // 
        // Animación de entrada del panel:
        // if (panelAnimator != null)
        //     panelAnimator.SetTrigger("Abrir");
        // =====================================
        
        Debug.Log($"💬 Diálogo iniciado: {dialogo.nombreNPC} ({dialogo.GetTotalLineas()} líneas)");
    }
    
    void MostrarLinea(string linea)
    {
        if (textoDialogo == null) return;
        
        // Detener corrutina anterior si existe
        if (coroutinaEscribir != null)
        {
            StopCoroutine(coroutinaEscribir);
        }
        
        // Ocultar indicador mientras escribe
        if (indicadorContinuar != null)
            indicadorContinuar.SetActive(false);
        
        if (usarEfectoTypewriter)
        {
            coroutinaEscribir = StartCoroutine(EscribirTextoProgresivo(linea));
        }
        else
        {
            textoDialogo.text = linea;
            estaEscribiendoTexto = false;
            MostrarIndicadorContinuar();
        }
    }
    
    IEnumerator EscribirTextoProgresivo(string linea)
    {
        estaEscribiendoTexto = true;
        textoDialogo.text = "";
        
        foreach (char letra in linea)
        {
            textoDialogo.text += letra;
            
            // Sonido de texto (opcional)
            if (sonidoTexto != null && audioSource != null)
            {
                audioSource.PlayOneShot(sonidoTexto, 0.1f);
            }
            
            yield return new WaitForSeconds(velocidadTexto);
        }
        
        estaEscribiendoTexto = false;
        MostrarIndicadorContinuar();
    }
    
    void CompletarTextoInmediato()
    {
        if (coroutinaEscribir != null)
        {
            StopCoroutine(coroutinaEscribir);
        }
        
        textoDialogo.text = dialogoActual.GetLinea(indiceLineaActual);
        estaEscribiendoTexto = false;
        MostrarIndicadorContinuar();
    }
    
    void MostrarIndicadorContinuar()
    {
        if (indicadorContinuar != null)
            indicadorContinuar.SetActive(true);
    }
    
    void MostrarSiguienteLinea()
    {
        indiceLineaActual++;
        
        // Reproducir sonido de cambio de línea
        if (sonidoCambioLinea != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoCambioLinea);
        }
        
        // Verificar si hay más líneas
        if (indiceLineaActual < dialogoActual.GetTotalLineas())
        {
            MostrarLinea(dialogoActual.GetLinea(indiceLineaActual));
        }
        else
        {
            // Diálogo terminado
            TerminarDialogo();
        }
    }
    
    void TerminarDialogo()
    {
        dialogoActivo = false;
        
        // Descongelar jugador
        if (congelarJugadorDuranteDialogo)
        {
            DescongelarJugador();
        }
        
        // Ocultar panel
        if (panelDialogo != null)
            panelDialogo.SetActive(false);
        
        if (indicadorContinuar != null)
            indicadorContinuar.SetActive(false);
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Reanudar el juego:
        // if (pausarJuego)
        //     Time.timeScale = 1f;
        // 
        // Animación de salida del panel:
        // if (panelAnimator != null)
        //     panelAnimator.SetTrigger("Cerrar");
        // 
        // Notificar al NPC que terminó:
        // FindObjectOfType<Dialogo>()?.OnDialogoTerminado();
        // =====================================
        
        Debug.Log("💬 Diálogo terminado");
    }
    
    // Métodos públicos
    public bool EstaEnDialogo()
    {
        return dialogoActivo;
    }
    
    public void CerrarDialogoForzado()
    {
        if (dialogoActivo)
        {
            TerminarDialogo();
        }
    }
    
    public void SetVelocidadTexto(float velocidad)
    {
        velocidadTexto = Mathf.Max(0.01f, velocidad);
    }
    
    void CongelarJugador()
    {
        // Buscar el jugador activo
        CharacterSwitch characterSwitch = FindFirstObjectByType<CharacterSwitch>();
        if (characterSwitch != null)
        {
            if (characterSwitch.playerEspada.activeInHierarchy)
                jugadorActual = characterSwitch.playerEspada;
            else if (characterSwitch.playerPico.activeInHierarchy)
                jugadorActual = characterSwitch.playerPico;
        }
        
        if (jugadorActual == null) return;
        
        // Desactivar scripts de movimiento y control del jugador
        MonoBehaviour[] todosLosScripts = jugadorActual.GetComponents<MonoBehaviour>();
        System.Collections.Generic.List<MonoBehaviour> scriptsADesactivar = new System.Collections.Generic.List<MonoBehaviour>();
        
        foreach (MonoBehaviour script in todosLosScripts)
        {
            // Desactivar scripts comunes de movimiento (agrega los nombres de tus scripts aquí)
            string nombreScript = script.GetType().Name;
            if (nombreScript.Contains("Movement") || 
                nombreScript.Contains("Movimiento") || 
                nombreScript.Contains("Controller") || 
                nombreScript.Contains("Input") ||
                nombreScript == "PlayerSword" ||
                nombreScript == "PlayerMine" ||
                (nombreScript.Contains("Player") && !nombreScript.Contains("Vida") && !nombreScript.Contains("Stats") && !nombreScript.Contains("Level") && !nombreScript.Contains("Upgrade")))
            {
                if (script.enabled)
                {
                    scriptsADesactivar.Add(script);
                    script.enabled = false;
                }
            }
        }
        
        scriptsJugadorDesactivados = scriptsADesactivar.ToArray();
        
        // Detener el Rigidbody2D si existe
        Rigidbody2D rb = jugadorActual.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        
        Debug.Log($"🔒 Jugador congelado durante diálogo ({scriptsJugadorDesactivados.Length} scripts desactivados)");
    }
    
    void DescongelarJugador()
    {
        if (jugadorActual == null || scriptsJugadorDesactivados == null) return;
        
        // Reactivar todos los scripts que fueron desactivados
        foreach (MonoBehaviour script in scriptsJugadorDesactivados)
        {
            if (script != null)
            {
                script.enabled = true;
            }
        }
        
        Debug.Log($"🔓 Jugador descongelado ({scriptsJugadorDesactivados.Length} scripts reactivados)");
        
        // Limpiar referencias
        scriptsJugadorDesactivados = null;
        jugadorActual = null;
    }
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public void MostrarOpciones(string[] opciones)
    // {
    //     // Mostrar opciones de respuesta del jugador
    //     if (panelOpciones != null && botonesRespuesta != null)
    //     {
    //         panelOpciones.SetActive(true);
    //         for (int i = 0; i < opciones.Length && i < botonesRespuesta.Length; i++)
    //         {
    //             botonesRespuesta[i].GetComponentInChildren<Text>().text = opciones[i];
    //             botonesRespuesta[i].gameObject.SetActive(true);
    //         }
    //     }
    // }
    // 
    // public void SeleccionarOpcion(int indice)
    // {
    //     // Manejar la opción seleccionada por el jugador
    //     Debug.Log($"Opción seleccionada: {indice}");
    //     // Continuar con diálogo ramificado o ejecutar evento
    // }
    // =====================================
}