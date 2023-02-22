using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create SkillTable", fileName = "SkillTable")]
[Serializable]
public class SkillTable : ScriptableObject
{
    public SkillInfo[] skillInfos;
}

[Serializable]
public struct SkillInfo
{
    //public GameObject skillPrefab;//技能 
    public string prefabName;//技能描述
    public string skillName;//技能描述
    [ShowAssetPreview(64, 64)]
    public Sprite skillIcon;//技能图标   
    public string skillDesc;//技能描述
    public float skillCd;//技能CD 
    public int Count;
}
