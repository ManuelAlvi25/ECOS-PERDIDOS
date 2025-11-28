using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class Movimiento : MonoBehaviour
{
    public float velocidad = 5f;

    private Rigidbody2D rb;
    private Animator animator;

    //Boost de velocidad
    private float velocidadBase;
    private float MultiplicadorDeVelocidad=1f;
    private float boostTimer=0f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        //controlar tiempo del boost
        if(boostTimer>0){
            boostTimer-=Time.deltaTime;
            if(boostTimer<=0){
                MultiplicadorDeVelocidad=1f; //se acaba el boost
            }
        }

        float movX = Input.GetAxisRaw("Horizontal"); // respuesta más inmediata
        // Si en tu Unity no existe linearVelocity, usa rb.velocity:
        rb.linearVelocity = new Vector2(movX * velocidad 
        * MultiplicadorDeVelocidad, rb.linearVelocity.y);
        
        // Activar animaciones según el tipo de personaje
        if (Input.GetKeyDown(KeyCode.F))
        {
            // Verificar si es el personaje con pico (PlayerMine)
            PlayerMine playerMine = GetComponent<PlayerMine>();
            if (playerMine != null && animator != null)
            {
                // Solo ejecutar si el animator tiene el parámetro Pickaxe
                if (HasParameter(animator, "Pickaxe"))
                {
                    animator.SetTrigger("Pickaxe");
                }
            }
            
            // Verificar si es el personaje con espada (PlayerSword)
            PlayerSword playerSword = GetComponent<PlayerSword>();
            if (playerSword != null && animator != null)
            {
                // Solo ejecutar si el animator tiene el parámetro Attack
                if (HasParameter(animator, "Attack"))
                {
                    animator.SetTrigger("Attack");
                }
            }
        }

        // Actualizar el parámetro de animación
        float speed = Mathf.Abs(rb.linearVelocity.x);
        animator.SetFloat("Speed", speed);

        // Voltear sprite
        if (movX > 0)
            transform.localScale = new Vector2(Mathf.Abs(transform.localScale.x),
             transform.localScale.y);
        else if (movX < 0)
            transform.localScale = new Vector2(-Mathf.Abs(transform.localScale.x), 
            transform.localScale.y);
    }
    public void ActivarBoost(float mult, float duracion){
        MultiplicadorDeVelocidad=mult;
        boostTimer=duracion;
    }
    
    // Método para verificar si el animator tiene un parámetro específico
    bool HasParameter(Animator animator, string parameterName)
    {
        foreach (AnimatorControllerParameter param in animator.parameters)
        {
            if (param.name == parameterName)
                return true;
        }
        return false;
    }
}
