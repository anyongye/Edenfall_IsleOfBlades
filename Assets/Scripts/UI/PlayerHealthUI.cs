
using UnityEngine;
using TMPro;

public class PlayerHealthUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public TextMeshProUGUI hpText;

    void Update()
    {
        if (playerHealth == null || hpText == null)
        {
            return;
        }

        float current = playerHealth.GetCurrentHealth();
        float maximum = playerHealth.maxHealth;

        hpText.text = "HP: " +
            Mathf.CeilToInt(current) +
            " / " +
            Mathf.CeilToInt(maximum);
    }
}
