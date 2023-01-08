using UnityEngine;
using cakeslice;
using DG.Tweening;
using System.Collections.Generic;

public class PlayerModelCtrl : MonoBehaviour
{  
    public Transform AtkPos;
    public float AtkRadius = 2.5f;   
    public Skill skill;
    string CurrentSkillName = string.Empty;
    int addArea = 0;
    private void Start()
    {
        //检测玩家技能
        EnablePlayerSkill();

        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {
            if (isGDMode)
            {
                addArea = 30;
                isIn = false;
                PlayerCtrl.Instance.outlineEffect.enabled = false;
                isCanEat = false;
                Messenger.Broadcast("CanEat", false);
                                   
                Messenger.Broadcast("EnableSkill", false, string.Empty, (Sprite)null);               
            }
            else
            {
                addArea = 0;
                if (CurrentSkillName != string.Empty)
                {
                    Destroy(transform.Find(CurrentSkillName).gameObject);
                    CurrentSkillName = string.Empty;
                }
                EnablePlayerSkill();
            }                
        });
        //更换技能
        Messenger.AddListener("ChangeSkill", (GameObject skillInstance) =>
        {           
            if (CurrentSkillName != string.Empty)
            {
                Destroy(transform.Find(CurrentSkillName).gameObject);
                CurrentSkillName = string.Empty;
            }
            var go = Instantiate(skillInstance, transform);            
            skill = go.GetComponent<Skill>();
            go.name = skill.SkillName;
            CurrentSkillName = skill.SkillName;
            Messenger.Broadcast("EnableSkill", true, skill.SkillName, skill.SkillImg);
        });

