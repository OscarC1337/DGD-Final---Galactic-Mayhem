using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; 
    public float spawnInterval = 2f; 

    
    public float minX = -9f;
    public float maxX = 9f;
    public float minY = -4f;
    public float maxY = 4f;

    void Start()
    {
        
        InvokeRepeating(nameof(SpawnEnemy), 0f, spawnInterval);
    }

    void SpawnEnemy()
    {
       
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        Vector2 spawnPosition = new Vector2(randomX, randomY);
        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}