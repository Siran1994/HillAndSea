using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create PropCardTable", fileName = "PropCardTable")]
[Serializable]
public class PropCardTable : ScriptableObject
{   
    [Header("∆’Õ® Ù–‘ø®≈∆ø‚")]
    public CardInfo[] NorCardPool;

    [Header("œ°”– Ù–‘ø®≈∆ø‚")]
    public CardInfo[] RareCardPool;

    [Header("…Ò∆˜ Ù–‘ø®≈∆ø‚")]
    public CardInfo[] BestCardPool;
}

[Serializable]
public struct CardInfo
{
    public string cardName;
    [ShowAssetPreview(64, 64)]
    public Sprite cardIcon;//ººƒ‹Õº±Í
    public string cardDesc;
    public QualityType cardType;
    public float addAtk;
    public float addDef;
    public float addHpMax;
    public float addVolume;
    public float addSkillDamage;
    public float reduceSkillCD;
    public float addMoveSpeed;
    public float addSkillLv;    
}

public class PropData
{
    public static float addSpeed
    {
        get
        {
            return PlayerPrefs.GetFloat("addSpeed", 0);
        }
        set
        {
            PlayerPrefs.SetFloat("addSpeed", value);
            PlayerPrefs.Save();
        }
    }
    public static float reduceSkillCD
    {
        get
        {
            return PlayerPrefs.GetFloat("reduceSkillCD", 0);
        }
        set
        {
            PlayerPrefs.SetFloat("reduceSkillCD", value);
            PlayerPrefs.Save();
        }
    }
}