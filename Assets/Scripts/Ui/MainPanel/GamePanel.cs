using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Tangzx.ABSystem;
using System.Collections;

public class GamePanel : MonoBehaviour
{
    [Header("玩家属性")]
    public Image HeadProtrait; 
    public Image hpProgress;
    public Text hpText;
    public Image expProgress;
    public Text expText;
    public Text nameText;
    public Text classText;
    public Text lvText;
    public Text powerText;
    public PowerUpTips powerUpTips; 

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
    public GameObject[] Stars;

    [Header("进阶过程")]
    public GameObject ClassProgressObj;
    public Image classProgress;

    [Header("吞噬过程")]
    public GameObject EatProgressObj;
    public Image EatProgress;

    [Header("升级界面")]
    public PropSelectPanel LvUpPanel;
    public Animation hitAnim;

    [Header("解锁提示")]
    public UnLockedTips UnLockedTips;

    [Header("等级解锁提示")]
    public LvTips lvTips;   

    private void Start()
    {
        StartCoroutine(Init());
    }

    IEnumerator Init()
    {
        yield return new WaitForSeconds(0.04f);
        MonsterInfoObj.SetActive(false);
        ClassProgressObj.SetActive(false);
        EatProgressObj.SetActive(false);
        yield return new WaitForSeconds(0.03f);
        UpDatePlayerInfo();
        yield return new WaitForSeconds(0.03f);
        Messenger.AddListener("ShowHitImgAni", delegate { hitAnim.Play("hit_img_anim"); });//播放受击动画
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
        HeadProtrait.sprite= DataManager.Instance.playerTable.headPortrait;
        switch (DataManager.Instance.playerTable.classInfo)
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
        if (DataManager.Instance.playerTable.lv > 60)
            classText.text = "神明";
        else
            classText.text = DataManager.Instance.playerTable.classInfo;

        nameText.text = DataManager.Instance.playerTable.monsterName;
        lvText.text = DataManager.Instance.playerTable.lv.ToString();
        //血量
        DataManager.Instance.playerTable.hp = DataManager.Instance.playerTable.maxHp;
        hpProgress.fillAmount = (float)DataManager.Instance.playerTable.hp / DataManager.Instance.playerTable.maxHp;
        hpText.text = DataManager.Instance.playerTable.hp + "/" + DataManager.Instance.playerTable.maxHp;
        //经验值  
        expProgress.fillAmount = (float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp;
        expText.text = "经验: " + DataManager.Instance.playerTable.exp + "/" + DataManager.Instance.playerTable.maxExp + " ("
            + (int)(((float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp) * 100) + "%)";
        //战力公式
        powerText.text = "战力 " + (int)(DataManager.Instance.playerTable.maxHp * 0.7f + DataManager.Instance.playerTable.atkValue * 0.9f + DataManager.Instance.playerTable.def * 1);
        if (PlayerPrefs.GetInt("OriPower", 0) != PlayerPrefs.GetInt("TarPower", 0))
            powerUpTips.ShowPowerChange(PlayerPrefs.GetInt("OriPower", 0), PlayerPrefs.GetInt("TarPower", 0));
    }
   
    private void UpdatePlayerHp()//更新玩家血量
    {
        if (GameManager.Instance.isGodWarMode)
        {            
            hpProgress.fillAmount = (float)DataManager.Instance.gDModeData.Hp / DataManager.Instance.gDModeData.MaxHp;
            hpText.text = DataManager.Instance.playerTable.hp + "/" + DataManager.Instance.playerTable.maxHp;          
        }
        else
        {
            hpProgress.fillAmount = (float)DataManager.Instance.playerTable.hp / DataManager.Instance.playerTable.maxHp;
            hpText.text = DataManager.Instance.playerTable.hp + "/" + DataManager.Instance.playerTable.maxHp;          
        }              
    }
  
    public static float rate = 1f;
    int tmpLv = 0;
    int count = 0;
    void CheckExp(int exp)
    {
        if (exp > DataManager.Instance.playerTable.maxExp)
        {
            exp = exp - DataManager.Instance.playerTable.maxExp;
            tmpLv += 1;
            count += 1;           
            DataManager.Instance.playerTable.LvUp(tmpLv, true);
            DataManager.Instance.playerTable.exp = exp;           
            expProgress.DOFillAmount((float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp, 0.5f);
            expText.text = "经验: " + DataManager.Instance.playerTable.exp + "/" + DataManager.Instance.playerTable.maxExp + " ("
            + (int)(((float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp) * 100) + "%)";
            if (DataManager.Instance.playerTable.exp < DataManager.Instance.playerTable.maxExp)
            { 
                AssetBundleManager.Instance.CreatePrefab("Effects.LvUp", (GameObject go) =>//攻击出血特效
                {                    
                    go.transform.parent = PlayerCtrl.Instance.ModelNode;
                    TimeManager.Instance.DelayCallBack(1f, delegate
                    {
                        LvUpPanel.LvUp(tmpLv);
                        count = 0;
                        tmpLv = 0;
                        MusicManager.Instance.PlaySound(3);
                        Destroy(go, 2f);
                    });
                });
            }
            CheckExp(exp);
        }       
    }

    private void UpdatePlayerCoin(int _coin)//更新玩家金币
    {
        DataManager.Instance.playerTable.coin += _coin;
        Coin[] Coins = FindObjectsOfType<Coin>();
        for (int i = 0; i < Coins.Length; i++)
            Coins[i].CoinText.text = DataManager.Instance.playerTable.coin.ToString();
        if (_coin > 0)
            GameManager.Instance.ShowMissonTips("恭喜获得<t=1,1> " + _coin + "个!");
    }

    private void UpdatePlayerExp(int exp)//更新经验值
    {
        MusicManager.Instance.PlaySound(6);
        PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
        TimeManager.Instance.DelayCallBack(1, delegate { PlayerCtrl.Instance.ExperienceEffect.SetActive(false); });
        GameManager.Instance.ShowMissonTips("恭喜获得<t=1,2> " + " <color=#00d92e>" + (int)(exp * rate) + "</color>点!");
        tmpLv = DataManager.Instance.playerTable.lv;      
        PlayerPrefs.SetInt("CurrentLv", tmpLv);       
        count = 0;
        if (exp > DataManager.Instance.playerTable.maxExp)
            CheckExp(exp);
        else
        {
            DataManager.Instance.playerTable.exp += exp;          
            expProgress.DOFillAmount((float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp, 0.5f);
            expText.text = "经验: " + DataManager.Instance.playerTable.exp + "/" + DataManager.Instance.playerTable.maxExp + " ("
              + (int)(((float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp) * 100) + "%)";
            if (DataManager.Instance.playerTable.exp >= DataManager.Instance.playerTable.maxExp)
            {
                var extraExp = DataManager.Instance.playerTable.exp - DataManager.Instance.playerTable.maxExp;
                DataManager.Instance.playerTable.exp = DataManager.Instance.playerTable.maxExp;
                expProgress.fillAmount = (float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp;
                expText.text = "经验: " + DataManager.Instance.playerTable.exp + "/" + DataManager.Instance.playerTable.maxExp + " ("
                + (int)(((float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp) * 100) + "%)";
                if (expProgress.fillAmount >= 1)//升级
                {
                    AssetBundleManager.Instance.CreatePrefab("Effects.LvUp", (GameObject go) =>//攻击出血特效
                    {                       
                        go.transform.parent = PlayerCtrl.Instance.ModelNode;
                        TimeManager.Instance.DelayCallBack(1f, delegate
                        {
                            LvUpPanel.LvUp(0);
                            MusicManager.Instance.PlaySound(3);
                            expProgress.fillAmount = (float)extraExp / DataManager.Instance.playerTable.maxExp;
                            expText.text = "经验: " + DataManager.Instance.playerTable.exp + "/" + DataManager.Instance.playerTable.maxExp + " ("
                             + (int)(((float)DataManager.Instance.playerTable.exp / DataManager.Instance.playerTable.maxExp) * 100) + "%)";
                            DataManager.Instance.playerTable.exp = extraExp;
                            Destroy(go, 2f);
                        });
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
            AssetBundleManager.Instance.CreatePrefab("Effects.BigUping", (GameObject go) =>//攻击出血特效
            {               
                go.transform.parent = PlayerCtrl.Instance.ModelNode.parent;
                effct = go;
                effct.transform.localPosition = Vector3.up * 0.3f;
                effct.transform.localScale = Vector3.one * 1.8f;
            });            
            ClassProgressObj.SetActive(true);
            classProgress.fillAmount = 0;
            classProgress.DOFillAmount(1, DataManager.Instance.otherSetting.BigUpTime).OnComplete(delegate
             {
                 MusicManager.Instance.PlaySound(9);
                 ClassProgressObj.SetActive(false);
                 effct.SetActive(false);


                 AssetBundleManager.Instance.CreatePrefab("Effects.BigUpOver", (GameObject go) =>//攻击出血特效
                 {
                     go.transform.parent = PlayerCtrl.Instance.ModelNode;
                     Destroy(go, 3f);
                 });
                 DataManager.Instance.playerTable.lv += 1;
                 DataManager.Instance.playerTable.LvUp(DataManager.Instance.playerTable.lv);                
                 TimeManager.Instance.DelayCallBack(0.8f, delegate
                 {
                     PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.zero, 0.1f).OnComplete(delegate
                     {
                         ChangeModel(index);
                     });
                 });
                 Destroy(effct, 2f);               
             });
        }
    } 

    void ChangeModel(int index)
    {
        Destroy(PlayerCtrl.Instance.PlayerModel);

        DataManager.Instance.playerTable.InitPlayerData(DataManager.Instance.playerTable.stateType, index);

        PlayerCtrl.Instance.InitInfo(true);

        PlayerCtrl.Instance.canMove = true;

        Messenger.Broadcast("BigUpSuccess");       

        PlayerPrefs.SetInt("TarPower", (int)(DataManager.Instance.playerTable.maxHp * 0.7f + DataManager.Instance.playerTable.atkValue * 0.9f + DataManager.Instance.playerTable.def * 1));

        UpDatePlayerInfo();//更新异兽信息

        ShowClassInfo(DataManager.Instance.playerTable.monsterName, DataManager.Instance.playerTable.classInfo, DataManager.Instance.playerTable.describe);//展示异兽介绍

        TimeManager.Instance.DelayCallBack(1f, delegate
        {
            if (DataManager.Instance.playerTable.classInfo == "猛兽")
                Messenger.Broadcast("ShowSkillTip");
        });

        //进阶任务检测
        switch (DataManager.Instance.playerTable.stateType)
        {            
            case StateType.猛兽:
                //进阶任务
                TaskSystem.Instance.CheckTask(1003, 2);
                break;
            case StateType.荒兽:
                //进阶任务
                TaskSystem.Instance.CheckTask(1007, 6);
                break;
            case StateType.幻兽:
                //进阶任务
                TaskSystem.Instance.CheckTask(1010, 9);
                break;
            case StateType.神兽:
                //进阶任务
                TaskSystem.Instance.CheckTask(1013, 12);
                break;
            case StateType.真灵:
                //进阶任务
                TaskSystem.Instance.CheckTask(1016, 15);
                break;            
        }
    }

    public void ShowClassInfo(string name,string classinfo,string desc)//展示进阶后的怪物说明
    {
        if (!ClassInfoObj.activeInHierarchy)
            ClassInfoObj.SetActive(true);

        ClassInfoObj.transform.DOScale(Vector3.one * 1.4f, 0.8f).SetEase(Ease.Linear);
        ClassInfoObj.transform.DOLocalMoveX(-300, 0.8f);
        classname.text = name;
        classInfo.text = classinfo;        
        classdesc.text = desc;
        SetStar(DataManager.Instance.playerTable.stateType, Stars);
        TimeManager.Instance.DelayCallBack(5f, delegate 
        {
            ClassInfoObj.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.Linear).OnComplete(delegate
            {
                ClassInfoObj.SetActive(false);               
            });
        });        
    }

    public void PlayerEatAni()//吞噬进度条动画
    {
        EatProgressObj.SetActive(true);
        EatProgress.fillAmount = 0;
        UICanvasControllerInput.Instance.EatBtn.gameObject.SetActive(false);//关闭吞噬按钮
        EatProgress.DOFillAmount(1, DataManager.Instance.otherSetting.EatSpeed)
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                EatProgressObj.SetActive(false);
                //吞噬任务
                TaskSystem.Instance.CheckTask(1001,0);                
            });
    }
    public void SetStar(StateType stateType, GameObject[] starList)
    {
        switch (stateType)
        {
            case StateType.幼兽:
                ShowStar(starList, 1);
                break;
            case StateType.猛兽:
                ShowStar(starList, 2);
                break;
            case StateType.荒兽:
                ShowStar(starList, 3);
                break;
            case StateType.幻兽:
                ShowStar(starList, 4);
                break;
            case StateType.神兽:
                ShowStar(starList, 5);
                break;
            case StateType.真灵:
                ShowStar(starList, 6);
                break;
        }
    }

    public void ShowStar(GameObject[] starList, int count)
    {
        for (int i = 0; i < starList.Length; i++)
        {
            starList[i].SetActive(false);
        }
        switch (count)
        {
            case 1:
                starList[0].SetActive(true);
                break;
            case 2:
                for (int i = 0; i < starList.Length - 4; i++)
                    starList[i].SetActive(true);
                break;
            case 3:
                for (int i = 0; i < starList.Length - 3; i++)
                    starList[i].SetActive(true);
                break;
            case 4:
                for (int i = 0; i < starList.Length - 2; i++)
                    starList[i].SetActive(true);
                break;
            case 5:
                for (int i = 0; i < starList.Length - 1; i++)
                    starList[i].SetActive(true);
                break;
            case 6:
                for (int i = 0; i < starList.Length; i++)
                    starList[i].SetActive(true);
                break;
        }
    }
}
