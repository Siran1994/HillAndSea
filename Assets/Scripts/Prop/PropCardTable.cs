using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create PropCardTable", fileName = "PropCardTable")]
[Serializable]
public class PropCardTable : ScriptableObject
{
    private static PropCardTable instance;
    public static PropCardTable Instance
    {
        get
        {
            if (instance == null)
            {
                PropCardTable PropCardTable = (PropCardTable)Resources.Load("PropCardTable");
                instance = PropCardTable;
            }
            return instance;
        }
    }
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
    public string cardDesc;
    public CardType cardType;
    public float addAtk;
    public float addDef;
    public float addHpMax;
    public float addVolume;
    public float addSkillDamage;
    public float reduceSkillCD;
    public float addMoveSpeed;
    public float addSkillLv;
}
