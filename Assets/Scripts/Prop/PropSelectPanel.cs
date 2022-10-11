using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PropSelectPanel : MonoBehaviour
{
    public Button DefaultBtn;
    public Button SelectBtn1;
    public Button SelectBtn2;
    public Button RefashBtn;

    public RoleItem[] propItems;

    public PropCardTable propCardTable;

    // 非Taptap版本的二级弹窗
    public GameObject LevelUpPopup;
    private int AttributeSelectIndex;
    public GameObject LevelUpRefreshPopup;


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
            if (propItems[1].CoinObj.activeInHierarchy)
            {
                PlayerTable.Instance.coin -= propItems[1].price;
                Messenger.Broadcast("UpdateCoin");
                PlayerCtrl.Instance.isGod = false;
                addProp(propCardTable.RareCardPool, propItems[1].index);
                ShowSelectUi(1);
            }
            else
            {
                if (ADManager._instance.isNotTapTap)
                {
                    LevelUpPopup.SetActive(true);
                    AttributeSelectIndex = 1;
                    ADManager._instance.showInsertDelay(0.8f, 20);
                }
                else
                    AttributeSelect(1);
            }
        });
        SelectBtn2.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(28);           
            if (propItems[2].CoinObj.activeInHierarchy)
            {
                PlayerTable.Instance.coin -= propItems[2].price;
                Messenger.Broadcast("UpdateCoin");
                PlayerCtrl.Instance.isGod = false;
                addProp(propCardTable.BestCardPool, propItems[2].index);
                ShowSelectUi(2);
            }
            else
            {
                if (ADManager._instance.isNotTapTap)
                {
                    LevelUpPopup.SetActive(true);
                    AttributeSelectIndex = 2;
                    ADManager._instance.showInsertDelay(0.8f, 21);
                }
                else
                    AttributeSelect(2);
            }           
        });

        RefashBtn.onClick.AddListener(delegate
        {
            if (ADManager._instance.isNotTapTap)
            {
                LevelUpRefreshPopup.SetActive(true);
                ADManager._instance.showInsertDelay(0.8f, 22);
            }
            else
            {
                WatchVideoToRefresh();
            }             
        });
    }

    void InitPropItem()
    {
        DisPlayPropInfo();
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

        int index3 = Random.Range(0, propCardTable.BestCardPool.Length);
        propItems[2].RoleName.text = propCardTable.BestCardPool[index3].cardName;
        propItems[2].RoleIcon.sprite = propCardTable.BestCardPool[index3].cardIcon;
        propItems[2].RoleDesc.text = propCardTable.BestCardPool[index3].cardDesc;
        propItems[2].index = index3;
    }

    public void addProp(CardInfo[] cardInfos,int index)
    {       
        PlayerTable.Instance.atkValue +=
            PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).atkValue * cardInfos[index].addAtk;
        PlayerTable.Instance.def +=
            PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).def * cardInfos[index].addDef;
        PlayerTable.Instance.maxHp +=
            PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).hp * cardInfos[index].addHpMax;
        Messenger.Broadcast("UpDatePlayerInfo");//更新玩家信息 

        PlayerTable.Instance.originalScale += Vector3.one * cardInfos[index].addVolume;
        PlayerCtrl.Instance.PlayerModel.transform.DOScale(PlayerTable.Instance.originalScale, 1);

        PlayerTable.Instance.skillDamage += cardInfos[index].addSkillDamage;

        PropData.addSpeed += cardInfos[index].addMoveSpeed;

        PlayerTable.Instance.runSpeed += PropData.addSpeed;

        PropData.reduceSkillCD += cardInfos[index].reduceSkillCD;
        if (PropData.reduceSkillCD >= 0.8f)
            PropData.reduceSkillCD = 0.8f;
        //  PlayerTable.Instance.skillCD *= 1 - PropData.reduceSkillCD;

        Debug.Log("技能CD:" + PlayerTable.Instance.skillCd * (1 - PropData.reduceSkillCD));
        Debug.Log("技能伤害系数:" + PlayerTable.Instance.skillDamage);
        Debug.Log("移动速度:" + PlayerTable.Instance.runSpeed);
        Debug.Log("怪物体积:" + PlayerTable.Instance.originalScale);
        Debug.Log("怪物攻击力:" + PlayerTable.Instance.atkValue);
        Debug.Log("怪物防御:" + PlayerTable.Instance.def);
        Debug.Log("怪物最大血量:" + PlayerTable.Instance.maxHp);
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
        MusicManager.Instance.PlaySound(29);
        PlayerCtrl.Instance.isGod = true;
        InitPropItem();
        CheckCoin();
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }

    void CheckCoin()
    {
        for (int i = 1; i < 3; i++)
        {
            if (PlayerTable.Instance.coin >= propItems[i].price)
            {
                propItems[i].CoinObj.SetActive(true);
                propItems[i].AdObj.SetActive(false);
                propItems[i].RoleDesc.alignment = TextAnchor.UpperCenter;
            }
            else
            {
                propItems[i].CoinObj.SetActive(false);
                propItems[i].AdObj.SetActive(true);
                propItems[i].RoleDesc.alignment = TextAnchor.MiddleCenter;
            }
        }        
    }

    void ClosePanel()
    {
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });      
        PlayerCtrl.Instance.isGod = false;
        for (int i = 0; i < propItems.Length; i++)
        {
            propItems[i].SelectUi.gameObject.SetActive(false);
            propItems[i].transform.localScale = Vector3.one;
        }
    }
    // 视频回调奖励，获得增强属性
    private void AttributeSelect(int index)
    {
        PlayerCtrl.Instance.isGod = true;        

        ADManager._instance.showVideo(() =>
        {
            PlayerCtrl.Instance.isGod = false;
            if (index == 1)
                addProp(propCardTable.RareCardPool, propItems[index].index);
            else
                addProp(propCardTable.BestCardPool, propItems[index].index);
            ShowSelectUi(index);
        });
    }

    // 看视频，刷新属性选择界面, 编辑器界面也有调用
    public void WatchVideoToRefresh()
    {
        PlayerCtrl.Instance.isGod = true;
        ADManager._instance.showVideo(() =>
        {
            PlayerCtrl.Instance.isGod = false;
            DisPlayPropInfo();
            CheckCoin();
        });
    }

    // 编辑器界面调用，看视频选择增强的属性
    public void WatchVideoToSelect()
    {
        AttributeSelect(AttributeSelectIndex);
    }
}
