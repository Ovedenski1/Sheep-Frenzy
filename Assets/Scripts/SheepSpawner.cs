using UnityEngine;

public class SheepSpawner : MonoBehaviour
{
    [SerializeField] GameObject sheepPrefab;
    [SerializeField] float spawnInterval =1f;
    [SerializeField] float spawnRangeX = 10f;
    float timer;
    void Start()
    {
    }
    void Update()
    {
        timer = timer + Time.deltaTime;
        

        if (timer > spawnInterval)
        {
            float xPos = Random.Range(-spawnRangeX, spawnRangeX);
            Vector3 position = new Vector3(xPos, transform.position.y, transform.position.z);
            Instantiate(sheepPrefab, position, transform.rotation);
            timer =0f;
        }
    
    }
}
