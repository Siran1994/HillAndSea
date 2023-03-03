using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create SkillTable", fileName = "SkillTable")]
[Serializable]
public class SkillTable : ScriptableObject
{
    public SkillInfo[] skillInfos;
    public SkillInfo GetSkillInfoById(SkillType _skillType)
    {
        for (int i = 0; i < skillInfos.Length; i++)
        {
            if (skillInfos[i].skillType == _skillType)
            {
                return skillInfos[i];
            }
        }
        return skillInfos[0];
    }
}

[Serializable]
public struct SkillInfo
{
    public SkillType skillType;//技能类型
    public BuffType buffType;//buff类型
    public GameObject skillPrefab;//技能    
    [ShowAssetPreview(64, 64)]
    public Sprite skillIcon;//技能图标   
    public string skillDesc;//技能描述
    public float skillCd;//技能CD 
    public int Count;
}
