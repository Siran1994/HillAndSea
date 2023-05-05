using UnityEngine;
public class Skill : MonoBehaviour
{
    public GameObject SkillInstance;  
    public SkillType skillType;//技能类型
    public ArmorType armorType;//属性
    public BuffType buffType;//buff类型
    public float SkillCD;
    public bool isFollow = false;
    public SkillDamage[] skillDamages;
    private void Start()
    {        
        SkillInstance.SetActive(false);
        for (int i = 0; i < skillDamages.Length; i++)
        {
            skillDamages[i].armorType = armorType;//设置五行属性
            skillDamages[i].buffType = buffType;//设置Buff类型
        }          
    }
    public void SetFree()
    {
        SkillInstance.SetActive(true);
        if (isFollow)
        {
            TimeManager.Instance.DelayCallBack(SkillCD, delegate { PlayerCtrl.Instance.SkillComplete = true; });
            if (skillType == SkillType.熔岩吐息)
            {
                SkillInstance.transform.parent = FindObjectOfType<PlayerModelCtrl>().AtkPos;
                SkillInstance.transform.localPosition = Vector3.zero;
            }
        }
        else
        {
            SkillInstance.transform.parent = PlayerCtrl.Instance.transform.parent;
            if (skillType == SkillType.龙息 || skillType == SkillType.霜落)
                SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 6f + new Vector3(0, 0.5f, 0);
            else if (skillType == SkillType.龙啸破)
                SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 4f + new Vector3(0, 4, 0);
            else if (skillType == SkillType.冰霜刺击)
                SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward + new Vector3(0, 0.5f, 0);
            else
                SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 2 + new Vector3(0, 0.5f, 0);

            if (skillType == SkillType.震地 || skillType == SkillType.爆裂溅)
            {
            }
            else
                SkillInstance.transform.localRotation = PlayerCtrl.Instance.transform.localRotation;
            // SkillInstance.transform.localScale = Vector3.one;
            if (skillType == SkillType.火凤燎原)
                SkillInstance.transform.localScale = Vector3.one * 0.5f;
        }
        TimeManager.Instance.DelayCallBack(SkillCD, delegate
        {
            if (isDes)
                return;
            PlayerCtrl.Instance.isGod = false;
            SkillInstance.SetActive(false);
            SkillInstance.transform.SetParent(transform);            
        });
    }

    bool isDes = false;
    private void OnDestroy()
    {
        isDes = true;
        Destroy(SkillInstance);
    }
}
