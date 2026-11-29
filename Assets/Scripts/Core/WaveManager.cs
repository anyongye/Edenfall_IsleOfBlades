
using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("References")]
    public GameObject enemyPrefab;
    [Header("Additional Enemy Prefabs")]
    public GameObject[] additionalEnemyPrefabs;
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

    [Header("Boss Settings")]
    public GameObject bossPrefab;
    public Vector2 bossSpawnPosition =
        new Vector2(0f, 6f);

    public bool IsBossFight { get; private set; }
    public bool IsVictory { get; private set; }

    private GameObject bossInstance;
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

        // Stop wave progression when the player dies.
        if (playerHealth.IsDead)
        {
            StopAllCoroutines();

            waveActive = false;
            gameFinished = true;

            Debug.Log("WaveManager: GAME OVER");
            return;
        }

        // Monitor the final boss.
        if (IsBossFight)
        {
            if (bossInstance == null)
            {
                CompleteBossFight();
            }

            return;
        }

        // Normal wave logic.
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
            BeginBossFight();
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


        GameObject selectedPrefab = enemyPrefab;

        if (additionalEnemyPrefabs != null &&
            additionalEnemyPrefabs.Length > 0 &&
            CurrentWave >= 2)
        {
            int choice = Random.Range(
                0,
                additionalEnemyPrefabs.Length + 1
            );

            if (choice > 0)
            {
                GameObject candidate =
                    additionalEnemyPrefabs[choice - 1];

                if (candidate != null)
                    selectedPrefab = candidate;
            }
        }

        Instantiate(
            selectedPrefab,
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


    void BeginBossFight()
    {
        if (bossPrefab == null)
        {
            Debug.LogError(
                "WaveManager: Boss Prefab missing!"
            );
            return;
        }

        IsBossFight = true;
        waveActive = false;

        bossInstance = Instantiate(
            bossPrefab,
            bossSpawnPosition,
            Quaternion.identity
        );
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(
                AudioManager.Instance.bossMusic
            );
        }
        Debug.Log(
            "=== BOSS FIGHT: WARDEN OF EDEN ==="
        );
    }

    void CompleteBossFight()
    {
        if (gameFinished)
            return;

        gameFinished = true;
        IsBossFight = false;
        IsVictory = true;

        Debug.Log(
            "=== VICTORY! EDEN HAS BEEN SAVED ==="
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
