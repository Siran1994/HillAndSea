using System;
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
    public GameObject LvUpPanel;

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
        Messenger.AddListener("ShowEnemyInfo", (EnemyInfo enemyInfo, bool isShow) => { ShowEnemyInfo(enemyInfo); });//展示怪物信息
        Messenger.AddListener("UpDatePlayerInfo", delegate { InitData(); });//更新玩家信息
      //  Messenger.AddListener("StartToBigUp", (float value,bool isAdd)=> { BigUpProgress(value,isAdd); });//进阶
        Messenger.AddListener("InitData", () => { InitData();});
        Messenger.AddListener("Eating", delegate { PlayerEat(); });

        Messenger.AddListener("StartBigUp", delegate
         {

         });
    }

    void InitData()//初始化玩家信息
    {
        HeadProtrait.sprite= PlayerTable.Instance.headPortrait;
        classText.text= PlayerTable.Instance.classInfo;
        nameText.text = PlayerTable.Instance.monsterName;
        lvText.text = "等级 " + PlayerTable.Instance.lv;
        hpProgress.fillAmount = PlayerTable.Instance.hp / PlayerTable.Instance.maxHp;
        hurtProgress.DOFillAmount(hpProgress.fillAmount, 1f).SetEase(Ease.OutCubic);
        expProgress.fillAmount = PlayerTable.Instance.exp / PlayerTable.Instance.maxExp;       
    }
   
    private void UpdatePlayerHp()//更新玩家血量
    {        
        hpProgress.fillAmount = PlayerTable.Instance.hp / PlayerTable.Instance.maxHp;
        if (hurtProgress.fillAmount != hpProgress.fillAmount)
            hurtProgress.DOFillAmount(hpProgress.fillAmount, 1f).SetEase(Ease.OutCubic);

    }
    float extraExp = 0;
    private void UpdatePlayerExp(float exp)//更新经验值
    {
        MusicManager.Instance.PlaySound(6);
        PlayerCtrl.Instance.ShowMissonTips("恭喜获得<color=#eee443>" + (int)exp + "</color>点经验");
        if (exp > PlayerTable.Instance.maxExp)
        {
            extraExp = exp - PlayerTable.Instance.maxExp;
            PlayerTable.Instance.exp = PlayerTable.Instance.maxExp;
        }
        else
        {
            PlayerTable.Instance.exp += exp;
            if (PlayerTable.Instance.exp>= PlayerTable.Instance.maxExp)
            {                
                extraExp = PlayerTable.Instance.exp - PlayerTable.Instance.maxExp;
                PlayerTable.Instance.exp = PlayerTable.Instance.maxExp;
            }
        }
        expProgress.fillAmount = PlayerTable.Instance.exp / PlayerTable.Instance.maxExp;
        if (PlayerTable.Instance.IsCanBig())
        {
            PlayerCtrl.Instance.ShowMissonTips("当前阶段已满级,请升阶进化!");
            PlayerTable.Instance.exp = PlayerTable.Instance.maxExp;
            Messenger.Broadcast("CanBigUp");
        }
        else
        {
            if (expProgress.fillAmount >= 1)//升级
            {
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.LvUp),
                PlayerCtrl.Instance.ModelNode);
                PlayerTable.Instance.originalScale += OtherSetting.Instance.ScaleRate;
                PlayerTable.Instance.AtkRadius += OtherSetting.Instance.AtkRadius;
                PlayerCtrl.Instance.PlayerModel.transform.DOScale(PlayerTable.Instance.originalScale
                    , 1);
                Messenger.Broadcast("PlayerLvUp");
                TimeManager.DelayCallBack(1f, delegate
                {
                    MusicManager.Instance.PlaySound(3);
                    expProgress.fillAmount = extraExp/ PlayerTable.Instance.maxExp;
                    PlayerTable.Instance.exp = extraExp;
                    LvUpPanel.SetActive(true);                    
                    Destroy(effct, 2f);
                });
            }
        }            
    }

    void ShowEnemyInfo(EnemyInfo enemyInfo)
    {      
        if (!MonsterInfoObj.activeInHierarchy)
        {
            MonsterInfoObj.SetActive(true);
            MonsterHurtProgress.fillAmount = 1;
        }
        MonsterHeadIcon.sprite = enemyInfo.headPortrait;       
        MonsterName.text = enemyInfo.aiName;
        MonsterLv.text = "Lv:" + enemyInfo.lv.ToString();

        var rate = enemyInfo.hp / enemyInfo.maxHp;      
        MonsterHPProgress.fillAmount = rate;
        if (MonsterHurtProgress.fillAmount!= MonsterHPProgress.fillAmount)
            MonsterHurtProgress.DOFillAmount(MonsterHPProgress.fillAmount, 0.5f).SetEase(Ease.OutCubic);
        if (MonsterHPProgress.fillAmount <= 0)
        {
            enemyInfo.hp = 0;
            MonsterInfoObj.SetActive(false);
        }
        MonsterHp.text = (int)enemyInfo.hp + "/" + enemyInfo.maxHp;
    }


    void BigUp()
    {
        if (effct == null && !ClassProgressObj.activeSelf)
        {
            effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.BigUping), PlayerCtrl.Instance.ModelNode);
            ClassProgressObj.SetActive(true);
            classProgress.fillAmount = 0;
            classProgress.DOFillAmount(1, 3f).OnComplete(delegate
             {
                 MusicManager.Instance.PlaySound(8);
                 ClassProgressObj.SetActive(false);
                 effct.SetActive(false);
                 var go = Instantiate(EffectTable.Instance.GetEffect(EffectType.BigUpOver), PlayerCtrl.Instance.ModelNode);

                 PlayerTable.Instance.lv += 1;
                 PlayerTable.Instance.LvUp(PlayerTable.Instance.lv);
                 PlayerTable.Instance.AtkRadius = 1.5f;
                 TimeManager.DelayCallBack(0.8f, delegate
                 {
                     PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.zero, 0.1f).OnComplete(delegate
                     {
                         Destroy(PlayerCtrl.Instance.PlayerModel);

                         PlayerTable.Instance.stateType += 1;
                         if ((int)PlayerTable.Instance.stateType == 4)
                             PlayerCtrl.Instance.ShowMissonTips("已进阶最高阶段!");

                         PlayerTable.Instance.InitPlayerData(PlayerTable.Instance.stateType);

                         PlayerCtrl.Instance.InitInfo(true);

                         Messenger.Broadcast("CameraAdjust");
                         Messenger.Broadcast("BigUpSuccess");

                         PlayerCtrl.Instance.canMove = true;

                         InitData();

                         ShowClassInfo(
                             PlayerTable.Instance.monsterName,
                             PlayerTable.Instance.classInfo,
                             PlayerTable.Instance.describe);

                         switch (PlayerTable.Instance.classInfo)
                         {
                             case "猛兽":
                                 SceneCtrl.Instance.DesertSceneDoor.SetActive(true);
                                 PlayerCtrl.Instance.ShowMissonTips("巨蝎领主已出现,请前往传送门挑战!");
                                 break;
                             case "幻兽":
                                 SceneCtrl.Instance.ForestSceneDoor.SetActive(true);
                                 PlayerCtrl.Instance.ShowMissonTips("猿王领主已出现,请前往传送门挑战!");
                                 break;
                             case "神兽":
                                 SceneCtrl.Instance.VolcanoSceneDoor.SetActive(true);
                                 PlayerCtrl.Instance.ShowMissonTips("火龙领主已出现,请前往传送门挑战!");
                                 break;
                         }

                     });
                 });

                 Destroy(effct, 2f);
                 Destroy(go, 3f);
             });

        }
    }



    GameObject effct = null;
    public static bool isBigUping = false;
    void BigUpProgress(float value,bool isAdd)//升阶
    {

        if (effct == null && !ClassProgressObj.activeSelf)
        {
            effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.BigUping), PlayerCtrl.Instance.ModelNode);
            ClassProgressObj.SetActive(true);
        }

        if (isAdd)
        {
            ClassProgressObj.SetActive(true);
            effct.SetActive(true);
            isBigUping = true;
            if (value >= 1)
            {
                MusicManager.Instance.PlaySound(8);
                ClassProgressObj.SetActive(false);
                effct.SetActive(false);
                var go = Instantiate(EffectTable.Instance.GetEffect(EffectType.BigUpOver), PlayerCtrl.Instance.ModelNode);

                PlayerTable.Instance.lv += 1;
                PlayerTable.Instance.LvUp(PlayerTable.Instance.lv);
                PlayerTable.Instance.AtkRadius = 1.5f;

                TimeManager.DelayCallBack(0.8f, delegate
                {
                    PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.zero, 0.1f).OnComplete(delegate
                    {
                        Destroy(PlayerCtrl.Instance.PlayerModel);

                        PlayerTable.Instance.stateType += 1;
                        if ((int)PlayerTable.Instance.stateType == 4)
                            PlayerCtrl.Instance.ShowMissonTips("已进阶最高阶段!");

                        PlayerTable.Instance.InitPlayerData(PlayerTable.Instance.stateType);

                        PlayerCtrl.Instance.InitInfo(true);

                        Messenger.Broadcast("CameraAdjust");
                        Messenger.Broadcast("BigUpSuccess");

                        PlayerCtrl.Instance.canMove = true;

                        InitData();

                        ShowClassInfo(
                            PlayerTable.Instance.monsterName,
                            PlayerTable.Instance.classInfo,
                            PlayerTable.Instance.describe);

                        switch (PlayerTable.Instance.classInfo)
                        {
                            case "猛兽":
                                SceneCtrl.Instance.DesertSceneDoor.SetActive(true);
                                PlayerCtrl.Instance.ShowMissonTips("巨蝎领主已出现,请前往传送门挑战!");
                                break;
                            case "幻兽":
                                SceneCtrl.Instance.ForestSceneDoor.SetActive(true);
                                PlayerCtrl.Instance.ShowMissonTips("猿王领主已出现,请前往传送门挑战!");
                                break;
                            case "神兽":
                                SceneCtrl.Instance.VolcanoSceneDoor.SetActive(true);
                                PlayerCtrl.Instance.ShowMissonTips("火龙领主已出现,请前往传送门挑战!");
                                break;
                        }

                    });
                });

                Destroy(effct, 2f);
                Destroy(go, 3f);
            }
            
        }
        else
        {
            
            if (value==0)
            {
                ClassProgressObj.SetActive(false);
                effct.SetActive(false);
                isBigUping = false;
            }           
        }       
        classProgress.fillAmount = value;
    }

    void ShowClassInfo(string name,string classinfo,string desc)
    {
        if (!ClassInfoObj.activeInHierarchy)
            ClassInfoObj.SetActive(true);

        ClassInfoObj.transform.DOScale(Vector3.one, 1f).SetEase(Ease.Linear);
        ClassInfoObj.transform.DOMove(new Vector3(500f,600f,0), 1f);
       classname.text = name;
        classInfo.text = classinfo;
        classdesc.text = desc;

        TimeManager.DelayCallBack(5f, delegate 
        {
            ClassInfoObj.transform.DOScale(Vector3.zero, 1f).SetEase(Ease.Linear).OnComplete(delegate
            {
                ClassInfoObj.SetActive(false);
            });
        });        
    }

    void PlayerEat()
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

    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }
}
