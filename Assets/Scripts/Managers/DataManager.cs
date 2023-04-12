using System.Collections.Generic;
using UnityEngine;
public class DataManager : MonoSigleton<DataManager>
{    
    [Header("异兽蛋数据库")]
    public EggTable eggTable;
    [Header("Buff数据库")]
    public BuffTable buffTable;
    [Header("成长属性表")]   
    public LvUpDataTable lvUpDataTable;
    [Header("特效表")]
    public EffectTable effectTable;
    new void Awake()
    {
        base.Awake();        
    }
    //-------------------------项目设置---------------------
    [Header("BoardKey")]
    public string BoardKey = "abcdefghijk";
    [Header("相机视野范围")]
    public float CameraDis = 1000f;
    [Header("镜头移动灵敏度")]
    public float Sensitivity = 3f;
    [Header("怪物检测距离")]
    public float CanSeeEnemy = 20f;
    [Header("玩家孵蛋速度")]
    public float HatchTime = 5f;
    [Header("玩家进阶时间")]
    public float BigUpTime = 2.5f;
    [Header("玩家攻击间隔")]
    public float AtkSpeed = 1;
    [Header("玩家吞噬速度秒")]
    public float EatSpeed = 1f;
    [Header("玩家加速CD")]
    public float SpeedCd = 5f;
    [Header("玩家普通模式加速")]
    public float NorSpeed = 20f;
    [Header("玩家神魔模式加速")]
    public float GdSpeed = 40f;
    [Header("玩家加速恢复CD")]
    public float RecoverSpeed = 5f;
    [Header("经验提升倍率")]
    public float ExpRate = 1.3f;
    [Header("玩家血量恢复倍率")]
    public float PlayerReceiveRate = 0.15f;
    [Header("敌人血量恢复倍率")]
    public float EnemyReceiveRate = 0.1f;
    [Header("龙爪攻击次数")]
    public int DragonFootCount = 10;
    [Header("蛋攻击次数")]
    public int EggMaxCount = 4;
    [Header("巨蝎副本刷新时间")]
    public int ScoRefreshTime = 480;
    [Header("血猿副本刷新时间")]
    public int ApeRefreshTime = 480;
    [Header("火龙副本刷新时间")]
    public int DarRefreshTime = 600;
    [Header("巨鲲副本刷新时间")]
    public int KunRefreshTime = 600;
    [Header("九尾副本刷新时间")]
    public int FoxRefreshTime = 900;
    [Header("神蛋掉落概率")]
    public List<float> EggrateList = new List<float>() { 0.3f, 0.2f, 0.1f, 0.08f, 0.05f, 0.03f };

    //-------------------------神魔战场---------------------
    [Header("玩家攻击力")]
    public int Atk = 3000;
    [Header("玩家血量")]
    public int Hp = 20000;
    [Header("玩家防御")]
    public int Def = 0;
    [Header("玩家最大血量")]
    public int MaxHp = 20000;
    [Header("怪物攻击力")]
    public int m_Atk = 2300;
    [Header("Boss攻击力")]
    public int b_Atk = 1300;
    [Header("怪物血量")]
    public int m_Hp = 20000;
    [Header("怪物最大血量")]
    public int m_MaxHp = 20000;
    [Header("玩家技能伤害倍率")]
    public float SkillDamageRate = 1.3f;
    [Header("怪物移动速度")]
    public float walkSpeed = 20f;
    [Header("玩家跑步速度")]
    public float runSpeed = 30f;
    [Header("怪物跑步速度")]
    public float MonsterRunSpeed = 35f;
    [Header("怪物体型倍数")]
    public float EnemyVolumeCount = 4;
    [Header("敌人领地范围")]
    public int EnemyLordCircle = 300;
    [Header("敌人安全范围")]
    public float EnemySafeArea = 200;
    [Header("敌人攻击范围")]
    public float EnemyAtkDis = 300;
    [Header("相机距离")]
    public float CameDis = 25;
    [Header("相机高度")]
    public float ShoulderOffset = 14;
    [Header("相机差距")]
    public float ArmOffset = 8;
    [Header("道具刷新时间")]
    public float AutoDropTime = 60;
    [Header("血量上限加成")]
    public int addMaxHp = 6000;
    [Header("血量加成")]
    public int addHp = 150;
    [Header("防御加成")]
    public int addDef = 200;
    [Header("攻击加成")]
    public int addAtk = 1000;
    public void InitData()
    {
        Atk = 3000;
        Hp = 20000;
        Def = 0;
        MaxHp = 20000;
        m_Atk = 2300;
        b_Atk = 1300;
        m_Hp = 20000;
        m_MaxHp = 20000;
        SkillDamageRate = 1.3f;
        walkSpeed = 20f;
        runSpeed = 30f;
        MonsterRunSpeed = 35f;
        EnemyVolumeCount = 4;
        EnemyLordCircle = 300;
        EnemySafeArea = 200;
        EnemyAtkDis = 300;
        CameDis = 25;
        ShoulderOffset = 14f;
        ArmOffset = 8f;
        AutoDropTime = 60f;
        addHp = 6000;
        addDef = 150;
        addAtk = 200;
        addMaxHp = 1000;
    }
}
