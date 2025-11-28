using UnityEngine;
using UnityEngine.UI;

public class PlayerUpgrade : MonoBehaviour
{
    [Header("Referencias")]
    public PlayerStats statsBase;
    public PlayerLevel sistemaLevel;
    public Canvas panelMejoras;
    public Text textoNivel;
    public Text textoPuntosDisponibles;
    
    [Header("Botones de Mejora")]
    public Button botonFuerza;
    public Button botonVelocidad;
    public Button botonVida;
    public Button botonAtaque;
    
    [Header("Textos de Stats")]
    public Text textoFuerza;
    public Text textoVelocidad;
    public Text textoVida;
    public Text textoAtaque;
    
    [Header("Configuración")]
    public int costoPorMejora = 1;
    
    // Stats mejorados (los que realmente se usan)
    [System.NonSerialized]
    public PlayerStats statsMejorados;
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // Aquí puedes agregar más tipos de mejoras:
    // public Button botonDefensa;
    // public Button botonSuerte;
    // public Button botonRegeneracion;
    // public Text textoDefensa;
    // public Text textoSuerte;
    // public Text textoRegeneracion;
    // 
    // Sistema de árboles de talentos:
    // public TalentTree arbolTalentos;
    // public bool[] talentosDesbloqueados;
    // =====================================
    
    bool panelAbierto = false;

    void Start()
    {
        // Inicializar stats mejorados como copia de los base
        statsMejorados = statsBase.Copiar();
        
        // Configurar panel de mejoras
        if (panelMejoras != null)
            panelMejoras.gameObject.SetActive(false);
        
        // Configurar botones
        ConfigurarBotones();
        
        // Suscribirse a eventos del sistema de level
        if (sistemaLevel != null)
        {
            sistemaLevel.OnPuntosHabilidadGanados += OnPuntosGanados;
        }
        
        ActualizarUI();
        
        Debug.Log("⚡ Sistema de mejoras inicializado");
    }
    
    void Update()
    {
        // Abrir/cerrar panel con T
        if (Input.GetKeyDown(KeyCode.T))
        {
            TogglePanel();
        }
        
        // Cerrar panel con Escape
        if (Input.GetKeyDown(KeyCode.Escape) && panelAbierto)
        {
            CerrarPanel();
        }
    }
    
    void ConfigurarBotones()
    {
        // Configurar eventos de los botones
        if (botonFuerza != null)
            botonFuerza.onClick.AddListener(() => MejorarStat("fuerza"));
        
        if (botonVelocidad != null)
            botonVelocidad.onClick.AddListener(() => MejorarStat("velocidad"));
        
        if (botonVida != null)
            botonVida.onClick.AddListener(() => MejorarStat("vida"));
        
        if (botonAtaque != null)
            botonAtaque.onClick.AddListener(() => MejorarStat("ataque"));
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Configurar botones adicionales:
        // if (botonDefensa != null)
        //     botonDefensa.onClick.AddListener(() => MejorarStat("defensa"));
        // =====================================
    }
    
    void TogglePanel()
    {
        panelAbierto = !panelAbierto;
        
        if (panelMejoras != null)
            panelMejoras.gameObject.SetActive(panelAbierto);
        
        if (panelAbierto)
        {
            ActualizarUI();
            Time.timeScale = 0f; // Pausar juego
            Debug.Log("📋 Panel de mejoras abierto");
        }
        else
        {
            Time.timeScale = 1f; // Reanudar juego
            Debug.Log("📋 Panel de mejoras cerrado");
        }
    }
    
