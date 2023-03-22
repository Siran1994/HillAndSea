using System;
using System.Collections;
using UniRx;
using UnityEngine;

public class TimeManager: MonoBehaviour
{
    public static TimeManager Instance;
    private void Awake()
    {
        Instance = this;
    }
    public void DelayCallBack(float Delay, Action CallBack)//不会随对象销毁而销毁
    {
        Observable.Timer(TimeSpan.FromSeconds(Delay))
           .Subscribe(delegate
           {
               CallBack();
           })
           .AddTo(this);
    }

    public void DelayForSecondsAction(float time, Action action = null)
    {
        StartCoroutine(WaitForSecondsAction(time, action));
    }

    public void DelayForEndOfFrameAction(Action action = null)
    {
        StartCoroutine(WaitForEndOfFrameAction(action));
    }

    public static IEnumerator Timer(float Seconds, Action callback)
    {
        yield return new WaitForSeconds(Seconds);
        callback();
    }

    IEnumerator WaitForSecondsAction(float time, Action action = null)
    {
        yield return new WaitForSeconds(time);
        if (action != null)
        {
            action.Invoke();
        }
    }

    IEnumerator WaitForEndOfFrameAction(Action action = null)
    {
        yield return new WaitForEndOfFrame();
        if (action != null)
        {
            action.Invoke();
        }
    }   
}
