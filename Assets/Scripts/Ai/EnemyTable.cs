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

    public GameObject GetEnemyPrefab(EnemyType enemyType)
    {
        GameObject tmpObj = null;
        switch (enemyType)
        {
            case EnemyType.迅猛龙:
                tmpObj = enemyInfos[0].prefab;
                break;           
        }
        return tmpObj;
    }
}

[Serializable]
public struct EnemyInfo
{  
    public EnemyType enemyType;   
    public EnemyAtkType enemyAtkType; 
    public string name;
    public string describe;
    public int lv;
    public int maxHp;
    public int hp;   
    public int hpReceiveRate;
    public int atkValue;
    public int def;
    public float walkSpeed;
    public int runSpeed;
    public int exp;
    public int resetTime;
    public int territorialLimits;
    public int safeDistance;
    public int atkDis;
    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;   
}