    void CerrarPanel()
    {
        panelAbierto = false;
        if (panelMejoras != null)
            panelMejoras.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
    
    void MejorarStat(string tipoStat)
    {
        // Verificar si tiene puntos disponibles
        if (sistemaLevel == null || sistemaLevel.puntosHabilidadDisponibles < costoPorMejora)
        {
            Debug.Log("❌ No tienes suficientes puntos de habilidad");
            return;
        }
        
        // Aplicar mejora según el tipo
        switch (tipoStat.ToLower())
        {
            case "fuerza":
                if (EsPersonajeMina())
                    statsMejorados.fuerzaMinado += 0.5f; // Mejora minado para personaje Pico
                else
                    statsMejorados.fuerzaAtaque += 2f;   // Mejora ataque para personaje Espada
                break;
                
            case "velocidad":
                statsMejorados.velocidadMovimiento += 0.3f;
                break;
                
            case "vida":
                statsMejorados.vidaMaxima += 15f;
                // También actualizar vida actual del componente PlayerVida
                PlayerVida vida = GetComponent<PlayerVida>();
                if (vida != null && vida.vidaActual == vida.vidaMaxima - 15f)
                {
                    vida.vidaActual = statsMejorados.vidaMaxima; // Curación completa al mejorar vida
                }
                break;
                
            case "ataque":
                statsMejorados.velocidadAtaque += 0.1f;
                statsMejorados.rangoAtaque += 0.1f;
                break;
                
            // ===== ÁREA PARA FUTURAS MEJORAS =====
            // case "defensa":
            //     statsMejorados.defensa += 1f;
            //     break;
            // case "suerte":
            //     statsMejorados.suerte += 0.2f;
            //     break;
            // =====================================
                
            default:
                Debug.LogError("Tipo de stat desconocido: " + tipoStat);
                return;
        }
        
        // Gastar puntos de habilidad
        sistemaLevel.puntosHabilidadDisponibles -= costoPorMejora;
        
        // Aplicar mejoras a los componentes correspondientes
        AplicarMejoras();
        
        // Actualizar UI
        ActualizarUI();
        
        Debug.Log($"⬆️ {tipoStat} mejorado! Puntos restantes: {sistemaLevel.puntosHabilidadDisponibles}");
    }
    
    void AplicarMejoras()
    {
        // Aplicar mejoras al componente de vida
        PlayerVida vida = GetComponent<PlayerVida>();
        if (vida != null)
        {
            vida.vidaMaxima = statsMejorados.vidaMaxima;
        }
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Aplicar mejoras a otros componentes:
        // PlayerMovement movimiento = GetComponent<PlayerMovement>();
        // if (movimiento != null)
        //     movimiento.velocidad = statsMejorados.velocidadMovimiento;
        // 
        // PlayerAttack ataque = GetComponent<PlayerAttack>();
        // if (ataque != null)
        // {
        //     ataque.daño = statsMejorados.fuerzaAtaque;
        //     ataque.rangoAtaque = statsMejorados.rangoAtaque;
        // }
        // =====================================
    }
    
    void ActualizarUI()
    {
        if (sistemaLevel != null)
        {
            // Actualizar información general
            if (textoNivel != null)
                textoNivel.text = $"Nivel: {sistemaLevel.nivelActual}";
            
            if (textoPuntosDisponibles != null)
                textoPuntosDisponibles.text = $"Puntos: {sistemaLevel.puntosHabilidadDisponibles}";
        }
        
        // Actualizar stats mostrados
        if (textoFuerza != null)
        {
            string tipoFuerza = EsPersonajeMina() ? "Minado" : "Ataque";
            float valorFuerza = EsPersonajeMina() ? statsMejorados.fuerzaMinado : statsMejorados.fuerzaAtaque;
            textoFuerza.text = $"{tipoFuerza}: {valorFuerza:F1}";
        }
        
        if (textoVelocidad != null)
            textoVelocidad.text = $"Velocidad: {statsMejorados.velocidadMovimiento:F1}";
        
        if (textoVida != null)
            textoVida.text = $"Vida Máx: {statsMejorados.vidaMaxima:F0}";
        
        if (textoAtaque != null)
            textoAtaque.text = $"Vel. Ataque: {statsMejorados.velocidadAtaque:F1}";
        
        // Actualizar estado de botones
        bool tienePuntos = sistemaLevel != null && sistemaLevel.puntosHabilidadDisponibles >= costoPorMejora;
        
        if (botonFuerza != null) botonFuerza.interactable = tienePuntos;
        if (botonVelocidad != null) botonVelocidad.interactable = tienePuntos;
        if (botonVida != null) botonVida.interactable = tienePuntos;
        if (botonAtaque != null) botonAtaque.interactable = tienePuntos;
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Actualizar botones adicionales:
        // if (botonDefensa != null) botonDefensa.interactable = tienePuntos;
        // =====================================
    }
    
    bool EsPersonajeMina()
    {
        // Detectar si es el personaje con pico
        return GetComponent<PlayerMine>() != null;
    }
    
    void OnPuntosGanados(int puntosNuevos)
    {
        Debug.Log($"🎯 Puntos de habilidad disponibles: {puntosNuevos}");
        ActualizarUI();
    }
    
    // Métodos públicos para obtener stats
    public float GetFuerzaAtaque()
    {
        return statsMejorados.fuerzaAtaque;
    }
    
    public float GetFuerzaMinado()
    {
        return statsMejorados.fuerzaMinado;
    }
    
    public float GetVelocidadMovimiento()
    {
        return statsMejorados.velocidadMovimiento;
    }
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public void GuardarProgreso()
    // {
    //     // Guardar stats en PlayerPrefs o archivo
    // }
    // 
    // public void CargarProgreso()
    // {
    //     // Cargar stats guardados
    // }
    // 
    // public void ResetearStats()
    // {
    //     // Resetear a stats base con confirmación
    // }
    // =====================================
    
    void OnDestroy()
    {
        // Limpiar eventos
        if (sistemaLevel != null)
        {
            sistemaLevel.OnPuntosHabilidadGanados -= OnPuntosGanados;
        }
        
        // Asegurar que el tiempo se reanude
        Time.timeScale = 1f;
    }
}