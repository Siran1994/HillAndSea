using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create EggTable", fileName = "EggTable")]
[Serializable]
public class EggTable : ScriptableObject
{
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
                if (_clipname == eggInfos[i].clipInfos[j].monsterId.ToString())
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
            if (EggName == eggInfos[i].eggType.ToString())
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
                if (eggInfos[i].clipInfos[j].monsterId.ToString() == clipName)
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
   // public int clipPrice;//碎片价值  
    public int MaxCount;//解锁数量  
    public int GetPrice(MonsterId monsterId)//碎片价值  
    {
        int tmp = 0;
        if ((int)monsterId >= 0 && (int)monsterId <= 4)
            tmp = 60;
        if ((int)monsterId >= 5 && (int)monsterId <= 11)
            tmp = 100;
        if ((int)monsterId >= 12 && (int)monsterId <= 18)
            tmp = 160;
        if ((int)monsterId >= 19 && (int)monsterId <= 25)
            tmp = 260;
        if ((int)monsterId >= 26 && (int)monsterId <= 33)
            tmp = 400;
        if ((int)monsterId >= 34 && (int)monsterId <= 45)
            tmp = 520;
        return tmp;
    }
}