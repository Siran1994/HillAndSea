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
    public GameObject DropEffect;
    private void Awake()
    {
        Instance = this;
    }
    public List<EggDropItem> eggDropList = new List<EggDropItem>();   
    public SkillTable skillTable;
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
                        DataManager.Instance.eggTable.GetEggInfo(eggType).prefab,
                        pos,
                        Quaternion.identity);
        go.transform.localScale = Vector3.zero;
        switch (eggType)
        {
            case EggType.ÈÛÑÒµ°:
                go.name = "ÈÛÑÒµ°";
                break;
            case EggType.ĞşÚ¤µ°:
                go.name = "ĞşÚ¤µ°";
                break;
            case EggType.ÁÛ¼×µ°:
                go.name = "ÁÛ¼×µ°";
                break;
            case EggType.»ğÁúµ°:
                go.name = "»ğÁúµ°";
                break;
            case EggType.±ÌÑ×µ°:
                go.name = "±ÌÑ×µ°";
                break;
            case EggType.½á¾§µ°:
                go.name = "½á¾§µ°";
                break;           
        }
        go.transform.DOScale(Vector3.one * 10, 0.3f);
        go.transform.position = pos + new Vector3(Random.Range(-2f, 2f), 1f, Random.Range(-2f, 2f));
        Destroy(go, 30);
    }
    #endregion   
}

[Serializable]
public class EggDropItem
{
    public EggType eggType;   
}