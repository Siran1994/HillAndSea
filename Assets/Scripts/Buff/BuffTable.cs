using NaughtyAttributes;
using System;
using UnityEngine;
using UniRx;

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

    public GameObject SetBuff(BuffType buffType, BaseAi baseAi)//上Buff
    {
        var info = baseAi;
        var buffInfo = buffInfos[(int)buffType];
        Debug.Log(baseAi.tag);     
        GameObject buffGo = Instantiate(buffInfo.buffPrefab, info.transform);
        buffGo.transform.localPosition += new Vector3(0, 1f, 0);
        buffGo.transform.localScale = Vector3.one * 2f;
        TimeManager.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); info.buffGo = null; });
        BuffDamage(info, buffInfo);        
        return buffGo;
    }

    void BuffDamage(BaseAi info, BuffInfo buffInfo)//buff伤害
    {
        Observable.Interval(TimeSpan.FromSeconds(buffInfo.gapTime))
                  .Where(_ => info.buffGo != null)
                  .Subscribe(_ =>
                  {
                      float damage = 400;
                      if (info.currentEnemyInfo.hp <= 0)
                          return;
                      if (info.CompareTag("Enemy"))
                          (info as EnemyAi).UpdateEnemyHp(damage);
                      else
                          (info as BossAI).UpdateEnemyHp(damage);

                      HUDText.Instance.Add("- "
                          + (int)(damage * SkillDamage.GetDamageRate(buffInfo.armorType, info.currentEnemyInfo.armorType)),
                          info.transform.position, AniType.Damage, 0, buffInfo.armorType);
                  });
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