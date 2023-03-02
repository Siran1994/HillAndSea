using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create MonsterPool", fileName = "S_Pool")]
[Serializable]
public class MonsterPool : ScriptableObject
{
    [Header("基础属性")]
    public StateType stateType;//阶段
    public float runSpeed;//奔跑速度  
    public MonsterData[] Monsters;
}

[Serializable]
public class MonsterData
{
    public MonsterId monsterId;//类型
    public QualityType monsterType;//怪物等级
    public ArmorType armorType;//怪物属性
    public string name;   //名字   
    public string describe;//描述    
    public int hp;//初始血量 
    public int atkValue;//攻击力
    public int def;//防御  
    public float originalScale = 1f;//初始比例大小 
    public float gdModeScale = 4f;//吃鸡模式比例大小
    public float cameraHight; //相机高度  
    public float cameraDis;//相机距离
    public float cameraOffset;//相机偏移值
    [ShowAssetPreview(32, 32)]
    public Sprite clipIcon;//怪物碎片图标
    [ShowAssetPreview(32, 32)]
    public Sprite headPortrait;//怪物头像
    [ShowAssetPreview(32, 32)]
    public Sprite BigIcon;//怪物大头
    [ShowAssetPreview(32, 32)]
    public Sprite Mask;//怪物    
    [ShowAssetPreview(32, 32)]
    public GameObject prefab;//模型  
    public SkillType skillType;//技能类型

    public GameObject skill;//技能   
    public string skillDesc;//技能介绍
    public float skillCd;//技能CD 


    public int price;//技能价值 
}

