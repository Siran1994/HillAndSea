using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    [Header("玩家属性")]
    public Image HeadProtrait; 
    public Image hpProgress;
    public Text hpText;
    public Image expProgress;
    //public Text expText;
    public Text nameText;
    public Text classText;
    public Text lvText;
    public Text powerText; 

    [Header("怪物属性")]
    public GameObject MonsterInfoObj;
    public Image MonsterHeadIcon;
    public Image MonsterHPProgress;
    public Image MonsterHurtProgress;
    public Text MonsterName;
    public Text MonsterLv;
    public Text MonsterHp;   

    [Header("进阶过程")]
    public GameObject ClassProgressObj;
    public Image classProgress;

    [Header("吞噬过程")]
    public GameObject EatProgressObj;
    public Image EatProgress;

    [Header("升级界面")]
    public PropSelectPanel LvUpPanel;  

    [Header("等级解锁提示")]
    public LvTips lvTips;
    public void Awake()
    {
        MonsterInfoObj.SetActive(false);      
        ClassProgressObj.SetActive(false);
        EatProgressObj.SetActive(false);      
    }
    private void Start()
    {
        UpDatePlayerInfo();       
        Messenger.AddListener("UpdatePlayerHp", () => { UpdatePlayerHp(); });//更新玩家血量
        Messenger.AddListener("UpdatePlayerExp", (int exp) => { UpdatePlayerExp(exp); });//更新玩家经验值
        Messenger.AddListener("UpdateCoin", (int _coin) => { UpdatePlayerCoin(_coin); });//更新玩家金币
        Messenger.AddListener("ShowEnemyInfo", (EnemyInfo enemyInfo, bool isShow) => { ShowEnemyInfo(enemyInfo, isShow); });//展示怪物信息
        Messenger.AddListener("UpDatePlayerInfo", delegate { UpDatePlayerInfo(); });//更新玩家信息      
        Messenger.AddListener("StartBigUp", (int index) => { BigUp(index); });//进阶 
        Messenger.AddListener("ChangeModel", (int index) => { ChangeModel(index); });//模型更换       
    }
    void UpDatePlayerInfo()//初始化玩家信息
    {
        HeadProtrait.sprite = LevelMgr.Instance.playerTable.headPortrait;
        SetClassInfo(classText);
        nameText.text = LevelMgr.Instance.playerTable.monsterId.ToString();
        lvText.text = LevelMgr.Instance.playerTable.lv.ToString();
        //血量
        LevelMgr.Instance.playerTable.hp = LevelMgr.Instance.playerTable.maxHp;
        hpProgress.fillAmount = (float)LevelMgr.Instance.playerTable.hp / LevelMgr.Instance.playerTable.maxHp;
        hpText.text = LevelMgr.Instance.playerTable.hp + "/" + LevelMgr.Instance.playerTable.maxHp;
        //经验值  
        expProgress.fillAmount = (float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp;
       // expText.text = "经验: " + LevelMgr.Instance.playerTable.exp + "/" + LevelMgr.Instance.playerTable.maxExp + " ("
            //+ (int)((float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp * 100) + "%)";

        //攻击公式                                          //怪物独立属性                                        //卡牌属性  //怪物固定属性
        LevelMgr.Instance.playerTable.atkValue = LevelMgr.Instance.playerTable.GetLvDataByMonsterId(LevelMgr.Instance.playerTable.lv).atk + PropData.addAtk + 10000000;

        //防御公式                                         //怪物独立属性                                        //卡牌属性
        LevelMgr.Instance.playerTable.def = LevelMgr.Instance.playerTable.GetLvDataByMonsterId(LevelMgr.Instance.playerTable.lv).def + PropData.addDef + 0;

        //血量上限公式                                     //怪物独立属性                                          //卡牌属性
        LevelMgr.Instance.playerTable.maxHp = LevelMgr.Instance.playerTable.GetLvDataByMonsterId(LevelMgr.Instance.playerTable.lv).hp + PropData.addHpMax + 0;

        //战力公式
        powerText.text = "战力 " + (int)(LevelMgr.Instance.playerTable.maxHp * 0.7f + LevelMgr.Instance.playerTable.atkValue * 0.9f + LevelMgr.Instance.playerTable.def * 1);
        if (PlayerPrefs.GetInt("OriPower", 0) != PlayerPrefs.GetInt("TarPower", 0))
            TipManager.Instance.ShowPowerChange(PlayerPrefs.GetInt("OriPower", 0), PlayerPrefs.GetInt("TarPower", 0));
    }
   
    private void UpdatePlayerHp()//更新玩家血量
    {
        if (GameManager.Instance.isGodWarMode)
        {            
            hpProgress.fillAmount = (float)DataManager.Instance.Hp / DataManager.Instance.MaxHp;
            hpText.text = LevelMgr.Instance.playerTable.hp + "/" + LevelMgr.Instance.playerTable.maxHp;          
        }
        else
        {
            hpProgress.fillAmount = (float)LevelMgr.Instance.playerTable.hp / LevelMgr.Instance.playerTable.maxHp;
            hpText.text = LevelMgr.Instance.playerTable.hp + "/" + LevelMgr.Instance.playerTable.maxHp;          
        }              
    }
  
    public static float rate = 1f;
    int tmpLv = 0;
    int count = 0;
    void CheckExp(int exp)
    {
        if (exp > LevelMgr.Instance.playerTable.maxExp)
        {
            exp = exp - LevelMgr.Instance.playerTable.maxExp;
            tmpLv += 1;
            count += 1;
            LevelMgr.Instance.playerTable.LvUp(tmpLv, true);
            LevelMgr.Instance.playerTable.exp = exp;           
            expProgress.DOFillAmount((float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp, 0.5f);
            //expText.text = "经验: " + LevelMgr.Instance.playerTable.exp + "/" + LevelMgr.Instance.playerTable.maxExp + " ("
            //+ (int)((float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp * 100) + "%)";
            if (LevelMgr.Instance.playerTable.exp < LevelMgr.Instance.playerTable.maxExp)
            {
                GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(2), PlayerCtrl.Instance.ModelNode);              

                TimeManager.Instance.DelayCallBack(1f, delegate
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

    private void UpdatePlayerCoin(int _coin)//更新玩家金币
    {
        LevelMgr.Instance.playerTable.coin += _coin;
        Coin[] Coins = FindObjectsOfType<Coin>();
        for (int i = 0; i < Coins.Length; i++)
            Coins[i].CoinText.text = LevelMgr.Instance.playerTable.coin.ToString();
        if (_coin > 0)
            TipManager.Instance.ShowMissonTips("恭喜获得<t=1,1> " + _coin + "个!");
    }

    private void UpdatePlayerExp(int exp)//更新经验值
    {
        MusicManager.Instance.PlaySound(6);
        PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
        TimeManager.Instance.DelayCallBack(1, delegate { PlayerCtrl.Instance.ExperienceEffect.SetActive(false); });
        if (exp > 0)
            TipManager.Instance.ShowMissonTips("恭喜获得<t=1,2> " + " <color=#00d92e>" + (int)(exp * rate) + "</color>点!");
        tmpLv = LevelMgr.Instance.playerTable.lv;      
        PlayerPrefs.SetInt("CurrentLv", tmpLv);       
        count = 0;
        if (exp > LevelMgr.Instance.playerTable.maxExp)
            CheckExp(exp);
        else
        {
            LevelMgr.Instance.playerTable.exp += exp;          
            expProgress.DOFillAmount((float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp, 0.5f);
            //expText.text = "经验: " + LevelMgr.Instance.playerTable.exp + "/" + LevelMgr.Instance.playerTable.maxExp + " ("
            //  + (int)((float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp * 100) + "%)";
            if (LevelMgr.Instance.playerTable.exp >= LevelMgr.Instance.playerTable.maxExp)
            {
                var extraExp = LevelMgr.Instance.playerTable.exp - LevelMgr.Instance.playerTable.maxExp;
                LevelMgr.Instance.playerTable.exp = LevelMgr.Instance.playerTable.maxExp;
                expProgress.fillAmount = (float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp;
               // expText.text = "经验: " + LevelMgr.Instance.playerTable.exp + "/" + LevelMgr.Instance.playerTable.maxExp + " ("
                //+ (int)((float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp * 100) + "%)";
                if (expProgress.fillAmount >= 1)//升级
                {
                    GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(2),
                    PlayerCtrl.Instance.ModelNode);           

                    TimeManager.Instance.DelayCallBack(1f, delegate
                    {
                        LvUpPanel.LvUp(0);
                        MusicManager.Instance.PlaySound(3);
                        expProgress.fillAmount = (float)extraExp / LevelMgr.Instance.playerTable.maxExp;
                        //expText.text = "经验: " + LevelMgr.Instance.playerTable.exp + "/" + LevelMgr.Instance.playerTable.maxExp + " ("
                         //+ (int)((float)LevelMgr.Instance.playerTable.exp / LevelMgr.Instance.playerTable.maxExp * 100) + "%)";
                        LevelMgr.Instance.playerTable.exp = extraExp;
                        Destroy(effct, 2f);
                    });
                }
            }
        }
    }
    public void SetClassInfo(Text text)
    {
        switch (LevelMgr.Instance.playerTable.stateType)
        {
            case StateType.幼兽:
                text.color = Color.white;
                break;
            case StateType.猛兽:
                text.color = new Color(0.5425863f, 0.8396226f, 0.6316972f, 1);
                break;
            case StateType.荒兽:
                text.color = new Color(0.4392157f, 0.6705883f, 0.8f, 1);
                break;
            case StateType.幻兽:
                text.color = new Color(0.5215687f, 0.4f, 0.8039216f, 1);
                break;
            case StateType.神兽:
                text.color = new Color(0.8784314f, 0.4784314f, 0.1215686f, 1);
                break;
            case StateType.真灵:
                text.color = Color.red;
                break;            
        }
        if (LevelMgr.Instance.playerTable.lv > 60)
            text.text = "神明";
        else
            text.text = LevelMgr.Instance.playerTable.stateType.ToString();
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
            MonsterName.text = enemyInfo.enemyType.ToString();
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
            effct = Instantiate(DataManager.Instance.effectTable.GetEffect(3), PlayerCtrl.Instance.ModelNode.parent);
            effct.transform.localPosition = Vector3.up * 0.3f;
            effct.transform.localScale = Vector3.one * 1.8f;
            ClassProgressObj.SetActive(true);
            classProgress.fillAmount = 0;
            classProgress.DOFillAmount(1, DataManager.Instance.BigUpTime).OnComplete(delegate
             {
                 MusicManager.Instance.PlaySound(9);
                 ClassProgressObj.SetActive(false);
                 effct.SetActive(false);
                 var go = Instantiate(DataManager.Instance.effectTable.GetEffect(4), PlayerCtrl.Instance.ModelNode);

                 LevelMgr.Instance.playerTable.lv += 1;
                 LevelMgr.Instance.playerTable.LvUp(LevelMgr.Instance.playerTable.lv);                
                 TimeManager.Instance.DelayCallBack(0.8f, delegate
                 {
                     PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.zero, 0.1f).OnComplete(delegate
                     {
                         ChangeModel(index);
                     });
                 });
                 Destroy(effct, 2f);
                 Destroy(go, 3f);
             });
        }
    } 

    void ChangeModel(int index)
    {
        Destroy(PlayerCtrl.Instance.PlayerModel);

        LevelMgr.Instance.playerTable.InitPlayerData(LevelMgr.Instance.playerTable.stateType, index);

        PlayerCtrl.Instance.InitInfo(true);

        PlayerCtrl.Instance.canMove = true;

        Messenger.Broadcast("BigUpSuccess");       

        PlayerPrefs.SetInt("TarPower", (int)(LevelMgr.Instance.playerTable.maxHp * 0.7f + LevelMgr.Instance.playerTable.atkValue * 0.9f + LevelMgr.Instance.playerTable.def * 1));

        UpDatePlayerInfo();//更新异兽信息

        TipManager.Instance.ShowClassInfo(LevelMgr.Instance.playerTable.monsterId.ToString(), LevelMgr.Instance.playerTable.stateType.ToString(), LevelMgr.Instance.playerTable.describe);//展示异兽介绍

        TimeManager.Instance.DelayCallBack(1f, delegate
        {
            if (LevelMgr.Instance.playerTable.stateType == StateType.猛兽)
                Messenger.Broadcast("ShowSkillTip");
        });

        //进阶任务检测
        switch (LevelMgr.Instance.playerTable.stateType)
        {            
            case StateType.猛兽:
                //进阶任务
                TaskSystem.Instance.CheckTask(1002, 2);
                break;
            case StateType.荒兽:
                //进阶任务
                TaskSystem.Instance.CheckTask(1006, 6);
                break;
            case StateType.幻兽:
                //进阶任务
                TaskSystem.Instance.CheckTask(1009, 9);
                break;
            case StateType.神兽:
                //进阶任务
                TaskSystem.Instance.CheckTask(1012, 12);
                break;
            case StateType.真灵:
                //进阶任务
                TaskSystem.Instance.CheckTask(1015, 15);
                break;            
        }
    }   

    public void PlayerEatAni()//吞噬进度条动画
    {
        ADManager._instance.onEvent("firstEat");
        EatProgressObj.SetActive(true);
        EatProgress.fillAmount = 0;
        GameManager.Instance.PlayPanel.EatBtn.gameObject.SetActive(false);//关闭吞噬按钮
        EatProgress.DOFillAmount(1, DataManager.Instance.EatSpeed)
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                EatProgressObj.SetActive(false);
                //吞噬任务
                TaskSystem.Instance.CheckTask(1000,0);                
            });
    }    
}
