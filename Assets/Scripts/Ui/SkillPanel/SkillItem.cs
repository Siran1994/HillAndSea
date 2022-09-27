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

    public void Start()
    {
        EquipBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(27);           
            PlayerPrefs.SetString("CurrentSkillName", skillName.text);
            Messenger.Broadcast("ChangeSkill", SkillInstance);
            PlayerTable.Instance.skillCD = SkillCD;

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
            // 观看视频，记录看视频次数
            ADManager._instance.showVideo(() =>
            {
                adCount++;
                string skillAdCount = skillName.text + "_skill";
                PlayerPrefs.SetInt(skillAdCount, adCount);
                Messenger.Broadcast("RefreshSkillList");
                // 满足次数要求后，解锁技能
                if (adCount == totalLockNum)
                {
                    UnlockSkill();
                }
            });
        });
    }

    private void UnlockSkill()
    {
        Debug.Log("当前要解锁的技能是" + skillName.text);
        AdUnLockBtn.gameObject.SetActive(false);
        PlayerPrefs.SetString(skillName.text, skillName.text);
        Messenger.Broadcast("RefreshSkillList");
    }

}
