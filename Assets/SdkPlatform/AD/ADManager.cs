using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ADManager : MonoBehaviour
{
    
    public static bool islandscape = true;
  
    public enum screenO
    {
        landscape,
        portrait,
    }
    [Tooltip("heng横竖屏改为这里了,landscape为横屏，portrait竖屏；设置完需要 运行项目才会生效自动修改文件")]
    public screenO screenOrientation;
    private Dictionary<Action, float> times = new Dictionary<Action, float>();
    public enum gnhw
    {
        EN,//海外
        CN,//国内
        APP,

    }

    [Tooltip("勾选每次都会清除数据，单次清除可选择菜单里的SDKTool,清除")]
    private bool cleanData;
    [HideInInspector]
    public string calssl = "com.game.common.UnityMainActivity";
    // Start is called before the first frame update
    [Tooltip("是否有更多精彩")]
    public Boolean hasMore = false;

    [Tooltip("是否是应用")]
    public Boolean isApplication = false;

    [Tooltip("是否开启自动弹插屏")]
    public Boolean hasInsert_Seconds = true;
    //自动弹插屏的间隔设置秒
    [Tooltip("自动弹插屏的间隔设置秒")]
    public int hasInsert_Seconds_time = 30;
    //广告策略
    [Tooltip("广告策略，海外版会自动设置固定3")]
    public int ggtype = 0;
    [Tooltip("是否为非Taptap安卓版本")]
    public bool isNotTapTap = false;

    [HideInInspector]
    public int startAdtime = 0;
    //国家地区：国内，海外
    [Tooltip("国家地区，cn：国内，en：海外，app应用")]
    public gnhw Locale_area;

    [HideInInspector]
    public bool isGuoNei = false;
    public static ADManager _instance;
    private Action action, falsecb;
    float insertTimeCount = 0;
    int insertTimeLimit = 0;
    //private GameObject logoimg;
    private float bannertimejg = 30;
    private float bjgcount = 0;

    private float inserttime = 60;
    private float insertcount = 0;
    private GameObject insertobj, banerobj, videoobj,entergameCenter,native, nativeImg, fullScreenVideo;

    // 自定义变量
    private float insertDelay = 0;
    private float insertDelaySetTime = 0;
    private bool canShowInsert = false;
    private int InsertIndex = 0;
    private void Awake()
    {
        //print("===awake==");

        //if (_instance == null)
        //{
        //    DontDestroyOnLoad(this.gameObject);
        //}

        //_instance = this;

        if (_instance == null)
            _instance = this;
        else
        {

            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);

        if (Locale_area == gnhw.EN)
        {
            isGuoNei = false;
        }
        else
        {
            isGuoNei = true;
        }
#if UNITY_EDITOR
        if (cleanData)
        {
            PlayerPrefs.DeleteAll();
        }
        if (screenOrientation==screenO.landscape)
        {
            islandscape = true;
        }
        else
        {
            islandscape = false;
        }
        AndroidMainfestScript.getInstance().Start();
#endif

        ggtype = getGGType();
    }
    void Start()
    {
        //print("===Start===");      
        if (ggtype == 1)
        {
            insertTimeLimit = 60;
        }
        else if (ggtype == 2)
        {
            insertTimeLimit = 30;
        }
        else if (ggtype == 3)
        {
            insertTimeLimit = 1;
        }
        native = this.transform.Find("Canvas_AD").Find("ADTest").Find("native").gameObject;
        nativeImg = this.transform.Find("Canvas_AD").Find("ADTest").Find("nativeImg").gameObject;
       // logoimg = this.transform.Find("Canvas_AD").Find("Image").gameObject;
        insertobj = this.transform.Find("Canvas_AD").Find("ADTest").Find("InsertTest").gameObject;
        banerobj = this.transform.Find("Canvas_AD").Find("ADTest").Find("bannerTest").gameObject;
        videoobj = this.transform.Find("Canvas_AD").Find("ADTest").Find("videoTest").gameObject;
        fullScreenVideo = this.transform.Find("Canvas_AD").Find("ADTest").Find("InsertVideo").gameObject;
        entergameCenter = this.transform.Find("Canvas_AD").Find("ADTest").Find("gameCenterDialog").gameObject;
        int h = UnityEngine.Screen.height;
        float bh = banerobj.GetComponent<RectTransform>().rect.height;
        banerobj.transform.position = new Vector3(banerobj.transform.position.x, 0 + bh / 2, banerobj.transform.position.z);

        //if (isApplication)
        //{

        //}else
        ////if (isGuoNei)
        ////{
        ////   // logoimg.SetActive(true);
        ////   // Invoke("logo", 2.5f);
        ////}
        ////else
        ////{
        ////   // logoimg.SetActive(false);
        ////}
        this.showBanner();

    }
    Action acbb;
    float timet;
    public void setTimeOut(Action acb, float time)
    {
        //  acbb=acb;
        //  timet=time;

        times.Add(acb, time);
    }
    //void logo()
    //{
    //    //logoimg.SetActive(false);
    //    //if (PlayerPrefs.GetInt("firstTimeEnterGame") == 1 && LevelMgr.Instance.playerTable.lv > 5)
    //    //{
    //    //    showInsertDelay(0.5f, 0);
    //    //}
    //}
    // Update is called once per frame
    void Update()
    {
        if (insertTimeCount > 0)
        {
            insertTimeCount -= Time.unscaledDeltaTime;
        }

        bjgcount += Time.unscaledDeltaTime;
        if (bjgcount >= bannertimejg)
        {
            bjgcount = 0;
            showBanner();

        }

        insertDelay += Time.unscaledDeltaTime;
        if (insertDelay >= insertDelaySetTime && canShowInsert && isNotTapTap)
        {
            insertDelay = 0;
            canShowInsert = false;
            if (hasMore)
            {
                showInsert();
            }
            else
            {
                showInsertIdIndex(InsertIndex);
                InsertIndex++;
                // 这样序列号就只能在0，1，2三个数轮流了
                if (InsertIndex > 2)
                {
                    InsertIndex = 0;
                }
            }

        }

        if (!isGuoNei)
        {
            if (hasInsert_Seconds)
            {
                insertcount += Time.unscaledDeltaTime;
                if (insertcount >= inserttime)
                {
                    insertcount = 0;
                    showInsert();
                }
            }

        }

        List<Action> test = new List<Action>(times.Keys);
        for (int i = 0; i < times.Count; i++)
        {
            Action ac = test[i];
            float kv = times[test[i]];
            times[ac] = times[ac] - Time.unscaledDeltaTime;
            if (times[test[i]] <= 0)
            {
                test[i]();
                times.Remove(test[i]);
            }
        }


    }
    public void showInsertDelay(float time, int number)
    {
        if (!isNotTapTap)
        {
            return;
        }
        // 自定义弹出时间
        insertDelay = 0;
        insertDelaySetTime = time;
        canShowInsert = true;
        //Debug.Log("这是插屏: " + number);
    }


    Action evgcsuccb;
    public void enterVivoGameCenter(Action succcb)
    {
        evgcsuccb = succcb;
#if UNITY_EDITOR
        entergameCenter.SetActive(true);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("enterVivoGameCenter");     // 调用静态方法(
#endif
    }
    public void enterVivoGameCenterSucccess()
    {

        if (evgcsuccb!=null)
        {
            evgcsuccb();
        }

    }
    public void onEvent(string str)
    {
        //print("====unit=====onEvent:"+str);
#if UNITY_EDITOR
        native.SetActive(false);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("onEvent",str);     // 调用静态方法(
#endif
    }
    public void showFullScreenVideo()
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
           // print("==haspaynoad==");
            return;
        }
        if (ggtype == 0)
        {
           // print("==ggtype == 0==");
            return;
        }
       // print("====unit=====showFullScreenVideo");
