
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "CardLibrary",
    menuName = "Edenfall/Card Library"
)]
public class CardLibrary : ScriptableObject
{
    public const int DeckSize = 8;
    public const int MaxCopies = 2;

    [Header("All Available Cards")]
    public List<CardData> allCards =
        new List<CardData>();

    [Header("Default Deck")]
    public List<CardData> defaultDeck =
        new List<CardData>();

    public CardData FindCard(string id)
    {
        foreach (CardData card in allCards)
        {
            if (card != null && card.name == id)
                return card;
        }

        return null;
    }

    public bool IsValidDeck(List<CardData> deck)
    {
        if (deck == null || deck.Count != DeckSize)
            return false;

        Dictionary<CardData, int> counts =
            new Dictionary<CardData, int>();

        foreach (CardData card in deck)
        {
            if (card == null ||
                !allCards.Contains(card))
                return false;

            if (!counts.ContainsKey(card))
                counts[card] = 0;

            counts[card]++;

            if (counts[card] > MaxCopies)
                return false;
        }

        return true;
    }
}
