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
    public int GetEggCount(string _eggname)
    {
        return PlayerPrefs.GetInt(_eggname, 0);
    }
    public void SetEggCount(string _eggname, int num = 0)
    {
        PlayerPrefs.SetInt(_eggname, PlayerPrefs.GetInt(_eggname, 0) + num); PlayerPrefs.Save();
    }
    public int GetClipCount(string _clipname)
    {
        return PlayerPrefs.GetInt(_clipname, 0);
    }
    public void SetClipCount(string _clipname, int num = 0)
    {
        PlayerPrefs.SetInt(_clipname, PlayerPrefs.GetInt(_clipname, 0) + num); PlayerPrefs.Save();
    }
    public int GetClipMaxCountByName(string _clipname)
    {
        for (int i = 0; i < eggInfos.Length; i++)
        {
            for (int j = 0; j < eggInfos[i].clipInfos.Length; j++)
            {                
                if (_clipname == eggInfos[i].clipInfos[j].clipName)
                {
                    return eggInfos[i].clipInfos[j].MaxCount;
                }
            }
        }
        return 0;
    }

    public string GetEggDescByName(string EggName)
    {
        for (int i = 0; i < eggInfos.Length; i++)
        {
            if (EggName == eggInfos[i].name)
            {
                return eggInfos[i].describe;
            }
        }
        return "";
    }
    public ClipInfo GetClipInfoByName(string clipName)
    {
        for (int i = 0; i < eggInfos.Length; i++)
        {
            for (int j = 0; j < eggInfos[i].clipInfos.Length; j++)
            {
                if (eggInfos[i].clipInfos[j].clipName== clipName)
                {
                    return eggInfos[i].clipInfos[j];
                }
            }
        }
        return eggInfos[0].clipInfos[0];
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
public class ClipInfo
{
    public MonsterId monsterId;
    [ShowAssetPreview(32, 32)]
    public Sprite clipIcon;//怪物碎片图标
    public QualityType qualityType;//碎片品质
    public int clipPrice;//碎片价值
    public string clipName;//碎片名称    
    public int MaxCount;//解锁数量     
}