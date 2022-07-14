using System.IO;
using UnityEditor;
using UnityEngine;
//using GameAnalyticsSDK;
//using Facebook.Unity;
//using com.adjust.sdk;
//using Tabtale.TTPlugins;

#pragma warning disable 0618, 0649, 0414
/*****************************************
	 文件:   SDKManager.cs
	 作者:   Siran
	 日期:   2021/6/9 16:25:54
	 功能:   广告接入管理类
 *****************************************/
public enum EventTypes
{
    LvStart,  
    LvFail,
    LvComplete   
}
[HelpURL("https://github.com/Siran1994/MyTools")]
[DisallowMultipleComponent]
[RequireComponent(typeof(LevelMgr))]
[DefaultExecutionOrder(-999)]
public class SDKManager : MonoSigleton<SDKManager>
{
   

    #region Unity方法
    protected override void Awake()
    {
        base.Awake();
       
        gameObject.name = "SDKManager";
    }
   
    void Update()
    {        
        if (Input.GetKeyDown(KeyCode.Escape))
            Application.Quit();
    }
    #endregion

    
}








