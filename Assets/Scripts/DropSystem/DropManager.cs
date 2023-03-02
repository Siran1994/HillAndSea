using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class DropManager : MonoBehaviour
{
    public static DropManager Instance;
    [Header("ÊÇ·ñ¿ªÆôµôÂäÏµÍ³")]
    public bool isEnableDropSystem = false;
    [Header("ÆÕÍ¨Ä£Ê½ÊÇ·ñ¿ªÆôµôÂäÏµÍ³")]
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
    
    public GameObject SkillItemPrefab;    
    public GameObject[] BuffItemPrefab;

    public GameObject DropEffect;
    public GameObject HpEffect;

    #region µ°µôÂä
    //¸ÅÂÊµôÂä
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
            Debug.Log("µ±Ç°¸ÅÂÊÊÇ: " + tmpRate);
            if (tmpRate <= rateList[i])
                CreateEgg(eggDropList[i].eggType, pos);
            yield return new WaitForSeconds(0.1f);
        }
    }
    //¹Ì¶¨µôÂä
    public void EggDropOut(Vector3 pos, int EggIndex, float rate = 1)
    {
        if (isEnableDropSystem)
            DropOut(pos, EggIndex, rate);
    }
    void DropOut(Vector3 pos, int EggIndex, float rate)
    {
        float tmpRate = Random.Range(0, 100) * 0.01f;
        Debug.Log("µ±Ç°¸ÅÂÊÊÇ: " + tmpRate);
        if (tmpRate <= rate)
            CreateEgg(eggDropList[EggIndex].eggType, pos);
    }
    void CreateEgg(EggType eggType, Vector3 pos)
    {
        var go = Instantiate(
                        EggTable.Instance.GetEggInfo(eggType).prefab,
                        pos,
                        Quaternion.identity);
        go.transform.localScale = Vector3.zero;
        switch (eggType)
        {
            case EggType.ÈÛÑÒµ°:
                go.name = "ÈÛÑÒµ°";
                break;
            case EggType.ÐþÚ¤µ°:
                go.name = "ÐþÚ¤µ°";
                break;
            case EggType.ÁÛ¼×µ°:
                go.name = "ÁÛ¼×µ°";
                break;
            case EggType.»ðÁúµ°:
                go.name = "»ðÁúµ°";
                break;
            case EggType.±ÌÑ×µ°:
                go.name = "±ÌÑ×µ°";
                break;
            case EggType.½á¾§µ°:
                go.name = "½á¾§µ°";
                break;           
        }
        #region ³Ô¼¦Ä£Ê½
        if (GameManager.Instance.isGodWarMode)
            go.transform.DOScale(Vector3.one * 40, 0.3f);
        else
            go.transform.DOScale(Vector3.one * 10, 0.3f);
        #endregion

        go.transform.position = pos + new Vector3(Random.Range(-2f, 2f), 1f, Random.Range(-2f, 2f));
        Destroy(go, 30);
    }
    #endregion

    #region ¼¼ÄÜºÍBuffµôÂä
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
            if (tmpRate <= dropItmeList[i].rate)
            {
                switch (dropItmeList[i].dropType)
                {                   
                    case DropType.¼¼ÄÜ://¼¼ÄÜµôÂä                                          
                        CreateItem(DropType.¼¼ÄÜ, SkillItemPrefab, pos);
                        break;
                    case DropType.Buff://BuffµôÂä   
                        float buffRate = Random.Range(0, 100) * 0.01f;
                        if (buffRate > 0 && buffRate <= 0.36f)
                            CreateItem(DropType.Buff, BuffItemPrefab[0], pos);
                        else if (buffRate > 0.36 && buffRate <= 0.58f)
                            CreateItem(DropType.Buff, BuffItemPrefab[1], pos);
                        else if (buffRate > 0.58f && buffRate <= 0.8f)
                            CreateItem(DropType.Buff, BuffItemPrefab[2], pos);
                        else
                            CreateItem(DropType.Buff, BuffItemPrefab[3], pos);
                        break;                    
                }
            }                
            yield return new WaitForSeconds(0.1f);
        }
    }

    SkillType[] skillPool = {
        SkillType.±ùº®Õð,
        SkillType.ÈýÎ¶Õæ»ð,
        SkillType.¶¾ÕÓ,
        SkillType.¹§Ï²·¢²Æ,
        SkillType.ÁúÏ¢,
        SkillType.öïÅôÔ¾,
        SkillType.Ì¤±ùÁÑ±¬,
        SkillType.Ð×¼¬´©´Ì,
        SkillType.±ùËª´Ì»÷,
        SkillType.Ìì»ðÃð,
        SkillType.»ð·ïÁÇÔ­,
        SkillType.ÈÛÑÒ³µ,
        SkillType.ºü»ð,
        SkillType.ÑªÕÓ¶¾Ôó,
        SkillType.ÔÉÐÇ
    };

    void CreateItem(DropType dropType, GameObject dropObj, Vector3 pos)
    {
        var go = Instantiate(
                        dropObj,
                        pos,
                        Quaternion.identity);
        Drop drop = go.GetComponent<Drop>();
        drop.dropType = dropType;
        if (dropType == DropType.¼¼ÄÜ)
            drop.CurrentSkillInfo = skillTable.GetSkillInfoById(skillPool[Random.Range(0, skillPool.Length)]);
        go.transform.localScale = Vector3.zero;
        #region ³Ô¼¦Ä£Ê½
        if (GameManager.Instance.isGodWarMode)
            go.transform.DOScale(Vector3.one * 4, 0.3f);
        else
            go.transform.DOScale(Vector3.one * 1.5f, 0.3f);
        #endregion
        go.transform.position = pos + new Vector3(Random.Range(-5f, 5f), 1f, Random.Range(-5f, 5f));
        Destroy(go, 30);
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
    public float rate;//¸ÅÂÊ
}
