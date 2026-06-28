using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager
{
    public event Action GameWonEvent;
    public event Action GameLostEvent;
    public event Action ScoreChanged;
    public event Action Promoting;
    
    private static GameManager _gameManager;

    public static GameManager Instance
    {
        get
        {
            _gameManager ??= new GameManager();
            return _gameManager;
        }
    }
    
    public const int TimeForGame = 60;

    private int _score;
    public bool IsGameFinished = false;

    public int Score
    {
        get => _score;
        set
        {
            _score = value;
            ScoreChanged?.Invoke();
            
            if (_score % 10 == 0)
                Promoting?.Invoke();
        }
    }

    public void GameWon()
    {
        Score += 10;
        IsGameFinished = true;
        Time.timeScale = 0;
        GameWonEvent?.Invoke();
    }

    public void GameLost()
    {
        IsGameFinished = true;
        Time.timeScale = 0;
        GameLostEvent?.Invoke();
    }

    public void RestartGame()
    {
        Reset();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }
    
    private void Reset()
    {
        _score = 0;
    }
}
