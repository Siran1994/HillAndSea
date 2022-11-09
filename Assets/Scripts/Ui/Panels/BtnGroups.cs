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
    public GameObject ChallengeTip;
    public Button SkillSelectBtn;//技能选择
    public Button TurnBtn;//轮回转世
    public Button HatchBtn;//孵蛋
    public Button BookBtn;//图鉴

    public GameObject GDModeUi;

    float totalTime = 180;

    void Init()
    {
        ChallengeTip.SetActive(false);
        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) => 
        {           
            gameObject.SetActive(!isGDMode);
            GDModeUi.SetActive(isGDMode);
        });
        #endregion
        Messenger.AddListener("BossChallenge", delegate { ChallengeTip.SetActive(true); });
        Messenger.AddListener("BigUpSuccess", delegate { UICanvasControllerInput.Instance.SkillBtn.enabled = true; SkillSelectBtn.gameObject.SetActive(true); });
        Messenger.AddListener("ShowTurn", delegate { TurnBtn.gameObject.SetActive(true); });
        if (PlayerTable.Instance.lv >= 10)
            SkillSelectBtn.gameObject.SetActive(true);
        else
            SkillSelectBtn.gameObject.SetActive(false);
        if (PlayerPrefs.GetInt("GameOver", 0) == 2)
            TurnBtn.gameObject.SetActive(true);
        else
            TurnBtn.gameObject.SetActive(false);
    }
    void Start()
    {
        Init();
        SetBtn.onClick.AddListener(delegate 
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
            LevelMgr.Instance.settingPanel.gameObject.SetActive(true);
        });
        ChallengeBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            ChallengeTip.SetActive(false);
            GameManager.Instance.BossFightPanel.BtnEffect.SetActive(false);
            PlayerCtrl.Instance.isGod = true;
        });
        SkillSelectBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance.SkillselectPanel.SetActive(true);
            PlayerCtrl.Instance.isGod = true;
        });
        TurnBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance._Popup.ShowPopup("轮回转世", "轮回转世,重新开启新的进化路线!", delegate
            {
                GameManager.Instance.Turn();
            });
        });
        ExpUpBtn.onClick.AddListener(delegate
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
        // 天降神蛋按钮
        EggCallBtn.onClick.AddListener(delegate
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
        //孵蛋
        HatchBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);           
            PlayerCtrl.Instance.isGod = true;
            GameManager.Instance.hatchPanel.gameObject.SetActive(true);
        });
        //图鉴
        BookBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            PlayerCtrl.Instance.isGod = true;
        });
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
