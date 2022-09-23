using UnityEngine;
using System.Collections;
using DG.Tweening;
using System.Collections.Generic;

public class CircleListTest : MonoBehaviour
{
    //列表实例
    public CircleList CircleListInstance;
    //item对象
    public RectTransform Item;
    //Sprite列表，用于初始化item
    public SkillTable skillTable;   

    List<SkillItem> TmpRectList = new List<SkillItem>();
    void Start()
    {
        //StartCoroutine(InitSkillItems());
        InitSkillItems();
    }



    void InitSkillItems()
    {
        for (int i = 0; i < skillTable.skillInfos.Length; i++)       
        {
            var itemInstance = Instantiate(Item);
            itemInstance.SetActive(true);
            var skillItem = itemInstance.GetComponent<SkillItem>();
            skillItem.skillName.text = skillTable.skillInfos[i].skillName;
            skillItem.skillIcon.sprite = skillTable.skillInfos[i].skillIcon;
            skillItem.skillLv.text = "技能等级:" + (PlayerTable.Instance.lv - 10);
            skillItem.skillDesc.text = skillTable.skillInfos[i].skillDesc;
            skillItem.SkillInstance = skillTable.skillInfos[i].skillPrefab;
            skillItem.SkillIcon = skillTable.skillInfos[i].skillIcon;
            skillItem.SkillCD = skillTable.skillInfos[i].skillCd;
            if (PlayerPrefs.HasKey(skillTable.skillInfos[i].skillName))
            {
                if (skillTable.skillInfos[i].skillName == PlayerPrefs.GetString(skillTable.skillInfos[i].skillName))
                {
                    skillItem.AdUnLockBtn.gameObject.SetActive(false);

                    skillItem.EquipBtnText.text = "装备";
                    skillItem.EquipBtnImg.sprite = skillItem.Equip;
                    skillItem.EquipBtn.enabled = true;

                    if (PlayerPrefs.GetString("CurrentSkillName") == skillTable.skillInfos[i].skillName)
                    {
                        skillItem.EquipBtnText.text = "已装备";
                        skillItem.EquipBtnImg.sprite = skillItem.Equiped;
                        skillItem.EquipBtn.enabled = false;                      
                    }
                }               
            }
            else
            {
                skillItem.AdUnLockBtn.gameObject.SetActive(true);
                skillItem.AdDescText.text = "观看解锁视频(" + skillTable.skillInfos[i].Count + "/" + skillTable.skillInfos[i].Count + ")";
            }
            if (skillItem.skillName.text == "潮汐旋击")
            {
                skillItem.EquipBtnText.text = "玄武专属";
                skillItem.EquipBtnImg.sprite = skillItem.Equiped;
                skillItem.EquipBtn.enabled = false;
                skillItem.AdUnLockBtn.gameObject.SetActive(false);
            }

            TmpRectList.Add(skillItem);
            CircleListInstance.AddItem(itemInstance);            
           // yield return new WaitForSeconds(0f);            
        }
        GameManager.Instance.SkillselectPanel.SetActive(false);
    }


    private void OnEnable()
    {
        for (int i = 0; i < TmpRectList.Count; i++)
        {
            if (PlayerPrefs.HasKey(skillTable.skillInfos[i].skillName))
            {
                if (skillTable.skillInfos[i].skillName == PlayerPrefs.GetString(skillTable.skillInfos[i].skillName))
                {
                    TmpRectList[i].AdUnLockBtn.gameObject.SetActive(false);

                    TmpRectList[i].EquipBtnText.text = "装备";
                    TmpRectList[i].EquipBtnImg.sprite = TmpRectList[i].Equip;
                    TmpRectList[i].EquipBtn.enabled = true;

                    if (PlayerPrefs.GetString("CurrentSkillName") == skillTable.skillInfos[i].skillName)
                    {
                        TmpRectList[i].EquipBtnText.text = "已装备";
                        TmpRectList[i].EquipBtnImg.sprite = TmpRectList[i].Equiped;
                        TmpRectList[i].EquipBtn.enabled = false;                      
                    }
                }
            }
            else
            {
                TmpRectList[i].AdUnLockBtn.gameObject.SetActive(true);
                TmpRectList[i].AdDescText.text = "观看解锁视频(" + skillTable.skillInfos[i].Count + "/" + skillTable.skillInfos[i].Count + ")";
            }
        }

        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }

    public void ClosePanel()
    {
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
        PlayerCtrl.Instance.isGod = false;
    }  
}
