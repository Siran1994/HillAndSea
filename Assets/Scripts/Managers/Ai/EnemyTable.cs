using NaughtyAttributes;
using System;
using System.Collections.Generic;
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
        Debug.Log("数组的长度是: " + enemyInfos.Length);
        return enemyInfos[(int)enemyType];
    }   
}

[Serializable]
public struct EnemyInfo
{
    public EnemyType enemyType;
    public EnemyAtkType enemyAtkType;
    public string aiName;
    public string describe;
    public int lv;
    public float hp;
    public float maxHp;
    public int hpReceiveRate;
    public float atkValue;
    public float def;
    public float walkSpeed;
    public float runSpeed;
    public float exp;
    public int resetTime;
    public int territorialLimits;
    public int safeDistance;
    public float atkDis;
    public int coin;
    [ShowAssetPreview(32, 32)]
    public GameObject prefab;
}

