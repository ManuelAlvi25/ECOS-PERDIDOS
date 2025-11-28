using UnityEngine;
using UnityEngine.UI;

public class ExperienceUI : MonoBehaviour
{
    [Header("UI de Experiencia")]
    public Slider barraExperiencia;
    public Text textoNivel;
    public Text textoExperiencia;
    public Text textoPuntosDisponibles;
    
    [Header("Notificaciones")]
    public GameObject panelNotificacion;
    public Text textoNotificacion;
    
    private PlayerLevel playerLevel;
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public Image iconoPersonaje;
    // public Text textoEstadisticas;
    // public AnimationCurve curvaAnimacion;
    // public AudioClip sonidoSubirNivel;
    // =====================================

    void Start()
    {
        // Buscar el sistema de level en el personaje activo
        // Nota: Este script debe estar en un GameObject UI, no en el personaje
        BuscarSistemaLevel();
        
        if (panelNotificacion != null)
            panelNotificacion.SetActive(false);
    }
    
    void BuscarSistemaLevel()
    {
        // Buscar en el CharacterSwitch para encontrar el personaje activo
        CharacterSwitch characterSwitch = FindFirstObjectByType<CharacterSwitch>();
        if (characterSwitch != null)
        {
            // Obtener el personaje actual
            GameObject personajeActivo = null;
            if (characterSwitch.playerEspada.activeInHierarchy)
                personajeActivo = characterSwitch.playerEspada;
            else if (characterSwitch.playerPico.activeInHierarchy)
                personajeActivo = characterSwitch.playerPico;
            
            if (personajeActivo != null)
            {
                playerLevel = personajeActivo.GetComponent<PlayerLevel>();
                if (playerLevel != null)
                {
                    // Suscribirse a eventos
                    playerLevel.OnExperienciaGanada += ActualizarExperiencia;
                    playerLevel.OnNivelSubido += MostrarNivelSubido;
                    playerLevel.OnPuntosHabilidadGanados += ActualizarPuntos;
                    
                    // Actualizar UI inicial
                    ActualizarUI();
                }
            }
        }
    }
    
    void Update()
    {
        // Verificar si cambió el personaje activo
        if (playerLevel == null)
        {
            BuscarSistemaLevel();
        }
        else
        {
            // Verificar si el personaje actual sigue activo
            if (!playerLevel.gameObject.activeInHierarchy)
            {
                DesuscribirEventos();
                BuscarSistemaLevel();
            }
        }
    }
    
    void ActualizarExperiencia(int actual, int maxima)
    {
        ActualizarUI();
    }
    
    void MostrarNivelSubido(int nuevoNivel)
    {
        ActualizarUI();
        MostrarNotificacion($"¡NIVEL {nuevoNivel}!");
    }
    
    void ActualizarPuntos(int puntosDisponibles)
    {
        ActualizarUI();
        if (puntosDisponibles > 0)
        {
            MostrarNotificacion($"¡+{playerLevel.puntosHabilidadPorNivel} Puntos de Habilidad!\nPresiona T para mejorar");
        }
    }
    
    void ActualizarUI()
    {
        if (playerLevel == null) return;
        
        // Actualizar barra de experiencia
        if (barraExperiencia != null)
        {
            barraExperiencia.value = playerLevel.GetPorcentajeExperiencia();
        }
        
        // Actualizar texto de nivel
        if (textoNivel != null)
        {
            textoNivel.text = $"Nivel {playerLevel.nivelActual}";
        }
        
        // Actualizar texto de experiencia
        if (textoExperiencia != null)
        {
            textoExperiencia.text = $"{playerLevel.experienciaActual} / {playerLevel.experienciaMaxima} XP";
        }
        
        // Actualizar puntos disponibles
        if (textoPuntosDisponibles != null)
        {
            textoPuntosDisponibles.text = $"Puntos: {playerLevel.puntosHabilidadDisponibles}";
            
            // Cambiar color si hay puntos disponibles
            textoPuntosDisponibles.color = playerLevel.TienePuntosHabilidad() ? Color.yellow : Color.white;
        }
    }
    
    void MostrarNotificacion(string mensaje)
    {
        if (panelNotificacion != null && textoNotificacion != null)
        {
            textoNotificacion.text = mensaje;
            panelNotificacion.SetActive(true);
            
            // ===== ÁREA PARA FUTURAS MEJORAS =====
            // Añadir animaciones:
            // StartCoroutine(AnimarNotificacion());
            // 
            // Reproducir sonido:
            // if (sonidoSubirNivel != null)
            //     AudioSource.PlayClipAtPoint(sonidoSubirNivel, Camera.main.transform.position);
            // =====================================
            
            // Ocultar después de 3 segundos
            Invoke(nameof(OcultarNotificacion), 3f);
        }
    }
    
    void OcultarNotificacion()
    {
        if (panelNotificacion != null)
            panelNotificacion.SetActive(false);
    }
    
    void DesuscribirEventos()
    {
        if (playerLevel != null)
        {
            playerLevel.OnExperienciaGanada -= ActualizarExperiencia;
            playerLevel.OnNivelSubido -= MostrarNivelSubido;
            playerLevel.OnPuntosHabilidadGanados -= ActualizarPuntos;
        }
    }
    
    void OnDestroy()
    {
        DesuscribirEventos();
    }
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // System.Collections.IEnumerator AnimarNotificacion()
    // {
    //     // Animación de aparición con escalado y fade
    //     float tiempo = 0f;
    //     Vector3 escalaInicial = Vector3.zero;
    //     Vector3 escalaFinal = Vector3.one;
    //     
    //     while (tiempo < 0.5f)
    //     {
    //         tiempo += Time.unscaledDeltaTime;
    //         float progreso = curvaAnimacion.Evaluate(tiempo / 0.5f);
    //         panelNotificacion.transform.localScale = Vector3.Lerp(escalaInicial, escalaFinal, progreso);
    //         yield return null;
    //     }
    // }
    // =====================================
}