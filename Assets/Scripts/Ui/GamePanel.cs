using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    [Header("玩家属性")]
    public Image HeadProtrait;
    public Image hpProgress;
    public Image expProgress;   
    public Text nameText;
    public Text classText;
    public Text lvText;

    [Header("怪物属性")]
    public GameObject MonsterInfoObj;
    public Image MonsterHeadIcon;
    public Image MonsterHPProgress;
    public Text MonsterName;
    public Text MonsterHp;

    [Header("进阶怪物介绍")]
    public GameObject ClassInfoObj;
    public Text classname;
    public Text classInfo;
    public Text classdesc;

    [Header("进阶过程")]
    public GameObject ClassProgressObj;
    public Image classProgress;


    public Animation hitAnim;   

    public void Awake()
    {
        MonsterInfoObj.SetActive(false);
        ClassInfoObj.SetActive(false);
        ClassProgressObj.SetActive(false);
    }

    private void Start()
    {
        InitData();
        Messenger.AddListener("ShowHitImgAni", delegate { hitAnim.Play("hit_img_anim");});
        Messenger.AddListener("UpdatePlayerInfo", () => { UpdatePlayerInfo(); });
        Messenger.AddListener("UpdateEnemyInfo", () => { UpdatePlayerInfo(); });
        Messenger.AddListener("ShowEnemyInfo", (EnemyInfo enemyInfo) => { ShowEnemyInfo(enemyInfo); });
    }

    void InitData()//初始化玩家信息
    {
        HeadProtrait.sprite= PlayerCtrl.Instance.currentPlayerData.headPortrait;
        classText.text= PlayerCtrl.Instance.currentPlayerData.classInfo;
        nameText.text = PlayerCtrl.Instance.currentPlayerData.name;
        lvText.text = "等级 " + PlayerCtrl.Instance.currentPlayerData.lv;
        hpProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.hp / PlayerCtrl.Instance.currentPlayerData.maxHp;
        expProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.exp / 1000;       
    }
   
    private void UpdatePlayerInfo()//更新玩家信息
    {        
        hpProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.hp / PlayerCtrl.Instance.currentPlayerData.maxHp;
        expProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.exp / 1000;       
    }

    void ShowEnemyInfo(EnemyInfo enemyInfo)
    {
        if (!MonsterInfoObj.activeInHierarchy)
            MonsterInfoObj.SetActive(true);
        MonsterHeadIcon.sprite = enemyInfo.headPortrait;       
        MonsterName.text = enemyInfo.aiName;
        var rate = enemyInfo.hp / enemyInfo.maxHp;      
        MonsterHPProgress.fillAmount = rate;       
        if ((int)enemyInfo.hp<=0)
        {
           enemyInfo.hp = 0;
            MonsterInfoObj.SetActive(false);
        }
        MonsterHp.text = (int)enemyInfo.hp + "/" + enemyInfo.maxHp;
    }
}
