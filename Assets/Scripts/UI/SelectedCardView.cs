
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectedCardView : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text nameText;
    public TMP_Text costText;
    public Image cardIcon;
    public Button button;

    public void Setup(
        CardData card,
        int index,
        Action<int> onRemove)
    {
        nameText.text = card.cardName;

        if (costText != null)
        {
            costText.text =
                card.energyCost.ToString();
        }

        if (cardIcon != null)
        {
            cardIcon.sprite = card.artwork;
            cardIcon.enabled = card.artwork != null;
            cardIcon.preserveAspect = true;
        }

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(() =>
        {
            onRemove?.Invoke(index);
        });
    }
}
