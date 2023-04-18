using UnityEngine;
using UnityEngine.UI;

public class ItemPanel : MonoBehaviour
{
    public Image itemIcon;
    public Text itmeName;
    public Text itmeDesc;
    public Button GetBtn;

    public void ShowItemPanel(bool isShow, Item tmpItem)
    {
        if (isShow)
        {
            itemIcon.sprite = tmpItem.ItemIcon;
            itmeName.text = tmpItem.ItemType.ToString();
            itmeDesc.text = tmpItem.ItemDesc;
            GetBtn.onClick.AddListener(delegate
            {
               
                tmpItem.BeEat();
                switch (tmpItem.ItemType)
                {
                    case ItemType.血龙果:
                        AddHp(200);
                        PlayerPrefs.SetInt("EatXLG", PlayerPrefs.GetInt("EatXLG", 0) + 1);
                        if (PlayerPrefs.GetInt("EatXLG", 0) >= 3)
                            //血龙果任务
                            TaskSystem.Instance.CheckTask(1001, 1);
                        break;
                    case ItemType.龙血灵芝:
                        AddHp(1000);
                        break;
                    case ItemType.荒原仙人掌:
                        AddHp(1500);
                        break;                   
                }
                Destroy(gameObject);
            });
        }
        else
            Destroy(gameObject);
    }

    void AddHp(int addHp)//增加血量
    {
        Debug.Log("玩家加血!!!");
        HUDText.Instance.Add("<color=green>+" + addHp + "</color>", PlayerCtrl.Instance.transform.position, AniType.Recover);
        if (LevelMgr.Instance.playerTable.hp < LevelMgr.Instance.playerTable.maxHp)
        {
            LevelMgr.Instance.playerTable.hp += addHp;
            if (LevelMgr.Instance.playerTable.hp > LevelMgr.Instance.playerTable.maxHp)
                LevelMgr.Instance.playerTable.hp = LevelMgr.Instance.playerTable.maxHp;
            Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
        }
    }
}
