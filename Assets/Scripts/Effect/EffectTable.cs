using System;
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

    public GameObject GetEffect(int index)
    {        
        return Effects[index].prefab;
    }
    
}
[Serializable]
public struct EffectInfo
{    
    public GameObject prefab;
}