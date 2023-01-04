using UnityEngine;
using UnityEngine.UI;

public class BtnGroups : MonoBehaviour
{
    public Button ExpUpBtn;//经验提升
    public Text expText;
    public Button EggCallBtn;//天降神蛋
    public Button OnLineBtn;//在线奖励
    public Button SetBtn;//设置按钮
    public Button ChallengeBtn;//Boss挑战
  
    public Button SkillSelectBtn;//技能选择  
    public Button HatchBtn;//孵蛋
    public Button BookBtn;//图鉴
    public Button BagBtn;//背包

    public Button GDBtn;//神魔战场
    public Button SkyBtn;//失落天宫

    public GameObject GDModeUi;

    float totalTime = 180;

    void Init()
    {      
        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) => 
        {           
            gameObject.SetActive(!isGDMode);
            GDModeUi.SetActive(isGDMode);
        });
        #endregion
       
        Messenger.AddListener("BigUpSuccess", delegate { UICanvasControllerInput.Instance.SkillBtn.enabled = true; SkillSelectBtn.gameObject.SetActive(true); });
        //解锁孵化和背包系统
        Messenger.AddListener("EnableHatchSystemAndBagSystem", delegate
         {
             HatchBtn.gameObject.SetActive(true);
             BagBtn.gameObject.SetActive(true);
             PlayerPrefs.SetInt("EnableHatchSystemAndBagSystem", 1);
             //新手引导部分
             TimeManager.DelayCallBack(0.5f, delegate
             {
                 if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                     Messenger.Broadcast("EnterUserGuide", HatchBtn, false);
             });            
         });
        //解锁图鉴系统
        Messenger.AddListener("EnableBookSystem",delegate 
        {
            BookBtn.gameObject.SetActive(true);
            PlayerPrefs.SetInt("EnableBookSystem", 1);
            //新手引导部分
            TimeManager.DelayCallBack(0.5f, delegate
            {
                if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                    Messenger.Broadcast("EnterUserGuide", BookBtn, false);
            });
        });
       
        if (PlayerTable.Instance.lv >= 10)
            SkillSelectBtn.gameObject.SetActive(true);
        else
            SkillSelectBtn.gameObject.SetActive(false);

        if (PlayerPrefs.GetInt("EnableHatchSystemAndBagSystem", 0) == 0)
        {
            HatchBtn.gameObject.SetActive(false);
            BagBtn.gameObject.SetActive(false);
        }
        else
        {
            HatchBtn.gameObject.SetActive(true);
            BagBtn.gameObject.SetActive(true);
        }           

        if (PlayerPrefs.GetInt("EnableBookSystem", 0) == 0)
            BookBtn.gameObject.SetActive(false);
        else
            BookBtn.gameObject.SetActive(true);           
    }
    void Start()
    {
        Init();
        SetBtn.onClick.AddListener(delegate //设置按钮
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            LevelMgr.Instance.settingPanel.gameObject.SetActive(true);
        });
        ChallengeBtn.onClick.AddListener(delegate//Boss挑战
        {
            MusicManager.Instance.PlaySound(12);           
            PlayerCtrl.Instance.isGod = true;
        });
        SkillSelectBtn.onClick.AddListener(delegate//技能选择
        {
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance.SkillselectPanel.SetActive(true);
            PlayerCtrl.Instance.isGod = true;
        });        
        ExpUpBtn.onClick.AddListener(delegate//经验提升
        {
            if (ADManager._instance.isNotTapTap)
            {
                GameManager.Instance._Popup.ShowPopup("经验提升", "是否观看视频获得经验迅速提升?", delegate
                {
                    ExpDoubleVideo();
                });
            }
            else
            {
                ExpDoubleVideo();
            }
        });       
        EggCallBtn.onClick.AddListener(delegate // 天降神蛋按钮
        {
            if (ADManager._instance.isNotTapTap)
            {
                GameManager.Instance._Popup.ShowPopup("天降神蛋", "召唤神蛋, 吞噬可获得大量经验!", delegate
                {
                    EggFallVideo();
                });
            }
            else
            {
                EggFallVideo();
            }
        });        
        HatchBtn.onClick.AddListener(delegate //孵蛋
        {
            MusicManager.Instance.PlaySound(12);           
            PlayerCtrl.Instance.isGod = true;
            GameManager.Instance.hatchPanel.gameObject.SetActive(true);
        });      
        BookBtn.onClick.AddListener(delegate  //图鉴
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            GameManager.Instance.bookPanel.gameObject.SetActive(true);
        });        
        BagBtn.onClick.AddListener(delegate //背包
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            GameManager.Instance.bagPanel.gameObject.SetActive(true);
        });
        //零时需求
        GDBtn.onClick.AddListener(delegate//进入神魔战场
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            Messenger.Broadcast("EnterGDScene");
        });
        SkyBtn.onClick.AddListener(delegate//进入失落天宫
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            Messenger.Broadcast("EnterSkyScene");
        });

    }
    //零时需求
    private void OnEnable()
    {
        if (PlayerPrefs.GetInt("GDunLocked", 0) == 1)
            GDBtn.gameObject.SetActive(true);
        else
            GDBtn.gameObject.SetActive(false);
        if (PlayerPrefs.GetInt("SkyunLocked", 0) == 1)
            SkyBtn.gameObject.SetActive(true);
        else
            SkyBtn.gameObject.SetActive(false);
    }
    private void Update()
    {
        if (ExpUpBtn.enabled == false)
        {
            totalTime -= Time.deltaTime;
            if (totalTime <= 0)
                totalTime = 0;
            expText.text = ((int)totalTime) + "s";
        }
    }
    // 看视频，获得经验提升
    public void ExpDoubleVideo()
    {
        PlayerCtrl.Instance.isGod = true;
        ADManager._instance.showVideo(() =>
        {
            ExpUpBtn.enabled = false;
            PlayerCtrl.Instance.isGod = false;
            GameManager.Instance.ShowMissonTips("3分钟内,击败怪物将大幅提升经验值!");
            GamePanel.rate = OtherSetting.Instance.ExpRate;
            TimeManager.DelayCallBack(180, delegate
            {
                GamePanel.rate = 1;
                ExpUpBtn.enabled = true;
                expText.text = "经验提升";
                totalTime = 180;
            });
        });
    }
    // 看视频，天降神蛋
    private void EggFallVideo()
    {
        PlayerCtrl.Instance.isGod = true;
        ADManager._instance.showVideo(() =>
        {
            PlayerCtrl.Instance.isGod = false;
            EggCallBtn.enabled = false;
            GameManager.Instance.ShowMissonTips("5s后神蛋降临!");
            Messenger.Broadcast("EggComingEvent");
            TimeManager.DelayCallBack(10, delegate
            {
                EggCallBtn.enabled = true;
            });
        });
    }
}
