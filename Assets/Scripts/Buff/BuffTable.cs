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

    public GameObject SetBuff<T>(BuffType buffType, T target)//ÉÏBuff
    {
        if (buffType == BuffType.None)
            return null;
        GameObject buffGo = null;
        var buffInfo = buffInfos[(int)buffType];//buffÐÅÏ¢
        if (target.GetType() == typeof(EnemyAi))//¸øµÐÈËÉÏBuff
        {
            EnemyAi info = target as EnemyAi;
            buffGo = Instantiate(buffInfo.buffPrefab);
            if (buffType == BuffType.»Ø¸´ || buffType == BuffType.¿ñ±©)
                buffGo.transform.parent = FindObjectOfType<PlayerModelCtrl>().EffectPos;
            else
                buffGo.transform.parent = info.EffectPos;
            buffGo.transform.localPosition = Vector3.zero;
            buffGo.transform.localPosition += new Vector3(0, 0.5f, 0);
            buffGo.transform.localScale = Vector3.one * 2f;
            switch (buffType)
            {
                case BuffType.Ñ£ÔÎ:
                    BuffSpecialAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.damageOrOtherEffects[GetIndex()], delegate { Destroy(buffGo); buffGo = null; });
                    break;
                case BuffType.ÐéÈõ:
                case BuffType.³Ù»º:
                case BuffType.»Ø¸´:
                case BuffType.¿ñ±©:
                case BuffType.±ù¶³:
                    Debug.Log(1111111);
                    Debug.Log(buffInfo.lastTime);
                    BuffSpecialAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); buffGo = null; });
                    break;
                case BuffType.ÉÕ×Æ:
                case BuffType.ÖÐ¶¾:
                case BuffType.Á÷Ñª:
                    BuffAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); buffGo = null; });
                    break;
            }
        }
        if (target.GetType() == typeof(BossAI))//¸øBossÉÏBuff
        {
            BossAI info = target as BossAI;
            buffGo = Instantiate(buffInfo.buffPrefab);
            if (buffType == BuffType.»Ø¸´ || buffType == BuffType.¿ñ±©)
                buffGo.transform.parent = FindObjectOfType<PlayerModelCtrl>().EffectPos;
            else
                buffGo.transform.parent = info.EffectPos;
            buffGo.transform.localPosition = Vector3.zero;
            buffGo.transform.localPosition += new Vector3(0, 1f, 0);
            buffGo.transform.localScale = Vector3.one * 3f;
            switch (buffType)
            {
                case BuffType.Ñ£ÔÎ:
                    BuffSpecialAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.damageOrOtherEffects[GetIndex()], delegate { Destroy(buffGo); buffGo = null; });
                    break;
                case BuffType.ÐéÈõ:
                case BuffType.³Ù»º:
                case BuffType.»Ø¸´:
                case BuffType.¿ñ±©:
                case BuffType.±ù¶³:
                    BuffSpecialAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); buffGo = null; });
                    break;
                case BuffType.ÉÕ×Æ:
                case BuffType.ÖÐ¶¾:
                case BuffType.Á÷Ñª:
                    BuffAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); buffGo = null; });
                    break;
            }
        }
        if (target.GetType() == typeof(PlayerModelCtrl))//¸øÍæ¼ÒÉÏBuff
        {
            PlayerModelCtrl info = target as PlayerModelCtrl;
            buffGo = Instantiate(buffInfo.buffPrefab);
            if (buffType != BuffType.»Ø¸´ && buffType != BuffType.¿ñ±©)
                buffGo.transform.parent = info.EffectPos;
            buffGo.transform.localPosition = Vector3.zero;
            buffGo.transform.localPosition += new Vector3(0, 1f, 0);
            buffGo.transform.localScale = Vector3.one * 2f;
            switch (buffType)
            {
                case BuffType.Ñ£ÔÎ:
                    BuffSpecialAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.damageOrOtherEffects[GetIndex()], delegate { Destroy(buffGo); buffGo = null; });
                    break;
                case BuffType.ÐéÈõ:
                case BuffType.³Ù»º:
                case BuffType.»Ø¸´:
                case BuffType.¿ñ±©:
                case BuffType.±ù¶³:
                    BuffSpecialAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); buffGo = null; });
                    break;
                case BuffType.ÉÕ×Æ:
                case BuffType.ÖÐ¶¾:
                case BuffType.Á÷Ñª:
                    BuffAffect(info, buffInfo);
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate { Destroy(buffGo); buffGo = null; });
                    break;
            }
        }
        return buffGo;
    }

    void BuffAffect<T>(T target, BuffInfo buffInfo)//BuffÉËº¦
    {
        if (target.GetType() == typeof(EnemyAi))
        {
            EnemyAi info = target as EnemyAi;
            Observable.Interval(TimeSpan.FromSeconds(buffInfo.gapTime))
                  .Take((int)(buffInfo.lastTime / buffInfo.gapTime))
                  .Subscribe(_ =>
                  {
                      float damage = buffInfo.damageOrOtherEffects[GetIndex()];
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
                      float damage = buffInfo.damageOrOtherEffects[GetIndex()];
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
                      float damage = buffInfo.damageOrOtherEffects[GetIndex()];
                      LevelMgr.Instance.playerTable.hp -= (int)damage;
                      if (LevelMgr.Instance.playerTable.hp <= 0)
                      {
                          LevelMgr.Instance.playerTable.hp = 0;
                          PlayerCtrl.Instance.Die();
                      }                         
                      Messenger.Broadcast("UpdatePlayerHp"); //¸üÐÂÍæ¼ÒÐÅÏ¢                                      
                      HUDText.Instance.Add("- "
                          + damage,
                          info.transform.position, AniType.Damage, 0, buffInfo.armorType);
                  });
        }
    }
    void BuffSpecialAffect<T>(T target, BuffInfo buffInfo)//buffÆäËûÓ°Ïì
    {
        if (target.GetType() == typeof(EnemyAi))
        {
            EnemyAi info = target as EnemyAi;
            switch (buffInfo.buffType)
            {               
                case BuffType.Ñ£ÔÎ:
                    var tmp1 = info.walkSpeed;
                    var tmp2 = info.runSpeed;
                    info.walkSpeed = 0;
                    info.runSpeed = 0;
                    TimeManager.Instance.DelayCallBack(buffInfo.damageOrOtherEffects[GetIndex()], delegate
                     {
                         info.walkSpeed = tmp1;
                         info.runSpeed = tmp2;
                     });
                    break;
                case BuffType.±ù¶³:
                case BuffType.³Ù»º:
                    var tmp3 = info.walkSpeed;
                    var tmp4 = info.runSpeed;
                    var tmp5= info.anim.speed;
                    info.walkSpeed *= 1 - buffInfo.damageOrOtherEffects[GetIndex()];
                    info.runSpeed *= 1 - buffInfo.damageOrOtherEffects[GetIndex()];
                    info.anim.speed *= 1 - buffInfo.damageOrOtherEffects[GetIndex()];                   
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate
                    {
                        info.walkSpeed = tmp3;
                        info.runSpeed = tmp4;
                        info.anim.speed = tmp5;
                    });
                    break;              
                case BuffType.»Ø¸´:
                    Observable.Interval(TimeSpan.FromSeconds(buffInfo.gapTime))
                      .Take((int)(buffInfo.lastTime / buffInfo.gapTime))
                     .Subscribe(_ =>
                     {
                         float damage = buffInfo.damageOrOtherEffects[GetIndex()];
                         if (info.currentEnemyInfo.hp <= 0)
                             return;
                         AddHp((int)buffInfo.damageOrOtherEffects[GetIndex()]);
                     });                   
                    break;              
                case BuffType.ÐéÈõ://-µÐÈË¹¥»÷Á¦
                    var tmp6 = info.currentEnemyInfo.atkValue;
                    info.currentEnemyInfo.atkValue -= (int)buffInfo.damageOrOtherEffects[GetIndex()];
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate
                    {
                        info.currentEnemyInfo.atkValue = tmp6;
                    });
                    break;
                case BuffType.¿ñ±©://+ÒÆËÙºÍ¹¥ËÙ                                    
                    LevelMgr.Instance.playerTable.runSpeed *= 1 + (int)buffInfo.damageOrOtherEffects[GetIndex()];
                    PlayerCtrl.Instance._animator.speed *= 1 + (int)buffInfo.damageOrOtherEffects[GetIndex()];
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate
                    {
                        switch (LevelMgr.Instance.playerTable.stateType)
                        {
                            case StateType.Ó×ÊÞ:                             
                            case StateType.ÃÍÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 6;
                                break;
                            case StateType.»ÄÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 7;
                                break;
                            case StateType.»ÃÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 8;
                                break;
                            case StateType.ÉñÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 9;
                                break;
                            case StateType.ÕæÁé:
                                LevelMgr.Instance.playerTable.runSpeed = 10;
                                break;                           
                        }
                        PlayerCtrl.Instance._animator.speed = 1;
                    });
                    break;
            }
        }
        if (target.GetType() == typeof(BossAI))
        {
            BossAI info = target as BossAI;
            switch (buffInfo.buffType)
            {
                case BuffType.Ñ£ÔÎ:
                    var tmp1 = info.walkSpeed;
                    var tmp2 = info.runSpeed;
                    info.walkSpeed = 0;
                    info.runSpeed = 0;
                    TimeManager.Instance.DelayCallBack(buffInfo.damageOrOtherEffects[GetIndex()], delegate
                    {
                        info.walkSpeed = tmp1;
                        info.runSpeed = tmp2;
                    });
                    break;
                case BuffType.±ù¶³:
                case BuffType.³Ù»º:
                    var tmp3 = info.walkSpeed;
                    var tmp4 = info.runSpeed;
                    var tmp5 = info.anim.speed;
                    info.walkSpeed *= 1 - buffInfo.damageOrOtherEffects[GetIndex()];
                    info.runSpeed *= 1 - buffInfo.damageOrOtherEffects[GetIndex()];
                    info.anim.speed *= 1 - buffInfo.damageOrOtherEffects[GetIndex()];
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate
                    {
                        info.walkSpeed = tmp3;
                        info.runSpeed = tmp4;
                        info.anim.speed = tmp5;
                    });
                    break;
                case BuffType.»Ø¸´:
                    Observable.Interval(TimeSpan.FromSeconds(buffInfo.gapTime))
                       .Take((int)(buffInfo.lastTime / buffInfo.gapTime))
                      .Subscribe(_ =>
                      {
                          float damage = buffInfo.damageOrOtherEffects[GetIndex()];
                          if (info.currentEnemyInfo.hp <= 0)
                              return;
                          AddHp((int)buffInfo.damageOrOtherEffects[GetIndex()]);
                      });
                    break;
                case BuffType.ÐéÈõ://-µÐÈË¹¥»÷Á¦
                    var tmp6 = info.currentEnemyInfo.atkValue;
                    info.currentEnemyInfo.atkValue -= (int)buffInfo.damageOrOtherEffects[GetIndex()];
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate
                    {
                        info.currentEnemyInfo.atkValue = tmp6;
                    });
                    break;
                case BuffType.¿ñ±©://+ÒÆËÙºÍ¹¥ËÙ
                    LevelMgr.Instance.playerTable.runSpeed *= 1 + (int)buffInfo.damageOrOtherEffects[GetIndex()];
                    PlayerCtrl.Instance._animator.speed *= 1 + (int)buffInfo.damageOrOtherEffects[GetIndex()];
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate
                    {
                        switch (LevelMgr.Instance.playerTable.stateType)
                        {
                            case StateType.Ó×ÊÞ:
                            case StateType.ÃÍÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 6;
                                break;
                            case StateType.»ÄÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 7;
                                break;
                            case StateType.»ÃÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 8;
                                break;
                            case StateType.ÉñÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 9;
                                break;
                            case StateType.ÕæÁé:
                                LevelMgr.Instance.playerTable.runSpeed = 10;
                                break;
                        }
                        PlayerCtrl.Instance._animator.speed = 1;
                    });
                    break;
            }
        }
        if (target.GetType() == typeof(PlayerModelCtrl))
        {
            PlayerModelCtrl info = target as PlayerModelCtrl;
            switch (buffInfo.buffType)
            {
                case BuffType.Ñ£ÔÎ:
                    PlayerCtrl.Instance.canMove = false;
                    TimeManager.Instance.DelayCallBack(buffInfo.damageOrOtherEffects[GetIndex()], delegate
                    {
                        PlayerCtrl.Instance.canMove = true;
                    });
                    break;
                case BuffType.±ù¶³:
                case BuffType.³Ù»º:                   
                    PlayerCtrl.Instance.RunSpeed *= 1 - buffInfo.damageOrOtherEffects[GetIndex()];
                    PlayerCtrl.Instance._animator.speed *= 1 - buffInfo.damageOrOtherEffects[GetIndex()];
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate
                    {
                        switch (LevelMgr.Instance.playerTable.stateType)
                        {
                            case StateType.Ó×ÊÞ:
                            case StateType.ÃÍÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 6;
                                break;
                            case StateType.»ÄÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 7;
                                break;
                            case StateType.»ÃÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 8;
                                break;
                            case StateType.ÉñÊÞ:
                                LevelMgr.Instance.playerTable.runSpeed = 9;
                                break;
                            case StateType.ÕæÁé:
                                LevelMgr.Instance.playerTable.runSpeed = 10;
                                break;
                        }
                        PlayerCtrl.Instance._animator.speed = 1;
                    });                   
                    break;
                case BuffType.»Ø¸´:                   
                    break;
                case BuffType.ÐéÈõ:
                    LevelMgr.Instance.playerTable.atkValue -= (int)buffInfo.damageOrOtherEffects[GetIndex()];
                    TimeManager.Instance.DelayCallBack(buffInfo.lastTime, delegate
                    {
                        LevelMgr.Instance.playerTable.atkValue += (int)buffInfo.damageOrOtherEffects[GetIndex()];
                    });
                    break;
                case BuffType.¿ñ±©:                   
                    break;
            }
        }
    }
  
    void AddHp(int addHp)//Ôö¼ÓÑªÁ¿
    {
        Debug.Log("Íæ¼Ò¼ÓÑª!!!");
        HUDText.Instance.Add("<color=green>+" + addHp + "</color>", PlayerCtrl.Instance.transform.position, AniType.Recover);
        if (LevelMgr.Instance.playerTable.hp < LevelMgr.Instance.playerTable.maxHp)
        {
            LevelMgr.Instance.playerTable.hp += addHp;
            if (LevelMgr.Instance.playerTable.hp > LevelMgr.Instance.playerTable.maxHp)
                LevelMgr.Instance.playerTable.hp = LevelMgr.Instance.playerTable.maxHp;
            Messenger.Broadcast("UpdatePlayerHp"); //¸üÐÂÍæ¼ÒÐÅÏ¢
        }
    }
    public int GetIndex()
    {
        int index = 0;        
        if (LevelMgr.Instance.playerTable.lv >= 1 && LevelMgr.Instance.playerTable.lv <= 19)
            index = 0;
        if (LevelMgr.Instance.playerTable.lv >= 20 && LevelMgr.Instance.playerTable.lv <= 29)
            index = 1;
        if (LevelMgr.Instance.playerTable.lv >= 30 && LevelMgr.Instance.playerTable.lv <= 39)
            index = 2;
        if (LevelMgr.Instance.playerTable.lv >= 40 && LevelMgr.Instance.playerTable.lv <= 49)
            index = 3;
        if (LevelMgr.Instance.playerTable.lv >= 50)
            index = 4;
        return index;
    }
}
[Serializable]
public struct BuffInfo
{
    public BuffType buffType;//buffÀàÐÍ
    public GameObject buffPrefab;//buff 
    public ArmorType armorType;//ÉËº¦ÀàÐÍ   
    public float gapTime;
    public float lastTime;
    public float[] damageOrOtherEffects;
}