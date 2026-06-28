using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class UIControl : MonoBehaviour
{
    [SerializeField] private GameObject wonScreen;
    [SerializeField] private GameObject lostScreen;
    [SerializeField] private GameObject restartScreen;
    
    [SerializeField] private TextMeshProUGUI scoreValue;
    [SerializeField] private TextMeshProUGUI timeLeft;

    [SerializeField] private Timer gameOverTimer;
    [SerializeField] private SoundPlayer soundPlayer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreValue.text = GameManager.Instance.Score.ToString();
        gameOverTimer.StartTimer(GameManager.TimeForGame);
        timeLeft.text = gameOverTimer.GetCurrentSecond().ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        GameManager.Instance.ScoreChanged += OnScoreChanged;
        GameManager.Instance.GameWonEvent += ShowWonScreen;
        GameManager.Instance.GameLostEvent += ShowLostScreen;
        gameOverTimer.SecondPassed += OnSecondPassed;
        gameOverTimer.Finished += OnGameTimerFinished;
    }

    private void OnDisable()
    {
        GameManager.Instance.ScoreChanged -= OnScoreChanged;
        GameManager.Instance.GameWonEvent -= ShowWonScreen;
        GameManager.Instance.GameLostEvent -= ShowLostScreen;
        gameOverTimer.SecondPassed -= OnSecondPassed;
        gameOverTimer.Finished -= OnGameTimerFinished;
    }

    public void ShowWonScreen()
    {
        wonScreen.SetActive(true);
        restartScreen.SetActive(true);
        
        soundPlayer.PlayGameWon();
    }

    public void ShowLostScreen()
    {
        lostScreen.SetActive(true);
        restartScreen.SetActive(true);
        
        soundPlayer.PlayGameLost();
    }
    
    private void OnScoreChanged()
    {
        scoreValue.text = GameManager.Instance.Score.ToString();
        scoreValue.gameObject.transform.DOKill();
        scoreValue.gameObject.transform.localScale = Vector3.one;
        scoreValue.gameObject.transform.DOPunchScale(Vector3.one * 0.2f, 0.3f);
    }

    private void OnSecondPassed(int secondPassed)
    {
        timeLeft.text = secondPassed.ToString();

        if (secondPassed <= 10)
        {
            timeLeft.gameObject.transform.DOPunchScale(Vector3.one * 0.3f, 1f);
            timeLeft.DOColor(Color.red, 1f);
            soundPlayer.PlayLastSeconds();
        }
    }

    private void OnGameTimerFinished()
    {
        GameManager.Instance.GameLost();
    }
}
