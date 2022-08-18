using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SDKPlatformManager  {

    private static SDKPlatformManager _instance;
    public static SDKPlatformManager getInstance()
    {
        if (_instance==null)
        {
            _instance = new SDKPlatformManager();
        }
        return _instance;
    }

    public void SDKInit()
    {

    }
}
