using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class TilemapDestructible : MonoBehaviour
{
    [Header("Configuración del Tilemap")]
    public Tilemap tilemap;
    public float vidaPorTile = 1f;  // Vida de cada tile
    
    [Header("Efectos Visuales")]
    public GameObject efectoDestruction;  // Prefab de partículas
    public Color colorDañoNormal = Color.white;
    public Color colorDañoCritico = Color.red;
    
    [Header("Audio")]
    public AudioClip sonidoGolpe;
    public AudioClip sonidoRomperse;
    public float volumenSonido = 1f;
    
    [Header("Drops/Recompensas")]
    public GameObject[] itemsDrop;
    public float probabilidadDrop = 50f;
    public int cantidadMinDrop = 1;
    public int cantidadMaxDrop = 2;
    
    // Diccionario para almacenar la vida de cada tile
    private Dictionary<Vector3Int, float> vidaTiles = new Dictionary<Vector3Int, float>();
    private AudioSource audioSource;
    
    void Start()
    {
        // Auto-asignar tilemap si no está configurado
        if (tilemap == null)
            tilemap = GetComponent<Tilemap>();
        
        // Configurar AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        
        if (tilemap == null)
        {
            Debug.LogError("❌ TilemapDestructible necesita una referencia a Tilemap!");
        }
        else
        {
            Debug.Log("🗺️ TilemapDestructible inicializado en: " + gameObject.name);
        }
    }
    
    /// <summary>
    /// Recibe daño en una posición del mundo
    /// </summary>
    public void RecibirDañoEnPosicion(Vector3 posicionMundo, float cantidad)
    {
        if (tilemap == null) return;
        
        // Convertir posición del mundo a posición de celda del tilemap
        Vector3Int posicionCelda = tilemap.WorldToCell(posicionMundo);
        
        // Verificar si hay un tile en esa posición
        if (!tilemap.HasTile(posicionCelda))
        {
            return; // No hay tile aquí
        }
        
        // Inicializar vida del tile si es la primera vez que lo golpean
        if (!vidaTiles.ContainsKey(posicionCelda))
        {
            vidaTiles[posicionCelda] = vidaPorTile;
        }
        
        // Reducir vida
        vidaTiles[posicionCelda] -= cantidad;
        
        Debug.Log($"⛏️ Tile golpeado en {posicionCelda} - Vida: {vidaTiles[posicionCelda]:F1}/{vidaPorTile}");
        
        // Efectos del golpe
        MostrarEfectoGolpe(posicionMundo, cantidad);
        ReproducirSonidoGolpe();
        
        // Verificar si el tile se destruye
        if (vidaTiles[posicionCelda] <= 0)
        {
            DestruirTile(posicionCelda, posicionMundo);
        }
        else
        {
            // Cambiar el color del tile para indicar daño
            CambiarColorTile(posicionCelda, vidaTiles[posicionCelda] / vidaPorTile);
        }
    }
    
    void MostrarEfectoGolpe(Vector3 posicion, float daño)
    {
        // Instanciar efecto de golpe
        if (efectoDestruction != null)
        {
            GameObject efecto = Instantiate(efectoDestruction, posicion, Quaternion.identity);
            Destroy(efecto, 1f);
        }
    }
    
    void CambiarColorTile(Vector3Int posicionCelda, float porcentajeVida)
    {
        // Cambiar color del tile según su vida
        Color color = Color.Lerp(Color.red, Color.white, porcentajeVida);
        tilemap.SetTileFlags(posicionCelda, TileFlags.None);
        tilemap.SetColor(posicionCelda, color);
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
    
    void DestruirTile(Vector3Int posicionCelda, Vector3 posicionMundo)
    {
        Debug.Log($"💥 Tile destruido en {posicionCelda}");
        
        // Reproducir sonido
        ReproducirSonidoRomperse();
        
        // Generar drops
        GenerarDrops(posicionMundo);
        
        // Eliminar el tile del tilemap
        tilemap.SetTile(posicionCelda, null);
        
        // Limpiar del diccionario
        vidaTiles.Remove(posicionCelda);
        
        // Efecto de destrucción
        if (efectoDestruction != null)
        {
            GameObject efecto = Instantiate(efectoDestruction, posicionMundo, Quaternion.identity);
            Destroy(efecto, 2f);
        }
    }
    
    void GenerarDrops(Vector3 posicion)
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
                
                // Posición con variación
                Vector3 posicionDrop = posicion + new Vector3(
                    Random.Range(-0.3f, 0.3f),
                    Random.Range(-0.3f, 0.3f),
                    0f
                );
                
                // Instanciar el item
                GameObject item = Instantiate(itemAGenerar, posicionDrop, Quaternion.identity);
                
                // Agregar fuerza si tiene Rigidbody2D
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
            
            Debug.Log($"💎 Generados {cantidad} items del tile");
        }
    }
    
    /// <summary>
    /// Verifica si hay un tile en una posición del mundo
    /// </summary>
    public bool TieneTileEnPosicion(Vector3 posicionMundo)
    {
        if (tilemap == null) return false;
        Vector3Int posicionCelda = tilemap.WorldToCell(posicionMundo);
        return tilemap.HasTile(posicionCelda);
    }
    
    /// <summary>
    /// Obtiene la vida actual de un tile en una posición
    /// </summary>
    public float GetVidaTile(Vector3 posicionMundo)
    {
        if (tilemap == null) return 0f;
        Vector3Int posicionCelda = tilemap.WorldToCell(posicionMundo);
        
        if (vidaTiles.ContainsKey(posicionCelda))
            return vidaTiles[posicionCelda];
        
        return tilemap.HasTile(posicionCelda) ? vidaPorTile : 0f;
    }
    
    /// <summary>
    /// Repara un tile específico (restaura su vida)
    /// </summary>
    public void RepararTile(Vector3 posicionMundo)
    {
        if (tilemap == null) return;
        Vector3Int posicionCelda = tilemap.WorldToCell(posicionMundo);
        
        if (vidaTiles.ContainsKey(posicionCelda))
        {
            vidaTiles[posicionCelda] = vidaPorTile;
            tilemap.SetColor(posicionCelda, Color.white);
            Debug.Log($"🔧 Tile reparado en {posicionCelda}");
        }
    }
}
