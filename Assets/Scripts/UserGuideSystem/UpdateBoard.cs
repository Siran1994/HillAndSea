using DG.Tweening;
using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class UpdateBoard : MonoBehaviour
{
    public Text title;
    public Text content;
    public Button UpdateBoardCloseBtn;
    void Start()
    {
        UpdateBoardCloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            PlayerPrefs.SetInt(DataManager.Instance.otherSetting.BoardKey, 1);
            transform.DOScale(Vector3.zero, 0.3f)
            .OnComplete(delegate
            {
                DestroyImmediate(gameObject);
            });
        });

        if (PlayerPrefs.GetInt(DataManager.Instance.otherSetting.BoardKey, 0) == 0)
            gameObject.SetActive(true);
        else
            gameObject.SetActive(false);

        DateTime currentDateTime = DateTime.Now;
        StringBuilder sb = new StringBuilder();
        sb.Append("更新公告(");
        sb.Append(currentDateTime.Year);
        sb.Append(".");
        sb.Append(currentDateTime.Month);
        sb.Append(".");
        sb.Append(currentDateTime.Day);
        sb.Append(")");
        title.text = sb.ToString();

        StringBuilder sb1 = new StringBuilder();
        int i = 1;
        sb1.Append(i + ".<color=#ff2b2b>新增角色属性面板:</color>点击头像可查看当前属性。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>新增龙爪可击败功能:</color>击败龙爪可随机掉落物品道具。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>天降神蛋功能优化改版:</color>由血量计算改为次数计算。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>任务系统优化调整:</color>完成任务,可以获取丰富的任务奖励。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>Boss挑战优化改版</color>:前期升级也可重复挑战。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>朱厌,蛊雕,厉诡,怒熊</color>动作优化调整,体验优化。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>玩家属性成长更新至99级</color>请尽情挑战。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>玩家攻击频率,判定优化调整</color>,手感优化。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>游戏性能优化</color>体验更流畅。\n"); i++;
        sb1.Append(i + ".游戏系统数据平衡性优化,游玩更有趣味性。\n"); i++;
        sb1.Append(i + ".若干BUG修复。");

        content.text = sb1.ToString();
    }    
}
