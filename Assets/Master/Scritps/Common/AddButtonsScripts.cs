using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AddButtonsScripts : MonoBehaviour
{
    public Transform puzzleField;
    public ButtonBehaviour buttonPrefab;
    public List<CardData> cardDataList = new List<CardData>();
    public Sprite cardBackSprite;

    public GridLayoutGroup gridLayout;

    void Start()
    {
        gridLayout = puzzleField.GetComponent<GridLayoutGroup>();
    }

    public void StartSpawning(DifficultyType difficulty)
    {
        ClearBoard();
        SpawnButtons(difficulty);
    }

    private void SpawnButtons(DifficultyType difficulty)
    {
        int gridSizeX = 2;
        int gridSizeY = 2;
        gridLayout.cellSize = new Vector2(230, 250);
        gridLayout.spacing = new Vector2(50, 50);

        if (difficulty == DifficultyType.Medium)
        {
            gridSizeX = 2;
            gridSizeY = 3;
            gridLayout.cellSize = new Vector2(180, 200);
        }
        else if (difficulty == DifficultyType.Hard)
        {
            gridSizeX = 3;
            gridSizeY = 10;
            gridLayout.spacing = new Vector2(30, 50);
            gridLayout.cellSize = new Vector2(140, 150);
        }

        int totalCards = gridSizeX * gridSizeY;
        int requiredPairs = totalCards / 2;

        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = gridSizeY;

        List<CardData> selectedCards = new List<CardData>();

        for (int i = 0; i < requiredPairs; i++)
            selectedCards.Add(cardDataList[i]);

        List<CardData> shuffledCards = new List<CardData>();

        foreach (CardData data in selectedCards)
        {
            shuffledCards.Add(data);
            shuffledCards.Add(data);
        }

        for (int i = 0; i < shuffledCards.Count; i++)
        {
            CardData temp = shuffledCards[i];
            int randomIndex = Random.Range(i, shuffledCards.Count);
            shuffledCards[i] = shuffledCards[randomIndex];
            shuffledCards[randomIndex] = temp;
        }

        List<ButtonBehaviour> spawnedButtons = new List<ButtonBehaviour>();

        for (int i = 0; i < shuffledCards.Count; i++)
        {
            ButtonBehaviour button = Instantiate(buttonPrefab, puzzleField);
            button.SetUpButton(shuffledCards[i], cardBackSprite);
            spawnedButtons.Add(button);
        }

        GameController.Instance.StartGame(spawnedButtons);
    }

    private void ClearBoard()
    {
        for (int i = puzzleField.childCount - 1; i >= 0; i--)
            Destroy(puzzleField.GetChild(i).gameObject);
    }
}
