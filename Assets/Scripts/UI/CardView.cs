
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

    [Header("Card Artwork")]
    public Image cardIcon;


    public void Setup(
        CardData card,
        int cardIndex,
        int currentEnergy,
        bool requirementsMet,
        Action<int> onCardClicked)
    {

        if (card == null) return;

        if (cardIcon != null)
        {
            cardIcon.sprite = card.artwork;
            cardIcon.enabled = card.artwork != null;
        }


        cardNameText.text = card.cardName;

        cardCostText.text =
            "Cost: " + card.energyCost;

        cardDescriptionText.text =
            card.description;

        bool enoughEnergy =
            currentEnergy >= card.energyCost;

        cardButton.interactable =
            enoughEnergy && requirementsMet;

        cardButton.onClick.RemoveAllListeners();

        int selectedIndex = cardIndex;

        cardButton.onClick.AddListener(
            () => onCardClicked?.Invoke(selectedIndex)
        );
    }
}
