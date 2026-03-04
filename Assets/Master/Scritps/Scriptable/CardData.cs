using UnityEngine;

// Creates an entry in the Right-Click Menu: Create -> CardMatch -> CardData
[CreateAssetMenu(fileName = "NewCardData", menuName = "CardMatch/CardData")]
public class CardData : ScriptableObject
{
    [Header("Identification")]
    public string cardID;

    [Header("Visuals")]
    public Sprite cardSprite;
    public string cardName;
}
