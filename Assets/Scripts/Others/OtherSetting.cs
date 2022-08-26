using System;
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
    [Header("玩家升级体积加成")]
    public Vector3 ScaleRate = new Vector3(0.03f, 0.03f, 0.03f);     
    [Header("玩家孵蛋速度")]
    public float HatchTime = 5f;
    [Header("玩家进阶时间")]
    public float BigUpTime = 2.5f;    
    [Header("玩家攻击间隔")]
    public float AtkSpeed = 1;
    [Header("玩家吞噬速度秒")]
    public float EatSpeed = 1f;
    [Header("玩家加速")]
    public float Speed = 6f;
    [Header("玩家加速CD")]
    public float SpeedCd = 5f;
    [Header("玩家加速恢复CD")]
    public float RecoverSpeed = 5f;
    [Header("玩家技能CD")]
    public float SkillCd = 5f;
    [Header("玩家技能恢复CD")]
    public float SkillRecoverSpeed = 5f;
    [Header("经验提示倍率")]
    public float ExpRate = 1.3f;
    [Header("音乐音量")]
    public float BgmVolume = 0.7f;
    [Header("音效音量")]
    public float SoundVolume = 0.5f;
    [Header("背景故事")]
    public string[] Stories;
    [Header("提示语")]
    public string[] Tips;

}
