using UnityEngine;
using UnityEngine.UI;

public class LvTips : MonoBehaviour
{
    public Image Icon;
    public Text title;
    public Text content;
    public Sprite[] sprites;
    public void Start()
    {
        ShowLvTips(PlayerTable.Instance.lv);
    }
    public void ShowLvTips(int lv)
    {
        if (lv >= 0 && lv <= 12)
        {
            title.text = "魔鏖巨蝎";
            content.text = "10级开放";
            Icon.sprite = sprites[0];
        }
        else if (lv >= 13 && lv <= 22)
        {
            title.text = "齐天巨猿";
            content.text = "20级开放";
            Icon.sprite = sprites[1];
        }
        else if (lv >= 23 && lv <= 32)
        {
            title.text = "炼狱魔龙";
            content.text = "30级开放";
            Icon.sprite = sprites[2];
        }
        else if (lv >= 22 && lv <= 42)
        {
            title.text = "噬月巨鲲";
            content.text = "40级开放";
            Icon.sprite = sprites[3];
        }
        else if (lv >= 43 && lv <= 52)
        {
            title.text = "涂山九尾";
            content.text = "50级开放";
            Icon.sprite = sprites[4];
        }
        else if (lv >= 53 && lv <= 57)
        {
            title.text = "神魔战场";
            content.text = "55级开放";
            Icon.sprite = sprites[5];
            if (lv == 55)
                GameManager.Instance.gamePanel.UnLockedTips.ShowUnLockedTips("神魔战场", "副本解锁");
        }
        else
        {
            title.text = "失落天宫";
            content.text = "60级开放";
            Icon.sprite = sprites[6];
            if (lv == 60)
                GameManager.Instance.gamePanel.UnLockedTips.ShowUnLockedTips("失落天宫", "副本解锁");
        }
    }
}
