using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class SDKTool  {

    [MenuItem("SDKTool/CleanDAta")]
    static void cleandata()
    {
        PlayerPrefs.DeleteAll();
    }

    //[MenuItem("SDKTool/生成配置文件")]
    //static void config()
    //{
    //    AndroidMainfestScript.getInstance().Start();
    //}
}
