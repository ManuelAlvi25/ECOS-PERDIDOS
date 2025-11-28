using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiodeEscena : MonoBehaviour
{

    public string nombreEscena;
    
    public void CargarEscena(){

        SceneManager.LoadScene(nombreEscena);
    }
    
}
