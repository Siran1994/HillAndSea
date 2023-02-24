using System;
using UniRx;

public class TimeManager : MonoSigleton<TimeManager>
{
    new void Awake()
    {
        base.Awake();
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
