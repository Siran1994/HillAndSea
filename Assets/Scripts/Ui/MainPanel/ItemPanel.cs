using UnityEngine;
using UnityEngine.UI;

public class ItemPanel : MonoBehaviour
{
    public Image itemIcon;
    public Text itmeName;
    public Text itmeDesc;

    public Button GetBtn;

    public Sprite[] sprites;

    Sprite GetIcon(ItemType itemType)
    {
        return sprites[(int)itemType];
    }

    public void ShowItemPanel(bool isShow, Item tmpItem)
    {
        if (isShow)
        {
            itemIcon.sprite = GetIcon(tmpItem.ItemType);
            itmeName.text = tmpItem.ItemName;
            itmeDesc.text = tmpItem.ItemDesc;
            GetBtn.onClick.AddListener(delegate
            {
               
                tmpItem.BeEat();
                switch (tmpItem.ItemType)
                {
                    case ItemType.血龙果:
                        Debug.Log("玩家加血!!!");
                        HUDText.Instance.Add("<color=green>+" + (int)(PlayerTable.Instance.maxHp * 0.1f) + "</color>", PlayerCtrl.Instance.transform.position, AniType.Recover);
                        if (PlayerTable.Instance.hp < PlayerTable.Instance.maxHp)
                        {
                            PlayerTable.Instance.hp += (int)(PlayerTable.Instance.maxHp * 0.1f);
                            if (PlayerTable.Instance.hp > PlayerTable.Instance.maxHp)
                                PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
                            Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
                        }
                        PlayerPrefs.SetInt("EatXLG", PlayerPrefs.GetInt("EatXLG", 0) + 1);
                        if (PlayerPrefs.GetInt("EatXLG", 0) >= 3)
                            //血龙果任务
                            TaskSystem.Instance.CheckTask(1001, 1);
                        break;
                    case ItemType.雪莲:
                        break;                   
                }
                Destroy(gameObject);
            });
        }
        else
            Destroy(gameObject);
    }
}
