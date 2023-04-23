using DG.Tweening;
using NaughtyAttributes;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
public class LoadingPanel : MonoBehaviour
{
    public Image BgImg;
    [Header("背景图")]
    [ShowAssetPreview(64, 64)]
    public Sprite[] Bgs;
    [Header("提示语")]
    public string[] Tips;

    public GameObject NorLoad;   
    public Text tip;
    public Text info;
    public Text speedTxt;
    public Image progress;
    public GameObject GdLoad;
    public Text Desc;
    public Text Count;
    public Transform PlayerHeadIconList;
    public Sprite[] HeadPortrait;
    public Image[] HeadPortraitImgs;  

    public void SetCurrentBg(SceneId sceneId)
    {
        switch (sceneId)
        {
            case SceneId.首页场景:
                BgImg.sprite = Bgs[1];
                break;
            case SceneId.始龙之地:
                BgImg.sprite = Bgs[Random.Range(2, 4)];
                break;
            case SceneId.黄金沙漠:
                BgImg.sprite = Bgs[1];
                break;
            case SceneId.九黎沼泽:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.旷野森林:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.大荒之地:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.炎热地狱:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.劫烬火山:
                BgImg.sprite = Bgs[5];
                break;
            case SceneId.无尽大海:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.蓬莱仙岛:
                BgImg.sprite = Bgs[4];
                break;
            case SceneId.青丘之山:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.神魔战场:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.失落天宫:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.云顶天宫:
                BgImg.sprite = Bgs[2];
                break;            
        }
    }

    private void Start()
    {
        info.text = string.Empty;
        info.gameObject.SetActive(false);
    }
    private void OnEnable()
    {       
        progress.fillAmount = 0;       
        tip.text = "Tips:" + Tips[Random.Range(0, Tips.Length)];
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
        BgImg.sprite = Bgs[0];
        HeadPortraitImgs.SortRandom();
        for (int i = 0; i < HeadPortraitImgs.Length; i++)
        {
            if (i == 0)
                HeadPortraitImgs[i].sprite = LevelMgr.Instance.playerTable.headPortrait;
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
            yield return new WaitForSeconds(Random.Range(0.5f, 0.8f));
        }
        gameObject.SetActive(false);
        // TimeManager.Instance.DelayCallBack(3f, delegate { MusicManager.Instance.audioSource[0].volume = DataManager.Instance.BgmVolume; });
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
    int interval = 0;
    public void UpdateDownloadInfo(float speed, float m_downCur, float m_totalLen)//下载信息和进度展示
    {
        gameObject.SetActive(true);
        info.gameObject.SetActive(true);
        speedTxt.gameObject.SetActive(true);
        tip.text = "请保持网络通畅,建议在WiFi环境下进行游玩,第一次加载时间稍长,请耐心等待!";
        info.gameObject.SetActive(true);
        float precent = m_downCur / m_totalLen;
        progress.fillAmount = precent;
        string sPrecent = string.Format("{0} MB / {1} MB", (m_downCur / 1024d / 1024d).ToString("0.00"), (m_totalLen / 1024d / 1024d).ToString("0.00"));
        string sPeed = string.Format("{0} MB/s", (speed / 1024d / 1024d).ToString("0.00"));
        info.text = sPrecent;
        interval += 1;
        if (interval >= 10)
        {
            interval = 0;
            speedTxt.text = "速度:" + sPeed;
        }
    }

    public void StartUnZip(bool IsComplete)//开始解压
    {
        if (IsComplete)
        {
            info.gameObject.SetActive(false);
            speedTxt.gameObject.SetActive(false);
        }
        else
        {
            info.gameObject.SetActive(true);
            speedTxt.gameObject.SetActive(true);
            tip.text = "请保持网络通畅,建议在WiFi环境下进行游玩,第一次加载时间稍长,请耐心等待!";
            info.text = string.Format("资源包正在解压中...,请耐心等候! 速度:{0} MB/s", Random.Range(20, 30));
            speedTxt.text = string.Empty;
        }      
    }
}