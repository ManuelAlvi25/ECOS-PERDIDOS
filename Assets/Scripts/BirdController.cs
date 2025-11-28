using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class BirdController : MonoBehaviour
{
    public float fuerzaSalto = 6f;
    private Rigidbody2D rb;
    private Animator animator;
    private bool vivo = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!vivo) return;

        // Detecta salto
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            rb.linearVelocity = new Vector2(0, fuerzaSalto);
            


          //  // Cambia animación a Flap
           // animator.SetTrigger("Flap");
        }
            animator.SetBool("IsFlying", rb.linearVelocity.y > 0);

       // // Cambia a Idle cuando el personaje cae o no presiona nada
      //  animator.SetBool("IsIdle", rb.linearVelocity.y <= 0);
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        GameManager.Instance.GameOver();
        vivo = false;
    }
}
