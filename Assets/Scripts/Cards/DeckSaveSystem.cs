
using System;
using System.Collections.Generic;
using UnityEngine;

public static class DeckSaveSystem
{
    private const string SaveKey =
        "Edenfall.CustomDeck.V1";

    [Serializable]
    private class DeckSaveData
    {
        public List<string> cardIds =
            new List<string>();
    }

    public static bool SaveDeck(
        List<CardData> deck,
        CardLibrary library)
    {
        if (library == null ||
            !library.IsValidDeck(deck))
            return false;

        DeckSaveData data = new DeckSaveData();

        foreach (CardData card in deck)
        {
            data.cardIds.Add(card.name);
        }

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();

        Debug.Log("Custom deck saved.");

        return true;
    }

    public static List<CardData> LoadDeck(
        CardLibrary library)
    {
        if (library == null)
            return new List<CardData>();

        if (PlayerPrefs.HasKey(SaveKey))
        {
            try
            {
                string json =
                    PlayerPrefs.GetString(SaveKey);

                DeckSaveData data =
                    JsonUtility.FromJson<DeckSaveData>(
                        json
                    );

                List<CardData> result =
                    new List<CardData>();

                if (data != null &&
                    data.cardIds != null)
                {
                    foreach (string id in data.cardIds)
                    {
                        CardData card =
                            library.FindCard(id);

                        if (card != null)
                            result.Add(card);
                    }
                }

                if (library.IsValidDeck(result))
                    return result;
            }
            catch (Exception exception)
            {
                Debug.LogWarning(
                    "Could not load custom deck: " +
                    exception.Message
                );
            }
        }

        if (!library.IsValidDeck(library.defaultDeck))
        {
            Debug.LogError(
                "CardLibrary default deck is invalid."
            );

            return new List<CardData>();
        }

        return new List<CardData>(
            library.defaultDeck
        );
    }

    public static void ClearSavedDeck()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}
