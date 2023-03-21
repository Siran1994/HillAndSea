using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create EnemyTable", fileName = "EnemyTable")]
[Serializable]
public class EnemyTable : ScriptableObject
{
    private static EnemyTable instance;
    public static EnemyTable Instance
    {
        get
        {
            if (instance == null)
            {
                EnemyTable EnemyInfo = (EnemyTable)Resources.Load("EnemyTable");
                instance = EnemyInfo;
            }
            return instance;
        }
    }

    public EnemyInfo[] enemyInfos;

    public EnemyInfo GetEnemyInfo(EnemyType enemyType)
    {        
        return enemyInfos[(int)enemyType];
    }
}

[Serializable]
public struct EnemyInfo
{
    public EnemyType enemyType;
    public ArmorType armorType;//π÷ŒÔ Ù–‘
    public EnemyAtkType enemyAtkType;
    public string aiName;  
    public int lv;
    public float hp;
    public float maxHp;   
    public float atkValue;
    public int def;
    public int exp;   
    public int territorialLimits;
    public int safeDistance;
    public float atkDis;   
    [ShowAssetPreview(32, 32)]
    public Sprite headIcon;
    [ShowAssetPreview(32, 32)]
    public GameObject prefab;
}