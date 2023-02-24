using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class CircleListTest : MonoBehaviour
{
    //列表实例
    public CircleList CircleListInstance;
    //item对象
    public RectTransform Item;   
    // 仅仅用于跳过第一次onEnable的判断
    private bool firstTime = true;

    List<SkillItem> TmpRectList = new List<SkillItem>();
    void Start()
    {
        MusicManager.Instance.PlaySound(29);
        InitSkillItems();
        Messenger.AddListener("RefreshSkillList", delegate
         {
             RefreshSkillList();
         });
    }
    void InitSkillItems()
    {
        for (int i = 0; i < DropManager.Instance.skillTable.skillInfos.Length; i++)       
        {
            var itemInstance = Instantiate(Item);
            itemInstance.SetActive(true);
            var skillItem = itemInstance.GetComponent<SkillItem>();
            skillItem.skillName.text = DropManager.Instance.skillTable.skillInfos[i].skillName;
            skillItem.skillIcon.sprite = DropManager.Instance.skillTable.skillInfos[i].skillIcon;
            skillItem.skillLv.gameObject.SetActive(false);
            // 获得解锁所需要的广告次数
            skillItem.totalLockNum = DropManager.Instance.skillTable.skillInfos[i].Count;
           // skillItem.skillLv.text = "技能等级:" + (DataManager.Instance.playerTable.lv - 10);
            skillItem.skillDesc.text = DropManager.Instance.skillTable.skillInfos[i].skillDesc;
            skillItem.SkillName = DropManager.Instance.skillTable.skillInfos[i].prefabName;          
            skillItem.SkillCD = DropManager.Instance.skillTable.skillInfos[i].skillCd;
            if (PlayerPrefs.HasKey(DropManager.Instance.skillTable.skillInfos[i].skillName))//获得过的技能列表
            {
                if (DropManager.Instance.skillTable.skillInfos[i].skillName == PlayerPrefs.GetString(DropManager.Instance.skillTable.skillInfos[i].skillName))
                {
                    skillItem.AdUnLockBtn.gameObject.SetActive(false);

                    if (PlayerPrefs.GetString("CurrentSkillName") == DropManager.Instance.skillTable.skillInfos[i].skillName)
                    {
                        skillItem.EquipBtnText.text = "已装备";
                        skillItem.EquipBtnImg.sprite = skillItem.Equiped;
                        skillItem.EquipBtn.enabled = false;
                        skillItem.ItemBg.sprite = skillItem.UnlockSprite;
                    }
                    else
                    {
                        skillItem.EquipBtnText.text = "装备";
                        skillItem.EquipBtnImg.sprite = skillItem.Equip;
                        skillItem.EquipBtn.enabled = true;
                        skillItem.ItemBg.sprite = skillItem.UnlockSprite;
                    }
                }               
            }
            else
            {
                skillItem.AdUnLockBtn.gameObject.SetActive(true);
                // 记录观看广告次数
                string skillAdCount = DropManager.Instance.skillTable.skillInfos[i].skillName + "_skill";
                skillItem.AdDescText.text = "观看解锁视频(" + PlayerPrefs.GetInt(skillAdCount) + "/" + DropManager.Instance.skillTable.skillInfos[i].Count + ")";
                skillItem.ItemBg.sprite = skillItem.LockSprite;
            }
            if (skillItem.skillName.text == "潮汐旋击")
            {
                if (DataManager.Instance.playerTable.monsterId == MonsterId.玄武)
                {
                    skillItem.EquipBtnText.text = "装备";
                    skillItem.EquipBtnImg.sprite = skillItem.Equip;
                    skillItem.EquipBtn.enabled = true;
                    skillItem.ItemBg.sprite = skillItem.UnlockSprite;
                }
                else
                {
                    skillItem.AdUnLockBtn.gameObject.SetActive(false);
                    skillItem.EquipBtnText.text = "玄武专属";
                    skillItem.EquipBtnImg.sprite = skillItem.Equiped;
                    skillItem.EquipBtn.enabled = false;
                }                            
            }

            TmpRectList.Add(skillItem);
            CircleListInstance.AddItem(itemInstance);                     
        }
        GameManager.Instance.SkillselectPanel.SetActive(false);
    }


    void RefreshSkillList()
    {
        for (int i = 0; i < TmpRectList.Count; i++)
        {
            if (PlayerPrefs.HasKey(DropManager.Instance.skillTable.skillInfos[i].skillName))
            {
                if (DropManager.Instance.skillTable.skillInfos[i].skillName == PlayerPrefs.GetString(DropManager.Instance.skillTable.skillInfos[i].skillName))
                {
                    TmpRectList[i].AdUnLockBtn.gameObject.SetActive(false);

                    if (PlayerPrefs.GetString("CurrentSkillName") == DropManager.Instance.skillTable.skillInfos[i].skillName)
                    {
                        TmpRectList[i].EquipBtnText.text = "已装备";
                        TmpRectList[i].EquipBtnImg.sprite = TmpRectList[i].Equiped;
                        TmpRectList[i].EquipBtn.enabled = false;
                        TmpRectList[i].ItemBg.sprite = TmpRectList[i].UnlockSprite;
                    }
                    else
                    {
                        TmpRectList[i].EquipBtnText.text = "装备";
                        TmpRectList[i].EquipBtnImg.sprite = TmpRectList[i].Equip;
                        TmpRectList[i].EquipBtn.enabled = true;
                        TmpRectList[i].ItemBg.sprite = TmpRectList[i].UnlockSprite;
                    }
                }
            }
            else
            {
                TmpRectList[i].AdUnLockBtn.gameObject.SetActive(true);
                string skillAdCount = DropManager.Instance.skillTable.skillInfos[i].skillName + "_skill";
                TmpRectList[i].AdDescText.text = "观看解锁视频(" + PlayerPrefs.GetInt(skillAdCount) + "/" + DropManager.Instance.skillTable.skillInfos[i].Count + ")";
                TmpRectList[i].ItemBg.sprite = TmpRectList[i].LockSprite;
            }
            if (TmpRectList[i].skillName.text == "潮汐旋击")
            {
                if (DataManager.Instance.playerTable.monsterId == MonsterId.玄武)
                {
                    TmpRectList[i].EquipBtnText.text = "装备";
                    TmpRectList[i].EquipBtnImg.sprite = TmpRectList[i].Equip;
                    TmpRectList[i].EquipBtn.enabled = true;
                    TmpRectList[i].ItemBg.sprite = TmpRectList[i].UnlockSprite;
                }
                else
                {
                    TmpRectList[i].AdUnLockBtn.gameObject.SetActive(false);
                    TmpRectList[i].EquipBtnText.text = "玄武专属";
                    TmpRectList[i].EquipBtnImg.sprite = TmpRectList[i].Equiped;
                    TmpRectList[i].EquipBtn.enabled = false;
                }
            }
        }
    }

    private void OnEnable()
    {
        PlayerCtrl.Instance.isGod = true;
        RefreshSkillList();
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
        if (ADManager._instance.isNotTapTap && !firstTime)
        {
            ADManager._instance.showInsertDelay(0.8f, 12);
        }
        else
        {
            firstTime = false;
        }
    }
    private void OnDisable()
    {
        PlayerCtrl.Instance.isGod = false;
    }
    public void ClosePanel()
    {
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });        
    }  
}
