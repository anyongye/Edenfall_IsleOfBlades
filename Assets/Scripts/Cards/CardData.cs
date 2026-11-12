
using UnityEngine;

public enum WeaponRequirement
{
    None,
    Bow,
    Blades,
    Staff
}

[CreateAssetMenu(
    fileName = "NewCard",
    menuName = "Edenfall/Card"
)]
public class CardData : ScriptableObject
{
    [Header("Card Information")]
    public string cardName;

    [TextArea(2, 4)]
    public string description;

    public Sprite artwork;
    public int energyCost = 1;

    [Header("Card Effect")]
    public CardEffectType effectType;
    public float effectValue = 0.15f;

    [Header("Requirements")]
    public WeaponRequirement requiredWeapon =
        WeaponRequirement.None;
}
