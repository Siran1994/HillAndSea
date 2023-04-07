using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class RoleInfoPanel : MonoBehaviour
{
    public Button OpenBtn;
    public Button CloseBtn;

    [Header("玩家属性")]
    public Image HeadProtrait;//当前头像
    public Text nameText;//名字
    public Text lvText;//等级
    public Text classText;//位阶
    [Header("基础属性")]
    public Text hpText;//血量
    public Text hpReceiveText;//血量恢复  
    public Text atkText;//攻击力
    public Text defText;//防御力
    public Text runSpeedText;//移动速度
    public Text criticalRateText;//暴击

    [Header("进阶属性")]
    public Text K_AtkText;
    public Text M_AtkText;
    public Text S_AtkText;
    public Text H_AtkText;
    public Text T_AtkText;

    public Text K_DefText;
    public Text M_DefText;
    public Text S_DefText;
    public Text H_DefText;
    public Text T_DefText;

    [Header("战力属性")]
    public Text powerText;
    private void Start()
    {
        OpenBtn.onClick.AddListener(delegate 
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOMoveX(0, 0.5f);
            UpdateRoInfo();
            CloseBtn.gameObject.SetActive(true);
        });
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOMoveX(-820f, 0.5f);
            CloseBtn.gameObject.SetActive(false);
        });

        UpdateRoInfo();
    }

    void UpdateRoInfo()
    {
        HeadProtrait.sprite = LevelMgr.Instance.playerTable.headPortrait;
        nameText.text = LevelMgr.Instance.playerTable.monsterId.ToString();
        lvText.text = LevelMgr.Instance.playerTable.lv + "级";

        GameManager.Instance.gamePanel.SetClassInfo(classText);       

        hpText.text = "生命:  <color=#925858>" + LevelMgr.Instance.playerTable.hp + " </color>";
        hpReceiveText.text = "生命恢复:  <color=#925858>" + (int)(LevelMgr.Instance.playerTable.maxHp * 0.15f) + " </color>";
        atkText.text = "攻击:  <color=#925858>" + LevelMgr.Instance.playerTable.atkValue + " </color>";
        defText.text = "防御:  <color=#925858>" + LevelMgr.Instance.playerTable.def + " </color>";
        runSpeedText.text = "移动速度:  <color=#925858>" + LevelMgr.Instance.playerTable.runSpeed + " </color>";
        criticalRateText.text = "暴击:  <color=#925858>" + PropData.addCritRate * 100 + " %</color>";

        K_AtkText.text = "金攻:  <color=#925858>" + 0 + "</color>";
        M_AtkText.text = "木攻:  <color=#925858>" + 0 + "</color>";
        S_AtkText.text = "水攻:  <color=#925858>" + 0 + "</color>";
        H_AtkText.text = "火攻:  <color=#925858>" + 0 + "</color>";
        T_AtkText.text = "土攻:  <color=#925858>" + 0 + "</color>";

        K_DefText.text = "金抗:  <color=#925858>" + 0 + "</color>";
        M_DefText.text = "木抗:  <color=#925858>" + 0 + "</color>";
        S_DefText.text = "水抗:  <color=#925858>" + 0 + "</color>";
        H_DefText.text = "火抗:  <color=#925858>" + 0 + "</color>";
        T_DefText.text = "土抗:  <color=#925858>" + 0 + "</color>";

        powerText.text = "战斗力:  <b> " +
            (int)(LevelMgr.Instance.playerTable.maxHp * 0.7f
            + LevelMgr.Instance.playerTable.atkValue * 0.9f
            + LevelMgr.Instance.playerTable.def * 1) + "</b>";
    }
}