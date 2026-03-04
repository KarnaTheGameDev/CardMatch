using UnityEngine;
using UnityEngine.UI;

public class ButtonBehaviour : MonoBehaviour
{
    public Button thisButton;
    public Image cardImage;

    public Sprite defaultSprite;
    public Sprite revealedSprite;

    public bool isRevealed = false;
    public bool isMatched = false;
    public string buttonID;

    void Awake()
    {
        thisButton = GetComponent<Button>();
        cardImage = GetComponent<Image>();
        thisButton.onClick.AddListener(OnButtonClick);
    }

    public void SetUpButton(CardData cardData, Sprite backSprite)
    {
        buttonID = cardData.cardID;
        revealedSprite = cardData.cardSprite;
        defaultSprite = backSprite;

        cardImage.sprite = defaultSprite;
        isRevealed = false;
        isMatched = false;
    }

    public void RevealCard()
    {
        if (isMatched)
            return;

        cardImage.sprite = revealedSprite;
        isRevealed = true;
    }

    public void HideCard()
    {
        if (isMatched)
            return;

        cardImage.sprite = defaultSprite;
        isRevealed = false;
    }

    public void SetMatch()
    {
        isMatched = true;
        thisButton.interactable = false;
    }

    public void OnButtonClick()
    {
        Debug.Log("Clicked " + buttonID);

        if (isRevealed || isMatched)
            return;

        GameController.Instance.SelectCard(this);
    }
}
