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
    [Header("音乐音量")]
    public float BgmVolume = 0.7f;
    [Header("音效音量")]
    public float SoundVolume = 0.5f;
    [Header("背景故事")]
    public string[] Stories;
    [Header("提示语")]
    public string[] Tips;
    [Header("神蛋掉落概率")]
    public List<float> EggrateList=new List<float>();
    [Header("巨蟹掉落概率")]
    public List<float> ScorpionrateList = new List<float>();
    [Header("巨猿掉落概率")]
    public List<float> MonkeyrateList = new List<float>();
    [Header("火龙掉落概率")]
    public List<float>  DragonrateList = new List<float>();
    [Header("巨鲲掉落概率")]
    public List<float> IkunrateList = new List<float>();
    [Header("九尾掉落概率")]
    public List<float> FoxrateList = new List<float>();
    [Header("刑天掉落概率")]
    public List<float> SkyHitrateList = new List<float>();
    [Header("树精掉落概率")]
    public List<float> TreeBossrateList = new List<float>();

}
