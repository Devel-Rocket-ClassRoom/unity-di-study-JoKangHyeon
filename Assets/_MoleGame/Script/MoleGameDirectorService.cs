using System;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class MoleGameDirectorService: ITickable, IStartable
{
    public Action<int> OnTimerTick = (_) => { };
    public Action OnGameStart = () => { };
    public Action OnGameEnd = () => { };

    float timer;
    float nextMoleSpawn;

    public bool IsPlaying { get; private set; } = false;

    private MoleGameConfigure m_Configure;

    public MoleGameDirectorService(MoleGameConfigure configure)
    {
        m_Configure = configure;
    }

    public void Start()
    {
        GameStart();
    }

    public void SpawnMole()
    {
        nextMoleSpawn -= m_Configure.moleSpawnTime;
        int selectedMole = UnityEngine.Random.Range(0,m_Configure.moles.Count);
        m_Configure.moles[selectedMole].Spawn();
    }

    public void Tick()
    {
        if (IsPlaying)
        {
            timer -= Time.deltaTime;
            if(timer <= 0)
            {
                timer = 0;
                OnTimerTick?.Invoke((int)timer);
                GameEnd();
                return;
            }

            if (timer < nextMoleSpawn)
            {
                SpawnMole();
            }

            OnTimerTick?.Invoke((int)timer);
        }
    }

    public void GameStart()
    {
        foreach(var mole in m_Configure.moles)
        {
            mole.ResetMole();
        }
        timer = m_Configure.gameTime;
        nextMoleSpawn = m_Configure.gameTime;


        OnGameStart?.Invoke();
        OnTimerTick?.Invoke((int)timer);
        IsPlaying = true;
    }


    private void GameEnd()
    {
        IsPlaying = false;
        OnGameEnd?.Invoke();
    }
}