
using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    [Header("Starting Deck")]
    public List<CardData> startingDeck = new List<CardData>();

    [Header("Custom Deck")]
    public CardLibrary cardLibrary;

    private List<CardData> drawPile = new List<CardData>();
    private List<CardData> hand = new List<CardData>();
    private List<CardData> discardPile = new List<CardData>();

    public IReadOnlyList<CardData> Hand => hand;

    void Start()
    {
        InitializeDeck();
    }

    public void InitializeDeck()
    {

        if (cardLibrary != null)
        {
            List<CardData> customDeck =
                DeckSaveSystem.LoadDeck(cardLibrary);

            if (cardLibrary.IsValidDeck(customDeck))
            {
                startingDeck = customDeck;

                Debug.Log(
                    "Loaded custom deck: " +
                    startingDeck.Count + " cards"
                );
            }
        }


        drawPile.Clear();
        hand.Clear();
        discardPile.Clear();

        foreach (CardData card in startingDeck)
        {
            if (card != null)
                drawPile.Add(card);
        }

        Shuffle(drawPile);
        Debug.Log("Deck initialized: " + drawPile.Count);
    }

    public void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (drawPile.Count == 0)
            {
                ReshuffleDiscardPile();
            }

            if (drawPile.Count == 0)
                break;

            CardData card = drawPile[0];
            drawPile.RemoveAt(0);
            hand.Add(card);
        }

        PrintHand();
    }

    public CardData GetCard(int index)
    {
        if (index < 0 || index >= hand.Count)
            return null;

        return hand[index];
    }

    public void DiscardCard(int index)
    {
        if (index < 0 || index >= hand.Count)
            return;

        discardPile.Add(hand[index]);
        hand.RemoveAt(index);
    }

    public void DiscardHand()
    {
        discardPile.AddRange(hand);
        hand.Clear();
    }

    public void AddCard(CardData card)
    {
        if (card != null)
            discardPile.Add(card);
    }

    void ReshuffleDiscardPile()
    {
        if (discardPile.Count == 0)
            return;

        drawPile.AddRange(discardPile);
        discardPile.Clear();

        Shuffle(drawPile);
        Debug.Log("Discard pile reshuffled.");
    }

    void Shuffle(List<CardData> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            CardData temp = cards[i];
            cards[i] = cards[randomIndex];
            cards[randomIndex] = temp;
        }
    }

    public void PrintHand()
    {
        Debug.Log("----- CURRENT HAND -----");

        for (int i = 0; i < hand.Count; i++)
        {
            Debug.Log(
                (i + 1) + ": " +
                hand[i].cardName +
                " | Cost: " + hand[i].energyCost
            );
        }
    }
}
