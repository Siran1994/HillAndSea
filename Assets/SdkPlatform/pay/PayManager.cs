
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PayManager : MonoBehaviour
{
    // Start is called before the first frame update

    //public Texture bi;
    public static PayManager _instance;
    public GameObject adbtn;
    public GameObject noadtip;
    private GameObject payobj;

    private Action paycallback, paycallbackfalse;
    [HideInInspector]
    //public Dictionary<int, int> payid = new Dictionary<int, int>();


    public Dictionary<GameObject, int> noad_bind_object = new Dictionary<GameObject, int>();
    private void Awake()
    {
        print("==Awake==");
        print(_instance);
        //    PlayerPrefs.DeleteAll();



        if (_instance == null)
            _instance = this;
        else
        {

            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);

        //if (_instance == null)
        //{
        //    DontDestroyOnLoad(this.gameObject);
        //}

        //_instance = this;


        if (PlayerPrefs.GetInt("isorderCrash") == 1)
        {
            PlayerPrefs.SetInt("isorderCrash", 0);
            _instance.orderSuccess("");
        }

      
    }

    void Start()
    {
        //---------------
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        print("===haspaynoad==" + haspaynoad);
        if (haspaynoad == 1)
        {
            _instance.hideRemoveAdBt();
        }
        if (ADManager._instance.isGuoNei)
            _instance.hideRemoveAdBt();

        //---------------

        _instance.payobj = this.transform.Find("Canvas_pay").Find("PayTest").gameObject;
        payobj = this.transform.Find("Canvas_pay").Find("PayTest").gameObject;

    }
    public void showRemoveAdBt()
    {
        int haspaynoad = PlayerPrefs.GetInt("pay_noad");
        if (haspaynoad == 1)
        {
            _instance.adbtn.SetActive(false);
        }
        else
        {
            _instance.adbtn.SetActive(true);
        }
    }
    public void hideRemoveAdBt()
    {
        _instance.adbtn.SetActive(false);
    }
    public void click_showpay()
    {
        _instance.noadtip.SetActive(true);
    }
    public void click_colsepaytip()
    {
        _instance.noadtip.SetActive(false);
    }
    public void clickbtn_noad()
    {
        _instance.pay(0, 2.99f, "Remove advertising", delegate
        {
            print(_instance.adbtn);
            print(_instance.adbtn.activeSelf);
            _instance.adbtn.SetActive(false);
            _instance.noadtip.SetActive(false);
            PlayerPrefs.SetInt("pay_noad", 1);
            _instance.noadSuccess();
        });
    }

    //private void OnGUI()
    //{
    //    if (GUI.RepeatButton(new Rect(10, 10, 80, 80), bi))
    //    {
    //        print("OK");
    //    }
    //}

    //----------------------------------pay-------
    bool isPay;
    public void pay1(int id, float price, string gooditem, Action action1)
    {
        //if (_instance.isPay)
        //{
        //    if (ADManager._instance.isGuoNei)
        //    {
        //        ADManager._instance.androidToast("在支付过程中，如果长时间没有响应，退出游戏，重新进入查看支付是否成功");
        //    }
        //    else
        //    {
        //        ADManager._instance.androidToast("In the process of payment, if there is no response for a long time, exit the game and re-enter to check whether the payment is successful");

        //    }

        //    return;
        //}
        _instance.paycallback = action1;
#if UNITY_EDITOR
        print("==pay==");


        _instance.payobj.SetActive(true);

#else
        isPay=true;
          AndroidJavaClass jc = new AndroidJavaClass(ADManager._instance.calssl);
        jc.CallStatic("pay", id, price, gooditem);     // 调用静态方法(
       
#endif

    }
    public void pay(int id, float price, string gooditem, Action action1, Action payfalsecb = null)
    {
        _instance.paycallbackfalse = payfalsecb;
        _instance.pay1(id, price, gooditem, action1);
        PlayerPrefs.SetInt("cur_orderid", id);

        print("==orderSuccess=id=" + PlayerPrefs.GetInt("cur_orderid", 0));

    }

    Action<int> register_order_cb;
    bool hasOrder = false;
    int hasOrderId = 0;

    //如果已经进行了查询订单，则根据订单id直接回调方法发放道具，如果还没进行订单查询，则注册回调方法,在订单查询的时候进行回调
    public void register_ordercb(Action<int> rocb)
    {


        if (_instance.hasOrder)
        {
            rocb(hasOrderId);
            _instance.hasOrder = false;
        }
        else
        {
            _instance.register_order_cb = rocb;
        }
    }
    public void orderCrash()
    {
        PlayerPrefs.SetInt("isorderCrash", 1);
        //Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
    public void orderSuccess(string id)
    {
#if UNITY_EDITOR
        id = "" + PlayerPrefs.GetInt("cur_orderid", 0);
#endif


        int payid = int.Parse(id);
        hasOrderId = payid;
        hasOrder = true;
        if (payid == 0)
        {

            _instance.hideRemoveAdBt();
            _instance.noadtip.SetActive(false);
            PlayerPrefs.SetInt("pay_noad", 1);
            _instance.noadSuccess();


        }
        else
        {
            if (_instance.register_order_cb != null)
            {
                _instance.register_order_cb(payid);
            }
        }



        _instance.isPay = false;

        print("==orderSuccess=id=" + id);
    }
    public void noadSuccess()
    {

        foreach (KeyValuePair<GameObject, int> item in _instance.noad_bind_object)
        {
            item.Key.SetActive(false);
        }
    }
    int curid;
    public void paySuccess(string id)
    {

        _instance.isPay = false;
        ADManager._instance.androidToast("购买成功");

        if (GameObject.Find("PayManager") == null)
        {
            print("没有找到PayManager");
        }
        else
        {
            PayManager._instance.paycallback();
        }
        // paycallback();
    }
    public void payFalse(string id)
    {
        _instance.isPay = false;
        ADManager._instance.androidToast("购买失败");
        print("==payFalse==");
        if (_instance.paycallbackfalse != null)
        {
            PayManager._instance.paycallbackfalse();
        }

    }
}
