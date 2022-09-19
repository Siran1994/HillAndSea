using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create SkillTable", fileName = "SkillTable")]
[Serializable]
public class SkillTable : ScriptableObject
{
    private static SkillTable instance;
    public static SkillTable Instance
    {
        get
        {
            if (instance == null)
            {
                SkillTable SkillTable = (SkillTable)Resources.Load("SkillTable");
                instance = SkillTable;
            }
            return instance;
        }
    }

    public SkillInfo[] skillInfos;

}

[Serializable]
public struct SkillInfo
{    
    public GameObject skillPrefab;//技能 
    [ShowAssetPreview(64, 64)]
    public Sprite skillIcon;//技能图标
    public float skillCd;//技能CD 
}
