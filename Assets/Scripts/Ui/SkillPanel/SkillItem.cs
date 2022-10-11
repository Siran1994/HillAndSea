using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SkillItem : MonoBehaviour
{
    public Text skillName;
    public Image skillIcon;
    public Text skillLv;
    public Button EquipBtn;
    public Text skillDesc;

    public Image EquipBtnImg;
    public Sprite Equip, Equiped;
    public Text EquipBtnText;

    public Button AdUnLockBtn;
    public Text AdDescText;
    public int adCount;
    public int totalLockNum;
    public GameObject SkillInstance;   
    public float SkillCD;

    public Image ItemBg;
    public Sprite UnlockSprite, LockSprite;

    // 非Taptap版本的二级弹窗
    public GameObject SkillSelectPopup;
    public Button OkayBtn;
    public static string tempSkillName;

    public void Start()
    {
        EquipBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(27);           
            PlayerPrefs.SetString("CurrentSkillName", skillName.text);
            Messenger.Broadcast("ChangeSkill", SkillInstance);
            PlayerTable.Instance.skillCD = SkillCD;
            Debug.Log("当前更换技能CD是" + PlayerTable.Instance.skillCD);

            transform.DOScale(1.2f, 0.2f);
            transform.DOScale(1f, 0.2f).SetDelay(0.2f).OnComplete(delegate 
            {
                GameManager.Instance.SkillselectPanel.transform.DOScale(Vector3.zero, 0.3f)
                .OnComplete(delegate
                {
                    GameManager.Instance.SkillselectPanel.SetActive(false);
                });
            });     

            EquipBtnText.text = "已装备";
            EquipBtnImg.sprite = Equiped;           
        });

        AdUnLockBtn.onClick.AddListener(delegate
        {
            if (ADManager._instance.isNotTapTap)
            {
                SkillSelectPopup.SetActive(true);
                tempSkillName = skillName.text;
                ADManager._instance.showInsertDelay(0.8f, 19);
            }
            else
            {
                UnlockSkillRecall();
            }
        });

        OkayBtn.onClick.AddListener(delegate
        {
            UnlockSkillRecall();
        });
    }

    private void UnlockSkill()
    {
        Debug.Log("当前要解锁的技能是" + skillName.text);
        AdUnLockBtn.gameObject.SetActive(false);
        PlayerPrefs.SetString(skillName.text, skillName.text);
        Messenger.Broadcast("RefreshSkillList");
    }

    // 视频回调奖励，观看视频解锁技能
    public void UnlockSkillRecall()
    {
        // 因为在 SkillItem 里面调用视频回调，会让所有的 SkillItem 个体都调用一次
        // 所以要先判断调用该方法的技能名字是否和点击的按钮一样
        if (ADManager._instance.isNotTapTap)
        {
            if (skillName.text != tempSkillName)
            {
                return;
            }
        }
        // 观看视频，记录看视频次数
        PlayerCtrl.Instance.isGod = true;
        ADManager._instance.showVideo(() =>
        {
            PlayerCtrl.Instance.isGod = false;
            adCount++;
            string skillAdCount = "";
            skillAdCount = skillName.text + "_skill";
            Debug.Log("当前解锁的技能名字是: "+ skillName.text);
            PlayerPrefs.SetInt(skillAdCount, adCount);
            Messenger.Broadcast("RefreshSkillList");
            // 满足次数要求后，解锁技能
            if (adCount == totalLockNum)
            {
                UnlockSkill();
            }
        });
    }

}
