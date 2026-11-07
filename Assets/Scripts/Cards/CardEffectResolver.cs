
using UnityEngine;

public class CardEffectResolver : MonoBehaviour
{
    private AutoBow bow;
    private OrbitBladeWeapon blades;
    private RuneStaffWeapon staff;

    void Awake()
    {
        bow = GetComponent<AutoBow>();
        blades = GetComponent<OrbitBladeWeapon>();
        staff = GetComponent<RuneStaffWeapon>();
    }

    public void ApplyEffect(CardData card)
    {
        if (card == null) return;

        float multiplier = 1f + card.effectValue;

        switch (card.effectType)
        {
            case CardEffectType.AllDamage:
                if (bow != null)
                    bow.IncreaseDamage(multiplier);

                if (blades != null)
                    blades.IncreaseDamage(multiplier);

                if (staff != null)
                    staff.IncreaseDamage(multiplier);
                break;

            case CardEffectType.AllAttackSpeed:
                if (bow != null)
                    bow.IncreaseAttackSpeed(multiplier);

                if (blades != null)
                    blades.IncreaseRotationSpeed(multiplier);

                if (staff != null)
                    staff.IncreaseAttackSpeed(multiplier);
                break;

            case CardEffectType.AllRange:
                if (bow != null)
                    bow.IncreaseRange(multiplier);

                if (blades != null)
                    blades.IncreaseRange(multiplier);

                if (staff != null)
                    staff.IncreaseRange(multiplier);
                break;

            case CardEffectType.AddLightningChain:
                if (staff != null)
                    staff.AddChain();
                break;
        }

        Debug.Log("Applied card: " + card.cardName);
    }
}
