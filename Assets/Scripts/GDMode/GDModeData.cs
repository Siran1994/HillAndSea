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
    public float Atk = 2000f;   

    [Header("玩家血量")]
    public float Hp = 20000f;

    [Header("玩家防御")]
    public float Def = 0;

    [Header("玩家最大血量")]
    public float MaxHp = 20000f;   

    [Header("怪物攻击力")]
    public float m_Atk = 2000f;

    [Header("Boss攻击力")]
    public float b_Atk = 1000f;

    [Header("怪物血量")]
    public float m_Hp = 20000f;

    [Header("怪物最大血量")]
    public float m_MaxHp = 20000f;       

    [Header("玩家技能伤害倍率")]
    public float SkillDamageRate = 1.5f;

    [Header("怪物移动速度")]
    public float walkSpeed = 15f;

    [Header("玩家跑步速度")]
    public float runSpeed = 20f;

    [Header("怪物跑步速度")]
    public float MonsterRunSpeed = 30f; 

    [Header("怪物体型倍数")]
    public float EnemyVolumeCount = 8f;

    [Header("敌人领地范围")]
    public int EnemyLordCircle = 600;

    [Header("敌人安全范围")]
    public float EnemySafeArea = 500f;

    [Header("敌人攻击范围")]
    public float EnemyAtkDis = 100f;    

    [Header("相机距离")]
    public float CameDis = 40f;
    [Header("相机高度")]
    public float ShoulderOffset = 15f;
    [Header("相机差距")]
    public float ArmOffset = 15f;

    [Header("道具刷新时间")]
    public float AutoDropTime = 60f;

    [Header("buff持续时间")]
    public float BuffTime = 15f;

    [Header("血量加成")]
    public float addHp = 500f;

    [Header("防御加成")]
    public float addDef = 500f;

    [Header("攻击加成")]
    public float addAtk = 500f;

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
        walkSpeed = 25f;
        runSpeed = 30f;
        MonsterRunSpeed = 50f;
        EnemyVolumeCount = 7;
        EnemyLordCircle = 300;
        EnemySafeArea = 100;
        EnemyAtkDis = 300;
        CameDis = 50;
        ShoulderOffset = 40;
        ArmOffset = 30f;
        AutoDropTime = 60f;
        BuffTime = 30;
        addHp = 8000f;
        addDef = 500f;
        addAtk = 900f;
    } 
}
