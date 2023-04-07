using UnityEngine;
public class DataManager : MonoSigleton<DataManager>
{    
    [Header("神魔战场数据库")]
    public GDModeData gDModeData;
    [Header("项目设置数据库")]
    public OtherSetting otherSetting;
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
}
