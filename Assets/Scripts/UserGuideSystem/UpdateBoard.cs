using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class UpdateBoard : MonoBehaviour
{
    public Text title;
    public Text content;
    void Start()
    {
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
        sb1.Append("1.<color=#ff2b2b>新增龙爪可击败功能:</color>击败龙爪可随机掉落物品道具。\n");
        sb1.Append("2.<color=#ff2b2b>任务系统优化调整:</color>完成任务,可以获取丰富的任务奖励。\n");
        sb1.Append("3.<color=#ff2b2b>Boss挑战优化改版</color>:前期升级也可重复挑战。\n");        
        sb1.Append("4.<color=#ff2b2b>朱厌,蛊雕,厉诡,怒熊</color>动作优化调整,体验优化。\n");
        sb1.Append("5.<color=#ff2b2b>玩家属性成长更新至99级</color>请尽情挑战。\n");
        sb1.Append("6.<color=#ff2b2b>玩家攻击频率,判定优化调整</color>,手感优化。\n");
        sb1.Append("7.<color=#ff2b2b>游戏性能优化</color>体验更流畅。\n");
        sb1.Append("8.游戏系统数据平衡性优化,游玩更有趣味性。\n");
        sb1.Append("9.若干BUG修复。");

        content.text = sb1.ToString();
    }    
}
