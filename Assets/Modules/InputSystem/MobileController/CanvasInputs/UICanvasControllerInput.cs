using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using StarterAssets;

public class UICanvasControllerInput : MonoBehaviour
{
    public static UICanvasControllerInput Instance;

    [Header("镜头移动灵敏度")]
    public float Sensitivity = 2f;
    [Header("Output")]
    public StarterAssetsInputs starterAssetsInputs;
    public Button RunBtn;
    public Button SkillBtn;
    public GameObject SkillTip;
    public Text SkillName;
    public Button SetBtn;
    public Button ChallengeBtn;
    public Button TurnBtn;

    public GameObject ChallengeTip;
    public Button EvolveBtn;
    public Button EatBtn;
    public Text expText;
    public BtnWave bigUpWave;
    public Image SpeedCD;
    public Image SKillIcon;
    public Image SKillCD;
    public Text CDText;

    public Button SkillSelectBtn;
    public Button ExpUpBtn;
    public Button EggCallBtn;
    public Button OnLineBtn;

    public GameObject RunEffect;
    // 自定义变量
    public Button EggBtn;
    public GameObject ExpPopupPanel;
    public Button ExpPopupOkay;
    public GameObject EggFallPanel;
    public Button EggFallOkayBtn;

    string TmpSkillName;
    Sprite TmpSkillIcon;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        Sensitivity = PlayerPrefs.GetFloat("Sensitive", 2);
        SkillTip.SetActive(false);
        Speed();
        Skill();

