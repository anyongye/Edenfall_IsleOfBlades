
using UnityEngine;

public class CardManager : MonoBehaviour
{
    [Header("References")]
    public DeckManager deckManager;
    public CardEffectResolver effectResolver;

    [Header("Energy")]
    public int maxEnergy = 5;
    public int currentEnergy;

    private bool isCardPhase;
    private float previousTimeScale = 1f;

    void Start()
    {
        currentEnergy = maxEnergy;
    }

    void Update()
    {
        // C: enter or leave the test card phase
        if (Input.GetKeyDown(KeyCode.C))
        {
            if (isCardPhase)
                EndCardPhase();
            else
                StartCardPhase();
        }

        if (!isCardPhase)
            return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
            PlayCard(0);

        if (Input.GetKeyDown(KeyCode.Alpha2))
            PlayCard(1);

        if (Input.GetKeyDown(KeyCode.Alpha3))
            PlayCard(2);

        if (Input.GetKeyDown(KeyCode.Alpha4))
            PlayCard(3);
    }

    public void StartCardPhase()
    {
        if (isCardPhase || deckManager == null)
            return;

        isCardPhase = true;
        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;

        currentEnergy = maxEnergy;

        deckManager.DrawCards(4);

        Debug.Log("=== CARD PHASE STARTED ===");
        Debug.Log("Energy: " + currentEnergy);
        Debug.Log("Press 1-4 to play a card, C to finish.");
    }

    public void PlayCard(int index)
    {
        if (!isCardPhase || deckManager == null ||
            effectResolver == null)
            return;

        CardData card = deckManager.GetCard(index);

        if (card == null)
        {
            Debug.Log("No card in this slot.");
            return;
        }

        if (currentEnergy < card.energyCost)
        {
            Debug.Log("Not enough energy!");
            return;
        }

        currentEnergy -= card.energyCost;

        effectResolver.ApplyEffect(card);
        deckManager.DiscardCard(index);

        Debug.Log(
            "Played: " + card.cardName +
            " | Energy left: " + currentEnergy
        );

        deckManager.PrintHand();
    }

    public void EndCardPhase()
    {
        if (!isCardPhase)
            return;

        deckManager.DiscardHand();

        isCardPhase = false;
        Time.timeScale = previousTimeScale;

        Debug.Log("=== CARD PHASE ENDED ===");
    }

    void OnDisable()
    {
        if (isCardPhase)
        {
            isCardPhase = false;
            Time.timeScale = previousTimeScale;
        }
    }
}
