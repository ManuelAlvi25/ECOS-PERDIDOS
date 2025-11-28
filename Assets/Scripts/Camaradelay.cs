using UnityEngine;
using System.Collections; // 👈 necesario para usar corrutinas

public class CameraDelay : MonoBehaviour
{
    public Transform player;       // Jugador a seguir
    public Transform background;   // Fondo del nivel
    public Vector3 offset = new Vector3(0f, 2f, -10f); // Ajuste de cámara
    public float smoothSpeed = 5f; // Suavizado (se recomienda un valor más alto)
    public float delayTime = 1.5f; // ⏱ tiempo que la cámara se queda quieta

    private float minX, maxX, minY, maxY; // Límites de la cámara
    private bool canFollow = false;       // 👈 control del seguimiento

    void Start()
    {
        if (player == null)
        {
            Debug.LogError("La referencia del jugador no está asignada en la cámara.");
            enabled = false;
            return;
        }

        if (background == null)
        {
            Debug.LogError("La referencia del fondo no está asignada en la cámara.");
            enabled = false;
            return;
        }

        SpriteRenderer bg = background.GetComponent<SpriteRenderer>();
        if (bg == null)
        {
            Debug.LogError("El objeto de fondo no tiene un SpriteRenderer.");
            enabled = false;
            return;
        }

        float camWidth = Camera.main.orthographicSize * Camera.main.aspect;
        float camHeight = Camera.main.orthographicSize;

        minX = bg.bounds.min.x + camWidth;
        maxX = bg.bounds.max.x - camWidth;
        minY = bg.bounds.min.y + camHeight;
        maxY = bg.bounds.max.y - camHeight;

        // 👇 iniciamos la corrutina del retardo
        StartCoroutine(EnableFollowAfterDelay());
    }

    void LateUpdate()
    {
        if (!canFollow || player == null) return; // 👈 espera hasta que se cumpla el tiempo

        Vector3 targetPos = player.position + offset;

        // Limitar la cámara dentro del fondo
        targetPos.x = Mathf.Clamp(targetPos.x, minX, maxX);
        targetPos.y = Mathf.Clamp(targetPos.y, minY, maxY);

        // Movimiento más suave de la cámara con interpolación dependiente de Time.deltaTime
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothSpeed * Time.deltaTime);
    }

    IEnumerator EnableFollowAfterDelay()
    {
        yield return new WaitForSeconds(delayTime);
        canFollow = true;
    }
}
