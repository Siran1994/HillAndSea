using System;
using UniRx;

public class TimeManager 
{
    public static void DelayCallBack(float Delay, Action CallBack)
    {
        Observable.Timer(TimeSpan.FromSeconds(Delay))
           .Subscribe(delegate
           {
               CallBack();
           });           
    }
}
