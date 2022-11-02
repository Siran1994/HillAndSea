using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class LoadingPanel : MonoBehaviour
{
    public static LoadingPanel Instance;

    public Image BgImg;
    public Sprite[] sprites;

    public GameObject NorLoad;  
    public Text title;
    public Text tip;
    public Image progress;

    public GameObject GdLoad;
    public Text Desc;
    public Text Count;
    public Transform PlayerHeadIconList;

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
            BgImg.sprite = sprites[0];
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
            BgImg.sprite = sprites[1];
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
            BgImg.sprite = sprites[0];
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
            BgImg.sprite = sprites[1];
        }
    }
    
}
