
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LibraryCardView : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text nameText;
    public TMP_Text descriptionText;
    public TMP_Text costText;
    public Button button;

    [Header("Artwork")]
    public Image cardIcon;

    public void Setup(
        CardData card,
        Action<CardData> onClick)
    {
        nameText.text = card.cardName;
        descriptionText.text = card.description;

        costText.text =
            card.energyCost.ToString();

        if (cardIcon != null)
        {
            cardIcon.sprite = card.artwork;
            cardIcon.enabled = card.artwork != null;
            cardIcon.preserveAspect = true;
        }

        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(() =>
        {
            onClick?.Invoke(card);
        });
    }
}
