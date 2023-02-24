using DG.Tweening;
using System.Collections;
using Tangzx.ABSystem;
using UnityEngine;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public bool isGodWarMode = false;   
    public bool isGetDropSkill = false;
    // 自定义变量
    public static bool BackFromBoss = true;
    private void Awake()
    {
        Instance = this;            
    }
    //主界面
    public GamePanel gamePanel;  
    //失败界面
    public GameObject LosePanel;
    public Button ReStartBtn;
    public Button AdReceiveBtn;    
    //boss挑战界面
    public BossFightPanel BossFightPanel;
    public ChallengePanel challengePanel;
    //属性选择界面
    public PropSelectPanel propSelectPanel;
    //角色选择界面
    public RoleSelectPanel selectPanel;
    //孵蛋界面
    public HatchSystem hatchPanel;
    //图鉴界面
    public BookPanel bookPanel;
    //背包界面
    public BagSystem bagPanel;
    //副本通关奖励界面
    public BossRewardPanel bossRewardPanel;
    //任务界面
    public TaskPanel taskPanel;
    //技能选择界面
    public GameObject SkillselectPanel;
    //拾取物界面
    public ItemPanel itemPanel;   
   //按钮组
    public BtnGroups btnGroups;
    //所有的画布
    public CanvasGroup[] canvasGroups;
    // 二级弹窗公用界面
    public Popup _Popup;
    private void Start()
    {
        StartCoroutine(Init());
    }
    IEnumerator Init()
    {
        yield return new WaitForSeconds(0.02f);
        ADManager._instance.onEvent("enterGameInterface");
        bookPanel.gameObject.SetActive(false);     
        LosePanel.SetActive(false);       
        BossFightPanel.gameObject.SetActive(false);
        itemPanel.gameObject.SetActive(false);
        selectPanel.gameObject.SetActive(false);
        bossRewardPanel.gameObject.SetActive(false);
        SkillselectPanel.SetActive(true);
        yield return new WaitForSeconds(0.1f);
        if (PlayerPrefs.GetInt("Haoping") == 0 && ADManager._instance.isNotTapTap)
        { // 如果玩家之前没有点击过好评, 900秒后出现窗口
            TimeManager.Instance.DelayCallBack(900, delegate { OpenHaoping(); });
        }
        yield return new WaitForSeconds(0.05f);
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
                            HUDText.Instance.Add("<color=green>+" + (int)(DataManager.Instance.playerTable.maxHp * 0.1f) + "</color>", PlayerCtrl.Instance.transform.position, Color.white, AniType.Recover);
                            if (DataManager.Instance.playerTable.hp < DataManager.Instance.playerTable.maxHp)
                            {
                                DataManager.Instance.playerTable.hp += (int)(DataManager.Instance.playerTable.maxHp * 0.1f);
                                if (DataManager.Instance.playerTable.hp > DataManager.Instance.playerTable.maxHp)
                                    DataManager.Instance.playerTable.hp = DataManager.Instance.playerTable.maxHp;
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
        ReStartBtn.onClick.AddListener(delegate  //从零开始,死亡惩罚
        {
            ADManager._instance.onEvent("clickStartAgainWhendeath");
            MusicManager.Instance.PlaySound(1);
            Debug.Log("死亡时等级: " + DataManager.Instance.playerTable.lv);
            DeadPunishment(DataManager.Instance.playerTable.lv);
            LevelMgr.Instance.LoadScene(1);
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
                Revive();
        });
    }   
    // 看视频复活
    public void Revive()
    {
        PlayerCtrl.Instance.isGod = true;
        VideoManager.getInstance().showVideo(() =>
        {
            MusicManager.Instance.PlaySound(1);
            LosePanel.SetActive(false);
            if (isGodWarMode)
                DataManager.Instance.gDModeData.Hp = DataManager.Instance.gDModeData.MaxHp;
            else
                DataManager.Instance.playerTable.hp = DataManager.Instance.playerTable.maxHp;

            AssetBundleManager.Instance.CreatePrefab("Effects.LvUp", (GameObject go) =>
            {               
                go.transform.parent = PlayerCtrl.Instance.ModelNode;
            });

            TimeManager.Instance.DelayCallBack(0.3f, delegate
            {
                MusicManager.Instance.PlaySound(24);
                PlayerCtrl.Instance._animator.Play("Blend Tree");
                PlayerCtrl.Instance.canMove = true;
                Messenger.Broadcast("UpdatePlayerHp");
                PlayerCtrl.Instance.isDie = false;
                ShowMissonTips("重生3秒内处于无敌状态!");
            });
            TimeManager.Instance.DelayCallBack(3, delegate
            {
                PlayerCtrl.Instance.isGod = false;
            });
        });
    }

    #region 提示模块
    [Header("提示框")]
    public Transform Parent;
    float i = -1.5f;
    public void ShowMissonTips(string tips)//提示信息
    {
        i += 1.5f;
        TimeManager.Instance.DelayCallBack(i, delegate
         {
             AssetBundleManager.Instance.CreatePrefab("Effects.Tips", (GameObject go) =>
             {
                 go.transform.SetParent(Parent);
                 go.GetComponentInChildren<EmojiText.EmojiText>().text = tips;
                 go.transform.localPosition = new Vector3(0, 130, 0);
                 go.transform.DOLocalMoveY(250f, 1f)
                      .SetEase(Ease.InOutQuad)
                      .OnComplete(delegate
                      {
                          go.GetComponent<Image>().DOFade(0, 0.5f);
                          go.GetComponentInChildren<Text>().DOFade(0, 0.5f)
                          .OnComplete(delegate { Destroy(go); i = 0f; });
                      });
             });          
         });
       
    }
    #endregion

    #region 画布处理
    public void SetCanvasAlpha(int alpha)
    {
        for (int i = 0; i < canvasGroups.Length; i++)
            canvasGroups[i].alpha = alpha;
    }
    #endregion   
    public void EggPopPanelAct()
    {
        TimeManager.Instance.DelayCallBack(5f, delegate
        {
            _Popup.ShowPopup("经验提升", "是否进一步消化神蛋?\n3分钟内获取经验提升", delegate
            {
                btnGroups.ExpDoubleVideo();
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
        TimeManager.Instance.DelayCallBack(1f, delegate
        {           
            Messenger.Broadcast("UpdatePlayerExp", (int)(DataManager.Instance.playerTable.lv * 100 * UnityEngine.Random.Range(0.8f, 1.2f)));
        });
    }
    public void DeadPunishment(int lv)//死亡惩罚
    {
        DataManager.Instance.playerTable.exp = 0;

        if (lv >= 1 && lv <= 10)
        {
            DataManager.Instance.playerTable.lv = 1;                  
            DataManager.Instance.playerTable.maxExp = 80;
            DataManager.Instance.playerTable.hp = 400;
            DataManager.Instance.playerTable.maxHp = 400;
            DataManager.Instance.playerTable.atkValue = 35;
            DataManager.Instance.playerTable.def = 5;                    
        }
        else if (lv >= 11 && lv <= 20)
        {          
            DataManager.Instance.playerTable.lv = 11;           
            DataManager.Instance.playerTable.maxExp = 640;
            DataManager.Instance.playerTable.hp = 2400;
            DataManager.Instance.playerTable.maxHp = 2400;
            DataManager.Instance.playerTable.atkValue = 190;
            DataManager.Instance.playerTable.def = 55;                       
        }
        else if (lv >= 21 && lv <= 30)
        {           
            DataManager.Instance.playerTable.lv = 21;          
            DataManager.Instance.playerTable.maxExp = 1710;
            DataManager.Instance.playerTable.hp = 5900;
            DataManager.Instance.playerTable.maxHp = 5900;
            DataManager.Instance.playerTable.atkValue = 619;
            DataManager.Instance.playerTable.def = 164;                  
        }
        else if (lv >= 31 && lv <= 40)
        {            
            DataManager.Instance.playerTable.lv = 31;            
            DataManager.Instance.playerTable.maxExp = 3450;
            DataManager.Instance.playerTable.hp = 15000;
            DataManager.Instance.playerTable.maxHp = 15000;
            DataManager.Instance.playerTable.atkValue = 1500;
            DataManager.Instance.playerTable.def = 360;                   
        }
        else if (lv >= 41 && lv <= 50)
        {            
            DataManager.Instance.playerTable.lv = 41;                
            DataManager.Instance.playerTable.maxExp = 6200;
            DataManager.Instance.playerTable.hp = 35500;
            DataManager.Instance.playerTable.maxHp = 35500;
            DataManager.Instance.playerTable.atkValue = 3700;
            DataManager.Instance.playerTable.def = 900;                     
        }
        else
        {
            if (DataManager.Instance.playerTable.lv - 10 <= 51)
                DataManager.Instance.playerTable.lv = 51;
            else
                DataManager.Instance.playerTable.lv -= 10;
              
            DataManager.Instance.playerTable.maxExp = 18100;
            DataManager.Instance.playerTable.hp = 58000;
            DataManager.Instance.playerTable.maxHp = 58000;
            DataManager.Instance.playerTable.atkValue = 6100;
            DataManager.Instance.playerTable.def = 2300;                   
        }
    }    

    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }    
}
