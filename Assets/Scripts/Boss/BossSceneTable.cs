using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create BossSceneTable", fileName = "BossSceneTable")]
[Serializable]
public class BossSceneTable : ScriptableObject
{
    private static BossSceneTable instance;
    public static BossSceneTable Instance
    {
        get
        {
            if (instance == null)
            {
                BossSceneTable BossSceneTable = (BossSceneTable)Resources.Load("BossSceneTable");
                instance = BossSceneTable;
            }
            return instance;
        }
    }

    public BossSceneInfo[] bossSceneInfos;

    public BossSceneInfo GetBossSceneInfo(BossSceneType bossSceneType)
    {
        BossSceneInfo tmpInfo = bossSceneInfos[0];

        switch (bossSceneType)
        {
            case BossSceneType.»Æ½ðÉ³Ä®:
                tmpInfo = bossSceneInfos[0];
                break;
            case BossSceneType.¿õÒ°É­ÁÖ:
                tmpInfo = bossSceneInfos[1];
                break;
            case BossSceneType.Ñ×ÈÈµØÓü:
                tmpInfo = bossSceneInfos[2];
                break;           
        }

        return tmpInfo;
    }
}

[Serializable]
public struct BossSceneInfo
{
    public BossSceneType bossSceneType;
    [ShowAssetPreview]
    public GameObject prefab;
}
