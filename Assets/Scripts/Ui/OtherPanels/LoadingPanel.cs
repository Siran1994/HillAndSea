using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using DG.Tweening;

public class LoadingPanel : MonoBehaviour
{
    public Image BgImg;
    [Header("背景图")]   
    public Sprite[] Bgs;
    [Header("加载图")]
    public Sprite[] Loadings;

    [Header("提示语")]
    public string[] Tips;  
    public Text tip;
    public Text info;
    public Text speedTxt;
    public Image progress;   

    public void SetCurrentBg(SceneId sceneId)
    {
        switch (sceneId)
        {
            case SceneId.首页场景:
            case SceneId.黄金沙漠:
            case SceneId.旷野森林:
            case SceneId.炎热地狱:
            case SceneId.无尽大海:
            case SceneId.青丘之山:
            case SceneId.神魔战场:
            case SceneId.云顶天宫:
                BgImg.sprite = Loadings[0];
                break;
            case SceneId.始龙之地:
                BgImg.sprite = Bgs[Random.Range(0, 2)];
                break;              
            case SceneId.九黎沼泽:
                BgImg.sprite = Bgs[5];
                break;
            case SceneId.大荒之地:
                BgImg.sprite = Bgs[4];
                break; 
            case SceneId.劫烬火山:
                BgImg.sprite = Bgs[3];
                break; 
            case SceneId.蓬莱仙岛:
                BgImg.sprite = Bgs[2];
                break;
            case SceneId.失落天宫:
                BgImg.sprite = Bgs[6];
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
            speedTxt.text = "  速度:" + sPeed;
        }
    }

    public void StartUnZip(bool IsComplete)//开始解压
    {
        if (IsComplete)
        {           
            TimeManager.Instance.DelayCallBack(2.5f, delegate
            {
                info.gameObject.SetActive(false);
                speedTxt.gameObject.SetActive(false);
            });           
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

    public void ChangeBg(bool isChange = false)
    {
        if (isChange)
        {
            TimeManager.Instance.DelayCallBack(3, delegate
            {
                BgImgFadeIn(isChange);
            });            
        }
        else
        {          
            BgImg.sprite = Loadings[0];
            BgImg.color = new Color(1, 1, 1, 1);
        }
        MusicManager.Instance.PlayMusic(0);
    }
    int index = 0;   
    void BgImgFadeIn(bool isChange)
    {
        BgImg.DOFade(0f, 0.5f).SetEase(Ease.Linear).OnComplete(delegate
        {
            index += 1;
            if (index >= 4)
                index = 0;
            BgImg.sprite = Loadings[index];
            if (isChange)
                BgImgFadeOut(isChange);
        });
    }

    void BgImgFadeOut(bool isChange)
    {
        BgImg.DOFade(1, 0.5f).SetEase(Ease.Linear).OnComplete(delegate
        {
            TimeManager.Instance.DelayCallBack(5, delegate
            {
                if (isChange)
                    BgImgFadeIn(isChange);
            });
        });
    }
}