using NaughtyAttributes;
using System;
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

    [Header("掉落蛋种")]
    [SerializeField]
    public EggInfo[] eggInfos;

    public EggInfo GetEggInfo(EggType eggType)
    {
        return eggInfos[(int)eggType];
    }

    public int RY_Count
    {
        get { return PlayerPrefs.GetInt("RY_Count", 0); }
        set { PlayerPrefs.SetInt("RY_Count", value); PlayerPrefs.Save(); }
    }
    public int XM_Count
    {
        get { return PlayerPrefs.GetInt("XM_Count", 0); }
        set { PlayerPrefs.SetInt("XM_Count", value); PlayerPrefs.Save(); }
    }
    public int LJ_Count
    {
        get { return PlayerPrefs.GetInt("LJ_Count", 0); }
        set { PlayerPrefs.SetInt("LJ_Count", value); PlayerPrefs.Save(); }
    }
    public int HL_Count
    {
        get { return PlayerPrefs.GetInt("HL_Count", 0); }
        set { PlayerPrefs.SetInt("HL_Count", value); PlayerPrefs.Save(); }
    }
}
[Serializable]
public struct EggInfo
{
    public EggType eggType;//类型
    public QualityType qualityType;
    public string name;   //名字   
    public string describe;//描述   
    public float hatchTime;//孵化时间
    public int eggPrice;//蛋价格
    [ShowAssetPreview(64, 64)]
    public Sprite EggIcon;//蛋头像
    [ShowAssetPreview(64, 64)]
    public Sprite EggSmallIcon;//蛋小头像
    [ShowAssetPreview(64, 64)]
    public GameObject prefab;//模型
    public ClipInfo[] clipInfos;    
}

[Serializable]
public struct ClipInfo
{
    public MonsterId monsterId;
    [ShowAssetPreview(32, 32)]
    public Sprite clipIcon;//怪物碎片图标
    public QualityType qualityType;//碎片品质
    public int clipPrice;//碎片价值
    public string clipName;//碎片名称
    public int MaxCount;
    public int GetClipCount(string _clipname)
    {
        return PlayerPrefs.GetInt(_clipname, 0);
    }
    public void SetClipCount(string _clipname, int num = 0)
    {
        PlayerPrefs.SetInt(clipName, PlayerPrefs.GetInt(_clipname, 0) + num); PlayerPrefs.Save();
    }
}