#if UNITY_EDITOR
        fullScreenVideo.SetActive(true);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("FullScreenVideo");     // 调用静态方法(
#endif
    }



    Action<string> snircb;
    public void showNativeImage(Action<string> rcb)
    {
        snircb = rcb;
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            snircb(null);
            return;
        }
        if (ggtype == 0)
        {
            snircb(null);
            //print("==ggtype == 0==");
            return;
        }
       // print("====unit=====showNativeImage");
#if UNITY_EDITOR

        int w = UnityEngine.Screen.width;
        int h = UnityEngine.Screen.height;


        String str = "title,3D卡车驾驶模拟器;desc,最近超火的休闲小游戏，好玩到停不下来;logo,https://adsfs.heytapimage.com/union/adlogo/logo_w_b.png;img,https://adsfs.heytapimage.com/ads-material-depot/image/34acf0ed5872141ae26c8cf6ff8fd523.jpg.short.webp;icon,https://store.heytapimage.com/img/202203/14/ea0472d381f658bb281b512312ea7133.png;clickBnText,去看看;";
        onRetrurnBtnStr(str);
#else

        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showNativeImage_self");     // 调用静态方法(

#endif
    }
    /**
     * id,广告id，adstr广告icon的位置大小信息，btnstr点击广告的位置大小信息，index广告icon的id一般默认即可
     * */
    public void showNativeImageId(Action<string> rcb,string id,string adstr,string btnstr,int index )
    {
        snircb = rcb;
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            snircb(null);
            return;
        }
        if (ggtype == 0)
        {
            snircb(null);
            //print("==ggtype == 0==");
            return;
        }
        //print("====unit=====showNativeImage");
