using DG.Tweening;
using NaughtyAttributes;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

public class DropManager : MonoBehaviour
{
    public static DropManager Instance;
    [Header("是否开启掉落系统")]
    public bool isEnableDropSystem = false;
    [Header("普通模式是否开启掉落系统")]
    public bool isEnableNorMode = true;
    private void Awake()
    {
        Instance = this;
    }
    public List<EggDropItem> eggDropList = new List<EggDropItem>();
    public List<DropItem> dropItmeList = new List<DropItem>();
    public SkillTable skillTable;

    [ShowAssetPreview(64, 64)]
    public GameObject DropItemPrefab;
    [ShowAssetPreview(64, 64)]
    public Sprite[] buffIcon;

    public GameObject DropEffect;
    public SkillInfo CurrentSkillInfo;
    public Sprite CurrentSprite;

    #region 蛋掉落
    public void EggDropOut(Vector3 pos)
    {
        if (isEnableDropSystem)
            StartCoroutine(DropOut(pos));
    }
    IEnumerator DropOut(Vector3 pos)
    {
        for (int i = 0; i < eggDropList.Count; i++)
        {
            float tmpRate = Random.Range(0, 100) * 0.01f;
            Debug.Log("当前概率是: " + tmpRate);
            if (tmpRate <= eggDropList[i].rate)
                CreateEgg(eggDropList[i].eggType, pos);
            yield return new WaitForSeconds(0.1f);
        }
    }

    void CreateEgg(EggType eggType, Vector3 pos)
    {
        var go = Instantiate(
                        EggTable.Instance.GetEggInfo(eggType).prefab,
                        pos,
                        Quaternion.identity);
        go.transform.localScale = Vector3.zero;
        go.transform.DOScale(Vector3.one * 10, 0.3f);
        go.transform.position = pos + new Vector3(Random.Range(-2f, 2f), 1f, Random.Range(-2f, 2f));
        Destroy(go, 15);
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
                        CurrentSkillInfo = skillTable.skillInfos[Random.Range(0, skillTable.skillInfos.Length)];
                        CreateItem(DropType.技能, CurrentSkillInfo.skillIcon, pos);
                        break;
                    case DropType.Buff://Buff掉落
                        CurrentSprite = buffIcon[Random.Range(0, buffIcon.Length)];
                        CreateItem(DropType.Buff, CurrentSprite, pos);
                        break;                    
                }
            }                
            yield return new WaitForSeconds(0.1f);
        }
    }
    void CreateItem(DropType dropType, Sprite sprite, Vector3 pos)
    {
        var go = Instantiate(
                        DropItemPrefab,
                        pos,
                        Quaternion.identity);
        go.GetComponent<Drop>().DropIcon.sprite = sprite;
        go.GetComponent<Drop>().dropType = dropType;
        go.transform.localScale = Vector3.zero;
        #region 吃鸡模式
        if (GameManager.Instance.isGodWarMode)
            go.transform.DOScale(Vector3.one * 15, 0.3f);
        else
            go.transform.DOScale(Vector3.one * 5, 0.3f);
        #endregion

        go.transform.position = pos + new Vector3(Random.Range(-2f, 2f), 1f, Random.Range(-2f, 2f));
        Destroy(go, 15);
    }
    #endregion
}

[Serializable]
public class EggDropItem
{
    public EggType eggType;
    public float rate;//概率
}

[Serializable]
public class DropItem
{
    public DropType dropType;
    public float rate;//概率
}
