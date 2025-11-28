using UnityEngine;

public class MoveLeft : MonoBehaviour
{
   public float velocidad = 2f;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.left * velocidad * Time.deltaTime);
        if (transform.position.x < -10f)
            Destroy(gameObject);
    }
}
