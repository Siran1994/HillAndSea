using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Demo : MonoBehaviour
{
    public Text goodnum;
    public Text btnName;
    public GameObject menu;
    public GameObject nativeImg;
    void Awake()
    {
        Screen.orientation = ScreenOrientation.AutoRotation;

        goodnum.text = PlayerPrefs.GetInt("gooditme") + "";
    }
    // Use this for initialization
    void Start()
    {
        PayManager._instance.register_ordercb(orderSuccess);

        Invoke("hide", 2.0f);
        Invoke("show", 4.0f);


        //AndroidJavaObject _aj = new AndroidJavaObject("com.tool.countrycode.AcquireCountryCode");
        //Debug.Log(_aj.Call<string>("getCountryCode"));
    }
    void hide()
    {
        menu.SetActive(false);
    }
    void show()
    {
        menu.SetActive(true);
    }
    public void showInsert()
    {
        //  ADManager._instance.showInsert();
        ADManager._instance.showInsertIdIndex(1);
    }
    //自己设置所弹出原生插屏的id，仅仅急试用OPPO渠道
    public void showInsertid(string id)
    {
        ADManager._instance.showInsertId(id);
    }
    public void showInsertVideo()
    {
        ADManager._instance.showFullScreenVideo();
    }
    public void showVideo()
    {
        ADManager._instance.showVideo(delegate
        {
            print("这里写获得奖励的方法");
            orderSuccess(2);
        });
    }

    //嵌入式原生
    public void showNativeImg()
    {
        //ADManager._instance.showNativeImage(delegate (string str){
        //    btnName.text = str;
        //});
        nativeImg.SetActive(true);
    }
    ////隐藏嵌入式原生
    //public void hideNativeImg()
    //{
    //    ADManager._instance.hideNativeImg();

    //}
    //点击嵌入式原生自定义按钮
    public void nativeImageBtnClicked()
    {
        ADManager._instance.nativeImageBtnClicked();
    }

    //打点
    public void onEvent()
    {
        ADManager._instance.onEvent("enterGame");
    }
    public void showBanner()
    {
        //  ADManager._instance.showBanner();
        ADManager._instance.showBanner(delegate {

            print("=onclose==");
        });
    }
    /**
  * 好评
  */
    public void haoping() {
        ADManager._instance.haoping();
    }
    public void hideBanner()
    {
        ADManager._instance.hideBanner();
    }
    /**
    * 隐藏嵌入式原生
    */
    public void hidNative()
    {
        ADManager._instance.hideNative();
    }
    /**
     * 嵌入式原生
     */
    public void showNative()
    {
        ADManager._instance.showNative(30, 10, 40);
    }
    public void pay(int id)
    {
        //  PayManager._instance.pay();
        PayManager._instance.pay(id, 2.0f, "add", delegate
        {
            print("这里写获得奖励的方法");
            PlayerPrefs.SetInt("gooditme", PlayerPrefs.GetInt("gooditme") + 1);
            goodnum.text = PlayerPrefs.GetInt("gooditme") + "";


        });
    }
    public void orderSuccess(int id)
    {
        if (id == 2)
        {
            PlayerPrefs.SetInt("gooditme", PlayerPrefs.GetInt("gooditme") + 1);
            goodnum.text = PlayerPrefs.GetInt("gooditme") + "";
        }
    }
    public void slts()
    {
        ADManager._instance.showslts(16);
    }
    public void more()
    {
        ADManager._instance.more();
    }
    public void yszc()
    {
        ADManager._instance.yizc();
    }
    public void exitgame()
    {
        ADManager._instance.exitGame();
    }
    public void enterGameCenter()
    {
        ADManager._instance.enterVivoGameCenter(delegate
        {
            print("获得奖励");
        });
    }
    public void showInsertSize()
    {
        ADManager._instance.showInsertCloseSize(50);
    }
}
