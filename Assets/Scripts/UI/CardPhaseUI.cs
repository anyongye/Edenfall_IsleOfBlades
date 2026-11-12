
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CardPhaseUI : MonoBehaviour
{
    [Header("System")]
    public CardManager cardManager;

    [Header("UI")]
    public GameObject cardPanel;
    public Transform handContainer;
    public CardView cardPrefab;
    public TextMeshProUGUI energyText;
    public Button endPhaseButton;

    private readonly List<CardView> activeCards =
        new List<CardView>();

    void OnEnable()
    {
        if (cardManager != null)
        {
            cardManager.OnCardUIChanged += RefreshUI;
        }
    }

    void Start()
    {
        if (endPhaseButton != null)
        {
            endPhaseButton.onClick.AddListener(
                EndCardPhase
            );
        }

        RefreshUI();
    }

    public void RefreshUI()
    {
        if (cardManager == null ||
            cardPanel == null)
            return;

        bool isOpen = cardManager.IsCardPhase;

        cardPanel.SetActive(isOpen);

        if (!isOpen)
            return;

        if (handContainer == null ||
            cardPrefab == null ||
            energyText == null ||
            cardManager.deckManager == null)
        {
            Debug.LogError(
                "CardPhaseUI: Missing UI references!"
            );
            return;
        }

        ClearCards();

        energyText.text =
            "Energy: " +
            cardManager.currentEnergy +
            " / " +
            cardManager.maxEnergy;

        IReadOnlyList<CardData> hand =
            cardManager.deckManager.Hand;

        for (int i = 0; i < hand.Count; i++)
        {
            CardView newCard = Instantiate(
                cardPrefab,
                handContainer
            );


            bool requirementsMet =
                cardManager.effectResolver != null &&
                cardManager.effectResolver.CanApply(hand[i]);

            newCard.Setup(
                hand[i],
                i,
                cardManager.currentEnergy,
                requirementsMet,
                OnCardClicked
            );


            activeCards.Add(newCard);
        }
    }

    void ClearCards()
    {
        foreach (CardView card in activeCards)
        {
            if (card != null)
            {
                // Hide immediately, destroy at end of frame
                card.gameObject.SetActive(false);
                Destroy(card.gameObject);
            }
        }

        activeCards.Clear();
    }

    void OnCardClicked(int index)
    {
        if (cardManager == null)
            return;

        cardManager.PlayCard(index);
    }

    void EndCardPhase()
    {
        if (cardManager != null)
        {
            cardManager.EndCardPhase();
        }
    }

    void OnDisable()
    {
        if (cardManager != null)
        {
            cardManager.OnCardUIChanged -= RefreshUI;
        }

        if (endPhaseButton != null)
        {
            endPhaseButton.onClick.RemoveListener(
                EndCardPhase
            );
        }
    }
}
