using UnityEngine;

[System.Serializable]
public class PlayerStats
{
    [Header("Stats Base")]
    public float fuerzaAtaque = 10f;        // Para personaje Espada
    public float fuerzaMinado = 1f;         // Para personaje Pico
    public float velocidadMovimiento = 5f;  // Velocidad general
    public float resistencia = 100f;        // Stamina/Energía
    public float vidaMaxima = 100f;         // Vida máxima
    public float velocidadAtaque = 1f;      // Velocidad de ataques
    public float rangoAtaque = 1.2f;        // Alcance de ataques/minado
    
    // ===== ÁREA PARA FUTURAS MEJORAS =====
    // Aquí puedes agregar nuevos stats:
    // public float defensa = 0f;           // Reducción de daño
    // public float suerte = 1f;            // Para drops y críticos
    // public float regeneracion = 0f;      // Vida por segundo
    // public float experienciaMultiplicador = 1f; // Bonus de XP
    // public float criticos = 5f;          // Probabilidad de crítico
    // public float esquivar = 0f;          // Probabilidad de evadir
    // =====================================
    
    // Constructor
    public PlayerStats()
    {
        // Valores por defecto - se pueden personalizar por personaje
    }
    
    // Constructor con valores personalizados
    public PlayerStats(float ataque, float minado, float velocidad, float vida)
    {
        fuerzaAtaque = ataque;
        fuerzaMinado = minado;
        velocidadMovimiento = velocidad;
        vidaMaxima = vida;
        resistencia = vida; // Por defecto igual a la vida
    }
    
    // Método para copiar stats
    public PlayerStats Copiar()
    {
        PlayerStats nuevos = new PlayerStats();
        nuevos.fuerzaAtaque = this.fuerzaAtaque;
        nuevos.fuerzaMinado = this.fuerzaMinado;
        nuevos.velocidadMovimiento = this.velocidadMovimiento;
        nuevos.resistencia = this.resistencia;
        nuevos.vidaMaxima = this.vidaMaxima;
        nuevos.velocidadAtaque = this.velocidadAtaque;
        nuevos.rangoAtaque = this.rangoAtaque;
        
        // ===== ÁREA PARA FUTURAS MEJORAS =====
        // Copiar nuevos stats aquí cuando los agregues
        // nuevos.defensa = this.defensa;
        // nuevos.suerte = this.suerte;
        // =====================================
        
        return nuevos;
    }
}