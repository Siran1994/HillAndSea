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
            PlayerPrefs.SetInt(DataManager.Instance.BoardKey, 1);
            transform.DOScale(Vector3.zero, 0.3f)
            .OnComplete(delegate
            {
                DestroyImmediate(gameObject);
            });
        });

        if (PlayerPrefs.GetInt(DataManager.Instance.BoardKey, 0) == 0)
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
        sb1.Append(i + ".<color=#ff2b2b>山海经地图场景美术全新升级:</color>原大世界地图优化改版升级。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>新增若干主题场景:</color>推出主题场景,玩法更加丰富,敬请游玩。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>新增场景事件系统:</color>每个地图场景都有不同的事件发生哦。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>新增五行属性系统:</color>金木水火土相生相克。\n"); i++;       
        sb1.Append(i + ".<color=#ff2b2b>新增Buff系统:</color>Boss,技能等攻击会产生Buff效果。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>新增若干怪物:</color>食人花,旱魃,金刚琉璃,增长天王,白泽,旱魃。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>新增龙爪可击败功能:</color>击败龙爪可随机掉落物品道具。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>新增若干地图可交互道具:</color>快去地图中找寻并拾取吧。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>精英怪系统优化调整</color>新增若干精英怪,请前去挑战吧。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>属性卡牌系统优化调整</color>属性成长更加合理。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>天降神蛋功能优化调整:</color>由血量计算改为次数计算。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>任务系统优化调整:</color>完成任务,可以获取丰富的任务奖励。\n"); i++;
        sb1.Append(i + ".<color=#ff2b2b>Boss挑战优化改版</color>:前期升级也可重复挑战。\n"); i++;       
        sb1.Append(i + ".<color=#ff2b2b>玩家属性成长更新至99级</color>请尽情升级挑战。\n"); i++;         
        sb1.Append(i + ".<color=#ff2b2b>游戏性能优化</color>体验更流畅。\n"); i++;
        sb1.Append(i + ".游戏系统数据平衡性优化,游玩更有趣味性。\n"); i++;
        sb1.Append(i + ".若干BUG修复。");
        content.text = sb1.ToString();
    }    
}
