using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
public class LoadingPanel : MonoBehaviour
{
    public static LoadingPanel Instance;

    public Image BgImg;
    public Sprite[] Bgs;

    public GameObject NorLoad;  
    public Text title;
    public Text tip;
    public Image progress;

    public GameObject GdLoad;
    public Text Desc;
    public Text Count;
    public Transform PlayerHeadIconList;
    public Sprite[] HeadPortrait;
    public Image[] HeadPortraitImgs;
    private void OnEnable()
    {
        progress.fillAmount = 0;
        title.text = OtherSetting.Instance.Stories[Random.Range(0, OtherSetting.Instance.Stories.Length)];
        tip.text = "Tips:" + OtherSetting.Instance.Tips[Random.Range(0, OtherSetting.Instance.Tips.Length)];        
    }   
    //普通加载
    public void ShowLoadingPanel(int loadType = 1)
    {
        gameObject.SetActive(true);
        if (loadType == 1)
        {
            NorLoad.SetActive(true);
            GdLoad.SetActive(false);           
            BgImg.sprite = Bgs[0];
            progress.fillAmount = 0;
            progress.DOFillAmount(1, 2)
           .SetEase(Ease.Linear)
           .OnComplete(delegate
           {
               gameObject.SetActive(false);
           });
        }
        else
        {
            NorLoad.SetActive(false);
            GdLoad.SetActive(true);
            BgImg.sprite = Bgs[1];
        }
    }

    //场景加载
    public void ShowLoadingPanel(Action callBack, int loadType = 1)
    {
        gameObject.SetActive(true);
        if (loadType == 1)
        {
            NorLoad.SetActive(true);
            GdLoad.SetActive(false);
            progress.fillAmount = 0;
            BgImg.sprite = Bgs[0];
            progress.DOFillAmount(1, 1)
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                callBack();                
            });
        }
        else
        {
            NorLoad.SetActive(false);
            GdLoad.SetActive(true);
            BgImg.sprite = Bgs[1];
        }
    }
    //吃鸡加载
    int index = 1;
    public void ShowLoadingPanel(string desc, int loadType = 2)
    {
        MusicManager.Instance.PlaySound(34);
        MusicManager.Instance.audioSource[0].volume = 0;
        gameObject.SetActive(true);
        if (loadType == 2)
        {
            NorLoad.SetActive(false);
            GdLoad.SetActive(true);
            BgImg.sprite = Bgs[1];            
            HeadPortraitImgs.SortRandom();
            for (int i = 0; i < HeadPortraitImgs.Length; i++)
            {
                if (i == 0)
                    HeadPortraitImgs[i].sprite = PlayerTable.Instance.headPortrait;
                else
                    HeadPortraitImgs[i].sprite = HeadPortrait[Random.Range(0, HeadPortrait.Length)];
            }
           
            DOTween.To(() => index, x => index = x, 31, 1.5f)
                .OnStart(delegate 
                {
                    MusicManager.Instance.PlaySound(35);
                })
                .OnUpdate(delegate
                {
                    Count.text = index + "/" + 40;                   
                });
            StartCoroutine(InitHeadPortrait());
        }
    }
    IEnumerator InitHeadPortrait()
    {
        HeadPortraitImgs.SortRandom();

        for (int i = 0; i < HeadPortraitImgs.Length; i++)
        {           
            if (i == 0)
            {
                HeadPortraitImgs[i].transform.parent.Find("ready").gameObject.SetActive(false);
                HeadPortraitImgs[i].transform.parent.Find("OutBg").gameObject.SetActive(true);
                HeadPortraitImgs[i].transform.parent.Find("Circle").gameObject.SetActive(true);
                HeadPortraitImgs[i].transform.parent.Find("Circle").GetComponent<Image>().DOFillAmount(1, 1f);
            }               
            else
            {
                HeadPortraitImgs[i].transform.parent.Find("ready").gameObject.SetActive(false);
                HeadPortraitImgs[i].transform.parent.Find("OutBg").gameObject.SetActive(true);
                HeadPortraitImgs[i].transform.parent.Find("Circle").gameObject.SetActive(true);
                HeadPortraitImgs[i].transform.parent.Find("Circle").GetComponent<Image>().DOFillAmount(1, 1f);
            }          
            ConnectAni(i);           
            Count.text = index + i + "/" + 40;
            yield return new WaitForSeconds(Random.Range(0.5f,0.8f));
        }
        gameObject.SetActive(false);
       // TimeManager.DelayCallBack(3f, delegate { MusicManager.Instance.audioSource[0].volume = OtherSetting.Instance.BgmVolume; });
        Init();
    }    

    void Init()
    {
        for (int i = 0; i < HeadPortraitImgs.Length; i++)
        {
            HeadPortraitImgs[i].sprite = null;
            HeadPortraitImgs[i].transform.parent.Find("ready").gameObject.SetActive(true);
            HeadPortraitImgs[i].transform.parent.Find("OutBg").gameObject.SetActive(false);
            HeadPortraitImgs[i].transform.parent.Find("Circle").gameObject.SetActive(false);
            HeadPortraitImgs[i].transform.parent.Find("Circle").GetComponent<Image>().fillAmount = 0;
        }       
    }
    void ConnectAni(int index)
    {
        switch (index % 2)
        {
            case 0:
                Desc.text = "等待其他剑魂归位.";
                break;
            case 1:
                Desc.text = "等待其他剑魂归位..";
                break;
            case 2:
                Desc.text = "等待其他剑魂归位...";
                break;
        }       
    }
}
