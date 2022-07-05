using System;
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu(menuName = "Create EggTable", fileName = "EggTable")]
[Serializable]
public class EggTable : ScriptableObject
{
    private static EggTable instance;
    public static EggTable Instance
    {
        get
        {
            if (instance == null)
            {
                EggTable EggTable = (EggTable)Resources.Load("EggTable");
                instance = EggTable;
            }
            return instance;
        }
    }

    public EggInfo[] eggInfos;

    public EggInfo GetEggInfo(EggType eggType)
    {
        EggInfo tmpInfo = eggInfos[0];
        switch (eggType)
        {
            case EggType.»Ä¹ÅÈÛÑÒµ°:
                tmpInfo = eggInfos[0];
                break;
            case EggType.ºìÁ«»ðÁúµ°:
                tmpInfo = eggInfos[1];
                break;
            case EggType.½ðìÍ÷ë¼×µ°:
                tmpInfo = eggInfos[2];
                break;
            case EggType.ÐþÚ¤ËÄ¼«µ°:
                tmpInfo = eggInfos[3];
                break;
            case EggType.»ÃÄ§ËøÐÄµ°:
                tmpInfo = eggInfos[4];
                break;              
        }
        return tmpInfo;
    }
}

[Serializable]
public struct EggInfo
{
    public EggType eggType;
    public string name;
    [ShowAssetPreview]
    public Sprite sprite;
    [ShowAssetPreview]
    public GameObject prefab;
}