#if UNITY_EDITOR

        int w = UnityEngine.Screen.width;
        int h = UnityEngine.Screen.height;

        
        String str = "title,3D卡车驾驶模拟器;desc,最近超火的休闲小游戏，好玩到停不下来;logo,https://adsfs.heytapimage.com/union/adlogo/logo_w_b.png;img,https://adsfs.heytapimage.com/ads-material-depot/image/34acf0ed5872141ae26c8cf6ff8fd523.jpg.short.webp;icon,https://store.heytapimage.com/img/202203/14/ea0472d381f658bb281b512312ea7133.png;clickBnText,去看看;";
        onRetrurnBtnStr(str);
#else

        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showNativeImage_selfId",id,adstr,btnstr,index);     // 调用静态方法(

#endif
    }
    public void onRetrurnBtnStr(String str) {
        snircb(str);
    }

    public void nativeImageBtnClicked()
    {
        //print("====unit=====nativeImageBtnClicked");
#if UNITY_EDITOR
        nativeImg.SetActive(false);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("nativeImageBtnClicked_self");     // 调用静态方法(
#endif
    }



    public void showNative(int x, int y, int size)
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            return;
        }
        if (ggtype == 0)
        {
            //print("==ggtype == 0==");
            return;
        }
        //print("====unit=====showNative");
#if UNITY_EDITOR

        int w = UnityEngine.Screen.width;
        int h = UnityEngine.Screen.height;
        native.GetComponent<RectTransform>().sizeDelta = new Vector2(size * w / 100, 200F);
        native.transform.localPosition = new Vector3(x * w / 100 - w / 2 + size * w / 100 / 2, -(y * h / 100 - h / 2 + 100), native.transform.position.z);
        native.SetActive(true);
#else

        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showNative",x,y,size);     // 调用静态方法(

#endif
    }

    public void hideNative()
    {
        //print("====unit=====hideNative");
#if UNITY_EDITOR
        native.SetActive(false);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("hideNative");     // 调用静态方法(
#endif
    }
    public void hideBanner()
    {
        //print("====unit=====hideBanner");
#if UNITY_EDITOR
        native.SetActive(false);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("hideBanner");     // 调用静态方法(
#endif
    }


    public void showInsert()
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            return;
        }
        if (ggtype == 0)
        {
            //print("==ggtype == 0==");
            return;
        }
        if (insertTimeCount > 0)
        {
            //print("==插屏间隔未到==" + insertTimeCount);
            return;
        }
        insertTimeCount = insertTimeLimit;
        //print("==showInsert==");
