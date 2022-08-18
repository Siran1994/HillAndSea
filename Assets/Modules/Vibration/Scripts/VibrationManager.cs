using UnityEngine;

public class VibrationManager 
{
    public static void TapVibrate()
    {
        if (Application.platform == RuntimePlatform.Android)
            Vibration.Vibrate();
    }

    public static void TapVibrateCustom(int millisecond)
    {
        if (Application.platform == RuntimePlatform.Android && PlayerPrefs.GetInt("VibratorMute", 0) == 1)
            Vibration.Vibrate(millisecond);
    }

    public static void TapVibratePattern(long[] longs)
    {
        if (Application.platform == RuntimePlatform.Android)
            Vibration.Vibrate(longs[0]);
    }

    public static void TapCancelVibrate()
    {
        if (Application.platform == RuntimePlatform.Android)
            Vibration.Cancel();
    }

    #region IOS
    public static void TapPopVibrate()
    {
        if (Application.platform == RuntimePlatform.IPhonePlayer)
            Vibration.VibratePop();
    }

    public static void TapPeekVibrate()
    {
        if (Application.platform == RuntimePlatform.IPhonePlayer)
            Vibration.VibratePeek();
    }

    public static void TapNopeVibrate()
    {
        if (Application.platform == RuntimePlatform.IPhonePlayer)
            Vibration.VibrateNope();
    }
    #endregion
}
