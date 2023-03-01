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
        return lvDatas[(int)monsterId];
    }
}

[Serializable]
public struct LvData
{
    public MonsterId monsterId;
    public TextAsset Lvdata;
}
