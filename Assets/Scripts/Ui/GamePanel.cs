using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class GamePanel : MonoBehaviour
{
    [Header("玩家属性")]
    public Image HeadProtrait;
    public Image hurtProgress;
    public Image hpProgress;
    public Image expProgress;
    public Text nameText;
    public Text classText;
    public Text lvText;

    [Header("怪物属性")]
    public GameObject MonsterInfoObj;
    public Image MonsterHeadIcon;
    public Image MonsterHPProgress;
    public Image MonsterHurtProgress;
    public Text MonsterName;
    public Text MonsterLv;
    public Text MonsterHp;

    [Header("进阶怪物介绍")]
    public GameObject ClassInfoObj;
    public Text classname;
    public Text classInfo;
    public Text classdesc;

    [Header("进阶过程")]
    public GameObject ClassProgressObj;
    public Image classProgress;

    [Header("吞噬过程")]
    public GameObject EatProgressObj;
    public Image EatProgress;

    [Header("升级界面")]
    public PropSelectPanel LvUpPanel;
    public Animation hitAnim;   

    public void Awake()
    {
        MonsterInfoObj.SetActive(false);      
        ClassProgressObj.SetActive(false);
        EatProgressObj.SetActive(false);      
    }

    private void Start()
    {
        InitData();
        Messenger.AddListener("ShowHitImgAni", delegate { hitAnim.Play("hit_img_anim");});//播放受击动画
        Messenger.AddListener("UpdatePlayerHp", () => { UpdatePlayerHp(); });//更新玩家血量
        Messenger.AddListener("UpdatePlayerExp", (float exp) => { UpdatePlayerExp(exp); });//更新玩家经验值
        Messenger.AddListener("ShowEnemyInfo", (EnemyInfo enemyInfo, bool isShow) => { ShowEnemyInfo(enemyInfo,isShow); });//展示怪物信息
        Messenger.AddListener("UpDatePlayerInfo", delegate { InitData(); });//更新玩家信息    
        Messenger.AddListener("InitData", () => { InitData();});
        Messenger.AddListener("Eating", delegate { PlayerEat(); });
        Messenger.AddListener("StartBigUp", (int index) => { BigUp(index); });//进阶        
    }

    void InitData()//初始化玩家信息
    {
        HeadProtrait.sprite= PlayerTable.Instance.headPortrait;
        switch (PlayerTable.Instance.classInfo)
        {
            case "幼兽":
                classText.color = Color.white;
                break;
            case "猛兽":
                classText.color = new Color(0.5425863f, 0.8396226f, 0.6316972f, 1);
                break;
            case "荒兽":
                classText.color = new Color(0.4392157f, 0.6705883f, 0.8f, 1);
                break;
            case "幻兽":
                classText.color = new Color(0.5215687f, 0.4f, 0.8039216f, 1);
                break;
            case "神兽":
                classText.color = new Color(0.8784314f, 0.4784314f, 0.1215686f, 1);
                break;
            case "真灵":
                classText.color = Color.red;
                break;
        }
        if (PlayerTable.Instance.lv > 60)
            classText.text = "神明";
        else
            classText.text = PlayerTable.Instance.classInfo;

        nameText.text = PlayerTable.Instance.monsterName;
        lvText.text = "等级 " + PlayerTable.Instance.lv;        
        hpProgress.fillAmount = PlayerTable.Instance.hp / PlayerTable.Instance.maxHp;
        hurtProgress.DOFillAmount(hpProgress.fillAmount, 1f).SetEase(Ease.OutCubic);
        expProgress.fillAmount = PlayerTable.Instance.exp / PlayerTable.Instance.maxExp;
        if (TmpData.TmpHp != 0)
            PlayerTable.Instance.hp = TmpData.TmpHp;
        if (TmpData.TmpMaxHp != 0)
            PlayerTable.Instance.maxHp = TmpData.TmpMaxHp;
        if (TmpData.TmpAtk != 0)
            PlayerTable.Instance.atkValue = TmpData.TmpAtk;
        if (TmpData.TmpDef != 0)
            PlayerTable.Instance.def = TmpData.TmpDef;
        TmpData.TmpHp = PlayerTable.Instance.hp;
        TmpData.TmpMaxHp = PlayerTable.Instance.maxHp;
        TmpData.TmpAtk = PlayerTable.Instance.atkValue;
        TmpData.TmpDef = PlayerTable.Instance.def;       
        #region 吃鸡模式       
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {
            if (isGDMode)
            {
                lvText.text = "等级 " + GDModeData.Instance.Lv;
                expProgress.fillAmount = 0;
                hpProgress.fillAmount = 1;
                PlayerTable.Instance.hp = GDModeData.Instance.Hp;
                PlayerTable.Instance.maxHp = GDModeData.Instance.MaxHp;
                PlayerTable.Instance.atkValue = GDModeData.Instance.Atk;
                PlayerTable.Instance.def = GDModeData.Instance.Def;
            }
            else
            {
                PlayerTable.Instance.hp = TmpData.TmpHp;
                PlayerTable.Instance.maxHp = TmpData.TmpMaxHp;
                PlayerTable.Instance.atkValue = TmpData.TmpAtk;
                PlayerTable.Instance.def = TmpData.TmpDef;
                lvText.text = "等级 " + PlayerTable.Instance.lv;                
                hpProgress.fillAmount = PlayerTable.Instance.hp / PlayerTable.Instance.maxHp;
                hurtProgress.DOFillAmount(hpProgress.fillAmount, 1f).SetEase(Ease.OutCubic);
                expProgress.fillAmount = PlayerTable.Instance.exp / PlayerTable.Instance.maxExp;
            }
            Debug.Log("当前玩家攻击力: " + PlayerTable.Instance.atkValue);
        });
        #endregion
        Debug.Log("当前玩家攻击力: " + PlayerTable.Instance.atkValue);
    }   
    private void UpdatePlayerHp()//更新玩家血量
    {        
        hpProgress.fillAmount = PlayerTable.Instance.hp / PlayerTable.Instance.maxHp;
        if (hurtProgress.fillAmount != hpProgress.fillAmount)
            hurtProgress.DOFillAmount(hpProgress.fillAmount, 1f).SetEase(Ease.OutCubic);
    }
  
    public static float rate = 1f;
    int tmpLv = 0;
    int count = 0;
    void CheckExp(float exp)
    {
        if (exp > PlayerTable.Instance.maxExp)
        {
            exp = exp - PlayerTable.Instance.maxExp;
            tmpLv += 1;
            count += 1;           
            PlayerTable.Instance.LvUp(tmpLv, true);
            PlayerTable.Instance.exp = exp;
            expProgress.fillAmount = PlayerTable.Instance.exp / PlayerTable.Instance.maxExp;

            if (PlayerTable.Instance.exp < PlayerTable.Instance.maxExp)
            {
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.LvUp), PlayerCtrl.Instance.ModelNode);              

                TimeManager.DelayCallBack(1f, delegate
                {
                    LvUpPanel.LvUp(tmpLv);
                    count = 0;
                    tmpLv = 0;
                    MusicManager.Instance.PlaySound(3);
                    Destroy(effct, 2f);
                });
            }
            CheckExp(exp);
        }       
    }
   
    private void UpdatePlayerExp(float exp)//更新经验值
    {
        MusicManager.Instance.PlaySound(6);
        GameManager.Instance.ShowMissonTips("恭喜获得<color=#00ff00>" + (int)(exp * rate) + "</color>点经验");
        tmpLv = PlayerTable.Instance.lv;      
        PlayerPrefs.SetInt("CurrentLv", tmpLv);       
        count = 0;
        if (exp > PlayerTable.Instance.maxExp)
            CheckExp(exp);
        else
        {
            PlayerTable.Instance.exp += exp;
            expProgress.fillAmount = PlayerTable.Instance.exp / PlayerTable.Instance.maxExp;
            if (PlayerTable.Instance.exp >= PlayerTable.Instance.maxExp)
            {
                var extraExp = PlayerTable.Instance.exp - PlayerTable.Instance.maxExp;
                PlayerTable.Instance.exp = PlayerTable.Instance.maxExp;
                expProgress.fillAmount = PlayerTable.Instance.exp / PlayerTable.Instance.maxExp;
                if (expProgress.fillAmount >= 1)//升级
                {
                    GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.LvUp),
                    PlayerCtrl.Instance.ModelNode);
                    ////体型增大
                    //if (PlayerTable.Instance.lv <= 60)
                    //    PlayerTable.Instance.originalScale += OtherSetting.Instance.ScaleRate * count;
                    //PlayerCtrl.Instance.PlayerModel.transform.DOScale(PlayerTable.Instance.originalScale, 1);

                    TimeManager.DelayCallBack(1f, delegate
                    {
                        LvUpPanel.LvUp(0);
                        MusicManager.Instance.PlaySound(3);
                        expProgress.fillAmount = extraExp / PlayerTable.Instance.maxExp;
                        PlayerTable.Instance.exp = extraExp;
                        Destroy(effct, 2f);
                    });
                }
            }
        }
    }   

    void ShowEnemyInfo(EnemyInfo enemyInfo,bool isShow)//展示怪物信息
    {
        if (isShow)
        {
            if (!MonsterInfoObj.activeInHierarchy)
            {
                MonsterInfoObj.SetActive(true);
                MonsterHurtProgress.fillAmount = 1;
            }
           // MonsterHeadIcon.sprite = enemyInfo.headPortrait;
            MonsterName.text = enemyInfo.aiName;
            MonsterLv.text = "Lv:" + enemyInfo.lv.ToString();

            var rate = enemyInfo.hp / enemyInfo.maxHp;
            MonsterHPProgress.fillAmount = rate;
            if (MonsterHurtProgress.fillAmount != MonsterHPProgress.fillAmount)
                MonsterHurtProgress.DOFillAmount(MonsterHPProgress.fillAmount, 0.5f).SetEase(Ease.OutCubic);
            if (MonsterHPProgress.fillAmount <= 0)
            {
                enemyInfo.hp = 0;
                MonsterInfoObj.SetActive(false);
            }
            MonsterHp.text = (int)enemyInfo.hp + "/" + enemyInfo.maxHp;
        }
        else
            MonsterInfoObj.SetActive(false);

    }
   
    void BigUp(int index)//怪物进阶
    {
        MusicManager.Instance.PlaySound(7);
        GameObject effct = null;
        if (effct == null && !ClassProgressObj.activeSelf)
        {
            effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.BigUping), PlayerCtrl.Instance.ModelNode.parent);
            effct.transform.localPosition = Vector3.up * 0.3f;
            effct.transform.localScale = Vector3.one * 1.8f;
            ClassProgressObj.SetActive(true);
            classProgress.fillAmount = 0;
            classProgress.DOFillAmount(1, OtherSetting.Instance.BigUpTime).OnComplete(delegate
             {
                 MusicManager.Instance.PlaySound(9);
                 ClassProgressObj.SetActive(false);
                 effct.SetActive(false);
                 var go = Instantiate(EffectTable.Instance.GetEffect(EffectType.BigUpOver), PlayerCtrl.Instance.ModelNode);

                 PlayerTable.Instance.lv += 1;
                 PlayerTable.Instance.LvUp(PlayerTable.Instance.lv);                
                 TimeManager.DelayCallBack(0.8f, delegate
                 {
                     PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.zero, 0.1f).OnComplete(delegate
                     {
                         Destroy(PlayerCtrl.Instance.PlayerModel);                         
                         PlayerTable.Instance.InitPlayerData(PlayerTable.Instance.stateType, index);                       

                         PlayerCtrl.Instance.InitInfo(true);                       

                         PlayerCtrl.Instance.canMove = true;

                         Messenger.Broadcast("BigUpSuccess");

                         InitData();

                         ShowClassInfo(
                             PlayerTable.Instance.monsterName,
                             PlayerTable.Instance.classInfo,
                             PlayerTable.Instance.describe);

                         TimeManager.DelayCallBack(1f, delegate
                         {
                             if (PlayerTable.Instance.classInfo == "猛兽")
                                 Messenger.Broadcast("ShowSkillTip");
                         });

                     });
                 });
                 Destroy(effct, 2f);
                 Destroy(go, 3f);
             });
        }
    }
    void ShowClassInfo(string name,string classinfo,string desc)//展示进阶后的怪物说明
    {
        if (!ClassInfoObj.activeInHierarchy)
            ClassInfoObj.SetActive(true);

        ClassInfoObj.transform.DOScale(Vector3.one * 1.4f, 0.8f).SetEase(Ease.Linear);
        ClassInfoObj.transform.DOMove(new Vector3(500f, 600f, 0), 0.8f);
        classname.text = name;
        classInfo.text = classinfo;        
        classdesc.text = desc;
        TimeManager.DelayCallBack(5f, delegate 
        {
            ClassInfoObj.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.Linear).OnComplete(delegate
            {
                ClassInfoObj.SetActive(false);               
            });
        });        
    }

    void PlayerEat()//吞噬进度条动画
    {
        EatProgressObj.SetActive(true);
        EatProgress.fillAmount = 0;
        EatProgress.DOFillAmount(1, OtherSetting.Instance.EatSpeed)
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                EatProgressObj.SetActive(false);
            });
    }   
}
