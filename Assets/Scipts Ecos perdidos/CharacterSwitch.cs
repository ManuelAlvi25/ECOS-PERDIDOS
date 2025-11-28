using UnityEngine;

public class CharacterSwitch : MonoBehaviour
{
    [Header("Jugadores")]
    public GameObject playerEspada;
    public GameObject playerPico;

    private GameObject currentPlayer;

    void Start()
    {
        // Activamos el jugador principal (Espada) al inicio
        playerEspada.SetActive(true);
        playerPico.SetActive(false);
        currentPlayer = playerEspada;
    }

    void Update()
    {
        // Presionar Q para cambiar
        if (Input.GetKeyDown(KeyCode.Q))
        {
            SwitchCharacter();
        }
    }

    void SwitchCharacter()
    {
        // Guardamos la posición actual
        Vector3 currentPos = currentPlayer.transform.position;

        // Cambiar entre personajes
        if (currentPlayer == playerEspada)
        {
            playerEspada.SetActive(false);
            playerPico.transform.position = currentPos;
            playerPico.SetActive(true);
            currentPlayer = playerPico;
        }
        else
        {
            playerPico.SetActive(false);
            playerEspada.transform.position = currentPos;
            playerEspada.SetActive(true);
            currentPlayer = playerEspada;
        }
        
        // Actualizar la UI de vida del personaje actual
        PlayerVida vidaPersonajeActual = currentPlayer.GetComponent<PlayerVida>();
        if (vidaPersonajeActual != null)
        {
            vidaPersonajeActual.ActualizarUIPublica();
        }
    }
}
