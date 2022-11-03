using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create MonsterPool", fileName = "S_Pool")]
[Serializable]
public class MonsterPool : ScriptableObject
{
    [Header("基础属性")]
    public StateType stateType;//阶段   
    public MonsterData[] Monsters;
}

[Serializable]
public class MonsterData
{
    public MonsterId monsterId;//类型
    public QualityType monsterType;//怪物等级
    public string name;   //名字   
    public string describe;//描述    
    public float hp;//初始血量
    public float hpReceiveRate;//恢复速度
    public float atkValue;//攻击力
    public float def;//防御   
    public float runSpeed;//奔跑速度  
    public Vector3 originalScale;//初始比例大小 
    public Vector3 gdModeScale = new Vector3(4, 4, 4);//吃鸡模式比例大小
    public float cameraHight; //相机高度  
    public float cameraDis;//相机距离
    public float cameraOffset;//相机偏移值
    [ShowAssetPreview(64, 64)]
    public Sprite headPortrait;//怪物头像
    [ShowAssetPreview(64, 64)]
    public Sprite BigIcon;//怪物大头
    [ShowAssetPreview(64, 64)]
    public GameObject prefab;//模型
    [ShowAssetPreview(64, 64)]
    public GameObject skill;//技能   
    public string skillDesc;//技能介绍
    public float skillCd;//技能CD 
    public int price;//技能CD 
}

