using UnityEngine;

public class PipeSpawner : MonoBehaviour
{

    public GameObject pipePrefab;
    public float intervalo = 2f;
    public float minY = -2f, maxY = 2f;

    float timer;
    
    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= intervalo){
            timer = 0;
            float y = Random.Range(minY, maxY);
            Instantiate(pipePrefab, new Vector3(transform.position.x, y , 0), Quaternion.identity);
        }
    }
}
