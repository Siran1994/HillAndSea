using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using StarterAssets;

public class UICanvasControllerInput : MonoBehaviour
{
    public static UICanvasControllerInput Instance;

    [Header("��ͷ�ƶ�������")]
    public float Sensitivity = 2f;
    [Header("Output")]
    public StarterAssets.StarterAssetsInputs starterAssetsInputs;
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

    public Button ExpUpBtn;
    public Button EggCallBtn;
    public Button OnLineBtn;

    public GameObject RunEffect;   
    // �Զ������
    public Button EggBtn;
    public GameObject ExpPopupPanel;
    public Button ExpPopupOkay;
    public GameObject EggFallPanel;
    public Button EggFallOkayBtn;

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
        Messenger.AddListener("BossChallenge", delegate { ChallengeTip.SetActive(true); });
        Messenger.AddListener("EndToEat", delegate { EatBtn.gameObject.SetActive(false); });
        Messenger.AddListener("BigUpSuccess", delegate { EvolveBtn.gameObject.SetActive(false); });
        Messenger.AddListener("ShowTurn", delegate { TurnBtn.gameObject.SetActive(true); });
        Messenger.AddListener("ShowSkillTip", delegate { SkillTip.gameObject.SetActive(true); });
        Messenger.AddListener("EnableSkill", (bool isHaveSkill, string skillName, Sprite skillImg) =>
        {
            if (isHaveSkill)
            {
                SkillBtn.gameObject.SetActive(true);
                SkillName.text = skillName;
                SKillIcon.sprite = skillImg;
                CDText.text = PlayerTable.Instance.skillCd.ToString();
                SKillCD.fillAmount = 1;
                CDText.gameObject.SetActive(false);
                SKillCD.gameObject.SetActive(false);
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
            if (SkillTip.activeInHierarchy)
                SkillTip.SetActive(false);
            PlayerCtrl.Instance.isGod = true;
            SkillBtn.enabled = false;
            MusicManager.Instance.PlaySound(12);
            CDText.gameObject.SetActive(true);
            SKillCD.gameObject.SetActive(true);
            float v = PlayerTable.Instance.skillCd;
            DOTween.To(() => v, x => v = x, 0, PlayerTable.Instance.skillCd)
                .OnUpdate(delegate
                {
                    CDText.text = ((int)v).ToString();
                })
                .OnComplete(delegate
                {
                    CDText.text = "0";
                    CDText.gameObject.SetActive(false);
                });
            SKillCD.DOFillAmount(0, PlayerTable.Instance.skillCd)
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
            GameManager.Instance.ShowBossTipPanel(true, "�ֻ�ת��,���¿����µĽ���·��!", delegate
            {
                GameManager.Instance.Turn();
            },
            "�ֻ�ת��");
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
            if (PlayerTable.Instance.IsCanBig(PlayerTable.Instance.lv))//��������
                EvolveBtn.gameObject.SetActive(true);
        });
        // �Զ��徭�����
        ExpUpBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            ADManager._instance.onEvent("clickExperienceImprovement");
            ExpPopupPanel.SetActive(true);
            ADManager._instance.showInsertDelay(0.8f, 3);
        });
        // �Զ��徭������ȷ����ť
        ExpPopupOkay.onClick.AddListener(delegate
        {
            ADManager._instance.showVideo(() =>
            {
                ExpUpBtn.enabled = false;

                GameManager.Instance.ShowMissonTips("3������,���ܹ��ｫ�����������ֵ!");
                GamePanel.rate = OtherSetting.Instance.ExpRate;
                TimeManager.DelayCallBack(180, delegate
                {
                    GamePanel.rate = 1;
                    ExpUpBtn.enabled = true;
                    expText.text = "��������";
                    totalTime = 180;
                });
            });
        });

        // �Զ����콵��
        EggCallBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            EggFallPanel.SetActive(true);
            ADManager._instance.showInsertDelay(0.8f, 14);
        });
        // �Զ����콵�񵰵Ĺ���
        EggFallOkayBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            ADManager._instance.showVideo(() =>
            {
                EggCallBtn.enabled = false;
                EggFallPanel.SetActive(false);
                GameManager.Instance.ShowMissonTips("5s���񵰽���!");
                Messenger.Broadcast("EggComingEvent");
                TimeManager.DelayCallBack(10, delegate
                {
                    EggCallBtn.enabled = true;
                });
            });
        });


        //OnLineBtn.onClick.AddListener(delegate
        //{
        //       ��ť����¼��� TimerReward ����ű���
        //    GameManager.Instance.ShowMissonTips("��������߽���!");               
        //});

        // �Զ��尴ť�¼�
        EggBtn.onClick.AddListener(delegate
        {
            ADManager._instance.showVideo(() =>
            {
                ExpUpBtn.enabled = false;
                MusicManager.Instance.PlaySound(12);
                GameManager.Instance.ShowMissonTips("3������,���ܹ��ｫ�����������ֵ!");
                GamePanel.rate = OtherSetting.Instance.ExpRate;
                TimeManager.DelayCallBack(180, delegate
                {
                    GamePanel.rate = 1;
                    ExpUpBtn.enabled = true;
                    expText.text = "��������";
                    totalTime = 180;
                });
            });
        });

        if (PlayerPrefs.GetInt("GameOver", 0) == 2)
            TurnBtn.gameObject.SetActive(true);
        else
            TurnBtn.gameObject.SetActive(false);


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
            SKillIcon.sprite = PlayerTable.Instance.skill.GetComponent<Skill>().SkillImg;
            SkillBtn.gameObject.SetActive(true);
            SkillBtn.enabled = true;          
            CDText.text = PlayerTable.Instance.skillCd.ToString();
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