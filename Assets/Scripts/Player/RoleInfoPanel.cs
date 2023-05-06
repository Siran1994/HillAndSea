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
    public Image RoleQuality;
    [Header("基础属性")]
    public Text hpText;//血量
    public Text hpReceiveText;//血量恢复  
    public Text atkText;//攻击力
    public Text defText;//防御力
    public Text runSpeedText;//移动速度
    public Text criticalRateText;//暴击

    [Header("进阶属性")]
    public Text SkillDamage;
    public Text CritDam;
    public Text AtkSpeed;
    public Text Desc;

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
        SetArmorType(LevelMgr.Instance.playerTable.armorType);

        GameManager.Instance.gamePanel.SetClassInfo(classText);       

        hpText.text = "生命:  <color=#925858>" + LevelMgr.Instance.playerTable.hp + " </color>";
        hpReceiveText.text = "生命恢复:  <color=#925858>" + (int)(LevelMgr.Instance.playerTable.maxHp * 0.15f) + " </color>";
        atkText.text = "攻击:  <color=#925858>" + LevelMgr.Instance.playerTable.atkValue + " </color>";
        defText.text = "防御:  <color=#925858>" + LevelMgr.Instance.playerTable.def + " </color>";
        runSpeedText.text = "移动速度:  <color=#925858>" + LevelMgr.Instance.playerTable.runSpeed + " </color>";
        criticalRateText.text = "暴击:  <color=#925858>" + PropData.addCritRate * 100 + " %</color>";

        SkillDamage.text = "技能攻击力:  <color=#925858>" + PropData.addSkillDamage + "</color>";
        CritDam.text = "暴击伤害:  <color=#925858>" + PropData.addCritDam + "</color>";
        if (PlayerCtrl.Instance._animator)
            AtkSpeed.text = "攻速:  <color=#925858>" + PlayerCtrl.Instance._animator.speed + "</color>";
        else
            AtkSpeed.text = "攻速:  <color=#925858>" + 1 + "</color>";

        Desc.text= "描述:  <color=#925858>" + LevelMgr.Instance.playerTable.describe + "</color>";


        powerText.text = "战斗力:  <b> " +
            (int)(LevelMgr.Instance.playerTable.maxHp * 0.7f
            + LevelMgr.Instance.playerTable.atkValue * 0.9f
            + LevelMgr.Instance.playerTable.def * 1) + "</b>";
    }
    void SetArmorType(ArmorType armorType)
    {
        switch (armorType)
        {
            case ArmorType.金:
                RoleQuality.sprite = GameManager.Instance.bookPanel.qualitys[0];
                break;
            case ArmorType.木:
                RoleQuality.sprite = GameManager.Instance.bookPanel.qualitys[1];
                break;
            case ArmorType.水:
                RoleQuality.sprite = GameManager.Instance.bookPanel.qualitys[2];
                break;
            case ArmorType.火:
                RoleQuality.sprite = GameManager.Instance.bookPanel.qualitys[3];
                break;
            case ArmorType.土:
                RoleQuality.sprite = GameManager.Instance.bookPanel.qualitys[4];
                break;
        }
    }
}