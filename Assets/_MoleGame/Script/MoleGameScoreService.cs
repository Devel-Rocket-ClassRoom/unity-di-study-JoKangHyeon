using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using VContainer.Unity;

public class MoleGameScoreService:IStartable, IDisposable
{
    private int m_Score;
    private int m_HighScore;

    public Action<int> OnScoreChanged = (_) => { };
    public Action<int> OnHighScoreChanged = (_) => { };

    private IMoleGameSaveService m_SaveService;
    private MoleGameDirectorService m_DirectorService;

    public MoleGameScoreService(IMoleGameSaveService saveService, MoleGameDirectorService directorService)
    {
        m_SaveService = saveService;
        m_DirectorService = directorService;

        m_DirectorService.OnGameEnd += GameEnd;
        m_DirectorService.OnGameStart += ResetScore;
    }

    public void AddScore(int score)
    {
        if (!m_DirectorService.IsPlaying)
            return;

        m_Score += score;
        OnScoreChanged?.Invoke(m_Score);
    }

    public int GetScore()
    {
        return m_Score;
    }

    public void ResetScore()
    {
        m_Score = 0;
        OnScoreChanged?.Invoke(m_Score);
    }

    public void SetHighScore(int score)
    {
        m_HighScore = score;
        OnHighScoreChanged.Invoke(m_HighScore);
    }

    public void GameEnd()
    {
        if (m_Score > m_HighScore)
        {
            m_HighScore = m_Score;
            OnHighScoreChanged?.Invoke(m_HighScore);
            m_SaveService.Save(m_HighScore);
        }
    }

    public int getHighScore()
    {
        return m_HighScore;
    }

    public void LoadScore() 
    {
        SetHighScore(m_SaveService.Load());
    }

    void IStartable.Start()
    {
        SetHighScore(m_SaveService.Load());
    }

    public void Dispose()
    {
        m_DirectorService.OnGameEnd -= GameEnd;
    }
}
