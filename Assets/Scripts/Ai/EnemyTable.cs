using NaughtyAttributes;
using System;
using UnityEngine;


public enum EnemyType
{   
    Z_Velociraptor = 0,//迅猛龙
}

public enum EnemyAtkType
{
    DoNo,
    ActiveAtk,
    PassiveAtk
}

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

    public GameObject GetEnemy(EnemyType enemyType,Vector3 pos, EnemyBorn enemyBorn)
    {        
        GameObject enemy = null;
        EnemyAi enemyAI = null;
        switch (enemyType)
        {
            case EnemyType.Z_Velociraptor:
                enemy = Instantiate(enemyInfos[0].prefab, pos, Quaternion.identity);
                enemy.transform.parent = GameObject.Find("EnemyList").transform;
                enemy.SetActive(true);
                enemyAI = enemy.GetComponent<EnemyAi>();
                enemyAI.InitData(pos);
                enemyAI.enemyBornCtr = enemyBorn;
                break;
            default:
                break;
        }
        return enemy;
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
    public float walkSpeed;//巡逻速度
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



    //һ�ι��������˺�=�������߹�����-�ܻ��߷�������*��������* ����ֵ
}

