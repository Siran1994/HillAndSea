using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

using UnityEngine;

public class AndroidMainfestScript 
{
   
    //横竖屏设置
    public bool islandscape;

    public string companeName = AndroidMainfestConfig.companeName;
    public string productName = AndroidMainfestConfig.productName;
    public string packageName = AndroidMainfestConfig.packageName;
    public string umentKey = AndroidMainfestConfig.umentKey;
    public string chinese_productName = AndroidMainfestConfig.chinese_productName;
    public string chinese_packageName = AndroidMainfestConfig.chinese_packageName;
    public string chinese_umentKey = AndroidMainfestConfig.chinese_umentKey;
  
    string fpath = System.Environment.CurrentDirectory + "\\Assets\\Plugins\\Android\\AndroidManifest.xml";
    string fpath1 = System.Environment.CurrentDirectory + "\\ProjectSettings\\ProjectSettings.asset";
    private static AndroidMainfestScript _instance;
    public static AndroidMainfestScript getInstance()
    {
        if (_instance==null)
        {
            _instance = new AndroidMainfestScript();
        }
        return _instance;
    }
    public void Start()
    {
#if UNITY_EDITOR
        islandscape = ADManager.islandscape;
        //MonoBehaviour.print(ADManager._instance.isGuoNei);
        if (ADManager._instance.isGuoNei)
        {
            init_pkg_value(chinese_packageName, chinese_umentKey);
         //   init_pkg_value1(chinese_productName, companeName, chinese_packageName);
        }
        else
        {
            init_pkg_value(packageName, umentKey);
        //    init_pkg_value1(productName, companeName, packageName);

        }

#endif

    }
    public void init_pkg_value(string packageName, string umentKey)
    {
        ReplaceValue(fpath, "Package_Name", "android:value=\"", "\"", packageName);
        ReplaceValue(fpath, "UMENG_APPKEY", "android:value=\"", "\"", umentKey);

        // print(packageName);
        if (islandscape)
        {

            ReplaceValue(fpath, "android:screenOrientation", "\"", "\"", "sensorLandscape");
        }
        else
        {
            ReplaceValue(fpath, "android:screenOrientation", "\"", "\"", "portrait");
        }
    }
    public void init_pkg_value1(string gamename, string company, string pacakagename)
    {
        ReplaceValue1(fpath1, "companyName", ": ", company);
        ReplaceValue1(fpath1, "productName", ": ", gamename);
        ReplaceValue1(fpath1, "    Android:", ": ", pacakagename);
        ReplaceValue1(fpath1, "bundleVersion", ": ", "1.0");
        ReplaceValue1(fpath1, "AndroidBundleVersionCode", ": ", "1");

        // System.Diagnostics.Process.Start("notepad.exe", fpath1);



    }


    public void ReplaceValue(string fpath, string bjStr, string bfStr, string afStr, string rpconent)
    {
        //MonoBehaviour.print(rpconent);

        string strFilePath = fpath;

        if (File.Exists(strFilePath))
        {
            string[] lines = System.IO.File.ReadAllLines(strFilePath);

            for (int i = 0; i < lines.Length; i++)
            {

                if (lines[i].Contains(bjStr))
                {

                    lines[i] = replace(lines[i], bjStr, bfStr, afStr,
                                    rpconent);



                    // lines[i] = lines[i].Replace(strIndex, newValue);

                }
            }
            File.WriteAllLines(strFilePath, lines);
        }
    }
    public void ReplaceValue1(string fpath, string bjStr, string fgf, string rpconent)
    {
        MonoBehaviour.print(rpconent);

        string strFilePath = fpath;
        string laststr = "";
        if (File.Exists(strFilePath))
        {
            string[] lines = System.IO.File.ReadAllLines(strFilePath);

            for (int i = 0; i < lines.Length; i++)
            {

                if (lines[i].Contains(bjStr))
                {
                    string[] sArray = Regex.Split(lines[i], fgf, RegexOptions.IgnoreCase);

                    if (sArray.Length>1)
                    {

                    

                    if (sArray[0].Equals("    Android") && laststr.Contains("applicationIdentifier"))
                    {

                        lines[i] = lines[i].Replace(sArray[1], rpconent);
                    }
                    else
                    {

                      
                        if (lines[i]!="")
                        {
                            lines[i] = lines[i].Replace(sArray[1], rpconent);
                        }
                      
                    }

                    }


                    // lines[i] = lines[i].Replace(strIndex, newValue);

                }
                laststr = lines[i];
            }

            File.WriteAllLines(strFilePath, lines);
        }
    }
    public string replace(string totalStr, string bjStr, string bfStr, string afStr, string rpconent)
    {

        int n1 = totalStr.IndexOf(bjStr);


        string beforeTotalStr = totalStr.Substring(0, n1);


        string afterTotalStr = totalStr.Substring(n1, totalStr.Length - n1);// 去标记字符串后面字符


        int bfn = afterTotalStr.IndexOf(bfStr);

        string bfnStr = afterTotalStr.Substring(0, bfn + bfStr.Length);


        string afbfstr = afterTotalStr.Substring(bfn + bfStr.Length, afterTotalStr.Length - (bfn + bfStr.Length));
        int afbfn = afbfstr.IndexOf(afStr);

        string rpc = afbfstr.Substring(0, afbfn);

        rpc = rpconent;

        string afnstr = afbfstr.Substring(afbfn, afbfstr.Length - afbfn);



        // System.out.println(afnstr);

        string str = beforeTotalStr + bfnStr + rpc + afnstr;

        return str;

    }


}