        #endregion
    }

    void EnablePlayerSkill()//检测玩家技能
    {
        if (PlayerTable.Instance.skill)//有技能
        {
            var go = Instantiate(PlayerTable.Instance.skill, transform);
            skill = go.GetComponent<Skill>();
            go.name = skill.SkillName;
            CurrentSkillName = skill.SkillName;
            PlayerTable.Instance.skillCD = PlayerTable.Instance.skillCd;
            Messenger.Broadcast("EnableSkill", true, skill.SkillName, skill.SkillImg);
            PlayerPrefs.SetString(skill.SkillName, skill.SkillName);
            PlayerPrefs.SetString("CurrentSkillName", skill.SkillName);
        }
        else//无技能
            Messenger.Broadcast("EnableSkill", false, string.Empty, (Sprite)null);
    }

    public void OnDrawGizmos()//攻击范围渲染
    {
        if (PlayerTable.Instance.lv >= 60)
            Gizmos.DrawWireSphere(AtkPos.position, AtkRadius * (1 + (PlayerTable.Instance.lv - 60) * 0.05f) + addArea);
        else
            Gizmos.DrawWireSphere(AtkPos.position, AtkRadius + addArea);
    }

    #region 帧事件

    public void AttackEvent()//玩家开始攻击
    {
        PlaySound(atk);
        Atk(PlayerCtrl.Instance.SetFreeSkill);
        if (isCanEat)
            Eat(PlayerCtrl.Instance.SetFreeSkill);           
    }  
    
    public void AttackOverEvent()//玩家攻击结束
    {
        if (CurrentEgg)
        {
            CurrentEgg.HatchEffect.SetActive(false);
            CurrentEgg.tweenAnimation.DOPause();
        }
        if (GameManager.Instance.isGodWarMode)
            PlayerCtrl.Instance.RunSpeed = GDModeData.Instance.runSpeed;
        else
            PlayerCtrl.Instance.RunSpeed = PlayerTable.Instance.runSpeed;
    }
    public void HurtAnimEvent()//玩家开始受击
    {
        PlaySound(audioHits[Random.Range(0, 3)]);       
        SpeedChangeAni(0.5f);
    }
    public void HurtAnimOverEvent()//玩家受击结束
    {
        if (GameManager.Instance.isGodWarMode)
            PlayerCtrl.Instance.RunSpeed = GDModeData.Instance.runSpeed;
        else
            PlayerCtrl.Instance.RunSpeed = PlayerTable.Instance.runSpeed;
    }
    public void PlayRunSound()
    {
        PlaySound(audioSteps[Random.Range(0, 4)]);
    }
    #endregion
    
     
    bool isFirst = true;
    Egg CurrentEgg;
    Trap CurrentTrap;

    void Atk(bool isSetFreeSkill)//攻击
    {
        if (isSetFreeSkill)
            skill.SetFree();
        else
        {
            Collider[] colliders;
            if (PlayerTable.Instance.lv >= 60)
                colliders = Physics.OverlapSphere(AtkPos.position, AtkRadius * (1 + (PlayerTable.Instance.lv - 60) * 0.05f) + addArea, 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
            else
                colliders = Physics.OverlapSphere(AtkPos.position, AtkRadius, 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
            if (colliders.Length > 0)
            {
                if (!colliders[0].gameObject.activeInHierarchy)
                    return;
                PlaySound(audioHits[Random.Range(0, 3)]);
                SpeedChangeAni(0.5f);               
                FrameFrozen(1f);
                Instantiate(EffectTable.Instance.GetEffect(0), AtkPos.position, Quaternion.identity);
                switch (colliders[0].transform.tag)
                {
                    case "Prop":
                        chaseTarget = colliders[0].gameObject;
                        isFocusEnemy = true;
                        CurrentEgg = colliders[0].transform.GetComponent<Egg>();
                        #region 吃鸡模式
                        if (GameManager.Instance.isGodWarMode)
                        {
                            CurrentEgg.gameObject.layer = 0;
                            CurrentEgg.animator.Play("EggDie");
                            CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                            CurrentEgg.HatchEffect.SetActive(true);
                            CurrentEgg.tweenAnimation.DOPlay();
                            DropManager.Instance.DropItemOut(colliders[0].transform.position);//掉落系统
                            TimeManager.DelayCallBack(0.5f, delegate
                            {
                                colliders[0].gameObject.SetActive(false);
                            });
                        }
                        else
                        {
                            var damage1 = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * 1 * Random.Range(0.85f, 1.15f);
                            if (CurrentEgg.hp <= 0)
                                return;
                            CurrentEgg.hp -= damage1;
                            CurrentEgg.headHPPanel.ShowEnemyInfo(damage1 / CurrentEgg.maxhp);
                            CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                            CurrentEgg.HatchEffect.SetActive(true);
                            CurrentEgg.tweenAnimation.DOPlay();
                            HUDText.Instance.Add("- " + (int)damage1, chaseTarget.transform.position, Color.white, AniType.Damage);
                            if (CurrentEgg.hp <= 0)
                                CurrentEgg.gameObject.layer = LayerMask.NameToLayer("EggDie");
                        }
                        #endregion
                        break;
                    case "Hand":
                        chaseTarget = colliders[0].gameObject;
                        isFocusEnemy = true;
                        CurrentTrap = colliders[0].transform.GetComponent<Trap>();
                        var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * 1 * Random.Range(0.85f, 1.15f);
                        if (CurrentTrap.hp <= 0)
                            return;
                        CurrentTrap.hp -= damage;
                        CurrentTrap.headHPPanel.ShowEnemyInfo(damage / CurrentTrap.maxhp);
                        CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                        HUDText.Instance.Add("- " + (int)damage, chaseTarget.transform.position, Color.white, AniType.Damage);
                        if (CurrentTrap.hp <= 0)
                            CurrentTrap.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                        break;
                    case "Enemy":
                        chaseTarget = colliders[0].gameObject;
                        isFocusEnemy = true;
                        var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                        var damage2 = (GameManager.Instance.isGodWarMode ? GDModeData.Instance.Atk : PlayerTable.Instance.atkValue) * Random.Range(0.85f, 1.15f);
                        if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                            return;
                        if (isFirst)
                        {
                            CurrentEnemy.PlaySound(CurrentEnemy.die);
                            isFirst = false;
                        }
                        CurrentEnemy.UpdateEnemyHp(damage2);
                        CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                        HUDText.Instance.Add("- " + (int)damage2, CurrentEnemy.transform.position, Color.white, AniType.Damage);
                        Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);
                        if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                        {
                            isFirst = true;
                            #region 吃鸡模式
                            if (GameManager.Instance.isGodWarMode)
                            {
                                if (CurrentEnemy.enemyType == EnemyType.刑天)
                                    CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                                else
                                {
                                    Messenger.Broadcast("UpdateCountUi", CurrentEnemy.currentEnemyInfo);
                                    TimeManager.DelayCallBack(1.5f, delegate
                                    {
                                        if (CurrentEnemy.dissolve)
                                        {
                                            CurrentEnemy.dissolve.DoFade(delegate {},
                                            delegate { Destroy(CurrentEnemy.gameObject); });
                                            
                                        }
                                        else
                                            Destroy(CurrentEnemy.gameObject, 1);
                                        
                                        DropManager.Instance.DropItemOut(colliders[0].transform.position);//掉落系统 
                                        TimeManager.DelayCallBack(2f, delegate { Messenger.Broadcast("BornNext"); });
                                    });                                  
                                }
                            }
                            else
                            {
                                if (DropManager.Instance.isEnableNorMode)
                                    DropManager.Instance.DropItemOut(colliders[0].transform.position);//掉落系统
                                if (CurrentEnemy.enemyType == EnemyType.小树精)
                                {
                                    CurrentEnemy.AICollider.enabled = false;
                                    CurrentEnemy.AITrigger.enabled = false;
                                    CurrentEnemy.hpPanel.gameObject.SetActive(false);
                                }
                                else
                                    CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");

                            }
                            #endregion
                        }
                        TimeManager.DelayCallBack(5f, delegate { Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, false); });
                        break;
                    default:
                        for (int i = 0; i < colliders.Length; i++)
                        {
                            if (colliders[i].transform.CompareTag("Boss"))
                            {
                                tmpBossAI = null;
                                if (tmpBossAI == null)
                                    tmpBossAI = colliders[i].transform.GetComponent<BossAI>();
                                var damage3 = PlayerTable.Instance.atkValue * Random.Range(0.85f, 1.15f);
                                if (tmpBossAI.currentEnemyInfo.hp <= 0)
                                    return;
                                tmpBossAI.UpdateEnemyHp(damage3);
                                CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                                HUDText.Instance.Add("- " + (int)damage3, tmpBossAI.transform.position, Color.white, AniType.Damage);
                                Messenger.Broadcast("ShowEnemyInfo", tmpBossAI.currentEnemyInfo, true);
                                if (tmpBossAI.currentEnemyInfo.hp <= 0)
                                    tmpBossAI.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                                return;
                            }
                        }
                        break;
                }              
            }
        }
    }
        
    void Eat(bool isSetFreeSkill)//吞噬
    {
        if (isSetFreeSkill)
            skill.SetFree();
        else
        {
            GameManager.Instance.gamePanel.PlayerEatAni();//播放吞噬动画   
            Collider[] colliders = Physics.OverlapSphere(AtkPos.position, AtkRadius + 5, 1 << LayerMask.NameToLayer("EnemyDie") | 1 << LayerMask.NameToLayer("EggDie"));
            if (colliders.Length > 0)
            {
                if (!colliders[0].gameObject.activeInHierarchy)
                    return;

                switch (colliders[0].transform.tag)
                {
                    case "Prop":
                        GameManager.Instance.EggPopPanelAct();
                        colliders[0].gameObject.transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                        {
                            ADManager._instance.onEvent("eatEgg");
                            Destroy(colliders[0].gameObject);
                        });
                        PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
                        TimeManager.DelayCallBack(1f, delegate
                        {
                            isIn = false;
                            isCanEat = false;
                            PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
                            Messenger.Broadcast("UpdatePlayerExp", (int)(PlayerTable.Instance.lv * 100 * Random.Range(0.8f, 1.2f)));
                        });
                        DropManager.Instance.EggDropOut(colliders[0].gameObject.transform.position, OtherSetting.Instance.EggrateList);//蛋掉落系统   
                        break;
                    case "Enemy":                        
                        var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                        switch (CurrentEnemy.enemyType)//击败天宫四神兽
                        {                           
                            case EnemyType.白虎:
                                Messenger.Broadcast("FourinagesDie", 0);
                                break;
                            case EnemyType.玄武:
                                Messenger.Broadcast("FourinagesDie", 1);
                                break;
                            case EnemyType.朱雀:
                                Messenger.Broadcast("FourinagesDie", 2);
                                break;
                            case EnemyType.青龙:
                                Messenger.Broadcast("FourinagesDie", 3);
                                break;
                        }
                        if (CurrentEnemy.dissolve)
                        {
                            colliders[0].gameObject.transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                            {
                                colliders[0].gameObject.SetActive(false);
                                ShowCoinEffect(CurrentEnemy.transform.position, transform.position, CurrentEnemy.currentEnemyInfo);
                            });
                            CurrentEnemy.dissolve.DoFade(delegate { PlayerCtrl.Instance.outlineEffect.enabled = false; },
                             delegate
                             {
                                 Destroy(CurrentEnemy.OutLineNode.GetComponent<Outline>());
                                 PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
                                 isIn = false;
                                 isCanEat = false;
                             });
                        }
                        else
                        {
                            colliders[0].transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                            {
                                isIn = false;
                                isCanEat = false;
                                colliders[0].gameObject.SetActive(false);
                                ShowCoinEffect(CurrentEnemy.transform.position, transform.position, CurrentEnemy.currentEnemyInfo);
                            });
                            Destroy(CurrentEnemy.OutLineNode.GetComponent<Outline>());
                            PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
                        }
                        switch (CurrentEnemy.enemyType)
                        {
                            case EnemyType.巨鲲:
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    ADManager._instance.onEvent("defeatFourthBoss");
                                    GameManager.Instance.ShowMissonTips("成功击败<color=#ffff00>噬月巨鲲</color>!");
                                    PlayerPrefs.SetInt("KunIsDead", 1);
                                    GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentEnemy.currentEnemyInfo.enemyType);
                                });
                                break;
                            case EnemyType.九尾:                               
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    GameManager.Instance.ShowMissonTips("成功击败<color=#ffff00>涂山九尾</color>!");
                                    PlayerPrefs.SetInt("FoxIsDead", 1);
                                    GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentEnemy.currentEnemyInfo.enemyType);
                                });
                                break;
                            case EnemyType.刑天:                               
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    GameManager.Instance.ShowMissonTips("成功击败<color=#ffff00>魔兵刑天</color>!");                                   
                                    TimeManager.DelayCallBack(0.5f, delegate
                                    {                                      
                                        CameraCtrl.Instance.Follow.CameraDistance = GDModeData.Instance.CameDis;
                                        CameraCtrl.Instance.Follow.ShoulderOffset.y = GDModeData.Instance.ShoulderOffset;
                                        CameraCtrl.Instance.Arm.m_TrackedObjectOffset.y = GDModeData.Instance.ArmOffset;

                                        PlayerPrefs.SetInt("SkyHitIsDead", 1);                                      
                                        GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentEnemy.currentEnemyInfo.enemyType);
                                    });
                                });
                                break;
                            case EnemyType.人参果树精:                               
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    GameManager.Instance.ShowMissonTips("成功击败<color=#ffff00>万年人参果树精</color>!");
                                    PlayerPrefs.SetInt("TreeBossIsDead", 1);
                                    GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentEnemy.currentEnemyInfo.enemyType);
                                });
                                break;
                        }                       
                        break;
                    case "Boss":
                        var CurrentBoss = colliders[0].transform.GetComponent<BossAI>();
                        CurrentBoss.AITrigger.enabled = false;
                        CurrentBoss.transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                        {
                            ShowCoinEffect(CurrentBoss.transform.position, transform.position, CurrentBoss.currentEnemyInfo);
                        });
                        CurrentBoss.dissolve.DoFade(delegate { PlayerCtrl.Instance.outlineEffect.enabled = false; },
                            delegate
                            {
                                isIn = false;
                                isCanEat = false;
                                CurrentBoss.gameObject.SetActive(false);                                
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
                                    switch (CurrentBoss.enemyType)
                                    {
                                        case EnemyType.巨蝎:                                            
                                            TimeManager.DelayCallBack(1f, delegate
                                            {
                                                ADManager._instance.onEvent("defeatFirstBoss");
                                                GameManager.Instance.ShowMissonTips("成功击败<color=#ffff00>魔鏖巨蝎</color>!");
                                                PlayerPrefs.SetInt("ScoIsDead", 1);
                                                GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentBoss.currentEnemyInfo.enemyType);
                                            });
                                            break;
                                        case EnemyType.血猿:                                           
                                            TimeManager.DelayCallBack(1f, delegate
                                            {
                                                ADManager._instance.onEvent("defeatSecondBoss");
                                                GameManager.Instance.ShowMissonTips("成功击败<color=#ffff00>齐天巨猿</color>!");
                                                PlayerPrefs.SetInt("ApeIsDead", 1);
                                                GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentBoss.currentEnemyInfo.enemyType);
                                            });
                                            break;
                                        case EnemyType.火龙:                                           
                                            TimeManager.DelayCallBack(1f, delegate
                                            {
                                                ADManager._instance.onEvent("defeatThirdBoss");
                                                GameManager.Instance.ShowMissonTips("成功击败<color=#ffff00>炼狱魔龙</color>!");
                                                PlayerPrefs.SetInt("DarIsDead", 1);
                                                GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentBoss.currentEnemyInfo.enemyType);
                                            });
                                            break;
                                    }
                                });
                            });                       
                        break;                   
                }                
            }              
        }
    }

    #region 展示金币特效
    void ShowCoinEffect(Vector3 currentPos, Vector3 targetPos, EnemyInfo enemyInfo)
    {
        if (enemyInfo.enemyType == EnemyType.巨蝎 ||
            enemyInfo.enemyType == EnemyType.血猿 ||
            enemyInfo.enemyType == EnemyType.火龙 ||
            enemyInfo.enemyType == EnemyType.巨鲲 ||
            enemyInfo.enemyType == EnemyType.九尾 ||
            enemyInfo.enemyType == EnemyType.刑天 ||
            enemyInfo.enemyType == EnemyType.人参果树精)
            return;
        var CoinEffect = Instantiate(EffectTable.Instance.GetEffect(16));
        CoinEffect.transform.position = currentPos + Vector3.up;
        TimeManager.DelayCallBack(0.5f, delegate
        {
            CoinEffect.AddComponent<FlyToPlayer>();
            TimeManager.DelayCallBack(1, delegate
            {
                //金币公式
                var TmpCoin = enemyInfo.lv * 5 + 195;
                PlayerTable.Instance.coin += TmpCoin;
                GameManager.Instance.ShowMissonTips("恭喜获得<t=1,1> " + TmpCoin + "个!");
                Messenger.Broadcast("UpdateCoin");
                TimeManager.DelayCallBack(1.5f, delegate
                {
                    PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
                    Messenger.Broadcast("UpdatePlayerExp", enemyInfo.exp);
                });
            });
        });
    }
    #endregion

    #region 减速
    public void SpeedChangeAni(float interval)//减速
    {
        PlayerCtrl.Instance.RunSpeed = 0;
        if (GameManager.Instance.isGodWarMode)
        {
            DOTween.To(() => PlayerCtrl.Instance.RunSpeed, x => PlayerCtrl.Instance.RunSpeed = x, GDModeData.Instance.runSpeed, interval * 2f)
                       .OnComplete(delegate { PlayerCtrl.Instance.RunSpeed = GDModeData.Instance.runSpeed; });
        }
        else
        {
            DOTween.To(() => PlayerCtrl.Instance.RunSpeed, x => PlayerCtrl.Instance.RunSpeed = x, PlayerTable.Instance.runSpeed, interval * 2f)
           .OnComplete(delegate { PlayerCtrl.Instance.RunSpeed = PlayerTable.Instance.runSpeed; });
        }
       
    }
    #endregion

    #region 顿帧
    float ffTimeer, ffTimerTotal;
    public void FrameFrozen(float time)
    {
        ffTimeer = time;
        ffTimerTotal = time;
    }
    private void FixedUpdate()
    {
        if (isFocusEnemy)
            FocusPlayer();
        if (ffTimeer > 0)
        {
            ffTimeer -= Time.deltaTime;
            Time.timeScale = Mathf.Lerp(0.5f, 1f, (1 - (ffTimeer / ffTimerTotal)));
        }
    }
    #endregion

    #region 近战修正
    GameObject chaseTarget = null;
    bool isFocusEnemy = false;
    private void FocusPlayer()
    {
        if (chaseTarget != null)
        {
            Quaternion landRotation = Quaternion.LookRotation(chaseTarget.transform.position - transform.position, Vector3.up);
            PlayerCtrl.Instance.transform.rotation = Quaternion.Slerp(
                PlayerCtrl.Instance.transform.rotation,
                Quaternion.Euler(0, landRotation.eulerAngles.y, 0),
                Time.deltaTime * 20f);

            TimeManager.DelayCallBack(0.1f, delegate
             {
                 chaseTarget = null;
                 isFocusEnemy = false;
             });
        }
    }
    #endregion

    #region 吞噬检测
    bool isIn = false;
    bool isCanEat = false;
    EnemyAi tmpEnemyAi = null;
    BossAI tmpBossAI = null;
    Item TmpItem = null;
    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.layer)
        {
            case 8://LayerMask.NameToLayer("EnemyDie")
                if (other.gameObject.CompareTag("Enemy"))
                {
                    isCanEat = true;
                    tmpEnemyAi = other.gameObject.GetComponent<EnemyAi>();
                    if (tmpEnemyAi.OutLineNode.GetComponent<Outline>() == null)
                        tmpEnemyAi.OutLineNode.AddComponent<Outline>();
                    PlayerCtrl.Instance.outlineEffect.enabled = true;
                    Messenger.Broadcast("CanEat", true);                   
                }
                if (other.gameObject.CompareTag("Boss"))
                {
                    isCanEat = true;
                    tmpBossAI = other.gameObject.GetComponent<BossAI>();
                    if (tmpBossAI.OutLineNode.GetComponent<Outline>() == null)
                        tmpBossAI.OutLineNode.AddComponent<Outline>();
                    PlayerCtrl.Instance.outlineEffect.enabled = true;
                    Messenger.Broadcast("CanEat", true);                   
                }
                break;
            case 12://LayerMask.NameToLayer("EggDie")
                isCanEat = true;
                Messenger.Broadcast("CanEat", true);               
                break;
            case 13://LayerMask.NameToLayer("Item")
                TmpItem = other.gameObject.GetComponent<Item>();
                Messenger.Broadcast("ShowItemInfo", true, TmpItem);
                break;
        }        
    }   
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("EnemyDie"))
        {
            if (other.gameObject.CompareTag("Enemy") && isIn == false)
            {
                isIn = true;               
                isCanEat = true;
                tmpEnemyAi = other.gameObject.GetComponent<EnemyAi>();

                if (tmpEnemyAi.OutLineNode.GetComponent<Outline>() == null)
                    tmpEnemyAi.OutLineNode.AddComponent<Outline>();
                PlayerCtrl.Instance.outlineEffect.enabled = true;
                Messenger.Broadcast("CanEat", true);                             
            }
            if (other.gameObject.CompareTag("Boss") && isIn == false)
            {
                isIn = true;               
                isCanEat = true;
                tmpBossAI = other.gameObject.GetComponent<BossAI>();

                if (tmpBossAI.OutLineNode.GetComponent<Outline>() == null)
                    tmpBossAI.OutLineNode.AddComponent<Outline>();
                PlayerCtrl.Instance.outlineEffect.enabled = true;
                Messenger.Broadcast("CanEat", true);               
            }           
        }
        if (other.gameObject.layer == LayerMask.NameToLayer("EggDie"))
        {
            if (other.gameObject.CompareTag("Prop") && isIn == false)
            {              
                isIn = true;
                isCanEat = true;
                Messenger.Broadcast("CanEat", true);                
            }             
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("EnemyDie")|| other.gameObject.layer == LayerMask.NameToLayer("EggDie"))
        {
            isIn = false;           
            PlayerCtrl.Instance.outlineEffect.enabled = false;
            isCanEat = false;
            Messenger.Broadcast("CanEat", false);            
        }
        if (other.gameObject.layer == LayerMask.NameToLayer("Item"))
        {
            TmpItem = other.gameObject.GetComponent<Item>();
            Messenger.Broadcast("ShowItemInfo", false, TmpItem);
        }
    }
    #endregion

    #region 音频音效
    public AudioSource audioSource;
    public AudioClip die, atk;
    public AudioClip[] audioSteps;
    public AudioClip[] audioHits;
    public void PlaySound(AudioClip clip)
    {
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (clip != null && audioSource != null)
        {
            if (PlayerPrefs.GetInt("SoundMute", 0) == 0)
                audioSource.volume = OtherSetting.Instance.SoundVolume;
            else
                audioSource.volume = 0;
            if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
                return;
            audioSource.clip = clip;
            audioSource.Play();
        }
    }
    #endregion
}
