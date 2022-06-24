using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Create EffectTable", fileName = "EffectTable")]
[Serializable]
public class EffectTable : ScriptableObject
{
    private static EffectTable instance;
    public static EffectTable Instance
    {
        get
        {
            if (instance == null)
            {
                EffectTable EffectTable = (EffectTable)Resources.Load("EffectTable");
                instance = EffectTable;
            }
            return instance;
        }
    }

    public EffectInfo[] Effects;


    public GameObject GetEffect(EffectType effectType)
    {
        GameObject tmp = null;
        switch (effectType)
        {
            case EffectType.Blood:
                tmp = Effects[0].prefab;
                break;
            case EffectType.HatchEgg:
                tmp = Effects[1].prefab;
                break;
            case EffectType.LvUp:
                tmp = Effects[2].prefab;
                break;
            case EffectType.BigUping:
                tmp = Effects[3].prefab;
                break;
            case EffectType.BigUpOver:
                tmp = Effects[4].prefab;
                break;            
        }       
        return tmp;
    }

    public Dictionary<EffectType, List<GameObject>> effectDic = new Dictionary<EffectType, List<GameObject>>();
    public void RecycleEffect(EffectType effectType, GameObject obj)
    {
        obj.transform.SetParent(GameObject.Find("EffectList").transform);
        obj.SetActive(false);
        effectDic[effectType].Add(obj);
    }
}
[Serializable]
public struct EffectInfo
{
    public EffectType effectType;
    public GameObject prefab;
}