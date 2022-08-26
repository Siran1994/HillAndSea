using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using StarterAssets;

public class UICanvasControllerInput : MonoBehaviour
{
    [Header("镜头移动灵敏度")]
    public float Sensitivity = 2f;
    [Header("Output")]
    public StarterAssets.StarterAssetsInputs starterAssetsInputs;
    public Button RunBtn;
    public Button SkillBtn;
    public Text SkillName;
    public Button SetBtn;
    public Button ChallengeBtn;
    public GameObject ChallengeTip;
    public Button EvolveBtn;
    public Button EatBtn;
    public Text expText;
    public BtnWave bigUpWave;
    public Image SpeedCD;
    public Image SKillCD;

    public Button ExpUpBtn;
    public Button EggCallBtn;
    public Button OnLineBtn;

    public GameObject RunEffect;   
    // 自定义变量
    public Button EggBtn;
    private void Start()
    {
        Sensitivity = PlayerPrefs.GetFloat("Sensitive", 2);

        Speed();
        Skill();

        ChallengeTip.SetActive(false);
        Messenger.AddListener("BossChallenge", delegate { ChallengeTip.SetActive(true); });
        Messenger.AddListener("EndToEat", delegate { EatBtn.gameObject.SetActive(false); });
        Messenger.AddListener("BigUpSuccess", delegate { EvolveBtn.gameObject.SetActive(false); });
        Messenger.AddListener("EnableSkill", (bool isHaveSkill,string skillName)=> 
        {
            if (isHaveSkill)
            {
                SkillBtn.gameObject.SetActive(true);
                SkillName.text = skillName;
            }               
            else
                SkillBtn.gameObject.SetActive(false);

        });
        EvolveBtn.gameObject.SetActive(false);
        EatBtn.gameObject.SetActive(false);
        RunBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            RunEffect.SetActive(true);
            PlayerCtrl.Instance.RunSpeed = OtherSetting.Instance.Speed;
            SpeedCD.DOFillAmount(0, OtherSetting.Instance.SpeedCd).OnComplete(delegate
            {
                RunEffect.SetActive(false);
                PlayerCtrl.Instance.RunSpeed = 6;
                Speed();
            });
        });
        SkillBtn.onClick.AddListener(delegate
        {          
            SkillBtn.enabled = false;
            MusicManager.Instance.PlaySound(12);
            SKillCD.DOFillAmount(0, OtherSetting.Instance.SkillCd).OnComplete(delegate
            {               
                Skill();
            });
        });
        SetBtn.onClick.AddListener(delegate { MusicManager.Instance.PlaySound(12); });
        ChallengeBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            ChallengeTip.SetActive(false);
            GameManager.Instance.BossFightPanel.BtnEffect.SetActive(false);
            PlayerCtrl.Instance.isGod = true;
        });
        EvolveBtn.onClick.AddListener(delegate {
            EvolveBtn.enabled = false;
            MusicManager.Instance.PlaySound(7);
            ADManager._instance.onEvent("clickEvolution");
            PlayerCtrl.Instance.canMove = false;
            Messenger.Broadcast("StartBigUp");
        });
        EatBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(4);
            PlayerCtrl.Instance.Eat();
        });
        Messenger.AddListener("CanEat", (bool isCanEat) => { EatBtn.gameObject.SetActive(isCanEat); });
        Messenger.AddListener("CanBigUp", delegate { EvolveBtn.gameObject.SetActive(true); EvolveBtn.enabled = true; });
        TimeManager.DelayCallBack(0.05f, delegate
        {
            if (PlayerTable.Instance.IsCanBig(PlayerTable.Instance.lv))//升阶条件
                EvolveBtn.gameObject.SetActive(true);
        });
        ExpUpBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            ADManager._instance.onEvent("clickExperienceImprovement");
            ADManager._instance.showVideo(() =>
            {
                ExpUpBtn.enabled = false;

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

        });
        EggCallBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            ADManager._instance.showVideo(() =>
            {
                EggCallBtn.enabled = false;
                GameManager.Instance.ShowMissonTips("5s后神蛋降临!");
                Messenger.Broadcast("EggComingEvent");
                TimeManager.DelayCallBack(10, delegate
                {
                    EggCallBtn.enabled = true;
                });
            });

        });
        //OnLineBtn.onClick.AddListener(delegate
        //{
        //       按钮点击事件在 TimerReward 这个脚本里
        //    GameManager.Instance.ShowMissonTips("请给予在线奖励!");               
        //});

        // 自定义按钮事件
        EggBtn.onClick.AddListener(delegate
        {
            ADManager._instance.showVideo(() =>
            {
                ExpUpBtn.enabled = false;
                MusicManager.Instance.PlaySound(12);
                GameManager.Instance.ShowMissonTips("3分钟内,击败怪物将大幅提升经验值!");
                GamePanel.rate = OtherSetting.Instance.ExpRate;
                TimeManager.DelayCallBack(180, delegate
                {
                    GamePanel.rate = 1;
                    ExpUpBtn.enabled = true;
                    expText.text = "经验提升";
                });
            });
        });
    }
    float totalTime = 180;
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

    public void Speed()
    {
        RunBtn.enabled = false;
        SpeedCD.fillAmount = 0;
        SpeedCD.DOFillAmount(1, OtherSetting.Instance.RecoverSpeed).OnComplete(delegate { RunBtn.enabled = true; });
    }

    public void Skill()
    {
        if (PlayerTable.Instance.skill)
        {
            SkillName.text = PlayerTable.Instance.skill.GetComponent<Skill>().SkillName;
            SkillBtn.gameObject.SetActive(true);
            SkillBtn.enabled = false;
            SKillCD.fillAmount = 0;
            SKillCD.DOFillAmount(1, OtherSetting.Instance.SkillRecoverSpeed).OnComplete(delegate { SkillBtn.enabled = true; });
        }
        else
            SkillBtn.gameObject.SetActive(false);
    }

    public void VirtualMoveInput(Vector2 virtualMoveDirection)
    {
        starterAssetsInputs.MoveInput(virtualMoveDirection);
    }

    public void VirtualLookInput(Vector2 virtualLookDirection)
    {
        starterAssetsInputs.LookInput(virtualLookDirection * Sensitivity);
    }

    public void VirtualJumpInput(bool virtualJumpState)
    {
        starterAssetsInputs.JumpInput(virtualJumpState);
    }

    public void VirtualSprintInput(bool virtualSprintState)
    {
        starterAssetsInputs.SprintInput(virtualSprintState);
    }

    public void VirtualInteractInput(bool virtualInteractState)
    {
        starterAssetsInputs.InteractInput(virtualInteractState);
    }
}