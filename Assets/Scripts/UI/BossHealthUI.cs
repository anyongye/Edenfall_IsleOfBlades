
using UnityEngine;
using TMPro;

public class BossHealthUI : MonoBehaviour
{
    public TextMeshProUGUI bossHPText;

    private BossController boss;
    private EnemyHealth bossHealth;

    void Update()
    {
        if (bossHPText == null)
            return;

        if (boss == null)
        {
            boss = FindFirstObjectByType<BossController>();

            if (boss != null)
            {
                bossHealth =
                    boss.GetComponent<EnemyHealth>();
            }
        }

        if (boss == null || bossHealth == null)
        {
            bossHPText.gameObject.SetActive(false);
            return;
        }

        bossHPText.gameObject.SetActive(true);

        string phase = boss.IsPhaseTwo
            ? "PHASE II"
            : "PHASE I";

        bossHPText.text =
            "WARDEN OF EDEN  " +
            Mathf.CeilToInt(
                bossHealth.GetCurrentHealth()
            ) +
            " / " +
            Mathf.CeilToInt(
                bossHealth.maxHealth
            ) +
            "  " + phase;
    }
}
