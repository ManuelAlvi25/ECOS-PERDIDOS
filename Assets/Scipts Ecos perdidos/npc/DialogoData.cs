using UnityEngine;

[System.Serializable]
public class DialogoData
{
    [Header("Información del Diálogo")]
    public string nombreNPC = "NPC";
    
    [TextArea(3, 10)]
    public string[] lineasDialogo; // Array de líneas de diálogo
    
    [Header("Configuración Visual")]
    public UnityEngine.Sprite iconoNPC; // Icono/retrato del NPC (opcional)
    public Color colorNombreNPC = Color.white;
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // public AudioClip vozNPC;              // Sonido de voz del NPC
    // public DialogoData[] dialogosSecundarios; // Ramificaciones de diálogo
    // public bool dialogoUnaVez = false;    // Solo se muestra una vez
    // public string[] opcionesRespuesta;    // Respuestas del jugador
    // public UnityEvent[] eventosPorRespuesta; // Eventos según respuesta
    // public ItemData itemRequerido;        // Item necesario para este diálogo
    // public int nivelMinimo = 0;           // Nivel mínimo del jugador
    // =====================================
    
    // Método para obtener una línea específica
    public string GetLinea(int indice)
    {
        if (lineasDialogo == null || lineasDialogo.Length == 0)
            return "...";
        
        if (indice >= 0 && indice < lineasDialogo.Length)
            return lineasDialogo[indice];
        
        return lineasDialogo[0];
    }
    
    // Método para obtener el total de líneas
    public int GetTotalLineas()
    {
        return lineasDialogo != null ? lineasDialogo.Length : 0;
    }
}