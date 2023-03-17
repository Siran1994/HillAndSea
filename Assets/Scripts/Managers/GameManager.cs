using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class GameManager : MonoSigleton<GameManager>
{
   // public static GameManager Instance;

    public bool isGodWarMode = false;   
    public bool isGetDropSkill = false;
    // 自定义变量
    public static bool BackFromBoss = true;
    [HideInInspector]
    public EventSystem eventSystem; 
    new void Awake()
    {
        base.Awake();
       // Instance = this;
        eventSystem = EventSystem.current;
    }
    //主界面
    public GamePanel gamePanel;
    //玩家控制界面
    public UICanvasControllerInput PlayPanel;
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
   //按钮组
    public BtnGroups btnGroups;
    [Header("buff表")]
    public BuffTable buffTable;

    private void Init()
    {
        ADManager._instance.onEvent("enterGameInterface");
        bookPanel.gameObject.SetActive(false);     
        LosePanel.SetActive(false);       
        BossFightPanel.gameObject.SetActive(false);       
        selectPanel.gameObject.SetActive(false);
        bossRewardPanel.gameObject.SetActive(false);
        SkillselectPanel.SetActive(true);
    }   

    private void Start()
    {
        Init();
        // 如果玩家之前没有点击过好评, 900秒后出现窗口
        if (PlayerPrefs.GetInt("Haoping") == 0 && ADManager._instance.isNotTapTap)
        {           
            TimeManager.Instance.DelayCallBack(900, delegate { OpenHaoping(); });
        }
        Messenger.AddListener("ShowItemInfo", (bool isShow, Item tmpItem) =>
        {
            TipManager.Instance.ShowItemPanel(isShow, tmpItem);
        });
        ReStartBtn.onClick.AddListener(delegate  //从零开始,死亡惩罚
        {
            ADManager._instance.onEvent("clickStartAgainWhendeath");
            MusicManager.Instance.PlaySound(1);
            Debug.Log("死亡时等级: " + PlayerTable.Instance.lv);
            DeadPunishment(PlayerTable.Instance.lv);
            LevelMgr.Instance.LoadScene(1);
        });
        AdReceiveBtn.onClick.AddListener(delegate 
        {
            ADManager._instance.onEvent("clickResurrection");
            if (ADManager._instance.isNotTapTap)
            {
                TipManager.Instance.ShowPopup("原地复活", "是否观看视频原地满血复活?", delegate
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
                GDModeData.Instance.Hp = GDModeData.Instance.MaxHp;
            else
                PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
           
            Instantiate(EffectTable.Instance.GetEffect(2), PlayerCtrl.Instance.ModelNode);

            TimeManager.Instance.DelayCallBack(0.3f, delegate
            {
                MusicManager.Instance.PlaySound(24);
                PlayerCtrl.Instance._animator.Play("Blend Tree");
                PlayerCtrl.Instance.canMove = true;
                Messenger.Broadcast("UpdatePlayerHp");
                PlayerCtrl.Instance.isDie = false;
                TipManager.Instance.ShowMissonTips("重生3秒内处于无敌状态!");
            });
            TimeManager.Instance.DelayCallBack(3, delegate
            {
                PlayerCtrl.Instance.isGod = false;
            });
        });
    }   

      
    public void EggPopPanelAct()
    {
        TimeManager.Instance.DelayCallBack(5f, delegate
        {
            TipManager.Instance.ShowPopup("经验提升", "是否进一步消化神蛋?\n3分钟内获取经验提升", delegate
            {
                btnGroups.ExpDoubleVideo();
            });
        });
    }
    // 打开好评弹窗窗口
    private void OpenHaoping()
    {
        TipManager.Instance.ShowPopup("意见收集", "喜欢这个游戏吗?\n给予我们好评, 获得经验奖励", delegate 
        {
            ClickHaoping();
        }, false);
        PlayerPrefs.SetInt("Haoping", 1);
    }

    public void ClickHaoping()
    {
        ADManager._instance.haoping();       
        TimeManager.Instance.DelayCallBack(1f, delegate
        {           
            Messenger.Broadcast("UpdatePlayerExp", (int)(PlayerTable.Instance.lv * 100 * UnityEngine.Random.Range(0.8f, 1.2f)));
        });
    }
    public void DeadPunishment(int lv)//死亡惩罚
    {
        PlayerTable.Instance.exp = 0;

        if (lv >= 1 && lv <= 10)
        {
            PlayerTable.Instance.lv = 1;                  
            PlayerTable.Instance.maxExp = 80;
            PlayerTable.Instance.hp = 400;
            PlayerTable.Instance.maxHp = 400;
            PlayerTable.Instance.atkValue = 35;
            PlayerTable.Instance.def = 5;                    
        }
        else if (lv >= 11 && lv <= 20)
        {          
            PlayerTable.Instance.lv = 11;           
            PlayerTable.Instance.maxExp = 640;
            PlayerTable.Instance.hp = 2400;
            PlayerTable.Instance.maxHp = 2400;
            PlayerTable.Instance.atkValue = 190;
            PlayerTable.Instance.def = 55;                       
        }
        else if (lv >= 21 && lv <= 30)
        {           
            PlayerTable.Instance.lv = 21;          
            PlayerTable.Instance.maxExp = 1710;
            PlayerTable.Instance.hp = 5900;
            PlayerTable.Instance.maxHp = 5900;
            PlayerTable.Instance.atkValue = 619;
            PlayerTable.Instance.def = 164;                  
        }
        else if (lv >= 31 && lv <= 40)
        {            
            PlayerTable.Instance.lv = 31;            
            PlayerTable.Instance.maxExp = 3450;
            PlayerTable.Instance.hp = 15000;
            PlayerTable.Instance.maxHp = 15000;
            PlayerTable.Instance.atkValue = 1500;
            PlayerTable.Instance.def = 360;                   
        }
        else if (lv >= 41 && lv <= 50)
        {            
            PlayerTable.Instance.lv = 41;                
            PlayerTable.Instance.maxExp = 6200;
            PlayerTable.Instance.hp = 35500;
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
              
            PlayerTable.Instance.maxExp = 18100;
            PlayerTable.Instance.hp = 58000;
            PlayerTable.Instance.maxHp = 58000;
            PlayerTable.Instance.atkValue = 6100;
            PlayerTable.Instance.def = 2300;                   
        }
    }    

    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }    
}
