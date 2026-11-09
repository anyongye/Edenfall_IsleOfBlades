
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class CardView : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI cardNameText;
    public TextMeshProUGUI cardCostText;
    public TextMeshProUGUI cardDescriptionText;
    public Button cardButton;

    public void Setup(
        CardData card,
        int cardIndex,
        int currentEnergy,
        Action<int> onCardClicked)
    {
        if (card == null) return;

        cardNameText.text = card.cardName;
        cardCostText.text =
            "Cost: " + card.energyCost;
        cardDescriptionText.text =
            card.description;

        cardButton.onClick.RemoveAllListeners();

        cardButton.interactable =
            currentEnergy >= card.energyCost;

        int selectedIndex = cardIndex;

        cardButton.onClick.AddListener(
            () => onCardClicked?.Invoke(selectedIndex)
        );
    }
}
