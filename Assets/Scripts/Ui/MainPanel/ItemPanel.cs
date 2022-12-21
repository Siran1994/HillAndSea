using UnityEngine;
using UnityEngine.UI;

public class ItemPanel : MonoBehaviour
{
    public Image itemIcon;
    public Text itmeName;
    public Text itmeDesc;

    public Button GetBtn;

    public Sprite[] sprites;

    public Sprite GetIcon(ItemType itemType)
    {
        return sprites[(int)itemType];
    }
}
