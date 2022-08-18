using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VivoScript : MonoBehaviour
{

    public GameObject gamecenterLayer;
    public GameObject btn1,btn2;
    private void Start()
    {
        int day = DateTime.Now.Day;
        int recourdday = PlayerPrefs.GetInt("vivo_gamecenter_day", 0);

        print("=======recourdday:" + recourdday);
        if (day == recourdday)
        {
            btn1.SetActive(false);
        }
        else
        {
            btn1.SetActive(true);
        }
    }
    public void clickbtn()
    {
        gamecenterLayer.SetActive(true);
    }
    public void open()
    {
        ADManager._instance.enterVivoGameCenter(delegate {

            print(" == enter==");

            btn1.SetActive(false);
            btn2.SetActive(false);
            ADManager._instance.androidToast("恭喜获得奖励");
            int day = DateTime.Now.Day;
            PlayerPrefs.SetInt("vivo_gamecenter_day", day);




        });
    }
   
}
