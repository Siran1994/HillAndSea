using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using Tangzx.ABSystem;
using UnityEngine;
using Random = UnityEngine.Random;

public class DropManager : MonoBehaviour
{
    public static DropManager Instance;
    [Header("是否开启掉落系统")]
    public bool isEnableDropSystem = false;
    [Header("普通模式是否开启掉落系统")]
    public bool isEnableNorMode = true;

    public float HpBuffRate = 0.35f;
    public float DefBuffRate = 0.2f;
    public float AtkBuffRate = 0.2f;
    public float HeartBuffRate = 0.25f;

    private void Awake()
    {
        Instance = this;
    }
    public List<EggDropItem> eggDropList = new List<EggDropItem>();
    public List<DropItem> dropItmeList = new List<DropItem>();
    public SkillTable skillTable;   

    #region 蛋掉落
    //概率掉落
    public void EggDropOut(Vector3 pos, List<float> rateList)
    {
        if (isEnableDropSystem)
            StartCoroutine(DropOut(pos, rateList));
    }
    IEnumerator DropOut(Vector3 pos, List<float> rateList)
    {
        for (int i = 0; i < eggDropList.Count; i++)
        {
            float tmpRate = Random.Range(0, 100) * 0.01f;
            Debug.Log("当前概率是: " + tmpRate);
            if (tmpRate <= rateList[i])
                CreateEgg(eggDropList[i].eggType, pos);
            yield return new WaitForSeconds(0.1f);
        }
    }
    //固定掉落
    public void EggDropOut(Vector3 pos, int EggIndex, float rate = 1)
    {
        if (isEnableDropSystem)
            DropOut(pos, EggIndex, rate);
    }
    void DropOut(Vector3 pos, int EggIndex, float rate)
    {
        float tmpRate = Random.Range(0, 100) * 0.01f;
        Debug.Log("当前概率是: " + tmpRate);
        if (tmpRate <= rate)
            CreateEgg(eggDropList[EggIndex].eggType, pos);
    }
    void CreateEgg(EggType eggType, Vector3 pos)
    {
        AssetBundleManager.Instance.CreatePrefab("DropItem." + DataManager.Instance.eggTable.GetEggInfo(eggType).Eggname, (GameObject go) =>
        {
             go.transform.position = pos;
             go.transform.localRotation = Quaternion.identity;
             go.transform.localScale = Vector3.zero;
             switch (eggType)
             {
                 case EggType.熔岩蛋:
                     go.name = "熔岩蛋";
                     break;
                 case EggType.玄冥蛋:
                     go.name = "玄冥蛋";
                     break;
                 case EggType.鳞甲蛋:
                     go.name = "鳞甲蛋";
                     break;
                 case EggType.火龙蛋:
                     go.name = "火龙蛋";
                     break;
                 case EggType.碧炎蛋:
                     go.name = "碧炎蛋";
                     break;
                 case EggType.结晶蛋:
                     go.name = "结晶蛋";
                     break;
             }
             #region 吃鸡模式
             if (GameManager.Instance.isGodWarMode)
                 go.transform.DOScale(Vector3.one * 40, 0.3f);
             else
                 go.transform.DOScale(Vector3.one * 10, 0.3f);
             #endregion

             go.transform.position = pos + new Vector3(Random.Range(-2f, 2f), 1f, Random.Range(-2f, 2f));
             Destroy(go, 30);
         });
    }
    #endregion

    #region 技能和Buff掉落
    public void DropItemOut(Vector3 pos)
    {
        if (isEnableDropSystem)
            StartCoroutine(ItemDropOut(pos));
    }
    IEnumerator ItemDropOut(Vector3 pos)
    {
        for (int i = 0; i < dropItmeList.Count; i++)
        {
            float tmpRate = Random.Range(0, 100) * 0.01f;
            Debug.Log("当前概率是: " + tmpRate);
            if (tmpRate <= dropItmeList[i].rate)
            {
                switch (dropItmeList[i].dropType)
                {                   
                    case DropType.技能://技能掉落 
                        CreateItem(DropType.技能, "DropItem.Skill", pos);
                        break;
                    case DropType.Buff://Buff掉落   
                        float buffRate = Random.Range(0, 100) * 0.01f;
                        if (buffRate > 0 && buffRate <= 0.36f)
                            CreateItem(DropType.Buff, "DropItem.Hp", pos);
                        else if (buffRate > 0.36 && buffRate <= 0.58f)
                            CreateItem(DropType.Buff, "DropItem.Def", pos);
                        else if (buffRate > 0.58f && buffRate <= 0.8f)
                            CreateItem(DropType.Buff, "DropItem.Atk", pos);
                        else
                            CreateItem(DropType.Buff, "DropItem.Heart", pos);
                        break;                    
                }
            }                
            yield return new WaitForSeconds(0.1f);
        }
    }
    void CreateItem(DropType dropType, string prefabName, Vector3 pos)
    {
        AssetBundleManager.Instance.CreatePrefab(prefabName, (GameObject go) =>
         {           
             go.transform.localPosition= pos;
             go.transform.localRotation = Quaternion.identity;
             go.GetComponent<Drop>().dropType = dropType;
             if (dropType == DropType.技能)
                 go.GetComponent<Drop>().CurrentSkillInfo = skillTable.skillInfos[Random.Range(23, skillTable.skillInfos.Length)];
             go.transform.localScale = Vector3.zero;
             #region 吃鸡模式
             if (GameManager.Instance.isGodWarMode)
                 go.transform.DOScale(Vector3.one * 4, 0.3f);
             else
                 go.transform.DOScale(Vector3.one * 1.5f, 0.3f);
             #endregion
             go.transform.position = pos + new Vector3(Random.Range(-5f, 5f), 1f, Random.Range(-5f, 5f));
             Destroy(go, 30);
         });       
    }
    #endregion
}

[Serializable]
public class EggDropItem
{
    public EggType eggType;   
}

[Serializable]
public class DropItem
{
    public DropType dropType;
    public float rate;//概率
}
