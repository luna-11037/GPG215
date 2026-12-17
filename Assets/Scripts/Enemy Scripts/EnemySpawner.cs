using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyFactory enemyFactory;
    [SerializeField] private EnemyType enemyType;
    [SerializeField] private Transform spawnPoint;

    private EnemyBase spawnedEnemy;
    private bool hasSpawned = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !hasSpawned)
        {
            SpawnEnemy();
            hasSpawned = true;
        }
    }

    public void SpawnEnemy()
    {
        spawnedEnemy = enemyFactory.CreateEnemy(
            enemyType,
            spawnPoint.position
        );
    }
}