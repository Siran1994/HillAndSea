using StarterAssets;
using System;
using System.Collections;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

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

    [Header("升级界面")]
    public GameObject LvUpPanel;

    public Animation hitAnim;   

    public void Awake()
    {
        MonsterInfoObj.SetActive(false);
      //  ClassInfoObj.SetActive(false);
        ClassProgressObj.SetActive(false);
    }

    private void Start()
    {
        InitData();
        Messenger.AddListener("ShowHitImgAni", delegate { hitAnim.Play("hit_img_anim");});
        Messenger.AddListener("UpdatePlayerHp", () => { UpdatePlayerHp(); });
        Messenger.AddListener("UpdatePlayerExp", (float exp) => { UpdatePlayerExp(exp); });
        Messenger.AddListener("ShowEnemyInfo", (EnemyInfo enemyInfo,bool isShow) => { ShowEnemyInfo(enemyInfo,isShow); });
        Messenger.AddListener("UpDatePlayerInfo", delegate { InitData(); });
        Messenger.AddListener("StartToBigUp", (float value,bool isAdd)=> { BigUpProgress(value,isAdd); });
        Messenger.AddListener("InitData", () => { InitData();});
    }

    void InitData()//初始化玩家信息
    {
        HeadProtrait.sprite= PlayerCtrl.Instance.currentPlayerData.headPortrait;
        classText.text= PlayerCtrl.Instance.currentPlayerData.classInfo;
        nameText.text = PlayerCtrl.Instance.currentPlayerData.name;
        lvText.text = "等级 " + PlayerCtrl.Instance.currentPlayerData.lv;
        hpProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.hp / PlayerCtrl.Instance.currentPlayerData.maxHp;
        expProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.exp / PlayerCtrl.Instance.currentPlayerData.maxExp;       
    }
   
    private void UpdatePlayerHp()//更新玩家信息
    {        
        hpProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.hp / PlayerCtrl.Instance.currentPlayerData.maxHp;       
    }
    private void UpdatePlayerExp(float exp)//更新玩家信息
    {
        PlayerCtrl.Instance.ShowMissonTips("恭喜获得<color=#eee443>" + exp + "</color>点经验");
        PlayerCtrl.Instance.currentPlayerData.exp += exp;        
        expProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.exp / PlayerCtrl.Instance.currentPlayerData.maxExp;
        if (PlayerCtrl.Instance.currentPlayerData.exp>= PlayerCtrl.Instance.currentPlayerData.maxExp)
        {
            PlayerCtrl.Instance.currentPlayerData.exp = 0;

            //  var go = EffectTable.Instance.GetEffect(EffectType.LvUp);
            GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.LvUp),
                PlayerCtrl.Instance.ModelNode);
            PlayerCtrl.Instance.currentPlayerData.scaleRate += 0.1f;
            PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.one * PlayerCtrl.Instance.currentPlayerData.scaleRate
                , 1);

            Observable.Timer(TimeSpan.FromSeconds(2f))
           .Subscribe(delegate
           {
               LvUpPanel.SetActive(true);
               Messenger.Broadcast("PlayerLvUp");              
               Destroy(effct, 2f);
           });
        }
    }

    void ShowEnemyInfo(EnemyInfo enemyInfo,bool IsShow)
    {
        MonsterInfoObj.SetActive(IsShow);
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

    GameObject effct = null;
    void BigUpProgress(float value,bool isAdd)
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

            if (value >= 1)
            {
                ClassProgressObj.SetActive(false);
                effct.SetActive(false);
                var go = Instantiate(EffectTable.Instance.GetEffect(EffectType.BigUpOver), PlayerCtrl.Instance.ModelNode);

                //PlayerCtrl.Instance.currentPlayerData.lv = 1;

                Observable.Timer(TimeSpan.FromSeconds(0.8f))
                .Subscribe(delegate
                {
                    PlayerCtrl.Instance.PlayerModel.transform.DOScale(Vector3.zero, 0.1f).OnComplete(delegate
                    {
                        Destroy(PlayerCtrl.Instance.PlayerModel);

                        PlayerPrefs.SetInt("MonsterID", (PlayerPrefs.GetInt("MonsterID") + 1));
                        var MonsterID = PlayerPrefs.GetInt("MonsterID", 0);
                        PlayerCtrl.Instance.InitInfo((PlayerType)MonsterID, true);
                        PlayerCtrl.Instance.canMove = true;
                        InitData();

                        ShowClassInfo(
                            PlayerCtrl.Instance.currentPlayerData.name,
                            PlayerCtrl.Instance.currentPlayerData.classInfo,
                            PlayerCtrl.Instance.currentPlayerData.describe);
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
        classInfo.text = "品阶丶"+classinfo;
        classdesc.text = desc;

        Observable.Timer(TimeSpan.FromSeconds(5f))
            .Subscribe(delegate
            {
                ClassInfoObj.transform.DOScale(Vector3.zero, 1f).SetEase(Ease.Linear);
            });
    }

    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }
}
