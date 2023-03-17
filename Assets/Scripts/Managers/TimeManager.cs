using System;
using UniRx;
using UnityEngine;

public class TimeManager: MonoBehaviour
{
    public static TimeManager Instance;
    private void Awake()
    {
        Instance = this;
    }
    public void DelayCallBack(float Delay, Action CallBack)
    {
        Observable.Timer(TimeSpan.FromSeconds(Delay))
           .Subscribe(delegate
           {
               CallBack();
           })
           .AddTo(this);
    }
}
