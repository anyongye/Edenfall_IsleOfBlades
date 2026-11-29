
using UnityEngine;

public class CardEffectResolver : MonoBehaviour
{
    [Header("Starting Weapons")]
    public bool startWithBow = true;
    public bool startWithBlades = false;
    public bool startWithStaff = false;

    private AutoBow bow;
    private OrbitBladeWeapon blades;
    private RuneStaffWeapon staff;

    [Header("Player References")]
    public PlayerHealth playerHealth;
    public PlayerController playerController;

    void Awake()
    {
        bow = GetComponent<AutoBow>();
        blades = GetComponent<OrbitBladeWeapon>();
        staff = GetComponent<RuneStaffWeapon>();

        if (bow != null)
            bow.enabled = startWithBow;

        if (blades != null)
            blades.enabled = startWithBlades;

        if (staff != null)
            staff.enabled = startWithStaff;

        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerController == null)
            playerController = GetComponent<PlayerController>();
    }

    public bool HasWeapon(WeaponRequirement weapon)
    {
        switch (weapon)
        {
            case WeaponRequirement.None:
                return true;

            case WeaponRequirement.Bow:
                return bow != null && bow.enabled;

            case WeaponRequirement.Blades:
                return blades != null && blades.enabled;

            case WeaponRequirement.Staff:
                return staff != null && staff.enabled;
        }

        return false;
    }

    public bool CanApply(CardData card)
    {
        if (card == null)
            return false;

        if (!HasWeapon(card.requiredWeapon))
            return false;

        switch (card.effectType)
        {
            case CardEffectType.EquipBow:
                return bow != null;

            case CardEffectType.EquipBlades:
                return blades != null;

            case CardEffectType.EquipStaff:
                return staff != null;

            case CardEffectType.BowPiercing:
                return HasWeapon(WeaponRequirement.Bow);

            case CardEffectType.DancingSteel:
                return HasWeapon(WeaponRequirement.Blades);

            case CardEffectType.AddLightningChain:
                return HasWeapon(WeaponRequirement.Staff);

            case CardEffectType.HealPlayer:
                return playerHealth != null &&
                       !playerHealth.IsFullHealth;

            case CardEffectType.IncreaseMoveSpeed:
                return playerController != null;

            default:
                return true;
        }
    }

    public void ApplyEffect(CardData card)
    {
        if (!CanApply(card))
        {
            Debug.LogWarning(
                "Cannot use card: " +
                (card != null ? card.cardName : "null")
            );
            return;
        }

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

            case CardEffectType.EquipBow:
                if (!bow.enabled)
                    bow.enabled = true;
                else
                    bow.IncreaseDamage(1.2f);
                break;

            case CardEffectType.EquipBlades:
                if (!blades.enabled)
                    blades.enabled = true;
                else
                    blades.AddBlade();
                break;

            case CardEffectType.EquipStaff:
                if (!staff.enabled)
                    staff.enabled = true;
                else
                    staff.IncreaseDamage(1.2f);
                break;

            case CardEffectType.BowPiercing:
                bow.AddPierce();
                break;

            case CardEffectType.DancingSteel:
                blades.IncreaseRotationSpeed(1.25f);
                blades.IncreaseDamage(1.15f);
                break;

            case CardEffectType.AddLightningChain:
                staff.AddChain();
                break;

            // Eden's Blessing
            case CardEffectType.HealPlayer:
                if (playerHealth != null)
                {
                    playerHealth.Heal(card.effectValue);
                }
                break;

            // Windrunner
            case CardEffectType.IncreaseMoveSpeed:
                if (playerController != null)
                {
                    playerController.IncreaseMoveSpeed(
                        card.effectValue
                    );
                }
                break;
        }
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(
                AudioManager.Instance.cardPlay
            );
        }
        Debug.Log("Applied card: " + card.cardName);
    }
}
