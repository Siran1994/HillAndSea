using System;
using UnityEngine;
[CreateAssetMenu(menuName = "Create LvUpDataTable", fileName = "LvUpDataTable")]
[Serializable]
public class LvUpDataTable : ScriptableObject
{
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
