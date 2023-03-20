using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
public class LoadingPanel : MonoBehaviour
{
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
    //吃鸡加载   
    int index = 1;
    public void ShowLoadingPanel(Action action)
    {      
        MusicManager.Instance.PlaySound(34);
        MusicManager.Instance.audioSource[0].volume = 0;
        gameObject.SetActive(true);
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
        MusicManager.Instance.PlaySound(35);
        DOTween.To(() => index, x => index = x, 31, 1.5f)               
                .OnUpdate(delegate
                {
                    Count.text = index + "/" + 40;
                })
                .OnComplete(delegate 
                {
                    action();
                });            
        StartCoroutine(InitHeadPortrait());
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
       // TimeManager.Instance.DelayCallBack(3f, delegate { MusicManager.Instance.audioSource[0].volume = OtherSetting.Instance.BgmVolume; });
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
