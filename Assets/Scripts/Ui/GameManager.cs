using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;

        LoadingPanel.SetActive(false);
        WinPanel.SetActive(false);
        RewardPanel.SetActive(false);
        LosePanel.SetActive(false);
    }

    public GameObject LoadingPanel;
    public Image progress;

    public GameObject WinPanel;
    public Button ResumeBtn;
    public Button TurnBtn;
    public Text Desc;
    public GameObject RewardPanel;
    public Button AdGetBtn;

    public GameObject LosePanel;
    public Button ReStartBtn;
    public Button AdReceiveBtn;   

    public GameObject BossTipPanel;
    public GameObject TipBg;
    public Text tip;
    public Button ConfirmBtn;

    public BossFightPanel BossFightPanel;

    public GameObject UserGuidePanel;

    // 自定义变量
    public GameObject EggPopPanel;
    public GameObject BackFromBossPop;
    public static bool BackFromBoss = false;
    public GameObject RevivePanel;
    public GameObject HaopingPanel;


    private void Init()
    {
         ADManager._instance.onEvent("enterGameInterface");
        Application.targetFrameRate = 30;
        progress.fillAmount = 0;
        if (PlayerPrefs.GetInt("isFirstGame", 0) == 0)
            RewardPanel.SetActive(true);
        else
            RewardPanel.SetActive(false);
        LoadingPanel.SetActive(false);
        WinPanel.SetActive(false);
        LosePanel.SetActive(false);
        BossTipPanel.SetActive(false);
        BossFightPanel.gameObject.SetActive(false);       
    }

    public void Turn()
    {
         ADManager._instance.onEvent("clickReborn");
        PlayerPrefs.SetInt("isFirstGame", 1);
        PlayerPrefs.SetInt("isHaveRole", 0);
        LoadingPanel.SetActive(true);
        progress.fillAmount = 0;
        progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
        {
            PlayerPrefs.SetInt("ScoIsDead", 0);
            PlayerPrefs.SetInt("ApeIsDead", 0);
            PlayerPrefs.SetInt("DarIsDead", 0);
            PlayerPrefs.SetInt("KunIsDead", 0);
            LevelMgr.LoadNextLv(1);
            PlayerPrefs.SetInt("GameOver", 1);
        });
    }  

    private void Start()
    {
        Init();
        // 进入游戏后倒计时15分钟后弹出好评窗口
        if (PlayerPrefs.GetInt("Haoping") == 0)
        {
            Invoke("OpenHaoping", 900);
        }

        TimeManager.DelayCallBack(1.5f, delegate
         {
             if (PlayerPrefs.GetInt("ShowGuide", 0) == 0)
             {
                 PlayerCtrl.Instance.isGod = true;
                 UserGuidePanel.SetActive(true);
                 PlayerPrefs.SetInt("ShowGuide", 1);
             }
         });
        
        ResumeBtn.onClick.AddListener(delegate   //继续游戏
        {
            PlayerPrefs.SetInt("GameOver", 2);
            WinPanel.SetActive(false);
             ADManager._instance.onEvent("clickContinue");
        });

        TurnBtn.onClick.AddListener(delegate     //轮回转世
        {
             ADManager._instance.onEvent("clickReborn");
            PlayerPrefs.SetInt("isFirstGame", 1);
            PlayerPrefs.SetInt("isHaveRole", 0);
            LoadingPanel.SetActive(true);
            progress.fillAmount = 0;
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {
                PlayerPrefs.SetInt("ScoIsDead", 0);
                PlayerPrefs.SetInt("ApeIsDead", 0);
                PlayerPrefs.SetInt("DarIsDead", 0);
                PlayerPrefs.SetInt("KunIsDead", 0);
                LevelMgr.LoadNextLv(1);
                PlayerPrefs.SetInt("GameOver", 1);
            });
        });

        AdGetBtn.onClick.AddListener(delegate 
        {
            ADManager._instance.showVideo(() =>
            {
                ShowMissonTips("成功解锁<color=#ffff00>红莲火龙蛋</color>!");
                RewardPanel.SetActive(false);
            });
            
        });
        ReStartBtn.onClick.AddListener(delegate
        {
             ADManager._instance.onEvent("clickStartAgainWhendeath");
            MusicManager.Instance.PlaySound(1);
            LoadingPanel.SetActive(true);
            progress.fillAmount = 0;
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {
                PlayerTable.Instance.hp = PlayerTable.Instance.maxHp / 2;
                PlayerTable.Instance.exp = 0;
                LevelMgr.LoadNextLv(1);
            });
        });
        AdReceiveBtn.onClick.AddListener(delegate 
        {
            RevivePanel.SetActive(true);
            ADManager._instance.showInsertDelay(0.8f, 12);
            ADManager._instance.onEvent("clickResurrection");

            //ADManager._instance.showVideo(() =>
            //{
            
            //});

        });      
    }
    // 点击复活
    public void Revive()
    {
        ADManager._instance.showVideo(() =>
        {
            MusicManager.Instance.PlaySound(1);
            LosePanel.SetActive(false);
            PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
            Instantiate(EffectTable.Instance.GetEffect(EffectType.LvUp), PlayerCtrl.Instance.ModelNode);

            TimeManager.DelayCallBack(0.3f, delegate
            {
                MusicManager.Instance.PlaySound(24);
                PlayerCtrl.Instance._animator.Play("Blend Tree");
                PlayerCtrl.Instance.canMove = true;
                Messenger.Broadcast("InitData");
                PlayerCtrl.Instance.isDie = false;
                ShowMissonTips("重生3秒内处于无敌状态!");
            });
            TimeManager.DelayCallBack(3, delegate
            {
                PlayerCtrl.Instance.isGod = false;
            });
        });

    }

    public void ShowBossTipPanel(bool isShow,string Tips,Action callBack)
    {       
        if (isShow)
        {
            BossTipPanel.SetActive(isShow);
            TipBg.transform.localScale = Vector3.zero;
            TipBg.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.Linear);
        }
        else
        {
            TipBg.transform.localScale = Vector3.one;
            TipBg.transform.DOScale(Vector3.zero, 0.5f).OnComplete(delegate 
            {
                BossTipPanel.SetActive(isShow);
            })
            .SetEase(Ease.Linear);
        }       
        tip.text = Tips;
        ConfirmBtn.onClick.AddListener(delegate { 
            callBack();
            if (BackFromBoss)
            {
                BackFromBoss = false;
                TimeManager.DelayCallBack(5f, delegate {
                    BackFromBossPop.SetActive(true);
                    ADManager._instance.showInsertDelay(0.5f, 6);
                });
            }
        });
    }
    public void ShowLoadingPanel()
    {
        progress.fillAmount = 0;
        LoadingPanel.SetActive(true);
        progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
        {
            LoadingPanel.SetActive(false);
        });
    }

    #region 提示模块
    [Header("[吐司提示]")]
    public Text tipsText;
    public void ShowMissonTips(string tipsMessage)
    {
        tipsText.transform.parent.gameObject.SetActive(true);
        tipsText.text = tipsMessage;
        tipsText.transform.parent.SetAsLastSibling();
        CancelInvoke("HideMissonTips");
        Invoke("HideMissonTips", 3);
    }

    private void HideMissonTips()
    {
        tipsText.transform.parent.gameObject.SetActive(false);
    }
    #endregion


    float interval = 50;

    private void LateUpdate()
    {
        if (Time.frameCount % interval == 0)
        {
            GC.Collect();
        }      
    }

    public void EggPopPanelAct()
    {
        TimeManager.DelayCallBack(5f, delegate
        {
            EggPopPanel.SetActive(true);
            ADManager._instance.showInsertDelay(0.8f, 7);
        });
    }

    // 自定义广告用的功能函数
    private void OpenHaoping()
    {
        HaopingPanel.SetActive(true);
        PlayerPrefs.SetInt("Haoping", 1);
    }

    public void ClickHaoping()
    {
        ADManager._instance.haoping();
        HaopingPanel.SetActive(false);
        Debug.Log("好评奖励");
        PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
        TimeManager.DelayCallBack(1f, delegate
        {
            PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
            Messenger.Broadcast("UpdatePlayerExp", PlayerTable.Instance.lv * 100 * UnityEngine.Random.Range(0.8f, 1.2f));
        });
    }
}
