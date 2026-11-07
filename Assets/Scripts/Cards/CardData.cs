
using UnityEngine;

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
}
