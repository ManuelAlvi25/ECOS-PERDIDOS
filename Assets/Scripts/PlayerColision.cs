using UnityEngine;
using TMPro;

public class PlayerColision : MonoBehaviour
{

    //public TextMeshProUGUI mensaje;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemigo"))
        {
            Debug.Log("EL jugador toco un enemigo!");
            GetComponent<vidas>().PerderVida();
        }
    }
    
}
