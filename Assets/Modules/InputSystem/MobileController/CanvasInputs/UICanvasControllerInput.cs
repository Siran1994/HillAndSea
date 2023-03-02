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
    public Button EvolveBtn;
    public Button EatBtn;   
    public BtnWave bigUpWave;
    public Image SpeedCD;
    public Image SKillIcon;
    public Image SKillCD;
    public Text CDText;
    public Text UseText;
    int UseCount = 3;
   
    string TmpSkillName;
    Sprite TmpSkillIcon;
    Tweener tween;
    private void Awake()
    {
        Instance = this;
    }

    void Init()
    {
        Sensitivity = PlayerPrefs.GetFloat("Sensitive", 2);
        SkillTip.SetActive(false);
        EvolveBtn.gameObject.SetActive(false);
        EatBtn.gameObject.SetActive(false);
        Speed();
        Skill();
    }
    private void Start()
    {
        Init();
        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {                      
            SkillBtn.gameObject.SetActive(!isGDMode);
            UseText.gameObject.SetActive(isGDMode);
        });
        #endregion
        Messenger.AddListener("CanEat", (bool isCanEat) => { EatBtn.gameObject.SetActive(isCanEat); });
        Messenger.AddListener("CanBigUp", delegate { EvolveBtn.gameObject.SetActive(true); EvolveBtn.enabled = true; });         
        Messenger.AddListener("ShowSkillTip", delegate { SkillTip.gameObject.SetActive(true); });
        Messenger.AddListener("EnableSkill", (bool isHaveSkill, string skillName, Sprite skillImg) =>
        {
            if (isHaveSkill)
            {
                TmpSkillName = skillName;
                TmpSkillIcon = skillImg;
                UseCount = 3;
                UseText.text = UseCount.ToString();
                SkillBtn.gameObject.SetActive(true);
                SkillName.text = skillName;
                SKillIcon.sprite = skillImg;
                CDText.text = ((int)(PlayerTable.Instance.skillCd * (1 - PropData.reduceSkillCD))).ToString();
                if (PlayerPrefs.GetInt("FirstUse", 0) == 0)
                {
                    PlayerPrefs.SetInt("FirstUse", 1);
                    SKillCD.gameObject.SetActive(false);
                    CDText.gameObject.SetActive(false);
                }
            }
            else
            {
                tween.Rewind();
                SkillBtn.gameObject.SetActive(false);
            }                
        });        
        RunBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            RunBtn.enabled = false;
            PlayerCtrl.Instance.RunEffect.SetActive(true);

            if (GameManager.Instance.isGodWarMode)
                PlayerCtrl.Instance.RunSpeed = OtherSetting.Instance.GdSpeed;
            else
            {
                var targetSpeed = PlayerCtrl.Instance.RunSpeed * 1.5f;
                PlayerCtrl.Instance.RunSpeed = targetSpeed;
            }              

            PlayerCtrl.Instance._animator.speed = 1.5f;
            SpeedCD.DOFillAmount(0, OtherSetting.Instance.SpeedCd)
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                RunBtn.enabled = true;
                PlayerCtrl.Instance.RunEffect.SetActive(false);
                if (GameManager.Instance.isGodWarMode)
                    PlayerCtrl.Instance.RunSpeed = GDModeData.Instance.runSpeed;
                else
                    PlayerCtrl.Instance.RunSpeed = PlayerTable.Instance.runSpeed;
                PlayerCtrl.Instance._animator.speed = 1f;
                Speed();
            });
        });
        SkillBtn.onClick.AddListener(delegate
        {
            if (UseText.gameObject.activeInHierarchy)
            {
                UseCount -= 1;
                UseText.text = UseCount.ToString();
                if (UseCount <= 0)
                    SkillBtn.gameObject.SetActive(false);
            }
            if (SkillTip.activeInHierarchy)
                SkillTip.SetActive(false);
            PlayerCtrl.Instance.isGod = true;
            SkillBtn.enabled = false;
            MusicManager.Instance.PlaySound(12);
            CDText.gameObject.SetActive(true);
            SKillCD.gameObject.SetActive(true);
            float v = PlayerTable.Instance.skillCd * (1 - PropData.reduceSkillCD);
            tween = DOTween.To(() => v, x => v = x, 0, PlayerTable.Instance.skillCd * (1 - PropData.reduceSkillCD))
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
            SKillCD.DOFillAmount(0, PlayerTable.Instance.skillCd * (1 - PropData.reduceSkillCD))
            .SetEase(Ease.Linear)            
            .OnComplete(delegate
            {
                Skill();                
            });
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
        TimeManager.DelayCallBack(0.05f, delegate
        {
            if (PlayerTable.Instance.IsCanBig(PlayerTable.Instance.lv))//升阶条件
                EvolveBtn.gameObject.SetActive(true);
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
        if (PlayerTable.Instance.skillType != SkillType.None)//有技能
        {
            var skillInfo = DropManager.Instance.skillTable.GetSkillInfoById(PlayerTable.Instance.skillType);//技能信息
            PlayerTable.Instance.skillCd = skillInfo.skillCd;//技能CD


            if (TmpSkillIcon != null)
                SKillIcon.sprite = TmpSkillIcon;
            else
                SKillIcon.sprite = skillInfo.skillIcon;

            if (TmpSkillName != null)
                SkillName.text = TmpSkillName;
            else
                SkillName.text = PlayerTable.Instance.skillType.ToString();

            if (GameManager.Instance.isGetDropSkill || GameManager.Instance.isGodWarMode == false)
            {
                if (UseCount <= 0)
                    SkillBtn.gameObject.SetActive(false);
                else
                    SkillBtn.gameObject.SetActive(true);
            }                

            SkillBtn.enabled = true;          
            CDText.text = (PlayerTable.Instance.skillCd * (1 - PropData.reduceSkillCD)).ToString();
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