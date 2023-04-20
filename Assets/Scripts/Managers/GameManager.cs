using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
public class GameManager : MonoSigleton<GameManager>
{ 
    public bool isGodWarMode = false;   
    public bool isGetDropSkill = false;
    // 自定义变量
    public static bool BackFromBoss = true;
    [HideInInspector]
    public EventSystem eventSystem; 
    new void Awake()
    {
        base.Awake();      
        eventSystem = EventSystem.current;
    }
    //主界面
    public GamePanel gamePanel;
    //玩家控制界面
    public UICanvasControllerInput PlayPanel;
    //失败界面
    public LosePanel LosePanel;   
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

    private void Init()
    {
        ADManager._instance.onEvent("enterGameInterface");
        bookPanel.gameObject.SetActive(false);     
        LosePanel.gameObject.SetActive(false);       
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
            Messenger.Broadcast("UpdatePlayerExp", (int)(LevelMgr.Instance.playerTable.lv * 100 * UnityEngine.Random.Range(0.8f, 1.2f)));
        });
    }    
    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }    
}
