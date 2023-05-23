using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PropSelectPanel : MonoBehaviour
{
    public Button DefaultBtn;
    public Button SelectBtn1;
    public Button SelectBtn2;
    public Button AdSelectBtn2;

    public RoleItem[] propItems;

    public PropCardTable propCardTable;    

    private void Start()
    {
        DefaultBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(28);
            addProp(propCardTable.NorCardPool, propItems[0].index);
            ShowSelectUi(0);                     
        });
        SelectBtn1.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(28);
            if (LevelMgr.Instance.playerTable.coin >= propItems[1].price)
            {                
                Messenger.Broadcast("UpdateCoin", -propItems[1].price);                
                addProp(propCardTable.RareCardPool, propItems[1].index);
                ShowSelectUi(1);
            }
            else
            {
                TipManager.Instance.ShowPopup("金币不足?", "当前金币不足,是否观看视频解锁属性加成?", delegate
                {
                    AttributeSelect(1);
                });
            }
        });
        SelectBtn2.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(28);
            if (LevelMgr.Instance.playerTable.coin >= propItems[2].price)
            {               
                Messenger.Broadcast("UpdateCoin", -propItems[2].price);                
                addProp(propCardTable.BestCardPool, propItems[2].index);
                ShowSelectUi(2);
            }
            else
            {
                TipManager.Instance.ShowPopup("金币不足?", "当前金币不足,是否观看视频解锁属性加成?", delegate 
                {
                    AttributeSelect(2);                    
                });                
            }           
        });
        AdSelectBtn2.onClick.AddListener(delegate
        {
            AttributeSelect(2);
        });
    }

    void InitPropItem()
    {
        DisPlayPropInfo();
    }

    public void LvUp(int count)
    {
        gameObject.SetActive(true);

        if (count != 0)
            LevelMgr.Instance.playerTable.lv = count;
        else
            LevelMgr.Instance.playerTable.lv += 1;

        LevelMgr.Instance.playerTable.LvUp(LevelMgr.Instance.playerTable.lv);
        Messenger.Broadcast("UpDatePlayerInfo");
        //进化条件检测触发
        if (LevelMgr.Instance.playerTable.IsCanBig(LevelMgr.Instance.playerTable.lv))
            Messenger.Broadcast("CanBigUp");
    }
    public void DisPlayPropInfo()
    {
        int index1 = Random.Range(0, propCardTable.NorCardPool.Length);
        propItems[0].RoleName.text = propCardTable.NorCardPool[index1].cardName;
        propItems[0].RoleIcon.sprite = propCardTable.NorCardPool[index1].cardIcon;
        propItems[0].RoleDesc.text = propCardTable.NorCardPool[index1].cards[GetCardIndex()].cardDesc;
        propItems[0].index = index1;

        int index2 = Random.Range(0, propCardTable.RareCardPool.Length);
        propItems[1].RoleName.text = propCardTable.RareCardPool[index2].cardName;
        propItems[1].RoleIcon.sprite = propCardTable.RareCardPool[index2].cardIcon;
        propItems[1].RoleDesc.text = propCardTable.RareCardPool[index2].cards[GetCardIndex()].cardDesc;
        propItems[1].index = index2;
        propItems[1].price = propCardTable.RareCardPool[index2].cards[GetCardIndex()].price;      
        propItems[1].CoinObj.GetComponentInChildren<Text>().text = propItems[1].price.ToString();

        int index3 = Random.Range(0, propCardTable.BestCardPool.Length);
        propItems[2].RoleName.text = propCardTable.BestCardPool[index3].cardName;
        propItems[2].RoleIcon.sprite = propCardTable.BestCardPool[index3].cardIcon;
        propItems[2].RoleDesc.text = propCardTable.BestCardPool[index3].cards[GetCardIndex()].cardDesc;
        propItems[2].index = index3;
        propItems[2].price = propCardTable.RareCardPool[index2].cards[GetCardIndex()].price;       
        propItems[2].CoinObj.GetComponentInChildren<Text>().text = propItems[2].price.ToString();
    }

    public void addProp(CardInfo[] cardInfos,int index)//卡牌属性成长
    {
        //卡牌属性
        PropData.addAtk += cardInfos[index].cards[GetCardIndex()].addAtk;//攻击加成
        PropData.addDef += cardInfos[index].cards[GetCardIndex()].addDef;//防御加成
        PropData.addHpMax += cardInfos[index].cards[GetCardIndex()].addHpMax;//血量上线加成
        PropData.addSkillDamage += cardInfos[index].cards[GetCardIndex()].addSkillDamage;//技能伤害倍率加成
        PropData.addCritRate += cardInfos[index].cards[GetCardIndex()].addCritRate;//暴击率加成
        PropData.addCritDam += cardInfos[index].cards[GetCardIndex()].addCritDam;//暴击伤害加成

        Debug.Log("当前攻击加成:" + PropData.addAtk);
        Debug.Log("当前防御加成:" + PropData.addDef);
        Debug.Log("当前血量加成:" + PropData.addHpMax);
        Debug.Log("当前技能伤害加成:" + PropData.addSkillDamage);
        Debug.Log("当前暴击率加成:" + PropData.addCritRate);
        Debug.Log("当前暴击伤害加成:" + PropData.addCritDam);

        //攻击公式                                          //怪物独立属性                                        //卡牌属性  //怪物固定属性
        LevelMgr.Instance.playerTable.atkValue = LevelMgr.Instance.playerTable.GetLvDataByMonsterId(LevelMgr.Instance.playerTable.lv).atk + PropData.addAtk + 0;

        //防御公式                                         //怪物独立属性                                        //卡牌属性
        LevelMgr.Instance.playerTable.def = LevelMgr.Instance.playerTable.GetLvDataByMonsterId(LevelMgr.Instance.playerTable.lv).def + PropData.addDef + 0;

        //血量上限公式                                     //怪物独立属性                                          //卡牌属性
        LevelMgr.Instance.playerTable.maxHp = LevelMgr.Instance.playerTable.GetLvDataByMonsterId(LevelMgr.Instance.playerTable.lv).hp + PropData.addHpMax + 0;

        PlayerPrefs.SetInt("TarPower", (int)(LevelMgr.Instance.playerTable.maxHp * 0.7f + LevelMgr.Instance.playerTable.atkValue * 0.9f + LevelMgr.Instance.playerTable.def * 1));
        Messenger.Broadcast("UpDatePlayerInfo");//更新玩家信息 
    }
    public void ShowSelectUi(int index)
    {
        for (int i = 0; i < propItems.Length; i++)
        {
            if (index == i)
            {
                propItems[i].SelectUi.gameObject.SetActive(true);
                propItems[i].transform.DOScale(1.2f, 0.2f);
                propItems[i].transform.DOScale(1f, 0.2f).SetDelay(0.2f).OnComplete(delegate { ClosePanel(); });
            }                
            else
                propItems[i].SelectUi.gameObject.SetActive(false);
        }
    }
    private void OnEnable()
    {
        PlayerCtrl.Instance.isGod = true;
        MusicManager.Instance.PlaySound(29);       
        InitPropItem();        
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
        if (LevelMgr.Instance.playerTable.lv > 1 && ADManager._instance.isNotTapTap)
        {
            ADManager._instance.showInsertDelay(0.8f, 2);
        }
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 1)
        {
            GetComponent<Image>().enabled = true;
        }
    }    
    void ClosePanel()
    {
        PlayerCtrl.Instance.isGod = false;
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate 
        {
            gameObject.SetActive(false);
            //if (LevelMgr.Instance.playerTable.lv > 5 && ADManager._instance.isNotTapTap)//华为渠道
            //{
            //    ADManager._instance.showInsertDelay(0.8f, 2);
            //}
        });       
        for (int i = 0; i < propItems.Length; i++)
        {
            propItems[i].SelectUi.gameObject.SetActive(false);
            propItems[i].transform.localScale = Vector3.one;
        }
    }
    // 视频回调奖励，获得增强属性
    private void AttributeSelect(int index)
    {
        VideoManager.getInstance().showVideo(() =>
        {            
            if (index == 1)
                addProp(propCardTable.RareCardPool, propItems[index].index);
            else
                addProp(propCardTable.BestCardPool, propItems[index].index);
            ShowSelectUi(index);
        });
    }
    public int GetCardIndex()
    {      
        int index = 0;
        if (LevelMgr.Instance.playerTable.lv >= 1 && LevelMgr.Instance.playerTable.lv <= 9)
            index = 0;
        if (LevelMgr.Instance.playerTable.lv >= 10 && LevelMgr.Instance.playerTable.lv <= 19)
            index = 1;
        if (LevelMgr.Instance.playerTable.lv >= 20 && LevelMgr.Instance.playerTable.lv <= 29)
            index = 2;
        if (LevelMgr.Instance.playerTable.lv >= 30 && LevelMgr.Instance.playerTable.lv <= 39)
            index = 3;
        if (LevelMgr.Instance.playerTable.lv >= 40 && LevelMgr.Instance.playerTable.lv <= 49)
            index = 4;
        if (LevelMgr.Instance.playerTable.lv >= 50)
            index = 5;
        return index;
    }
}
