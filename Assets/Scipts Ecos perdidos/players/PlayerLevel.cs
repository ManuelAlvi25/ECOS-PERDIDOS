using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    [Header("Sistema de Niveles")]
    public int nivelActual = 1;
    public int experienciaActual = 0;
    public int experienciaMaxima = 100;
    public int puntosHabilidadDisponibles = 0;
    
    [Header("Configuración de Experiencia")]
    public float multiplicadorXP = 1.5f;    // Cuánto aumenta la XP necesaria por nivel
    public int puntosHabilidadPorNivel = 2; // Puntos que se ganan al subir de nivel
    
    // Eventos para notificar cambios
    public System.Action<int> OnNivelSubido;
    public System.Action<int, int> OnExperienciaGanada; // (actual, máxima)
    public System.Action<int> OnPuntosHabilidadGanados;
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public int prestigio = 0;             // Sistema de prestigio/renacimiento
    // public float bonusXPEquipo = 1f;      // Bonus por equipo
    // public Dictionary<string, int> logrosDesbloqueados; // Sistema de logros
    // =====================================

    void Start()
    {
        // Calcular experiencia máxima para el nivel actual
        experienciaMaxima = CalcularExperienciaParaNivel(nivelActual + 1);
        
        Debug.Log($"📊 Sistema de niveles inicializado - Nivel: {nivelActual}, XP: {experienciaActual}/{experienciaMaxima}");
    }

    public void GanarExperiencia(int cantidad)
    {
        experienciaActual += cantidad;
        
        Debug.Log($"✨ Experiencia ganada: +{cantidad} XP ({experienciaActual}/{experienciaMaxima})");
        
        // Notificar cambio de experiencia
        OnExperienciaGanada?.Invoke(experienciaActual, experienciaMaxima);
        
        // Verificar si sube de nivel
        while (experienciaActual >= experienciaMaxima)
        {
            SubirDeNivel();
        }
    }
    
    void SubirDeNivel()
    {
        // Restar experiencia usada
        experienciaActual -= experienciaMaxima;
        
        // Subir nivel
        nivelActual++;
        
        // Ganar puntos de habilidad
        puntosHabilidadDisponibles += puntosHabilidadPorNivel;
        
        // Calcular nueva experiencia máxima
        experienciaMaxima = CalcularExperienciaParaNivel(nivelActual + 1);
        
        Debug.Log($"🎉 ¡NIVEL SUBIDO! Nivel {nivelActual} - Puntos de habilidad: +{puntosHabilidadPorNivel}");
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Aquí puedes agregar efectos especiales al subir de nivel:
        // - Curación completa
        // - Efectos visuales especiales
        // - Desbloquear nuevas habilidades por nivel
        // - Sistema de talentos por nivel específico
        // if (nivelActual % 5 == 0) DesbloquearTalento();
        // =====================================
        
        // Mostrar mensaje de nivel subido
        MostrarMensajeNivel();
        
        // Notificar eventos
        OnNivelSubido?.Invoke(nivelActual);
        OnPuntosHabilidadGanados?.Invoke(puntosHabilidadDisponibles);
        
        // Verificar si hay más niveles por subir
        if (experienciaActual >= experienciaMaxima)
        {
            SubirDeNivel(); // Recursivo para múltiples niveles
        }
    }
    
    int CalcularExperienciaParaNivel(int nivel)
    {
        // Fórmula: BaseXP * (multiplicador ^ (nivel - 1))
        return Mathf.RoundToInt(100 * Mathf.Pow(multiplicadorXP, nivel - 2));
    }
    
    void MostrarMensajeNivel()
    {
        // Crear mensaje flotante temporal
        GameObject mensaje = new GameObject("MensajeNivel");
        mensaje.transform.position = transform.position + Vector3.up * 2f;
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Aquí puedes mejorar el mensaje:
        // - Usar TextMeshPro para mejor tipografía
        // - Agregar animaciones (escalado, fade)
        // - Diferentes colores por tipo de nivel
        // - Sonidos especiales
        // - Partículas de celebración
        // =====================================
        
        // Por ahora usamos un simple Canvas con Text
        Canvas canvas = mensaje.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        
        UnityEngine.UI.Text texto = mensaje.AddComponent<UnityEngine.UI.Text>();
        texto.text = $"¡NIVEL {nivelActual}!";
        texto.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        texto.fontSize = 24;
        texto.color = Color.yellow;
        texto.alignment = TextAnchor.MiddleCenter;
        
        RectTransform rect = mensaje.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(200, 50);
        
        // Destruir mensaje después de 3 segundos
        Destroy(mensaje, 3f);
        
        // Animar el mensaje (subir y desvanecer)
        StartCoroutine(AnimarMensaje(mensaje, texto));
    }
    
    System.Collections.IEnumerator AnimarMensaje(GameObject mensaje, UnityEngine.UI.Text texto)
    {
        Vector3 posicionInicial = mensaje.transform.position;
        Vector3 posicionFinal = posicionInicial + Vector3.up * 1f;
        Color colorInicial = texto.color;
        
        float duracion = 3f;
        float tiempo = 0f;
        
        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float progreso = tiempo / duracion;
            
            // Mover hacia arriba
            mensaje.transform.position = Vector3.Lerp(posicionInicial, posicionFinal, progreso);
            
            // Desvanecer después de 1 segundo
            if (tiempo > 1f)
            {
                float alpha = Mathf.Lerp(1f, 0f, (tiempo - 1f) / 2f);
                Color colorActual = colorInicial;
                colorActual.a = alpha;
                texto.color = colorActual;
            }
            
            yield return null;
        }
    }
    
    // Métodos públicos para obtener información
    public float GetPorcentajeExperiencia()
    {
        return (float)experienciaActual / experienciaMaxima;
    }
    
    public int GetExperienciaRestante()
    {
        return experienciaMaxima - experienciaActual;
    }
    
    public bool TienePuntosHabilidad()
    {
        return puntosHabilidadDisponibles > 0;
    }
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public int GetNivelMaximo() { return configuracion.nivelMaximo; }
    // public bool PuedePrestigiar() { return nivelActual >= 100; }
    // public void ResetearConPrestigio() { /* Lógica de prestigio */ }
    // =====================================
    
    // Método para debug en el editor
    void OnDrawGizmosSelected()
    {
        if (Application.isPlaying)
        {
            Gizmos.color = TienePuntosHabilidad() ? Color.gold : Color.cyan;
            Gizmos.DrawWireSphere(transform.position + Vector3.up * 3f, 0.2f);
        }
    }
}