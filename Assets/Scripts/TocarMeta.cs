using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // Necesario para manejar escenas
public class TocarMeta : MonoBehaviour
{
  public string nombreEscena; // Escribe el nombre exacto de la escena en el Inspector
    public TextMeshProUGUI mensaje;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Meta"))
        {
            Debug.Log("¡Ganaste!");
               mensaje.gameObject.SetActive(true);
               mensaje.text="Ganaste";
                 SceneManager.LoadScene(nombreEscena);
            Destroy(gameObject); // Destruye al Player
       
        }
    }
}
