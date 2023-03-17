using UnityEngine;
public class Skill : MonoBehaviour
{
    public GameObject SkillInstance;  
    public SkillType skillType;//¼¼ÄÜÀàÐÍ
    public ArmorType armorType;//ÊôÐÔ
    public BuffType buffType;//buffÀàÐÍ
    public float SkillCD;
    public bool isFollow = false;
    public SkillDamage[] skillDamages;
    private void Start()
    {        
        SkillInstance.SetActive(false);
        for (int i = 0; i < skillDamages.Length; i++)
        {
            skillDamages[i].armorType = armorType;//ÉèÖÃÎåÐÐÊôÐÔ
            skillDamages[i].buffType = buffType;//ÉèÖÃBuffÀàÐÍ
        }          
    }
    public void SetFree()
    {
        SkillInstance.SetActive(true);

        #region ³Ô¼¦Ä£Ê½
        if (GameManager.Instance.isGodWarMode)
        {
            if (isFollow)
            {
                TimeManager.Instance.DelayCallBack(SkillCD, delegate { PlayerCtrl.Instance.SkillComplete = true; });
                if (skillType == SkillType.ÈÛÑÒÍÂÏ¢)
                {
                    SkillInstance.transform.parent = FindObjectOfType<PlayerModelCtrl>().AtkPos;
                    SkillInstance.transform.localPosition = Vector3.zero;
                }
            }
            else
            {
                SkillInstance.transform.parent = PlayerCtrl.Instance.transform.parent;
                if (skillType == SkillType.ÁúÏ¢ || skillType == SkillType.ËªÂä)
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 10f + new Vector3(0, 1f, 0);
                else if (skillType == SkillType.ÁúÐ¥ÆÆ)
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 8f + new Vector3(0, 8, 0);
                else if (skillType == SkillType.±ùËª´Ì»÷)
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward + new Vector3(0, 1f, 0);
                else if (skillType == SkillType.ºü»ð)
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 8f + new Vector3(0, 3f, 0);
                else
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 10 + new Vector3(0, 1f, 0);

                if (skillType == SkillType.ÕðµØ || skillType == SkillType.±¬ÁÑ½¦)
                {
                }
                else
                    SkillInstance.transform.localRotation = PlayerCtrl.Instance.transform.localRotation;

                SkillInstance.transform.localScale = Vector3.one * 4f;
                if (skillType == SkillType.»ð·ïÁÇÔ­)
                {
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 5 + new Vector3(0, 1f, 0);
                    SkillInstance.transform.localScale = Vector3.one;
                }
            }
        }
        else
        {
            if (isFollow)
            {
                TimeManager.Instance.DelayCallBack(SkillCD, delegate { PlayerCtrl.Instance.SkillComplete = true; });
                if (skillType == SkillType.ÈÛÑÒÍÂÏ¢)
                {
                    SkillInstance.transform.parent = FindObjectOfType<PlayerModelCtrl>().AtkPos;
                    SkillInstance.transform.localPosition = Vector3.zero;
                }
            }
            else
            {
                SkillInstance.transform.parent = PlayerCtrl.Instance.transform.parent;
                if (skillType == SkillType.ÁúÏ¢ || skillType == SkillType.ËªÂä)
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 6f + new Vector3(0, 0.5f, 0);
                else if (skillType == SkillType.ÁúÐ¥ÆÆ)
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 4f + new Vector3(0, 4, 0);
                else if (skillType == SkillType.±ùËª´Ì»÷)
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward + new Vector3(0, 0.5f, 0);
                else
                    SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 2 + new Vector3(0, 0.5f, 0);

                if (skillType == SkillType.ÕðµØ || skillType == SkillType.±¬ÁÑ½¦)
                {
                }
                else
                    SkillInstance.transform.localRotation = PlayerCtrl.Instance.transform.localRotation;
                // SkillInstance.transform.localScale = Vector3.one;
                if (skillType == SkillType.»ð·ïÁÇÔ­)
                    SkillInstance.transform.localScale = Vector3.one * 0.5f;
            }
        }        
        #endregion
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
