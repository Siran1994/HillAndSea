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
    public float HatchSpeed = 0.15f;
    [Header("玩家进阶速度")]
    public float BigUpSpeed = 0.25f;
    [Header("巨龙出现时间")]
    public float BossComing = 30f;
    [Header("玩家攻击间隔")]
    public float AtkSpeed = 1;
    [Header("玩家吞噬速度秒")]
    public float EatSpeed = 1f;
    [Header("玩家加速")]
    public float Speed = 6f;
    [Header("音乐音量")]
    public float BgmVolume = 0.7f;
    [Header("音效音量")]
    public float SoundVolume = 0.5f;
    [Header("背景故事")]
    public string[] Stories;
    [Header("提示语")]
    public string[] Tips;

}
