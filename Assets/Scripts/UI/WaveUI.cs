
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
            waveText.text =
                "Wave: " + waveManager.CurrentWave;
        }

        if (enemyCountText != null)
        {
            enemyCountText.text =
                "Enemies: " + waveManager.RemainingEnemies;
        }

        if (phaseText != null)
        {
            if (cardManager.IsCardPhase)
            {
                phaseText.text =
                    "CARD PHASE - Press 1-4, C to continue";
            }
            else
            {
                phaseText.text = "COMBAT";
            }
        }
    }
}
