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
        HeadProtrait.sprite = DataManager.Instance.playerTable.headPortrait;
        nameText.text = DataManager.Instance.playerTable.monsterName;
        lvText.text = DataManager.Instance.playerTable.lv + "级";
        switch (DataManager.Instance.playerTable.classInfo)
        {
            case "幼兽":
                classText.color = Color.white;
                break;
            case "猛兽":
                classText.color = new Color(0.5425863f, 0.8396226f, 0.6316972f, 1);
                break;
            case "荒兽":
                classText.color = new Color(0.4392157f, 0.6705883f, 0.8f, 1);
                break;
            case "幻兽":
                classText.color = new Color(0.5215687f, 0.4f, 0.8039216f, 1);
                break;
            case "神兽":
                classText.color = new Color(0.8784314f, 0.4784314f, 0.1215686f, 1);
                break;
            case "真灵":
                classText.color = Color.red;
                break;
        }
        if (DataManager.Instance.playerTable.lv > 60)
            classText.text = "神明";
        else
            classText.text = DataManager.Instance.playerTable.classInfo;

        hpText.text = "生命:  <color=#925858>" + DataManager.Instance.playerTable.hp + " </color>";
        hpReceiveText.text = "生命恢复:  <color=#925858>" + (int)(DataManager.Instance.playerTable.maxHp * 0.15f) + " </color>";
        atkText.text = "攻击:  <color=#925858>" + DataManager.Instance.playerTable.atkValue + " </color>";
        defText.text = "防御:  <color=#925858>" + DataManager.Instance.playerTable.def + " </color>";
        runSpeedText.text = "移动速度:  <color=#925858>" + DataManager.Instance.playerTable.runSpeed + " </color>";
        criticalRateText.text = "暴击:  <color=#925858>" + 0 + " %</color>";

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
            (int)(DataManager.Instance.playerTable.maxHp * 0.7f
            + DataManager.Instance.playerTable.atkValue * 0.9f
            + DataManager.Instance.playerTable.def * 1) + "</b>";

    }
}
