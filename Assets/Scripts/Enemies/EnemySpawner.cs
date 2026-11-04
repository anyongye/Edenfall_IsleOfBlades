
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;

    public float spawnInterval = 3f;
    public int maxEnemies = 8;

    public float spawnHalfWidth = 9f;
    public float spawnHalfHeight = 9f;

    private float timer;

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer > 0f) return;

        int currentCount =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            ).Length;

        if (currentCount >= maxEnemies) return;

        SpawnEnemy();
        timer = spawnInterval;
    }

    void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        Vector2 position = Vector2.zero;

        int side = Random.Range(0, 4);

        float x = Random.Range(
            -spawnHalfWidth, spawnHalfWidth
        );

        float y = Random.Range(
            -spawnHalfHeight, spawnHalfHeight
        );

        switch (side)
        {
            case 0:
                position = new Vector2(
                    x, spawnHalfHeight
                );
                break;

            case 1:
                position = new Vector2(
                    x, -spawnHalfHeight
                );
                break;

            case 2:
                position = new Vector2(
                    -spawnHalfWidth, y
                );
                break;

            case 3:
                position = new Vector2(
                    spawnHalfWidth, y
                );
                break;
        }

        Instantiate(
            enemyPrefab,
            (Vector2)transform.position + position,
            Quaternion.identity
        );
    }
}
