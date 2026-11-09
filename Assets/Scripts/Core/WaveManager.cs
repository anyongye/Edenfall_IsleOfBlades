
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    public GameObject enemyPrefab;
    public CardManager cardManager;
    public PlayerHealth playerHealth;

    [Header("Wave Settings")]
    public int[] enemiesPerWave = { 5, 8, 12, 15 };
    public float spawnInterval = 0.6f;

    [Header("Island Spawn Area")]
    public float spawnHalfWidth = 9f;
    public float spawnHalfHeight = 9f;

    [Header("Wave Delay")]
    public float timeBeforeFirstWave = 2f;
    public float timeBetweenWaves = 2f;

    public int CurrentWave { get; private set; }
    public int RemainingEnemies { get; private set; }

    private int spawnedEnemies;
    private bool spawningComplete;
    private bool waveActive;
    private bool waitingForCards;
    private bool gameFinished;

    void OnEnable()
    {
        if (cardManager != null)
        {
            cardManager.OnCardPhaseEnded +=
                HandleCardPhaseEnded;
        }
    }

    void Start()
    {
        if (cardManager == null ||
            enemyPrefab == null ||
            playerHealth == null)
        {
            Debug.LogError(
                "WaveManager: Missing references!"
            );

            enabled = false;
            return;
        }

        if (enemiesPerWave == null ||
            enemiesPerWave.Length == 0)
        {
            Debug.LogError(
                "WaveManager: No waves configured!"
            );

            enabled = false;
            return;
        }

        StartCoroutine(StartFirstWave());
    }

    IEnumerator StartFirstWave()
    {
        yield return new WaitForSeconds(
            timeBeforeFirstWave
        );

        BeginNextWave();
    }


    void Update()
    {
        if (gameFinished || playerHealth == null)
            return;

        if (playerHealth.IsDead)
        {
            StopAllCoroutines();
            waveActive = false;
            gameFinished = true;
            Debug.Log("WaveManager: GAME OVER");
            return;
        }

        if (!waveActive)
            return;

        int aliveEnemies =
            FindObjectsByType<EnemyHealth>(
                FindObjectsSortMode.None
            ).Length;

        int notSpawned =
            enemiesPerWave[CurrentWave - 1]
            - spawnedEnemies;

        RemainingEnemies = aliveEnemies + notSpawned;

        if (spawningComplete && aliveEnemies == 0)
        {
            CompleteWave();
        }
    }


    void BeginNextWave()
    {
        if (gameFinished || playerHealth.IsDead)
            return;

        if (CurrentWave >= enemiesPerWave.Length)
        {
            BeginBossPlaceholder();
            return;
        }

        CurrentWave++;

        spawnedEnemies = 0;
        spawningComplete = false;
        waitingForCards = false;
        waveActive = true;

        Debug.Log(
            "=== WAVE " + CurrentWave + " START ==="
        );

        StartCoroutine(SpawnWave());
    }

    IEnumerator SpawnWave()
    {
        int count = enemiesPerWave[CurrentWave - 1];

        while (spawnedEnemies < count)
        {
            if (gameFinished || playerHealth.IsDead)
                yield break;

            SpawnEnemy();

            spawnedEnemies++;

            yield return new WaitForSeconds(
                spawnInterval
            );
        }

        spawningComplete = true;
    }

    void SpawnEnemy()
    {
        Vector2 offset = Vector2.zero;

        float x = Random.Range(
            -spawnHalfWidth,
            spawnHalfWidth
        );

        float y = Random.Range(
            -spawnHalfHeight,
            spawnHalfHeight
        );

        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0:
                offset = new Vector2(
                    x, spawnHalfHeight
                );
                break;

            case 1:
                offset = new Vector2(
                    x, -spawnHalfHeight
                );
                break;

            case 2:
                offset = new Vector2(
                    -spawnHalfWidth, y
                );
                break;

            case 3:
                offset = new Vector2(
                    spawnHalfWidth, y
                );
                break;
        }

        Instantiate(
            enemyPrefab,
            transform.position + (Vector3)offset,
            Quaternion.identity
        );
    }

    void CompleteWave()
    {
        waveActive = false;
        waitingForCards = true;

        Debug.Log(
            "=== WAVE " + CurrentWave + " CLEARED ==="
        );

        cardManager.StartCardPhase();
    }

    void HandleCardPhaseEnded()
    {
        if (!waitingForCards || gameFinished)
            return;

        waitingForCards = false;

        StartCoroutine(WaitForNextWave());
    }

    IEnumerator WaitForNextWave()
    {
        yield return new WaitForSeconds(
            timeBetweenWaves
        );

        BeginNextWave();
    }

    void BeginBossPlaceholder()
    {
        gameFinished = true;

        Debug.Log(
            "=== ALL WAVES CLEARED ==="
        );

        Debug.Log(
            "Boss battle will be added later."
        );
    }

    void OnDisable()
    {
        StopAllCoroutines();

        if (cardManager != null)
        {
            cardManager.OnCardPhaseEnded -=
                HandleCardPhaseEnded;
        }
    }
}