        ChallengeTip.SetActive(false);
        Messenger.AddListener("BigUpSuccess", delegate { SkillBtn.enabled = true; SkillSelectBtn.gameObject.SetActive(true); });
        Messenger.AddListener("BossChallenge", delegate { ChallengeTip.SetActive(true); });
        Messenger.AddListener("EndToEat", delegate { EatBtn.gameObject.SetActive(false); });       
        Messenger.AddListener("ShowTurn", delegate { TurnBtn.gameObject.SetActive(true); });       
        Messenger.AddListener("ShowSkillTip", delegate { SkillTip.gameObject.SetActive(true); });
        Messenger.AddListener("EnableSkill", (bool isHaveSkill, string skillName, Sprite skillImg) =>
        {
            if (isHaveSkill)
            {
                TmpSkillName = skillName;
                TmpSkillIcon = skillImg;

                SkillBtn.gameObject.SetActive(true);
                SkillName.text = skillName;
                SKillIcon.sprite = skillImg;
                CDText.text = (PlayerTable.Instance.skillCD * (1 - PropData.reduceSkillCD)).ToString();
                SKillCD.fillAmount = 1;
                CDText.gameObject.SetActive(false);
                SKillCD.gameObject.SetActive(false);
            }
            else
                SkillBtn.gameObject.SetActive(false);
        });
        EvolveBtn.gameObject.SetActive(false);
        EatBtn.gameObject.SetActive(false);
        SkillSelectBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance.SkillselectPanel.SetActive(true);
            PlayerCtrl.Instance.isGod = true;
        });
        RunBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            RunEffect.SetActive(true);
            PlayerCtrl.Instance.RunSpeed = OtherSetting.Instance.Speed;
            PlayerCtrl.Instance._animator.speed = 1.5f;
            SpeedCD.DOFillAmount(0, OtherSetting.Instance.SpeedCd)
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                RunEffect.SetActive(false);
                PlayerCtrl.Instance.RunSpeed = 6;
                PlayerCtrl.Instance._animator.speed = 1f;
                Speed();
            });
        });
        SkillBtn.onClick.AddListener(delegate
        {
            if (SkillTip.activeInHierarchy)
                SkillTip.SetActive(false);
            PlayerCtrl.Instance.isGod = true;
            SkillBtn.enabled = false;
            MusicManager.Instance.PlaySound(12);
            CDText.gameObject.SetActive(true);
            SKillCD.gameObject.SetActive(true);
            float v = PlayerTable.Instance.skillCD * (1 - PropData.reduceSkillCD);
            DOTween.To(() => v, x => v = x, 0, PlayerTable.Instance.skillCD * (1 - PropData.reduceSkillCD))
                .SetEase(Ease.Linear)
                .OnUpdate(delegate
                {
                    CDText.text = ((int)v).ToString();
                })
                .OnComplete(delegate
                {
                    CDText.text = "0";
                    CDText.gameObject.SetActive(false);
                });
            SKillCD.DOFillAmount(0, PlayerTable.Instance.skillCD * (1 - PropData.reduceSkillCD))
            .SetEase(Ease.Linear)
            .OnUpdate(delegate 
            {
               
            })
            .OnComplete(delegate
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
        TurnBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);          
            GameManager.Instance.ShowBossTipPanel(true, "轮回转世,重新开启新的进化路线!", delegate
            {
                GameManager.Instance.Turn();
            },
            "轮回转世");
        });
        EvolveBtn.onClick.AddListener(delegate {
            PlayerCtrl.Instance.isGod = true;
            EvolveBtn.enabled = false;
            MusicManager.Instance.PlaySound(12);
            ADManager._instance.onEvent("clickEvolution");
            PlayerCtrl.Instance.canMove = false;
            GameManager.Instance.selectPanel.gameObject.SetActive(true);
            EvolveBtn.gameObject.SetActive(false);
        });
        EatBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(4);
            PlayerCtrl.Instance.Eat();
        });
        Messenger.AddListener("CanEat", (bool isCanEat) => { EatBtn.gameObject.SetActive(isCanEat); });
        Messenger.AddListener("CanBigUp", delegate { EvolveBtn.gameObject.SetActive(true); EvolveBtn.enabled = true; });        
        ExpUpBtn.onClick.AddListener(delegate
        {
            if (ADManager._instance.isNotTapTap)
            {
                MusicManager.Instance.PlaySound(12);
                ADManager._instance.onEvent("clickExperienceImprovement");
                ExpPopupPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 3);
            }
            else
            {
                ExpDoubleVideo();
            }
            
        });
        // 自定义按钮事件
        ExpPopupOkay.onClick.AddListener(delegate
        {
            ExpDoubleVideo();
        });

        // 天降神蛋按钮
        EggCallBtn.onClick.AddListener(delegate
        {
            if (ADManager._instance.isNotTapTap)
            {
                MusicManager.Instance.PlaySound(12);
                EggFallPanel.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 14);
            }
            else
            {
                MusicManager.Instance.PlaySound(12);
                EggFallVideo();
            }    
        });

        EggFallOkayBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            EggFallVideo();
        });

        // 天降神蛋吃完后的按钮
        EggBtn.onClick.AddListener(delegate
        {
            PlayerCtrl.Instance.isGod = true;
            ADManager._instance.showVideo(() =>
            {
                PlayerCtrl.Instance.isGod = false;
                ExpUpBtn.enabled = false;
                MusicManager.Instance.PlaySound(12);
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

        if (PlayerPrefs.GetInt("GameOver", 0) == 2)
            TurnBtn.gameObject.SetActive(true);
        else
            TurnBtn.gameObject.SetActive(false);

        if (PlayerTable.Instance.lv >= 10)
            SkillSelectBtn.gameObject.SetActive(true);
        else
            SkillSelectBtn.gameObject.SetActive(false);

        TimeManager.DelayCallBack(0.05f, delegate
        {
            if (PlayerTable.Instance.IsCanBig(PlayerTable.Instance.lv))//升阶条件
                EvolveBtn.gameObject.SetActive(true);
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

    // 看视频，获得经验提升
    private void ExpDoubleVideo()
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
            EggFallPanel.SetActive(false);
            GameManager.Instance.ShowMissonTips("5s后神蛋降临!");
            Messenger.Broadcast("EggComingEvent");
            TimeManager.DelayCallBack(10, delegate
            {
                EggCallBtn.enabled = true;
            });
        });
    }

    public void Speed()
    {
        RunBtn.enabled = false;
        SpeedCD.fillAmount = 0;
        SpeedCD.DOFillAmount(1, OtherSetting.Instance.RecoverSpeed)
            .SetEase(Ease.Linear)
            .OnComplete(delegate { RunBtn.enabled = true; });
    }

    public void Skill()
    {
        if (PlayerTable.Instance.skill)
        {
            if (TmpSkillIcon != null)
                SKillIcon.sprite = TmpSkillIcon;
            else
                SKillIcon.sprite = PlayerTable.Instance.skill.GetComponent<Skill>().SkillImg;

            if (TmpSkillName != null)
                SkillName.text = TmpSkillName;
            else
                SkillName.text = PlayerTable.Instance.skill.GetComponent<Skill>().SkillName;


            SkillBtn.gameObject.SetActive(true);
            SkillBtn.enabled = true;          
            CDText.text = (PlayerTable.Instance.skillCD * (1 - PropData.reduceSkillCD)).ToString();
            SKillCD.fillAmount = 1;
            CDText.gameObject.SetActive(false);
            SKillCD.gameObject.SetActive(false);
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