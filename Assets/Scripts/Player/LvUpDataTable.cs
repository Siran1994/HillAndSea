using System;
using UnityEngine;
[CreateAssetMenu(menuName = "Create LvUpDataTable", fileName = "LvUpDataTable")]
[Serializable]
public class LvUpDataTable : ScriptableObject
{
    [Header("经验值表")]
    public TextAsset ExpTable;
    [Header("异兽属性值表")]
    public LvData[] lvDatas;
    public LvData GetData(MonsterId monsterId)
    {
        //Debug.Log("目标怪物ID是: " + monsterId);       
        for (int i = 0; i < lvDatas.Length; i++)
        {
            if (lvDatas[i].monsterId == monsterId)
            {
               // Debug.Log("读表下标是: " + i);
                return lvDatas[i];
            }               
        }
        return lvDatas[0];
    }
}

[Serializable]
public struct LvData
{
    public MonsterId monsterId;
    public TextAsset Lvdata;
}
