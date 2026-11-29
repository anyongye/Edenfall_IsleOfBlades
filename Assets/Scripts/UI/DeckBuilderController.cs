
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckBuilderController : MonoBehaviour
{
    [Header("Card Library")]
    public CardLibrary cardLibrary;

    [Header("Panel")]
    public GameObject deckBuilderPanel;

    [Header("Containers")]
    public Transform cardLibraryContainer;
    public Transform selectedDeckContainer;

    [Header("Prefabs")]
    public LibraryCardView libraryCardPrefab;
    public SelectedCardView selectedCardPrefab;

    [Header("Text")]
    public TMP_Text deckCountText;
    public TMP_Text statusText;

    [Header("Buttons")]
    public Button saveDeckButton;

    [Header("Scroll View")]
    public ScrollRect cardLibraryScrollRect;

    [Header("Main Menu")]
    public GameObject mainMenuPanel;

    private List<CardData> workingDeck =
        new List<CardData>();

    private readonly List<GameObject> libraryViews =
        new List<GameObject>();

    private readonly List<GameObject> deckViews =
        new List<GameObject>();

    void Start()
    {
        if (deckBuilderPanel != null)
            deckBuilderPanel.SetActive(false);
    }

    public void OpenDeckBuilder()
    {
        if (cardLibrary == null)
        {
            Debug.LogError(
                "CardLibrary is missing."
            );
            return;
        }

        workingDeck =
            DeckSaveSystem.LoadDeck(cardLibrary);

        deckBuilderPanel.SetActive(true);
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false);
        }

        BuildLibrary();
        RefreshDeck();
        Canvas.ForceUpdateCanvases();

        if (cardLibraryScrollRect != null)
        {
            cardLibraryScrollRect.StopMovement();
            cardLibraryScrollRect.verticalNormalizedPosition = 1f;
        }

        SetStatus(
            "Select cards to build your deck."
        );
    }

    public void CloseDeckBuilder()
    {
        deckBuilderPanel.SetActive(false);

        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(true);
        }
    }

    void BuildLibrary()
    {
        ClearViews(libraryViews);

        foreach (CardData card in cardLibrary.allCards)
        {
            if (card == null)
                continue;

            LibraryCardView view = Instantiate(
                libraryCardPrefab,
                cardLibraryContainer
            );

            view.Setup(card, AddCard);

            libraryViews.Add(view.gameObject);
        }
    }

    public void AddCard(CardData card)
    {
        if (card == null ||
            !cardLibrary.allCards.Contains(card))
            return;

        if (workingDeck.Count >= CardLibrary.DeckSize)
        {
            SetStatus(
                "Deck is full. Remove a card first."
            );
            return;
        }

        int copies = 0;

        foreach (CardData selected in workingDeck)
        {
            if (selected == card)
                copies++;
        }

        if (copies >= CardLibrary.MaxCopies)
        {
            SetStatus(
                "Maximum 2 copies of each card."
            );
            return;
        }

        workingDeck.Add(card);

        RefreshDeck();

        SetStatus(
            card.cardName + " added."
        );
    }

    public void RemoveCard(int index)
    {
        if (index < 0 ||
            index >= workingDeck.Count)
            return;

        string removedName =
            workingDeck[index].cardName;

        workingDeck.RemoveAt(index);

        RefreshDeck();

        SetStatus(
            removedName + " removed."
        );
    }

    public void ResetDeck()
    {
        workingDeck = new List<CardData>(
            cardLibrary.defaultDeck
        );

        RefreshDeck();

        SetStatus(
            "Default deck restored."
        );
    }

    public void SaveDeck()
    {
        if (!DeckSaveSystem.SaveDeck(
            workingDeck,
            cardLibrary))
        {
            SetStatus(
                "Your deck must contain exactly 8 cards."
            );
            return;
        }

        Debug.Log(
            "Deck Builder: Deck saved successfully."
        );

        CloseDeckBuilder();
    }

    void RefreshDeck()
    {
        ClearViews(deckViews);

        for (int i = 0; i < workingDeck.Count; i++)
        {
            SelectedCardView view = Instantiate(
                selectedCardPrefab,
                selectedDeckContainer
            );

            view.Setup(
                workingDeck[i],
                i,
                RemoveCard
            );

            deckViews.Add(view.gameObject);
        }

        if (deckCountText != null)
        {
            deckCountText.text =
                workingDeck.Count +
                " / " +
                CardLibrary.DeckSize;
        }

        if (saveDeckButton != null)
        {
            saveDeckButton.interactable =
                cardLibrary.IsValidDeck(workingDeck);
        }
    }

    void ClearViews(List<GameObject> views)
    {
        foreach (GameObject view in views)
        {
            if (view != null)
            {
                view.SetActive(false);
                Destroy(view);
            }
        }

        views.Clear();
    }

    void SetStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
