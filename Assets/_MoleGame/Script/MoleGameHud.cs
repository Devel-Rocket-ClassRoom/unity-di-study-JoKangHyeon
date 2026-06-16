using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;


public class MoleGameHud : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text timeLeftText;
    public TMP_Text highScoreText;
    public TMP_Text statusText;
    public Button restartButton;

    private MoleGameScoreService scoreService;
    private MoleGameDirectorService gameDirectorService;

    private const string c_ScoreTextFormat = "점수: {0}";
    private const string c_TimeLeftTextFormat = "남은 시간: {0}";
    private const string c_HighScoreTextFormat = "최고: {0}";

    private const string c_StatusGameEndTextFormat = "게임 종료! 점수 {0} / 최고 {1}\n'다시 시작'으로 새 판을 시작하세요.";
    private const string c_StatusNewGameStartText = "새 판 시작!";

    [Inject]
    public void Construct(MoleGameScoreService scoreService, MoleGameDirectorService  gameDirectorService)
    {
        this.scoreService = scoreService;
        this.gameDirectorService = gameDirectorService;

        scoreService.OnScoreChanged += OnScoreChanged;
        scoreService.OnHighScoreChanged += OnHighScoreChanged;
        gameDirectorService.OnTimerTick += OnTimerTick;
        gameDirectorService.OnGameStart += OnGameStart;
        gameDirectorService.OnGameEnd += OnGameEnd;

        restartButton.onClick.AddListener(gameDirectorService.GameStart);
    }

    private void OnDestroy()
    {
        scoreService.OnScoreChanged -= OnScoreChanged;
        scoreService.OnHighScoreChanged -= OnHighScoreChanged;
        gameDirectorService.OnTimerTick -= OnTimerTick;
        gameDirectorService.OnGameStart -= OnGameStart;
        gameDirectorService.OnGameEnd -= OnGameEnd;

        restartButton.onClick.RemoveListener(gameDirectorService.GameStart);
    }

    private void OnHighScoreChanged(int score)
    {
        highScoreText.text = string.Format(c_HighScoreTextFormat, score);
    }

    private void OnScoreChanged(int score)
    {
        scoreText.text = string.Format(c_ScoreTextFormat, score);
    }
    
    private void OnTimerTick(int timeLeft)
    {
        timeLeftText.text = string.Format(c_TimeLeftTextFormat, timeLeft);
    }

    private void OnGameStart()
    {
        statusText.text = c_StatusNewGameStartText;
    }

    private void OnGameEnd()
    {
        statusText.text = string.Format(c_StatusGameEndTextFormat, scoreService.GetScore(), scoreService.getHighScore());
    }
}
