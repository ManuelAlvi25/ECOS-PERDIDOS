using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Configuración de Jugadores")]
    public Transform playerEspada;      // Jugador con espada
    public Transform playerPico;        // Jugador con pico
    
    [Header("Configuración de Cámara")]
    public Transform background;        // Fondo del nivel
    public Vector3 offset = new Vector3(0f, 2f, -10f); // Ajuste de cámara
    public float smoothSpeed = 5f;      // Suavizado (se recomienda un valor más alto)
    
    [Header("Detección Automática (Opcional)")]
    public bool usarDeteccionAutomatica = true; // Si está activo, busca automáticamente el CharacterSwitch
    
    private Transform currentPlayer;    // Jugador actual que se está siguiendo
    private CharacterSwitch characterSwitch; // Referencia al sistema de cambio de personajes
    private float minX, maxX, minY, maxY; // Límites de la cámara
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public float shakeIntensity = 0f;     // Intensidad de shake de cámara
    // public float shakeDuration = 0f;      // Duración del shake
    // public Vector3 offsetEspada = new Vector3(0f, 2f, -10f);  // Offset específico para espada
    // public Vector3 offsetPico = new Vector3(0f, 1.5f, -10f);  // Offset específico para pico
    // public float zoomEspada = 5f;         // Zoom para modo espada
    // public float zoomPico = 6f;           // Zoom para modo pico
    // =====================================

    void Start()
    {
        // Inicializar detección de jugadores
        InicializarSeguimientoJugador();
        
        // Configurar límites de cámara
        ConfigurarLimitesCamara();
        
        Debug.Log("📷 Sistema de cámara inicializado");
    }
    
    void InicializarSeguimientoJugador()
    {
        if (usarDeteccionAutomatica)
        {
            // Buscar el CharacterSwitch automáticamente
            characterSwitch = FindFirstObjectByType<CharacterSwitch>();
            if (characterSwitch != null)
            {
                playerEspada = characterSwitch.playerEspada?.transform;
                playerPico = characterSwitch.playerPico?.transform;
                Debug.Log("🔍 CharacterSwitch detectado automáticamente");
            }
            else
            {
                Debug.LogWarning("⚠️ No se encontró CharacterSwitch. Asegúrate de que esté en la escena.");
            }
        }
        
        // Determinar jugador actual
        DeterminarJugadorActual();
        
        // Verificar que tenemos al menos un jugador
        if (currentPlayer == null)
        {
            Debug.LogError("❌ No se encontró ningún jugador activo. Asigna los jugadores manualmente en el inspector.");
            enabled = false;
            return;
        }
        
        Debug.Log($"📷 Siguiendo a: {currentPlayer.name}");
    }
    
    void DeterminarJugadorActual()
    {
        // Determinar cuál jugador está activo
        if (playerEspada != null && playerEspada.gameObject.activeInHierarchy)
        {
            currentPlayer = playerEspada;
        }
        else if (playerPico != null && playerPico.gameObject.activeInHierarchy)
        {
            currentPlayer = playerPico;
        }
        else if (playerEspada != null)
        {
            currentPlayer = playerEspada; // Fallback al primero disponible
        }
        else if (playerPico != null)
        {
            currentPlayer = playerPico; // Fallback al segundo disponible
        }
    }
    
    void ConfigurarLimitesCamara()
    {
        if (background == null)
        {
            Debug.LogWarning("⚠️ La referencia del fondo no está asignada. Los límites de cámara no funcionarán.");
            return;
        }

        SpriteRenderer bg = background.GetComponent<SpriteRenderer>();
        if (bg == null)
        {
            Debug.LogWarning("⚠️ El objeto de fondo no tiene un SpriteRenderer. Los límites de cámara no funcionarán.");
            return;
        }

        float camWidth = Camera.main.orthographicSize * Camera.main.aspect;
        float camHeight = Camera.main.orthographicSize;

        minX = bg.bounds.min.x + camWidth;
        maxX = bg.bounds.max.x - camWidth;
        minY = bg.bounds.min.y + camHeight;
        maxY = bg.bounds.max.y - camHeight;
        
        Debug.Log($"📷 Límites de cámara configurados: X({minX:F1}, {maxX:F1}) Y({minY:F1}, {maxY:F1})");
    }

    void LateUpdate()
    {
        // Verificar si cambió el jugador activo
        VerificarCambioJugador();
        
        if (currentPlayer == null) return;

        Vector3 targetPos = currentPlayer.position + offset;

        // Limitar la cámara dentro del fondo (solo si está configurado)
        if (background != null)
        {
            targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
            targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);
        }

        // Movimiento más suave de la cámara con interpolación dependiente de Time.deltaTime
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }
    
    void VerificarCambioJugador()
    {
        // Verificar si el jugador actual sigue activo
        if (currentPlayer != null && !currentPlayer.gameObject.activeInHierarchy)
        {
            // El jugador actual se desactivó, buscar el nuevo jugador activo
            Transform nuevoJugador = null;
            
            if (playerEspada != null && playerEspada.gameObject.activeInHierarchy)
            {
                nuevoJugador = playerEspada;
            }
            else if (playerPico != null && playerPico.gameObject.activeInHierarchy)
            {
                nuevoJugador = playerPico;
            }
            
            if (nuevoJugador != currentPlayer && nuevoJugador != null)
            {
                currentPlayer = nuevoJugador;
                Debug.Log($"📷 Cámara cambió a seguir: {currentPlayer.name}");
                
                // ===== ÁREA PARA FUTURAS MEJORAS =====
                // Transición suave entre personajes:
                // StartCoroutine(TransicionSuaveHacia(nuevoJugador));
                // 
                // Cambiar offset según personaje:
                // if (currentPlayer == playerEspada)
                //     offset = offsetEspada;
                // else if (currentPlayer == playerPico)
                //     offset = offsetPico;
                // =====================================
            }
        }
    }
    
    // Métodos públicos para configuración manual
    public void AsignarJugadores(Transform espada, Transform pico)
    {
        playerEspada = espada;
        playerPico = pico;
        DeterminarJugadorActual();
        Debug.Log("📷 Jugadores asignados manualmente");
    }
    
    public void CambiarJugadorObjetivo(Transform nuevoJugador)
    {
        if (nuevoJugador != null)
        {
            currentPlayer = nuevoJugador;
            Debug.Log($"📷 Forzado seguimiento a: {currentPlayer.name}");
        }
    }
    
    public Transform GetJugadorActual()
    {
        return currentPlayer;
    }
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public void IniciarShake(float intensidad, float duracion)
    // {
    //     shakeIntensity = intensidad;
    //     shakeDuration = duracion;
    //     StartCoroutine(ShakeCamera());
    // }
    // 
    // System.Collections.IEnumerator ShakeCamera()
    // {
    //     Vector3 originalPos = transform.position;
    //     while (shakeDuration > 0)
    //     {
    //         Vector3 shakeOffset = Random.insideUnitSphere * shakeIntensity;
    //         transform.position = originalPos + shakeOffset;
    //         shakeDuration -= Time.deltaTime;
    //         yield return null;
    //     }
    //     transform.position = originalPos;
    // }
    // 
    // System.Collections.IEnumerator TransicionSuaveHacia(Transform objetivo)
    // {
    //     Vector3 posicionInicial = transform.position;
    //     Vector3 posicionObjetivo = objetivo.position + offset;
    //     float tiempo = 0f;
    //     float duracionTransicion = 1f;
    //     
    //     while (tiempo < duracionTransicion)
    //     {
    //         tiempo += Time.deltaTime;
    //         float progreso = tiempo / duracionTransicion;
    //         transform.position = Vector3.Lerp(posicionInicial, posicionObjetivo, progreso);
    //         yield return null;
    //     }
    // }
    // =====================================
}
