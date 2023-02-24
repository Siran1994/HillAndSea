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
            if (DataManager.Instance.playerTable.coin >= propItems[1].price)
            {                
                Messenger.Broadcast("UpdateCoin", -propItems[1].price);                
                addProp(propCardTable.RareCardPool, propItems[1].index);
                ShowSelectUi(1);
            }
            else
            {
                GameManager.Instance._Popup.ShowPopup("金币不足?", "当前金币不足,是否观看视频解锁属性加成?", delegate
                {
                    AttributeSelect(1);
                });
            }
        });
        SelectBtn2.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(28);
            if (DataManager.Instance.playerTable.coin >= propItems[2].price)
            {               
                Messenger.Broadcast("UpdateCoin", -propItems[2].price);                
                addProp(propCardTable.BestCardPool, propItems[2].index);
                ShowSelectUi(2);
            }
            else
            {
                GameManager.Instance._Popup.ShowPopup("金币不足?", "当前金币不足,是否观看视频解锁属性加成?", delegate 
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
            DataManager.Instance.playerTable.lv = count;
        else
            DataManager.Instance.playerTable.lv += 1;

        DataManager.Instance.playerTable.LvUp(DataManager.Instance.playerTable.lv);
        Messenger.Broadcast("UpDatePlayerInfo");
        //进化条件检测触发
        if (DataManager.Instance.playerTable.IsCanBig(DataManager.Instance.playerTable.lv))
            Messenger.Broadcast("CanBigUp");
    }
    public void DisPlayPropInfo()
    {
        int index1 = Random.Range(0, propCardTable.NorCardPool.Length);
        propItems[0].RoleName.text = propCardTable.NorCardPool[index1].cardName;
        propItems[0].RoleIcon.sprite = propCardTable.NorCardPool[index1].cardIcon;
        propItems[0].RoleDesc.text = propCardTable.NorCardPool[index1].cardDesc;
        propItems[0].index = index1;

        int index2 = Random.Range(0, propCardTable.RareCardPool.Length);
        propItems[1].RoleName.text = propCardTable.RareCardPool[index2].cardName;
        propItems[1].RoleIcon.sprite = propCardTable.RareCardPool[index2].cardIcon;
        propItems[1].RoleDesc.text = propCardTable.RareCardPool[index2].cardDesc;
        propItems[1].index = index2;
        propItems[1].price = 400 + DataManager.Instance.playerTable.lv * 50;       
        if (DataManager.Instance.playerTable.lv >= 60)
            propItems[1].price = 3400;
        propItems[1].CoinObj.GetComponentInChildren<Text>().text = propItems[1].price.ToString();

        int index3 = Random.Range(0, propCardTable.BestCardPool.Length);
        propItems[2].RoleName.text = propCardTable.BestCardPool[index3].cardName;
        propItems[2].RoleIcon.sprite = propCardTable.BestCardPool[index3].cardIcon;
        propItems[2].RoleDesc.text = propCardTable.BestCardPool[index3].cardDesc;
        propItems[2].index = index3;
        propItems[2].price = 600 + DataManager.Instance.playerTable.lv * 100;
        if (DataManager.Instance.playerTable.lv >= 60)
            propItems[2].price = 7200;
        propItems[2].CoinObj.GetComponentInChildren<Text>().text = propItems[2].price.ToString();
    }

    public void addProp(CardInfo[] cardInfos,int index)
    {       
        DataManager.Instance.playerTable.atkValue +=
            (int)(DataManager.Instance.playerTable.GetMonsterData(DataManager.Instance.playerTable.stateType, DataManager.Instance.playerTable.monsterId).atkValue * cardInfos[index].addAtk);
        DataManager.Instance.playerTable.def +=
            (int)(DataManager.Instance.playerTable.GetMonsterData(DataManager.Instance.playerTable.stateType, DataManager.Instance.playerTable.monsterId).def * cardInfos[index].addDef);
        DataManager.Instance.playerTable.maxHp +=
            (int)(DataManager.Instance.playerTable.GetMonsterData(DataManager.Instance.playerTable.stateType, DataManager.Instance.playerTable.monsterId).hp * cardInfos[index].addHpMax);
      

        DataManager.Instance.playerTable.originalScale += cardInfos[index].addVolume;
        PlayerCtrl.Instance.PlayerModel.transform.DOScale(DataManager.Instance.playerTable.originalScale, 1);

        DataManager.Instance.playerTable.skillDamage += cardInfos[index].addSkillDamage;

        PropData.addSpeed += cardInfos[index].addMoveSpeed;

        DataManager.Instance.playerTable.runSpeed += PropData.addSpeed;

        PropData.reduceSkillCD += cardInfos[index].reduceSkillCD;
        if (PropData.reduceSkillCD >= 0.8f)
            PropData.reduceSkillCD = 0.8f;
        PlayerPrefs.SetInt("TarPower", (int)(DataManager.Instance.playerTable.maxHp * 0.7f + DataManager.Instance.playerTable.atkValue * 0.9f + DataManager.Instance.playerTable.def * 1));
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
        if (DataManager.Instance.playerTable.lv > 5 && ADManager._instance.isNotTapTap)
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
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });       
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
}
