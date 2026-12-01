using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;
    public int enemyCount = 3;
    public bool spawnOnStart = true;
    public float spawnRadius = 5.0f;

    private void Start()
    {
        if (spawnOnStart)
            SpawnEnemies();
    }

    public void SpawnEnemies()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("EnemySpawner needs an enemy prefab assigned.", this);
            return;
        }

        if (enemyCount <= 0)
            return;

        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            int amountToSpawn = Mathf.Min(enemyCount, spawnPoints.Length);
            for (int i = 0; i < amountToSpawn; i++)
            {
                if (spawnPoints[i] != null)
                    Instantiate(enemyPrefab, spawnPoints[i].position, spawnPoints[i].rotation);
                else
                    Debug.LogWarning($"EnemySpawner spawn point {i} is not assigned.", this);
            }

            return;
        }

        for (int i = 0; i < enemyCount; i++)
        {
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            Vector3 position = transform.position + new Vector3(offset.x, offset.y, 0.0f);
            Instantiate(enemyPrefab, position, Quaternion.identity);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
