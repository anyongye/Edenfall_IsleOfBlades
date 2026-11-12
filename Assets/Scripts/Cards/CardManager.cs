
using System;
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [Header("References")]
    public DeckManager deckManager;
    public CardEffectResolver effectResolver;

    [Header("Energy")]
    public int maxEnergy = 5;
    public int currentEnergy;

    public bool IsCardPhase { get; private set; }

    // UI listens to this event
    public event Action OnCardUIChanged;

    // WaveManager listens to this event
    public event Action OnCardPhaseEnded;

    private float previousTimeScale = 1f;

    void Start()
    {
        currentEnergy = maxEnergy;
    }

    void Update()
    {
        if (!IsCardPhase)
            return;

        // Keep keyboard shortcuts for debugging
        if (Input.GetKeyDown(KeyCode.Alpha1))
            PlayCard(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            PlayCard(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            PlayCard(2);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            PlayCard(3);

        if (Input.GetKeyDown(KeyCode.C))
            EndCardPhase();
    }

    public void StartCardPhase()
    {
        if (IsCardPhase ||
            deckManager == null ||
            effectResolver == null)
        {
            Debug.LogWarning(
                "Cannot start card phase."
            );
            return;
        }

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        currentEnergy = maxEnergy;
        IsCardPhase = true;

        deckManager.DrawCards(4);

        Debug.Log("=== CARD PHASE STARTED ===");

        OnCardUIChanged?.Invoke();
    }

    public void PlayCard(int index)
    {
        if (!IsCardPhase)
            return;

        CardData card = deckManager.GetCard(index);

        if (card == null)
            return;

        if (currentEnergy < card.energyCost)
        {
            Debug.Log("Not enough energy!");
            return;
        }
        if (effectResolver == null || !effectResolver.CanApply(card))
        {
            Debug.Log(
                "Card requirements not met: " +
                card.cardName
            );
            return;
        }

        currentEnergy -= card.energyCost;

        effectResolver.ApplyEffect(card);
        deckManager.DiscardCard(index);

        Debug.Log(
            "Played: " + card.cardName +
            " | Energy: " + currentEnergy
        );

        OnCardUIChanged?.Invoke();
    }

    public void EndCardPhase()
    {
        if (!IsCardPhase)
            return;

        deckManager.DiscardHand();

        IsCardPhase = false;
        Time.timeScale = previousTimeScale;

        OnCardUIChanged?.Invoke();

        Debug.Log("=== CARD PHASE ENDED ===");

        OnCardPhaseEnded?.Invoke();
    }

    void OnDisable()
    {
        if (IsCardPhase)
        {
            IsCardPhase = false;
            Time.timeScale = previousTimeScale;
            OnCardUIChanged?.Invoke();
        }
    }
}
