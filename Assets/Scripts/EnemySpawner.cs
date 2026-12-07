using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab; 
    public float spawnInterval = 2f; 

    
    public float minX = -10f;
    public float maxX = 10f;
    public float minY = -7f;
    public float maxY = 7f;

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