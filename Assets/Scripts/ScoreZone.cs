using UnityEngine;

public class ScoreZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other){

        if(other.CompareTag("player")){
            GameManager.Instance.AddScore(1);
        }
    }
}
