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

    public EnemyInfo GetEnemyInfo(EnemyType enemyType)
    {
        EnemyInfo tmpInfo = enemyInfos[0];
        switch (enemyType)
        {
            case EnemyType.迅猛龙:
                tmpInfo = enemyInfos[0];
                break;
        }
        return tmpInfo;
    }

    public Dictionary<string, List<GameObject>> enemyDic = new Dictionary<string, List<GameObject>>();

    public void RecycleEnemy(string path, GameObject obj)
    {
        if (enemyDic.ContainsKey(path)) enemyDic[path].Add(obj);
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
    public float maxHp;
    public float hp;   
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
    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;   
}