#if UNITY_EDITOR
        insertobj.SetActive(true);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showInsert");     // 调用静态方法(
#endif
    }
    /**
     * id参数为索引值，填数值（0,1,2,3.....）
     */
    public void showInsertIdIndex(int id)
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            return;
        }
        if (ggtype == 0)
        {
            //print("==ggtype == 0==");
            return;
        }
        if (insertTimeCount > 0)
        {
            //print("==插屏间隔未到==" + insertTimeCount);
            return;
        }
        insertTimeCount = insertTimeLimit;
        //print("==showInsertIdIndex==" + id);
#if UNITY_EDITOR
        insertobj.SetActive(true);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showInsertIdIndex",id);     // 调用静态方法(
#endif
    }

    public void showInsertId(String id)
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            return;
        }
        if (ggtype == 0)
        {
            //print("==ggtype == 0==");
            return;
        }
        if (insertTimeCount > 0)
        {
            //print("==插屏间隔未到==" + insertTimeCount);
            return;
        }
        insertTimeCount = insertTimeLimit;
        //print("==showInsertId=="+id);
#if UNITY_EDITOR
        insertobj.SetActive(true);
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showInsertId",id);     // 调用静态方法(
#endif
    }
    //动态改变关闭按钮大小的插屏，size百分百，原关闭按钮大小的百分比大小，比如50，就是百分之五十的大小
    public void showInsertCloseSize(int size)
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            return;
        }
        if (ggtype == 0)
        {
            //print("==ggtype == 0==");
            return;
        }
        if (insertTimeCount > 0)
        {
            //print("==插屏间隔未到==" + insertTimeCount);
            return;
        }

        insertTimeCount = insertTimeLimit;
        //print("==showInsert==");
#if UNITY_EDITOR
        insertobj.SetActive(true);
#else
          AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showInsertSzie",size);       // 调用静态方法(
#endif
    }
    public void showBanner()
    {
        if (!isNotTapTap)
        {
            return;
        }
        if (ggtype == 0)
        {
            //print("==ggtype=0=");
            return;
        }
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            return;
        }
        //print("==showBanner==");
#if UNITY_EDITOR
        banerobj.SetActive(true);
#else
         AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showBanner");     // 调用静态方法(
#endif
    }
    Action baneradcallback;
    public void showBanner(Action adc)
    {
        if (!isNotTapTap)
        {
            return;
        }
        if (ggtype == 0)
        {
           // print("==ggtype=0=");
            return;
        }
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
           // print("==haspaynoad==");
            return;
        }
        baneradcallback = adc;
        //print("==showBanner==");
#if UNITY_EDITOR
        banerobj.SetActive(true);
#else
         AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showBanner");     // 调用静态方法(
#endif
    }
    ADCallback adcallback;
    int ADIndex;
    public void showVideo(ADCallback adc, int index)
    {



        action = null;
        //print("==showVideo==");
        ADIndex = index;
        adcallback = adc;
        if (ggtype == 0)
        {
            //print("==ggtype=0=");
            onVideoComplete();
            return;
        }
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            onVideoComplete();
            return;
        }

#if UNITY_EDITOR
        videoobj.SetActive(true);

#else
          AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showVideo");     // 调用静态方法(
#endif


    }
    public void yizc()
    {
        //print("==yszc==");
#if UNITY_EDITOR

#else
         AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("yszc");     // 调用静态方法(
#endif
    }
    public void more()
    {
        //print("==more==");
#if UNITY_EDITOR

#else
         AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("more");     // 调用静态方法(
#endif
    }
    public void showVideo(Action action1, Action falsecb = null)
    {
        action = action1;
        this.falsecb = falsecb;
        if (ggtype == 0)
        {
            onVideoComplete();
            return;
        }
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            //print("==haspaynoad==");
            onVideoComplete();
            return;
        }
        //print("==showVideo==");


