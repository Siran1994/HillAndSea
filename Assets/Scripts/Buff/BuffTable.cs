using NaughtyAttributes;
using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Create BuffTable", fileName = "BuffTable")]
[Serializable]
public class BuffTable : ScriptableObject
{
    public BuffInfo[] buffInfos;

    public BuffInfo GetSkillInfoById(BuffType _buffType)
    {
        for (int i = 0; i < buffInfos.Length; i++)
        {
            if (buffInfos[i].buffType == _buffType)
            {
                return buffInfos[i];
            }
        }
        return buffInfos[0];
    }

    public void SetBuff(BuffType buffType, BaseAi baseAi)
    {
        var info = baseAi;      
        Debug.Log(baseAi.tag);
        if (baseAi.CompareTag("Enemy"))
            info = baseAi as EnemyAi;
        else
            info = baseAi as BossAI;
        GameObject buffGo = Instantiate(buffInfos[(int)buffType].buffPrefab, info.transform);
        buffGo.transform.localPosition += new Vector3(0, 0.5f, 0);
        switch (buffType)
        {
            case BuffType.烧灼:
                             
                break;
            case BuffType.冰冻:
             
                break;
            case BuffType.眩晕:
              
                break;
            case BuffType.迟缓:
              
                break;
            case BuffType.中毒:
               
                break;
            case BuffType.流血:
                break;
            case BuffType.回复:
                break;
            case BuffType.强盛:
                break;
            case BuffType.虚弱:
                break;
            case BuffType.None:
                break;            
        }
       
    }
}
[Serializable]
public struct BuffInfo
{
    public BuffType buffType;//buff类型
    public GameObject buffPrefab;//buff    
    [ShowAssetPreview(64, 64)]
    public Sprite buffIcon;//buff图标   
    public string buffDesc;//buff描述
    public float gapTime;//间隔时间
    public float lastTime;//持续时间
    public ArmorType armorType;//伤害类型
    public bool CanOperate;
}