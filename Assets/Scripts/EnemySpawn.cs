using UnityEngine;

public class EnemySpawn : MonoBehaviour
{
    [SerializeField] private GameObject newEnemy;
    [SerializeField] private float interval;
    [SerializeField] private float range;
    private float spawnTimer;

    void SpawnEnemy() 
    {
        float rad = Random.Range(0f, range);
        float angle = Random.Range(0f, 2f) * Mathf.PI;
        float x = rad * Mathf.Cos(angle) + this.transform.position.x;
        float y = this.transform.position.y + 2f;
        float z = rad * Mathf.Sin(angle) + this.transform.position.z;
        Instantiate(newEnemy, new Vector3(x, y, z), Quaternion.identity);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnTimer = interval;    
    }

    // Update is called 50 times per second
    void FixedUpdate()
    {
        spawnTimer -= Time.fixedDeltaTime;
        if (spawnTimer < 0)
        {
            SpawnEnemy();
            spawnTimer = interval;
        }
    }
}
