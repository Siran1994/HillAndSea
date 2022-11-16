using System;
using UnityEngine;


[CreateAssetMenu(menuName = "Create GDModeData", fileName = "GDModeData")]
[Serializable]
public class GDModeData : ScriptableObject
{
    private static GDModeData instance;
    public static GDModeData Instance
    {
        get
        {
            if (instance == null)
            {
                GDModeData GDModeData = (GDModeData)Resources.Load("GDModeData");
                instance = GDModeData;
            }
            return instance;
        }
    }      

    [Header("玩家攻击力")]
    public float Atk;   

    [Header("玩家血量")]
    public float Hp;

    [Header("玩家防御")]
    public float Def;

    [Header("玩家最大血量")]
    public float MaxHp;   

    [Header("怪物攻击力")]
    public float m_Atk;

    [Header("Boss攻击力")]
    public float b_Atk;

    [Header("怪物血量")]
    public float m_Hp;

    [Header("怪物最大血量")]
    public float m_MaxHp;       

    [Header("玩家技能伤害倍率")]
    public float SkillDamageRate;

    [Header("怪物移动速度")]
    public float walkSpeed;

    [Header("玩家跑步速度")]
    public float runSpeed;

    [Header("怪物跑步速度")]
    public float MonsterRunSpeed; 

    [Header("怪物体型倍数")]
    public float EnemyVolumeCount;

    [Header("敌人领地范围")]
    public int EnemyLordCircle;

    [Header("敌人安全范围")]
    public float EnemySafeArea;

    [Header("敌人攻击范围")]
    public float EnemyAtkDis;    

    [Header("相机距离")]
    public float CameDis;
    [Header("相机高度")]
    public float ShoulderOffset;
    [Header("相机差距")]
    public float ArmOffset;

    [Header("道具刷新时间")]
    public float AutoDropTime;

    [Header("buff持续时间")]
    public float BuffTime;

    [Header("血量上限加成")]
    public float addMaxHp;

    [Header("血量加成")]
    public float addHp;

    [Header("防御加成")]
    public float addDef;

    [Header("攻击加成")]
    public float addAtk;

    public void InitData()
    {
        Atk = 2800;
        Hp = 20000f;
        Def = 0;
        MaxHp = 20000f;
        m_Atk = 2300f;
        b_Atk = 1000f;
        m_Hp = 20000f;
        m_MaxHp = 20000f;
        SkillDamageRate = 1.3f;
        walkSpeed = 20f;
        runSpeed = 30f;
        MonsterRunSpeed = 30f;
        EnemyVolumeCount = 4;
        EnemyLordCircle = 250;
        EnemySafeArea = 100;
        EnemyAtkDis = 300;
        CameDis = 25;
        ShoulderOffset = 14f;
        ArmOffset = 8f;
        AutoDropTime = 60f;
        BuffTime = 30;
        addHp = 8000f;
        addDef = 500f;
        addAtk = 600f;
        addMaxHp = 1000f;
    } 
}
