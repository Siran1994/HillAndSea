using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Native_Selfad : MonoBehaviour
{
    public Text adtext;
    public Image logo;
    public Image bg;

    public GameObject clickBtn;
    [Tooltip("广告位id如果不需要动态设置id，就默认0")]
    public string posid="0";
    [Tooltip("特殊情况，广告的索引id传到android方便判断是哪个原生icon")]
    public int adIndex;
    [Tooltip("动态加载StreamingAssets下的图片作为点击按钮的背景")]
    public string btnbgname;

 
    static Dictionary<GameObject, Native_Selfad> allAd = new Dictionary<GameObject, Native_Selfad>();
    private float sw ;
    private float sh;
    public string tran(GameObject go)
    {
        //Vector3 position = go.transform.localPosition;

        //Vector3 wroldzb = transform.TransformPoint(position);
        //print(wroldzb);
        //Vector3 pingmuzb = camera1.GetComponent<Camera>().WorldToScreenPoint(wroldzb);
        //print(pingmuzb);
        ////-------------------------------
        //Rect rect = GetScreenCoordinates(go.transform.GetComponent<RectTransform>());


        //float scx = Screen.width / sw;
        //float scy = Screen.height / sh;

        //string zb = "";

        //float x = (rect.x - rect.width / 2);
        //float y = (Screen.height - (rect.y + rect.height / 2));
        //float w = rect.width ;
        //float h = rect.height ;


        //zb = zb + x + ";";
        //zb = zb + y + ";";
        //zb = zb + w + ";";
        //zb = zb + h;

        //-------------------------------

        Vector3[] corners = new Vector3[4];

        float scx = Screen.width / sw;
        float scy = Screen.height / sh;
        //float scx = 1;
        //float scy =1;
        go.GetComponent<RectTransform>().GetWorldCorners(corners);
        //foreach (var item in corners)
        //{
        //    //  Debug.Log(item);
        //}
        
        Rect rect = go.transform.GetComponent<RectTransform>().rect;
        // print(corners[1].x+","+ corners[1].y);
       // go.transform.GetComponent<RectTransform>().anchorMin
        float x = (corners[1].x);
        float y = (Screen.height - corners[1].y);

        float w = rect.width * scx;
        float h = rect.height * scy;
        string zb = "";

        zb = zb + x + ";";
        zb = zb + y + ";";
        zb = zb + w + ";";
        zb = zb + h;
        return zb;
    }
    public Rect GetScreenCoordinates(RectTransform uiElement)
    {
        var worldCorners = new Vector3[4];
        uiElement.GetWorldCorners(worldCorners);
        var result = new Rect(
                      worldCorners[0].x + (worldCorners[2].x - worldCorners[0].x) / 2,
                      worldCorners[0].y + (worldCorners[2].y - worldCorners[0].y) / 2,
                      worldCorners[2].x - worldCorners[0].x,
                      worldCorners[2].y - worldCorners[0].y);

        Debug.Log(result);
        return result;
    }
    string adstr;
    string btnstr;
    void OnEnable()
    {
        Canvas topmostCanvas = transform.root.GetComponentInChildren<Canvas>();
        //sw = topmostCanvas.transform.GetComponent<CanvasScaler>().referenceResolution.x;
        //sh = topmostCanvas.transform.GetComponent<CanvasScaler>().referenceResolution.y;

        sw = topmostCanvas.transform.GetComponent<RectTransform>().rect.width;
        sh = topmostCanvas.transform.GetComponent<RectTransform>().rect.height;

        print(sw+":"+sh);
        print("Native_Selfad=OnEnable");
        if (!allAd.ContainsKey(this.gameObject))
        {
            allAd.Add(this.gameObject, this);
        }

        bg.gameObject.SetActive(false);

        if (ADManager._instance != null)
        {
            ADManager._instance.setTimeOut(delegate
            {
                iv();
            }, 0.01f);
        }
        else
        {
            Invoke("iv", 0.01f);
        }

    }
    public void flushAd()
    {
        iv();
    }
    void iv()
    {
        StartCoroutine(loadBtnbg(clickBtn.GetComponent<Image>(), btnbgname));

        print(Screen.width + "," + Screen.height);
        adstr = tran(bg.gameObject);
        if (clickBtn != null)
        {
            btnstr = tran(clickBtn);
            btnstr = btnstr + ";" + btnbgname;
        }
        else
        {
            print("btnstr=null");
        }

        print(adstr);
        print(btnstr);
        ADManager._instance.showNativeImageId(delegate (string stgr) {
            if (stgr == null || stgr.Equals(""))
            {

                return;
            }
            bg.gameObject.SetActive(true);

            string[] leibie = stgr.Split(';');
            Dictionary<string, string> adc = new Dictionary<string, string>();
            for (int i = 0; i < leibie.Length; i++)
            {

                string[] td = leibie[i].Split(',');
                if (!td[0].Equals(""))
                {
                    //   print(td[0] + ":" + td[1]);
                    string value = td[1];
                    if (value.EndsWith(".short.webp"))
                    {
                        value = value.Replace(".short.webp","");
                    }
                    adc.Add(td[0], value);

                }

            }
            foreach (KeyValuePair<GameObject, Native_Selfad> kv in allAd)

            {
                if (kv.Value != this && kv.Value && kv.Value.bg && kv.Value.bg.gameObject && kv.Value.bg.gameObject.activeSelf)
                {
                    kv.Value.bg.gameObject.SetActive(false);
                }



            }


            adtext.text = adc["clickBnText"];

            loadImg(logo, adc["logo"]);
            if (!adc["logo"].Equals("") && imageGeshe(adc["logo"]))
            {
                print(adc["logo"]);
                StartCoroutine(loadImg(logo, adc["logo"]));
            }


            if (!adc["img"].Equals("") && imageGeshe(adc["img"]))
            {
                print("img：" + adc["img"]);
                StartCoroutine(loadImg(bg, adc["img"]));
            }
            else if (!adc["icon"].Equals("") && imageGeshe(adc["icon"]))
            {
                print("icon:" + adc["icon"]);
                StartCoroutine(loadImg(bg, adc["icon"]));
            }

        

        }, posid,adstr,btnstr,adIndex);
    }
    private IEnumerator loadBtnbg(Image _Image, string btnname)
    {
      

#if UNITY_EDITOR
        string filepath = "file:///" + Application.streamingAssetsPath + "/" + btnname + ".png";

#else
         //打包后在安卓上的路径
           string filepath = Application.streamingAssetsPath + "/"  +btnname + ".png";

#endif
        //在unity中调试
        //  Debug.LogError("File Path: " + filepath);
        WWW www = new WWW(filepath);
        yield return www;
      //  print(www.bytes);
        Texture2D texture = www.texture;
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
       // print(sprite);
        _Image.sprite = sprite;

      
          


    }

    public void onAdClick()
    {
        ADManager._instance.nativeImageBtnClicked();
        bg.gameObject.SetActive(false);
    }
    private bool imageGeshe(string gs)
    {
        // return gs.EndsWith(".jpg") || gs.EndsWith(".png");
        return true;
    }
    IEnumerator loadImg(Image _Image, string url) // 协程
    {
        WWW www = new WWW(url);
        yield return www;
        Texture2D texture = www.texture;
        Sprite sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        print(sprite);
        _Image.sprite = sprite;
    }

}
