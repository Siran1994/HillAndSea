using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create EggTable", fileName = "EggTable")]
[Serializable]
public class EggTable : ScriptableObject
{
    private static EggTable instance;
    public static EggTable Instance
    {
        get
        {
            if (instance == null)
            {
                EggTable EggTable = (EggTable)Resources.Load("EggTable");
                instance = EggTable;
            }
            return instance;
        }
    }

    [Header("掉落蛋种")]
    [SerializeField]
    public EggInfo[] eggInfos;

    public EggInfo GetEggInfo(EggType eggType)
    {
        return eggInfos[(int)eggType];
    }
}
[Serializable]
public struct EggInfo
{
    public EggType eggType;//类型
    public QualityType monsterType;
    public string name;   //名字   
    public string describe;//描述   
    public float hatchTime;//孵化时间
    [ShowAssetPreview(64, 64)]
    public Sprite headPortrait;//怪物头像
    [ShowAssetPreview(64, 64)]
    public GameObject prefab;//模型
}