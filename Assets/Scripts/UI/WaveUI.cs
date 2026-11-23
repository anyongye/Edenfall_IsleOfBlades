
using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    [Header("References")]
    public WaveManager waveManager;
    public CardManager cardManager;

    [Header("Text UI")]
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI enemyCountText;
    public TextMeshProUGUI phaseText;

    void Update()
    {
        if (waveManager == null ||
            cardManager == null)
            return;

        if (waveText != null)
        {
            waveText.text = waveManager.IsBossFight
                ? "FINAL BOSS"
                : "Wave: " + waveManager.CurrentWave;
        }

        if (enemyCountText != null)
        {
            enemyCountText.gameObject.SetActive(
                !waveManager.IsBossFight
            );

            enemyCountText.text =
                "Enemies: " +
                waveManager.RemainingEnemies;
        }

        if (phaseText == null)
            return;

        if (waveManager.IsVictory)
        {
            phaseText.text = "VICTORY";
        }
        else if (waveManager.playerHealth != null &&
                 waveManager.playerHealth.IsDead)
        {
            phaseText.text = "GAME OVER";
        }
        else if (cardManager.IsCardPhase)
        {
            phaseText.text = "CARD PHASE";
        }
        else if (waveManager.IsBossFight)
        {
            phaseText.text = "WARDEN OF EDEN";
        }
        else if (waveManager.RemainingEnemies == 0)
        {
            phaseText.text = "PREPARE FOR BATTLE";
        }
        else
        {
            phaseText.text = "COMBAT";
        }
    }
}
