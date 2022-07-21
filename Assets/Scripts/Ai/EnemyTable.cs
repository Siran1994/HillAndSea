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
        EnemyInfo tmpInfo = enemyInfos[0];

        switch (enemyType)
        {
            case EnemyType.椰子蟹:
                tmpInfo = enemyInfos[0];
                break;
            case EnemyType.鸡:
                tmpInfo = enemyInfos[1];
                break;
            case EnemyType.渡渡鸟:
                tmpInfo = enemyInfos[2];
                break;
            case EnemyType.兔子:
                tmpInfo = enemyInfos[3];
                break;
            case EnemyType.绵羊:
                tmpInfo = enemyInfos[4];
                break;
            case EnemyType.奶牛:
                tmpInfo = enemyInfos[5];
                break;
            case EnemyType.独角兽:
                tmpInfo = enemyInfos[6];
                break;
            case EnemyType.犀牛:
                tmpInfo = enemyInfos[7];
                break;
            case EnemyType.鳄鱼:
                tmpInfo = enemyInfos[8];
                break;
            case EnemyType.鲨鱼:
                tmpInfo = enemyInfos[9];
                break;
            case EnemyType.独眼巨人:
                tmpInfo = enemyInfos[10];
                break;
            case EnemyType.猛犸:
                tmpInfo = enemyInfos[11];
                break;
            case EnemyType.翼龙:
                tmpInfo = enemyInfos[12];
                break;
            case EnemyType.食草龙:
                tmpInfo = enemyInfos[13];
                break;
            case EnemyType.脊龙:
                tmpInfo = enemyInfos[14];
                break;
            case EnemyType.甲龙:
                tmpInfo = enemyInfos[15];
                break;
            case EnemyType.迅猛龙:
                tmpInfo = enemyInfos[16];
                break;
            case EnemyType.三角龙:
                tmpInfo = enemyInfos[17];
                break;
            case EnemyType.霸王龙:
                tmpInfo = enemyInfos[18];
                break;
            case EnemyType.地龙:
                tmpInfo = enemyInfos[19];
                break;
            case EnemyType.巨蝎:
                tmpInfo = enemyInfos[20];
                break;
            case EnemyType.血猿:
                tmpInfo = enemyInfos[21];
                break;
            case EnemyType.火龙:
                tmpInfo = enemyInfos[22];
                break;
            case EnemyType.仙羊:
                tmpInfo = enemyInfos[23];
                break;
            case EnemyType.麒麟:
                tmpInfo = enemyInfos[24];
                break;
            case EnemyType.荒兽:
                tmpInfo = enemyInfos[25];
                break;
            case EnemyType.螃蟹:
                tmpInfo = enemyInfos[26];
                break;
            case EnemyType.角鹿:
                tmpInfo = enemyInfos[27];
                break;
            case EnemyType.豺狼:
                tmpInfo = enemyInfos[28];
                break;
            case EnemyType.犀渠:
                tmpInfo = enemyInfos[29];
                break;
            case EnemyType.文鳐:
                tmpInfo = enemyInfos[30];
                break;
            case EnemyType.狮鹫:
                tmpInfo = enemyInfos[31];
                break;
            case EnemyType.鸡蛇兽:
                tmpInfo = enemyInfos[32];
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
    [ShowAssetPreview]
    public GameObject prefab;
    [ShowAssetPreview]
    public Sprite headPortrait;   
}

