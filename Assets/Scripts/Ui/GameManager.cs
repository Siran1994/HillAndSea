using DG.Tweening;
using System;
using System.Collections.Generic;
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
    public Text title;
    public Text tip;
    public Button ConfirmBtn;

    public BossFightPanel BossFightPanel;

    public GameObject UserGuidePanel;
    // 自定义变量
    public static bool BackFromBoss = true;
    public ItemPanel itemPanel;
    public RoleSelectPanel selectPanel;
    public GameObject SkillselectPanel;
    // 二级弹窗公用界面
    public Popup _Popup;

    public List<string> SkillList = new List<string>();

    private void Init()
    {
        ADManager._instance.onEvent("enterGameInterface");       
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
        itemPanel.gameObject.SetActive(false);
        selectPanel.gameObject.SetActive(false);
        SkillselectPanel.SetActive(true);
    }

    public void Turn()
    {
        ADManager._instance.onEvent("clickReborn");
        PlayerPrefs.SetInt("isFirstGame", 1);
        PlayerPrefs.SetInt("isHaveRole", 0);
        LoadingPanel.SetActive(true);
        progress.fillAmount = 0;
        progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f))
        .SetEase(Ease.Linear)
        .OnComplete(delegate
        {
            PlayerPrefs.SetInt("ScoIsDead", 0);
            PlayerPrefs.SetInt("ApeIsDead", 0);
            PlayerPrefs.SetInt("DarIsDead", 0);
            PlayerPrefs.SetInt("KunIsDead", 0);
            PlayerPrefs.SetInt("FoxIsDead", 0);
            LevelMgr.LoadNextLv(1);
            PlayerPrefs.SetInt("GameOver", 1);
        });
    }  

    private void Start()
    {
        Init();
        // 如果玩家之前没有点击过好评, 900秒后出现窗口
        if (PlayerPrefs.GetInt("Haoping") == 0 && ADManager._instance.isNotTapTap)
        {
            Invoke("OpenHaoping", 900);
        }

        Messenger.AddListener("ShowItemInfo", (bool isShow, Item tmpItem) =>
         {
             itemPanel.gameObject.SetActive(isShow);
             if (isShow)
             {
                 itemPanel.itemIcon.sprite = itemPanel.GetIcon(tmpItem.ItemType);
                 itemPanel.itmeName.text = tmpItem.ItemName;
                 itemPanel.itmeDesc.text = tmpItem.ItemDesc;

                 itemPanel.GetBtn.onClick.AddListener(delegate
                 {
                     itemPanel.gameObject.SetActive(false);
                     tmpItem.BeEat();
                     switch (tmpItem.ItemType)
                     {
                         case ItemType.血龙果:
                             Debug.Log("玩家加血!!!");
                             PlayerCtrl.Instance.HUDRoot.NewText("+ " + (int)(PlayerTable.Instance.maxHp / 10), PlayerCtrl.Instance.transform, Color.green, 40, 20f, 0.5f, 0f, bl_Guidance.Recover);
                             if (PlayerTable.Instance.hp < PlayerTable.Instance.maxHp)
                             {
                                 PlayerTable.Instance.hp += (int)(PlayerTable.Instance.maxHp / 10);                                
                                 if (PlayerTable.Instance.hp > PlayerTable.Instance.maxHp)
                                     PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
                                 Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
                             }
                             break;
                         case ItemType.雪莲:
                             break;
                         default:
                             break;
                     }

                 });
             }

         });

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
            Messenger.Broadcast("ShowTurn");
        });

        TurnBtn.onClick.AddListener(delegate     //轮回转世
        {
             ADManager._instance.onEvent("clickReborn");
            PlayerPrefs.SetInt("isFirstGame", 1);
            PlayerPrefs.SetInt("isHaveRole", 0);
            LoadingPanel.SetActive(true);
            progress.fillAmount = 0;
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f))
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                PlayerPrefs.SetInt("ScoIsDead", 0);
                PlayerPrefs.SetInt("ApeIsDead", 0);
                PlayerPrefs.SetInt("DarIsDead", 0);
                PlayerPrefs.SetInt("KunIsDead", 0);
                PlayerPrefs.SetInt("FoxIsDead", 0);
                LevelMgr.LoadNextLv(1);
                PlayerPrefs.SetInt("GameOver", 1);
            });
        });

        AdGetBtn.onClick.AddListener(delegate 
        {
            PlayerCtrl.Instance.isGod = true;
            ADManager._instance.showVideo(() =>
            {
                PlayerCtrl.Instance.isGod = false;
                ShowMissonTips("成功解锁<color=#ffff00>红莲火龙蛋</color>!");
                RewardPanel.SetActive(false);
            });
            
        });
        ReStartBtn.onClick.AddListener(delegate  //从零开始,死亡惩罚
        {
            ADManager._instance.onEvent("clickStartAgainWhendeath");
            MusicManager.Instance.PlaySound(1);
            LoadingPanel.SetActive(true);
            progress.fillAmount = 0;
            Debug.Log("死亡时等级: " + PlayerTable.Instance.lv);
            DeadPunishment(PlayerTable.Instance.lv);
            progress.DOFillAmount(1, UnityEngine.Random.Range(1, 2.5f)).OnComplete(delegate
            {               
                LevelMgr.LoadNextLv(1);
            });
        });
        AdReceiveBtn.onClick.AddListener(delegate 
        {
            ADManager._instance.onEvent("clickResurrection");
            if (ADManager._instance.isNotTapTap)
            {
                _Popup.ShowPopup("原地复活", "是否观看视频原地满血复活?", delegate
                {
                    Revive();
                });
            }
            else
            {
                Revive();
            }           
        });      
    }
    // 看视频复活
    public void Revive()
    {
        PlayerCtrl.Instance.isGod = true;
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


    public void ShowBossTipPanel(bool isShow, string Tips, Action callBack, string Title = "Boss挑战")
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
        title.text = Title;
        tip.text = Tips;
        ConfirmBtn.onClick.AddListener(delegate { 
            callBack();
            if (BackFromBoss)
            {
                BackFromBoss = false;
                TimeManager.DelayCallBack(5f, delegate {
                    _Popup.ShowPopup("提示", "点击地图, 前往合适的地点去升级", delegate
                    {
                        Debug.Log("单纯关闭界面");
                        BackFromBoss = true;
                    }, false, false);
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
            _Popup.ShowPopup("经验提升", "是否进一步消化神蛋?\n3分钟内获取经验提升", delegate
            {
                UICanvasControllerInput.Instance.ExpDoubleVideo();
            });
        });
    }

    // 打开好评弹窗窗口
    private void OpenHaoping()
    {
        _Popup.ShowPopup("意见收集", "喜欢这个游戏吗?\n给予我们好评, 获得经验奖励", delegate {
            ClickHaoping();
        }, false);
        PlayerPrefs.SetInt("Haoping", 1);
    }

    public void ClickHaoping()
    {
        ADManager._instance.haoping();
        PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
        TimeManager.DelayCallBack(1f, delegate
        {
            PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
            Messenger.Broadcast("UpdatePlayerExp", PlayerTable.Instance.lv * 100 * UnityEngine.Random.Range(0.8f, 1.2f));
        });
    }

    public void DeadPunishment(int lv)//死亡惩罚
    {
        PlayerTable.Instance.exp = 0;

        if (lv >= 1 && lv <= 10)
        {
            PlayerTable.Instance.lv = 1;
            PlayerTable.Instance.hpReceiveRate = 50;          
            PlayerTable.Instance.maxExp = 80;
            PlayerTable.Instance.maxHp = 400;
            PlayerTable.Instance.atkValue = 35;
            PlayerTable.Instance.def = 5;                    
        }
        else if (lv >= 11 && lv <= 20)
        {          
            PlayerTable.Instance.lv = 11;
            PlayerTable.Instance.hpReceiveRate = 240;          
            PlayerTable.Instance.maxExp = 640;
            PlayerTable.Instance.maxHp = 2400;
            PlayerTable.Instance.atkValue = 190;
            PlayerTable.Instance.def = 55;                       
        }
        else if (lv >= 21 && lv <= 30)
        {           
            PlayerTable.Instance.lv = 21;
            PlayerTable.Instance.hpReceiveRate = 590;           
            PlayerTable.Instance.maxExp = 1710;
            PlayerTable.Instance.maxHp = 5900;
            PlayerTable.Instance.atkValue = 619;
            PlayerTable.Instance.def = 164;                  
        }
        else if (lv >= 31 && lv <= 40)
        {            
            PlayerTable.Instance.lv = 31;
            PlayerTable.Instance.hpReceiveRate = 1500;           
            PlayerTable.Instance.maxExp = 3450;
            PlayerTable.Instance.maxHp = 15000;
            PlayerTable.Instance.atkValue = 1500;
            PlayerTable.Instance.def = 360;                   
        }
        else if (lv >= 41 && lv <= 50)
        {            
            PlayerTable.Instance.lv = 41;
            PlayerTable.Instance.hpReceiveRate = 3550;           
            PlayerTable.Instance.maxExp = 6200;
            PlayerTable.Instance.maxHp = 35500;
            PlayerTable.Instance.atkValue = 3700;
            PlayerTable.Instance.def = 900;                     
        }
        else
        {
            if (PlayerTable.Instance.lv - 10 <= 51)
                PlayerTable.Instance.lv = 51;
            else
                PlayerTable.Instance.lv -= 10;

            PlayerTable.Instance.hpReceiveRate = 5800;            
            PlayerTable.Instance.maxExp = 18100;
            PlayerTable.Instance.hp = 58000;
            PlayerTable.Instance.atkValue = 6100;
            PlayerTable.Instance.def = 2300;                   
        }
    }

    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }
}