#if UNITY_EDITOR

        videoobj.SetActive(true);
        // onVideoComplete();
#else
          AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("showVideo");     // 调用静态方法(
#endif


    }
    /**
     * 适龄提示，age适龄年龄，content需要额外添加的适龄内容，没有的话为null
     * */
    public void showslts(int age,String content=null)
    {
#if UNITY_EDITOR
        //print(age+"==showslts=="+ content);

#else
          AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("slts",age,content);     // 调用静态方法(
#endif
    }
    Action exitcb;
    public void unityExitGame()
    {
        //print("==unityExitGame==");
        if (exitcb != null)
        {
            exitcb();
        }
    }
    public void reigstExitCb(Action ecb)
    {
        exitcb = ecb;

    }
    public void exitGame()
    {

        //showInsert();
#if UNITY_EDITOR
        //print("==exitGame==");
        unityExitGame();
#else
          AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("exitGame");     // 调用静态方法(
#endif
    }
    //GGtype
    public int getGGType()
    {

#if UNITY_ANDROID && !UNITY_EDITOR
     using (AndroidJavaClass unityClass = new AndroidJavaClass ("com.unity3d.player.UnityPlayer")){
         using (AndroidJavaObject jo = unityClass.GetStatic<AndroidJavaObject> ("currentActivity")){
            ggtype = jo.Call<int>("getGGtype");
      }
    } 
#endif
        if (!isGuoNei)
        {
            ggtype = 3;
        }

        //print("==ggtype==" + ggtype);
        return ggtype;


    }
    public void androidToast(string str)
    {
#if UNITY_EDITOR
        print(str);

#else
          AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("androidToast",str);     // 调用静态方法(
#endif
    }
   
    //--------------video callback-------------
    public void onVideoComplete()
    {
        if (GameObject.Find("ADManager") == null)
        {
            //print("ADManager");
            return;
        }

        //print("==onVideoComplete==");
        if (action != null)
        {
            action();
        }
        else
        {
            if (adcallback != null)
            {
                adcallback.onVideoComplete(ADIndex);
            }
        }
        if (isGuoNei)
        {
            androidToast("成功获得奖励");
        }
        else
        {
            androidToast("Reward for success");

        }
    }
    public void onVideoFailed()
    {

        //print("==onVideoFailed==");
        if (adcallback != null)
        {
            adcallback.onVideoFailed(ADIndex);
        }
        if (falsecb != null)
        {
            falsecb();
        }
        if (isGuoNei)
        {
            androidToast("暂时无广告");
        }
        else
        {
            androidToast("No advertising for the time being");

        }

    }
    public void onVideoClose()
    {
        //print("==onVideoClose==");
        if (adcallback != null)
        {
            adcallback.onVideoClose(ADIndex);
        }
        if (falsecb != null)
        {
            falsecb();
        }
        if (isGuoNei)
        {
          //  androidToast("未观看完整视频无法获得奖励");
        }
        else
        {
            androidToast("No reward for not watching full video");

        }
    }
    public void onVideoShow()
    {
        //print("==onVideoShow==");
        if (adcallback != null)
        {
            adcallback.onVideoShow(ADIndex);
        }
        if (isGuoNei)
        {
            androidToast("观看完整视频可获得奖励");
        }
        else
        {
            androidToast("Watch the full video for a reward");

        }
    }
    public void onBannerClose() {
        if (baneradcallback!=null)
        {
            baneradcallback();
        }
    }
    public void haoping()
    {
#if UNITY_EDITOR
        //print("haoping");
#else
        AndroidJavaClass jc = new AndroidJavaClass(calssl);
        jc.CallStatic("haoping");     // 调用静态方法(
#endif
    }
}
