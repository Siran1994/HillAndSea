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

    public GameObject SetBuff<T>(BuffType buffType, T target)//上Buff
    {
        GameObject buffGo = null;
        //var buffInfo = buffInfos[(int)buffType];//buff信息
        //if (target.GetType() == typeof(EnemyAi))
        //{
        //    EnemyAi info = target as EnemyAi;
        //    buffGo = Instantiate(buffInfo.buffPrefab, info.EffectPos);
        //    buffGo.transform.localPosition += new Vector3(0, 0.5f, 0);
        //    buffGo.transform.localScale = Vector3.one * 1f;
        //    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); info.buffGo = null; });
        //    BuffDamage(info, buffInfo);
        //}
        //if (target.GetType() == typeof(BossAI))
        //{
        //    BossAI info = target as BossAI;
        //    buffGo = Instantiate(buffInfo.buffPrefab, info.EffectPos);
        //    buffGo.transform.localPosition += new Vector3(0, 1f, 0);
        //    buffGo.transform.localScale = Vector3.one * 2f;
        //    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); info.buffGo = null; });
        //    BuffDamage(info, buffInfo);
        //}
        //if (target.GetType() == typeof(PlayerModelCtrl))
        //{
        //    PlayerModelCtrl info = target as PlayerModelCtrl;
        //    buffGo = Instantiate(buffInfo.buffPrefab, info.EffectPos);
        //    buffGo.transform.localPosition += new Vector3(0, 1f, 0);
        //    buffGo.transform.localScale = Vector3.one * 2f;
        //    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); info.buffGo = null; });
        //    BuffDamage(info, buffInfo);
        //}
        return buffGo;
    }

    void BuffDamage<T>(T target, BuffInfo buffInfo)//buff伤害
    {
        if (target.GetType() == typeof(EnemyAi))
        {
            EnemyAi info = target as EnemyAi;
            Observable.Interval(TimeSpan.FromSeconds(buffInfo.gapTime))
                  .Take((int)(buffInfo.lastTime / buffInfo.gapTime))
                  .Subscribe(_ =>
                  {
                      float damage = buffInfo.damageRate;
                      if (info.currentEnemyInfo.hp <= 0)
                          return;                      
                      (info as EnemyAi).UpdateEnemyHp(damage);
                      HUDText.Instance.Add("- "
                          + damage,
                          info.transform.position, AniType.Damage, 0, buffInfo.armorType);
                  });
        }
        if (target.GetType() == typeof(BossAI))
        {
            BossAI info = target as BossAI;
            Observable.Interval(TimeSpan.FromSeconds(buffInfo.gapTime))
                  .Take((int)(buffInfo.lastTime / buffInfo.gapTime))
                  .Subscribe(_ =>
                  {
                      float damage = buffInfo.damageRate;
                      if (info.currentEnemyInfo.hp <= 0)
                          return;
                      (info as BossAI).UpdateEnemyHp(damage);
                      HUDText.Instance.Add("- "
                          + damage,
                          info.transform.position, AniType.Damage, 0, buffInfo.armorType);
                  });
        }
        if (target.GetType() == typeof(PlayerModelCtrl))
        {           
            PlayerModelCtrl info = target as PlayerModelCtrl;         
            Observable.Interval(TimeSpan.FromSeconds(buffInfo.gapTime))
                  .Take((int)(buffInfo.lastTime / buffInfo.gapTime))
                  .Subscribe(_ =>
                  {
                      if (LevelMgr.Instance.playerTable.hp <= 0 || PlayerCtrl.Instance.isDie || PlayerCtrl.Instance.isGod)
                          return;
                      float damage = buffInfo.damageRate;
                      LevelMgr.Instance.playerTable.hp -= (int)damage;
                      if (LevelMgr.Instance.playerTable.hp <= 0)
                      {
                          LevelMgr.Instance.playerTable.hp = 0;
                          PlayerCtrl.Instance.Die();
                      }                         
                      Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息                                      
                      HUDText.Instance.Add("- "
                          + damage,
                          info.transform.position, AniType.Damage, 0, buffInfo.armorType);
                  });
        }
    }
    void BuffSpecialAffect<T>(T target, BuffInfo buffInfo)//buff其他影响
    {
        if (target.GetType() == typeof(EnemyAi))
        {
            EnemyAi info = target as EnemyAi;
        }
        if (target.GetType() == typeof(BossAI))
        {
            BossAI info = target as BossAI;
        }
        if (target.GetType() == typeof(PlayerModelCtrl))
        {
            PlayerModelCtrl info = target as PlayerModelCtrl;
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
    public ArmorType armorType;//伤害类型
    public float damageRate;//伤害比例
    public float gapTime;//间隔时间
    public float lastTime;//持续时间   
    public bool CanOperate;//是否可以操作
}