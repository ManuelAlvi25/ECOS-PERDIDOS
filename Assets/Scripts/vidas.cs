using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class vidas : MonoBehaviour
{
    public int vida=3;
    public GameObject iconoVidas1;
    public GameObject iconoVidas2;
    public GameObject iconoVidas3;
    public TextMeshProUGUI mensaje;

    public void PerderVida(){

        vida--;

        if(vida==2){
            iconoVidas3.SetActive(false);

        }
        if(vida==1){
            iconoVidas2.SetActive(false);

        }

        if(vida<=0){
            mensaje.gameObject.SetActive(true);
            Destroy(gameObject);

        }
        else{
            transform.position=Vector3.zero;
        }
    }
}
