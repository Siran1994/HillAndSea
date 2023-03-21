using UnityEngine;
using UnityEngine.UI;

public class LvTips : MonoBehaviour
{
    public Image Icon;
    public Text title;
    public Text content;
    public Sprite[] sprites;
    public Button BossRoomBtn;
    public void Start()
    {
        ShowLvTips(PlayerTable.Instance.lv);
        BossRoomBtn.onClick.AddListener(delegate
        {
            switch (SceneCtrl.Instance.GetSceneInfo().sceneId)
            {               
                case SceneId.黄金沙漠:
                case SceneId.狂野森林:
                case SceneId.炎热地狱:
                case SceneId.无尽大海:
                case SceneId.青丘之山:
                    TipManager.Instance.ShowMissonTips("请先完成Boss挑战!!!");
                    break;
                default:
                    GameManager.Instance.challengePanel.OpenChallengePanel();
                    break;               
            }           
        });

    }
    public void ShowLvTips(int lv)
    {
        if (lv >= 0 && lv < 12)
        {
            title.text = "魔鏖巨蝎";
            content.text = "10级开放";
            Icon.sprite = sprites[0];
        }
        if (lv >= 12 && lv < 22)
        {
            title.text = "齐天巨猿";
            content.text = "20级开放";
            Icon.sprite = sprites[1];
        }
        if (lv >= 22 && lv < 32)
        {
            title.text = "炼狱魔龙";
            content.text = "30级开放";
            Icon.sprite = sprites[2];
        }
        if (lv >= 32 && lv < 42)
        {
            title.text = "噬月巨鲲";
            content.text = "40级开放";
            Icon.sprite = sprites[3];
        }
        if (lv >= 42 && lv < 52)
        {
            title.text = "涂山九尾";
            content.text = "50级开放";
            Icon.sprite = sprites[4];
        }
        if (lv >= 52 && lv < 60)
        {
            title.text = "神魔战场";
            content.text = "55级开放";
            Icon.sprite = sprites[5];
            if (lv >= 55 && PlayerPrefs.GetInt("GDunLocked", 0) == 0)
            {
                TipManager.Instance.ShowUnLockedTips("神魔战场", "副本解锁");               
                PlayerPrefs.SetInt("GDunLocked", 1);
            }
        }
        if (lv >= 60)
        {
            title.text = "失落天宫";
            content.text = "60级开放";
            Icon.sprite = sprites[6];
            if (lv >= 60 && PlayerPrefs.GetInt("SkyunLocked", 0) == 0)
            {
                TipManager.Instance.ShowUnLockedTips("失落天宫", "副本解锁");               
                PlayerPrefs.SetInt("SkyunLocked", 1);
            }
        }
    } 
}
