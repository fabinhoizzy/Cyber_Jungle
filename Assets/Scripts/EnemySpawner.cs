using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Enemy enemyPrefab;

    private float minPositionX;
    private float maxPositionX;
    private float spawnTimer;
    private float spawnInterval;

    private void Start()
    {
        float positionOffset = 1;
        minPositionX = Camera.main.ScreenToWorldPoint(new Vector3(0, 0, 0)).x + positionOffset;
        maxPositionX = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, 0)).x - positionOffset;
        GenerateRandomInterval();
    }

    private void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnEnemy();
            spawnTimer = 0;
            GenerateRandomInterval();
        }
    }
    private void SpawnEnemy()
    {
        Vector3 position = transform.position;
        position.x = Random.Range(minPositionX, maxPositionX);
        Instantiate(enemyPrefab, position, Quaternion.identity);
    }

    private void GenerateRandomInterval()
    {
        spawnInterval = Random.Range(1, 3);
    }
}
