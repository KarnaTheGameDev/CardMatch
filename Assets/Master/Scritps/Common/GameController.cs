using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public static GameController Instance;

    public GameState CurrentState { get; private set; }

    public int matchScore = 100;
    public int mismatchPenalty = 10;
    public int comboBonus = 25;

    private int score;
    private int moves;
    private int comboCount;

    private int totalPairs;
    private int matchedPairs;

    private ButtonBehaviour firstCard;
    private ButtonBehaviour secondCard;

    private List<ButtonBehaviour> activeCards = new List<ButtonBehaviour>();

    [SerializeField]
    private AddButtonsScripts spawner;

    private void Awake()
    {
        Instance = this;
    }

    public void StartGameFlow(DifficultyType difficulty)
    {
        UIManager.Instance.ShowGame();
        spawner.StartSpawning(difficulty);
    }

    public void StartGame(List<ButtonBehaviour> cards)
    {
        CurrentState = GameState.Initializing;

        activeCards = cards;
        totalPairs = cards.Count / 2;
        matchedPairs = 0;

        score = 0;
        moves = 0;
        comboCount = 0;

        UIManager.Instance.UpdateScore(score);
        UIManager.Instance.UpdateMoves(moves);

        CurrentState = GameState.Playing;
    }

    public void SelectCard(ButtonBehaviour selected)
    {
        if (CurrentState != GameState.Playing)
            return;

        if (firstCard == null)
        {
            firstCard = selected;
            selected.RevealCard();
            return;
        }

        if (selected == firstCard)
            return;

        secondCard = selected;
        secondCard.RevealCard();

        moves++;
        UIManager.Instance.UpdateMoves(moves);

        CurrentState = GameState.Checking;
        StartCoroutine(CheckMatch());
    }

    private IEnumerator CheckMatch()
    {
        yield return new WaitForSeconds(0.6f);

        if (firstCard.buttonID == secondCard.buttonID)
            HandleMatch();
        else
            HandleMismatch();

        firstCard = null;
        secondCard = null;

        if (matchedPairs >= totalPairs)
            HandleWin();
        else
            CurrentState = GameState.Playing;
    }

    private void HandleMatch()
    {
        firstCard.SetMatch();
        secondCard.SetMatch();

        matchedPairs++;
        comboCount++;
        score += matchScore + (comboCount * comboBonus);

        UIManager.Instance.UpdateScore(score);
        AudioManager.Instance.PlayMatch();
    }

    private void HandleMismatch()
    {
        firstCard.HideCard();
        secondCard.HideCard();

        comboCount = 0;

        if (score > 0)
            score -= mismatchPenalty;

        UIManager.Instance.UpdateScore(score);
        AudioManager.Instance.PlayMismatch();
    }

    private void HandleWin()
    {
        CurrentState = GameState.GameOver;
        AudioManager.Instance.PlayGameOver();
        UIManager.Instance.ShowEnd(score, moves);
    }
}