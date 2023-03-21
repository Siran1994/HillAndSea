using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Create OtherSetting", fileName = "OtherSetting")]
[Serializable]
public class OtherSetting : ScriptableObject
{
    private static OtherSetting instance;
    public static OtherSetting Instance
    {
        get
        {
            if (instance == null)
            {
                OtherSetting OtherSetting = (OtherSetting)Resources.Load("OtherSetting");
                instance = OtherSetting;
            }
            return instance;
        }
    }
    [Header("BoardKey")]
    public string BoardKey = "abcdefghijk";
    [Header("相机视野范围")]
    public float CameraDis = 300f;
    [Header("镜头移动灵敏度")]
    public float Sensitivity = 2f;
    [Header("怪物检测距离")]
    public float CanSeeEnemy = 15f;    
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
    public int ScoRefreshTime = 180;
    [Header("血猿副本刷新时间")]
    public int ApeRefreshTime = 240;
    [Header("火龙副本刷新时间")]
    public int DarRefreshTime = 300;
    [Header("巨鲲副本刷新时间")]
    public int KunRefreshTime = 360;
    [Header("九尾副本刷新时间")]
    public int FoxRefreshTime = 420;
    [Header("音乐音量")]
    public float BgmVolume = 0.7f;
    [Header("音效音量")]
    public float SoundVolume = 0.5f;
    [Header("背景故事")]
    public string[] Stories;
    [Header("提示语")]
    public string[] Tips;
    [Header("神蛋掉落概率")]
    public List<float> EggrateList = new List<float>();
}
