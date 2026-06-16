using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;


public class Mole : MonoBehaviour, IPointerClickHandler
{

    bool shown = false;

    private MoleGameConfigure m_GameConfigure;
    private MoleGameScoreService m_ScoreService;

    private CancellationTokenSource m_MoleMoveCts;


    [Inject]
    public void Construct(MoleGameConfigure moleGameConfigure, MoleGameScoreService scoreService)
    {
        m_GameConfigure = moleGameConfigure;
        m_ScoreService = scoreService;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        m_MoleMoveCts?.Cancel();

        if (shown)
        {
            m_ScoreService.AddScore(1);
        }
        gameObject.SetActive(false);
        shown = false;
    }

    public void ResetMole()
    {
        m_MoleMoveCts?.Cancel();

        shown = false;
        gameObject.SetActive(false);
        transform.localPosition = Vector3.zero;
    }

    public void Spawn()
    {
        shown = true;
        gameObject.SetActive(true);
        Move(m_GameConfigure.moleMoveTime, m_GameConfigure.moleWaitTime, m_GameConfigure.moleMoveDisatnce).Forget();
    }

    private async UniTask Move(float upTime, float waitTime, float moveDisatnce)
    {
        m_MoleMoveCts?.Cancel();
        m_MoleMoveCts?.Dispose();
        m_MoleMoveCts = new CancellationTokenSource();

        try
        {
            float elapse = 0;
            while (elapse < upTime)
            {
                m_MoleMoveCts.Token.ThrowIfCancellationRequested();
                elapse += Time.deltaTime;
                float t = elapse/ upTime;
                transform.localPosition = new Vector3(0, t * moveDisatnce, 0);
                await UniTask.Yield();
            }
            transform.localPosition = new Vector3(0, moveDisatnce, 0);

            elapse = 0;
            while (elapse < waitTime)
            {
                m_MoleMoveCts.Token.ThrowIfCancellationRequested();
                elapse += Time.deltaTime;
                await UniTask.Yield();
            }

            elapse = 0;
            while(elapse < upTime)
            {
                m_MoleMoveCts.Token.ThrowIfCancellationRequested();
                elapse += Time.deltaTime;
                float t = elapse / upTime;
                transform.localPosition = new Vector3(0, moveDisatnce-t * moveDisatnce, 0);
                await UniTask.Yield();
            }
        }
        catch (OperationCanceledException)
        {

        }
        finally
        {
            ResetMole();
        }
    }
}
