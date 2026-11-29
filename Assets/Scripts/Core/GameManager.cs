
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState
    {
        Combat,
        CardPhase,
        BossFight,
        Paused,
        Victory,
        GameOver
    }

    [Header("References")]
    public PlayerHealth playerHealth;
    public WaveManager waveManager;
    public CardManager cardManager;

    [Header("UI Panels")]
    public GameObject pausePanel;
    public GameObject victoryPanel;
    public GameObject gameOverPanel;

    public GameState CurrentState { get; private set; }

    private GameState previousState;

    void Awake()
    {
        Time.timeScale = 1f;
        CurrentState = GameState.Combat;
    }

    void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);
    }

    void Update()
    {
        if (CurrentState == GameState.Victory ||
            CurrentState == GameState.GameOver)
            return;

        if (playerHealth != null &&
            playerHealth.IsDead)
        {
            ShowGameOver();
            return;
        }

        if (waveManager != null &&
            waveManager.IsVictory)
        {
            ShowVictory();
            return;
        }

        if (CurrentState == GameState.Paused)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                ResumeGame();

            return;
        }

        if (cardManager != null &&
            cardManager.IsCardPhase)
        {
            CurrentState = GameState.CardPhase;
            return;
        }

        if (waveManager != null &&
            waveManager.IsBossFight)
        {
            CurrentState = GameState.BossFight;
        }
        else
        {
            CurrentState = GameState.Combat;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (CurrentState != GameState.Combat &&
            CurrentState != GameState.BossFight)
            return;

        previousState = CurrentState;

        CurrentState = GameState.Paused;

        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (CurrentState != GameState.Paused)
            return;

        CurrentState = previousState;

        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);
    }

    public void ShowGameOver()
    {
        CurrentState = GameState.GameOver;

        StopPlayerWeapons();

        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayGameOver();
        }
        Debug.Log("GAME OVER");
    }

    public void ShowVictory()
    {
        CurrentState = GameState.Victory;

        StopPlayerWeapons();

        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(true);
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayVictory();
        }
        Debug.Log("VICTORY");
    }

    void StopPlayerWeapons()
    {
        if (playerHealth == null)
            return;

        GameObject player = playerHealth.gameObject;

        PlayerController controller =
            player.GetComponent<PlayerController>();

        AutoBow bow =
            player.GetComponent<AutoBow>();

        OrbitBladeWeapon blades =
            player.GetComponent<OrbitBladeWeapon>();

        RuneStaffWeapon staff =
            player.GetComponent<RuneStaffWeapon>();

        if (controller != null)
            controller.enabled = false;

        if (bow != null)
            bow.enabled = false;

        if (blades != null)
            blades.enabled = false;

        if (staff != null)
            staff.enabled = false;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
