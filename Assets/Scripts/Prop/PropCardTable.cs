using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create PropCardTable", fileName = "PropCardTable")]
[Serializable]
public class PropCardTable : ScriptableObject
{   
    [Header("普通属性卡牌库")]
    public CardInfo[] NorCardPool;

    [Header("稀有属性卡牌库")]
    public CardInfo[] RareCardPool;

    [Header("神器属性卡牌库")]
    public CardInfo[] BestCardPool;
}

[Serializable]
public struct CardInfo
{
    public QualityType cardType;
    public string cardName;
    [ShowAssetPreview(64, 64)]
    public Sprite cardIcon;//技能图标
    public Card[] cards;
}
[Serializable]
public struct Card
{
    public string cardDesc;//描述
    public int addHpMax;//血量上限
    public int addAtk;//攻击
    public int addDef;//防御      
    public float addSkillDamage;//技能伤害
    public float addCritRate; //暴击率
    public float addCritDam; //暴击伤害
    public int price;//价格
}

public class PropData
{
    public static int addAtk//攻击加成
    {
        get { return PlayerPrefs.GetInt("addAtk", 0); }
        set { PlayerPrefs.SetInt("addAtk", value); PlayerPrefs.Save(); }
    }
    public static int addDef//防御加成
    {
        get { return PlayerPrefs.GetInt("addDef", 0); }
        set { PlayerPrefs.SetInt("addDef", value); PlayerPrefs.Save(); }
    }
    public static int addHpMax//血量加成
    {
        get { return PlayerPrefs.GetInt("addHpMax", 0); }
        set { PlayerPrefs.SetInt("addHpMax", value); PlayerPrefs.Save(); }
    }
    public static float addSkillDamage//技能伤害加成
    {
        get { return PlayerPrefs.GetFloat("addSkillDamage", 0); }
        set { PlayerPrefs.SetFloat("addSkillDamage", value); PlayerPrefs.Save(); }
    }  
    public static float addCritRate//暴击率
    {
        get { return PlayerPrefs.GetFloat("addCritRate", 0.15f); }
        set { PlayerPrefs.SetFloat("addCritRate", value); PlayerPrefs.Save(); }
    }
    public static float addCritDam//暴击伤害
    {
        get { return PlayerPrefs.GetFloat("addCritDam", 2.0f); }
        set { PlayerPrefs.SetFloat("addCritDam", value); PlayerPrefs.Save(); }
    }
    public static int deadCount//死亡次数
    {
        get { return PlayerPrefs.GetInt("deadCount", 0); }
        set { PlayerPrefs.SetInt("deadCount", value); PlayerPrefs.Save(); }
    }
}