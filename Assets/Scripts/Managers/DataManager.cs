using UnityEngine;

public class DataManager : MonoSigleton<DataManager>
{
    [Header("玩家数据库")]
    public PlayerTable playerTable;
    [Header("怪物数据库")]
    public EnemyTable enemyTable;
    [Header("神魔战场数据库")]
    public GDModeData gDModeData;
    [Header("项目设置数据库")]
    public OtherSetting otherSetting;
    [Header("异兽蛋数据库")]
    public EggTable eggTable;

    new void Awake()
    {
        base.Awake();
    }
}
