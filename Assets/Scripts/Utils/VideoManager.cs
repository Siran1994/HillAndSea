using System.Collections;
using System;

public class VideoManager
{
    private static VideoManager _instance;

    public static VideoManager getInstance()
    {
        if (_instance == null)
        {
            _instance = new VideoManager();
        }
        return _instance;
    }

    public void showVideo(Action callBack)
    {
        ADManager._instance.showVideo(() =>
        {
            callBack();
        });
    }

}
