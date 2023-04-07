using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create EffectTable", fileName = "EffectTable")]
[Serializable]
public class EffectTable : ScriptableObject
{  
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