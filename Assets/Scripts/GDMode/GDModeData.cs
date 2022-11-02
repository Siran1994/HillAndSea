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

    [Header("吃鸡模式等级")]
    public int Lv = 1;

    [Header("吃鸡模式攻击力")]
    public float Atk = 2000f;

    [Header("吃鸡模式技能伤害倍率")]
    public float SkillDamageRate = 1.5f;

    [Header("吃鸡模式血量")]
    public float Hp = 20000f;

    [Header("吃鸡模式最大血量")]
    public float MaxHp = 20000f;

    [Header("吃鸡模式防雨")]
    public float Def = 1000f;

    [Header("吃鸡模式移动速度")]
    public float walkSpeed = 15f;

    [Header("吃鸡模式跑步速度")]
    public float runSpeed = 20f;

    [Header("吃鸡模式怪物跑步速度")]
    public float MonsterRunSpeed = 30f;

    [Header("吃鸡模式玩家体型倍数")]
    public float VolumeCount = 4f;

    [Header("吃鸡模式敌人体型倍数")]
    public float EnemyVolumeCount = 8f;

    [Header("吃鸡模式敌人领地范围")]
    public int EnemyLordCircle = 600;

    [Header("吃鸡模式敌人安全范围")]
    public float EnemySafeArea = 500f;

    [Header("吃鸡模式敌人攻击范围")]
    public float EnemyAtkDis = 100f;    

    [Header("吃鸡模式相机距离")]
    public float CameDis = 40f;
    [Header("吃鸡模式相机高度")]
    public float ShoulderOffset = 15f;
    [Header("吃鸡模式相机差距")]
    public float ArmOffset = 15f;

    [Header("吃鸡模式道具刷新时间")]
    public float AutoDropTime = 60f;

    [Header("吃鸡模式buff持续时间")]
    public float BuffTime = 15f;

    [Header("吃鸡模式血量加成")]
    public float addHp = 500f;

    [Header("吃鸡模式防御加成")]
    public float addDef = 500f;

    [Header("吃鸡模式攻击加成")]
    public float addAtk = 500f;
}
