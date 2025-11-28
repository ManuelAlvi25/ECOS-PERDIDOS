using UnityEngine;

public class BoostVelocidad : MonoBehaviour
{
    public float MultiplicadorDeVelocidad=2f;
    public float duracion=5f;
    
    void OnTriggerEnter2D(Collider2D other){
        if(other.CompareTag("player")){
            //Mover2D mover=other.GetComponent<Mover2D>();
            Movimiento mover=other.GetComponent<Movimiento>();
            if(mover!=null){
                mover.ActivarBoost(MultiplicadorDeVelocidad,
                duracion);
                Destroy(gameObject);
            }
        }

    }
}
