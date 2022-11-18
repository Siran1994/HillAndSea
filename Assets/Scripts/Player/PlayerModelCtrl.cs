using UnityEngine;
using cakeslice;
using DG.Tweening;

public class PlayerModelCtrl : MonoBehaviour
{  
    public Transform AtkPos;
    public float AtkRadius = 2.5f;
    public GameObject SkillGo;
    public Skill skill;
    int addArea = 0;
    #region Ö¡ÊÂ¼þ
    private void Start()
    {
        if (PlayerTable.Instance.skill)
        {
            if (SkillGo == null)
                SkillGo = Instantiate(PlayerTable.Instance.skill, transform);
            if (skill == null)
                skill = SkillGo.GetComponent<Skill>();

            PlayerTable.Instance.skillCD = PlayerTable.Instance.skillCd;              
            Messenger.Broadcast("EnableSkill", true, skill.SkillName, skill.SkillImg);           
            PlayerPrefs.SetString(skill.SkillName, skill.SkillName);
            PlayerPrefs.SetString("CurrentSkillName", skill.SkillName);
        }
        else
            Messenger.Broadcast("EnableSkill", false, string.Empty, (Sprite)null);

        #region ³Ô¼¦Ä£Ê½
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {
            if (isGDMode)
                addArea = 30;
            else
                addArea = 0;
        });
        #endregion
    }
    public void AttackEvent()//Íæ¼Ò¿ªÊ¼¹¥»÷
    {
        PlaySound(atk);
        Atk(PlayerCtrl.Instance.SetFreeSkill);
        if (isCanEat)
            Eat(PlayerCtrl.Instance.SetFreeSkill);           
    }  
    
    public void AttackOverEvent()//Íæ¼Ò¹¥»÷½áÊø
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
    public void HurtAnimEvent()//Íæ¼Ò¿ªÊ¼ÊÜ»÷
    {
        PlaySound(audioHits[Random.Range(0, 3)]);       
        SpeedChangeAni(0.5f);
    }
    public void HurtAnimOverEvent()//Íæ¼ÒÊÜ»÷½áÊø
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
    
    public void OnDrawGizmos()
    {
        if (PlayerTable.Instance.lv >= 60)
            Gizmos.DrawWireSphere(AtkPos.position, AtkRadius * (1 + (PlayerTable.Instance.lv - 60) * 0.05f) + addArea);
        else
            Gizmos.DrawWireSphere(AtkPos.position, AtkRadius + addArea);
    }   
    bool isFirst = true;

    Egg CurrentEgg;
    Trap CurrentTrap;
    void Atk(bool isSetFreeSkill)//¹¥»÷
    {
        if (isSetFreeSkill)
            skill.SetFree();
        else
        {
            Collider[] colliders;
            if (PlayerTable.Instance.lv >= 60)
                colliders = Physics.OverlapSphere(AtkPos.position, AtkRadius * (1 + (PlayerTable.Instance.lv - 60) * 0.05f)+addArea, 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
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
                if (colliders[0].transform.CompareTag("Prop"))
                {
                    chaseTarget = colliders[0].gameObject;
                    isFocusEnemy = true;
                    CurrentEgg = colliders[0].transform.GetComponent<Egg>();
                    #region ³Ô¼¦Ä£Ê½
                    if (GameManager.Instance.isGodWarMode)
                    {
                        CurrentEgg.animator.Play("EggDie");
                        CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                        CurrentEgg.HatchEffect.SetActive(true);
                        CurrentEgg.tweenAnimation.DOPlay();
                        TimeManager.DelayCallBack(0.5f, delegate
                         {                             
                             DropManager.Instance.DropItemOut(colliders[0].transform.position);//µôÂäÏµÍ³ 
                             Destroy(colliders[0].gameObject,0.5f);
                         });
                    }
                    else
                    {
                        var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * 1 * Random.Range(0.85f, 1.15f);
                        if (CurrentEgg.hp <= 0)
                            return;
                        CurrentEgg.hp -= damage;
                        CurrentEgg.headHPPanel.ShowEnemyInfo(damage / CurrentEgg.maxhp);
                        CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                        CurrentEgg.HatchEffect.SetActive(true);
                        CurrentEgg.tweenAnimation.DOPlay();
                        PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEgg.transform, Color.white, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                        if (CurrentEgg.hp <= 0)
                            CurrentEgg.gameObject.layer = LayerMask.NameToLayer("EggDie");
                    }                   
                    #endregion
                }
                else if (colliders[0].transform.CompareTag("Hand"))
                {
                    chaseTarget = colliders[0].gameObject;
                    isFocusEnemy = true;
                    CurrentTrap = colliders[0].transform.GetComponent<Trap>();
                    var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * 1 * Random.Range(0.85f, 1.15f);
                    if (CurrentTrap.hp <= 0)
                        return;
                    CurrentTrap.hp -= damage;
                    CurrentTrap.headHPPanel.ShowEnemyInfo(damage / CurrentTrap.maxhp);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentTrap.transform, Color.white, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                    if (CurrentTrap.hp <= 0)
                        CurrentTrap.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                }
                else if (colliders[0].transform.CompareTag("Enemy"))
                {
                    chaseTarget = colliders[0].gameObject;
                    isFocusEnemy = true;
                    var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                    var damage = (GameManager.Instance.isGodWarMode ? GDModeData.Instance.Atk : PlayerTable.Instance.atkValue) * Random.Range(0.85f, 1.15f);
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                        return;
                    if (isFirst)
                    {
                        CurrentEnemy.PlaySound(CurrentEnemy.die);
                        isFirst = false;
                    }
                    CurrentEnemy.UpdateEnemyHp(damage);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEnemy.transform, Color.white, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                    Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                    {
                        isFirst = true;
                        #region ³Ô¼¦Ä£Ê½
                        if (GameManager.Instance.isGodWarMode)
                        {
                            if (CurrentEnemy.enemyType == EnemyType.ÐÌÌì)
                                CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                            else
                            {                                
                                Messenger.Broadcast("UpdateCountUi", CurrentEnemy.currentEnemyInfo);
                                TimeManager.DelayCallBack(1.5f, delegate
                                {
                                    if (CurrentEnemy.dissolve)
                                    {
                                        CurrentEnemy.dissolve.DoFade(
                                       delegate { },
                                       delegate { Destroy(CurrentEnemy.gameObject); });
                                        TimeManager.DelayCallBack(2f, delegate { Messenger.Broadcast("BornNext"); });

                                    }
                                    else
                                        Destroy(CurrentEnemy.gameObject, 1);
                                });
                                DropManager.Instance.DropItemOut(colliders[0].transform.position);//µôÂäÏµÍ³ 
                            }
                        }
                        else
                        {                           
                            if (DropManager.Instance.isEnableNorMode)
                                DropManager.Instance.DropItemOut(colliders[0].transform.position);//µôÂäÏµÍ³
                            CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                        }
                            
                        #endregion

                    }
                    TimeManager.DelayCallBack(5f, delegate { Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, false); });
                }
                else
                {
                    for (int i = 0; i < colliders.Length; i++)
                    {
                        if (colliders[i].transform.CompareTag("Boss"))
                        {
                            tmpBossAI = null;
                            if (tmpBossAI == null)
                                tmpBossAI = colliders[i].transform.GetComponent<BossAI>();
                            var damage = PlayerTable.Instance.atkValue * Random.Range(0.85f, 1.15f);
                            if (tmpBossAI.currentEnemyInfo.hp <= 0)
                                return;
                            tmpBossAI.UpdateEnemyHp(damage);
                            CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                            PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, tmpBossAI.transform, Color.white, 4, 20f, -1f, 4f, bl_Guidance.Damage);
                            Messenger.Broadcast("ShowEnemyInfo", tmpBossAI.currentEnemyInfo, true);
                            if (tmpBossAI.currentEnemyInfo.hp <= 0)
                                tmpBossAI.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                            return;
                        }
                    }
                }
            }
        }
    }
   
    void Eat(bool isSetFreeSkill)//ÍÌÊÉ
    {
        if (isSetFreeSkill)
            skill.SetFree();
        else
        {
            Collider[] colliders = Physics.OverlapSphere(AtkPos.position, AtkRadius + 5, 1 << LayerMask.NameToLayer("EnemyDie") | 1 << LayerMask.NameToLayer("EggDie"));
            if (colliders.Length > 0)
            {
                if (!colliders[0].gameObject.activeInHierarchy)
                    return;
                Messenger.Broadcast("Eating");//¿ªÊ¼ÍÌÊÉ
                Messenger.Broadcast("EndToEat");//½áÊøÍÌÊÉ
                if (colliders[0].transform.CompareTag("Prop"))
                {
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
                        Messenger.Broadcast("UpdatePlayerExp", PlayerTable.Instance.lv * 100 * Random.Range(0.8f, 1.2f));
                    });
                    DropManager.Instance.EggDropOut(colliders[0].gameObject.transform.position);//µ°µôÂäÏµÍ³                    
                }
                if (colliders[0].transform.CompareTag("Enemy"))
                {
                    var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                    Dissolve dissolve = null;
                    if (colliders[0].transform.TryGetComponent(out dissolve))
                    {
                        colliders[0].gameObject.transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                        {
                            colliders[0].gameObject.SetActive(false);
                        });
                        dissolve.DoFade(delegate { PlayerCtrl.Instance.outlineEffect.enabled = false; },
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
                        colliders[0].gameObject.transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                        {
                            colliders[0].gameObject.SetActive(false);
                            isIn = false;
                            isCanEat = false;
                        });
                        Destroy(CurrentEnemy.OutLineNode.GetComponent<Outline>());
                        PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
                    }

                    switch (CurrentEnemy.enemyType)
                    {
                        case EnemyType.¾Þöï:
                            DropManager.Instance.EggDropOut(new Vector3(colliders[0].transform.position.x, 23f, colliders[0].transform.position.z));
                            TimeManager.DelayCallBack(1f, delegate
                            {
                                ADManager._instance.onEvent("defeatFourthBoss");
                                GameManager.Instance.ShowMissonTips("³É¹¦»÷°Ü<color=#ffff00>ÊÉÔÂ¾Þöï</color>!");
                                PlayerPrefs.SetInt("KunIsDead", 1);                              
                            });
                            break;
                        case EnemyType.¾ÅÎ²:
                            DropManager.Instance.EggDropOut(new Vector3(colliders[0].transform.position.x, colliders[0].transform.position.y, colliders[0].transform.position.z));
                            TimeManager.DelayCallBack(1f, delegate
                            {                              
                                GameManager.Instance.ShowMissonTips("³É¹¦»÷°Ü<color=#ffff00>Í¿É½¾ÅÎ²</color>!");
                                PlayerPrefs.SetInt("FoxIsDead", 1);                                
                                TimeManager.DelayCallBack(4f, delegate 
                                {
                                    PlayerPrefs.SetInt("FireSwordEnable", 1);
                                    GameManager.Instance.ShowMissonTips("´óÂ½¾ªÏÖ<color=#ffff00>ÐùÔ¯´ó½£</color>,Çë»ðËÙÇ°ÍùÒ»Ì½¾¿¾¹!");
                                    TimeManager.DelayCallBack(5f, delegate
                                    {
                                        GameManager.Instance.ShowMissonTips("´óÂ½¾ªÏÖ<color=#ffff00>ÐùÔ¯´ó½£</color>,Çë»ðËÙÇ°ÍùÒ»Ì½¾¿¾¹!");
                                        TimeManager.DelayCallBack(5f, delegate
                                        {
                                            GameManager.Instance.ShowMissonTips("´óÂ½¾ªÏÖ<color=#ffff00>ÐùÔ¯´ó½£</color>,Çë»ðËÙÇ°ÍùÒ»Ì½¾¿¾¹!");
                                        });
                                    });                                    
                                });
                            });
                            break;
                        case EnemyType.ÐÌÌì:
                            DropManager.Instance.EggDropOut(new Vector3(colliders[0].transform.position.x, colliders[0].transform.position.y, colliders[0].transform.position.z));
                            TimeManager.DelayCallBack(1f, delegate
                            {
                                GameManager.Instance.ShowMissonTips("³É¹¦»÷°Ü<color=#ffff00>Ä§±øÐÌÌì</color>!");
                                PlayerPrefs.SetInt("SkyHitIsDead", 1);                                
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    GameManager.Instance.GameOver();
                                    CameraCtrl.Instance.Follow.CameraDistance = GDModeData.Instance.CameDis;
                                    CameraCtrl.Instance.Follow.ShoulderOffset.y = GDModeData.Instance.ShoulderOffset;
                                    CameraCtrl.Instance.Arm.m_TrackedObjectOffset.y = GDModeData.Instance.ArmOffset;
                                });
                            });
                            break;
                    }
                    TimeManager.DelayCallBack(2f, delegate
                    {
                        PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
                        Messenger.Broadcast("UpdatePlayerExp", CurrentEnemy.currentEnemyInfo.exp);
                    });

                    PlayerCtrl.Instance.CoinEffect.transform.parent = null;
                    PlayerCtrl.Instance.CoinEffect.transform.position = CurrentEnemy.transform.position + Vector3.up * 2f;
                    PlayerCtrl.Instance.CoinEffect.SetActive(true);
                    PlayerCtrl.Instance.CoinEffect.transform.DOMove(this.transform.position + Vector3.up * 2f, 0.5f)
                        .SetDelay(0.5f)
                        .OnComplete(delegate
                        {
                            PlayerCtrl.Instance.CoinEffect.transform.parent = transform.parent.parent;
                            PlayerCtrl.Instance.CoinEffect.SetActive(false);
                            PlayerCtrl.Instance.CoinDisappearEffect.SetActive(true);
                            TimeManager.DelayCallBack(1, delegate { PlayerCtrl.Instance.CoinDisappearEffect.SetActive(false); });

                            var TmpCoin = (int)(CurrentEnemy.currentEnemyInfo.coin * Random.Range(0.8f, 1.2f));
                            PlayerTable.Instance.coin += TmpCoin;
                            GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<color=yellow>" + TmpCoin + "</color>¿ÅÑýµ¤");
                            Messenger.Broadcast("UpdateCoin");
                        });                  
                }
                if (colliders[0].transform.CompareTag("Boss"))
                {
                    var CurrentEnemy = colliders[0].transform.GetComponent<BossAI>();
                    colliders[0].gameObject.transform.DOScale(Vector3.zero, 0.4f);
                    colliders[0].transform.GetComponent<Dissolve>().DoFade(delegate { PlayerCtrl.Instance.outlineEffect.enabled = false; },
                        delegate
                       {
                           isIn = false;
                           isCanEat = false;
                           colliders[0].gameObject.SetActive(false);
                           DropManager.Instance.EggDropOut(new Vector3(colliders[0].transform.position.x, colliders[0].transform.position.y, colliders[0].transform.position.z));
                           TimeManager.DelayCallBack(2f, delegate
                           {
                               PlayerCtrl.Instance.ExperienceEffect.SetActive(false);
                               switch (CurrentEnemy.enemyType)
                               {
                                   case EnemyType.¾ÞÐ«:
                                       TimeManager.DelayCallBack(1f, delegate
                                       {
                                           ADManager._instance.onEvent("defeatFirstBoss");
                                           GameManager.Instance.ShowMissonTips("³É¹¦»÷°Ü<color=#ffff00>Ä§÷é¾ÞÐ«</color>!");
                                           PlayerPrefs.SetInt("ScoIsDead", 1);
                                       });
                                       break;
                                   case EnemyType.ÑªÔ³:
                                       TimeManager.DelayCallBack(1f, delegate
                                       {
                                           ADManager._instance.onEvent("defeatSecondBoss");
                                           GameManager.Instance.ShowMissonTips("³É¹¦»÷°Ü<color=#ffff00>ÆëÌì¾ÞÔ³</color>!");
                                           PlayerPrefs.SetInt("ApeIsDead", 1);
                                       });
                                       break;
                                   case EnemyType.»ðÁú:
                                       TimeManager.DelayCallBack(1f, delegate
                                       {
                                           ADManager._instance.onEvent("defeatThirdBoss");
                                           GameManager.Instance.ShowMissonTips("³É¹¦»÷°Ü<color=#ffff00>Á¶ÓüÄ§Áú</color>!");
                                           PlayerPrefs.SetInt("DarIsDead", 1);
                                       });
                                       break;
                               }
                           });
                       });
                    TimeManager.DelayCallBack(1f, delegate
                    {
                        PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
                        Messenger.Broadcast("UpdatePlayerExp", CurrentEnemy.currentEnemyInfo.exp);
                    });

                    PlayerCtrl.Instance.CoinEffect.transform.parent = null;
                    PlayerCtrl.Instance.CoinEffect.transform.position = CurrentEnemy.transform.position + Vector3.up * 2f;
                    PlayerCtrl.Instance.CoinEffect.SetActive(true);
                    PlayerCtrl.Instance.CoinEffect.transform.DOMove(this.transform.position + Vector3.up * 2f, 0.5f)
                        .SetDelay(0.5f)
                        .OnComplete(delegate
                        {
                            PlayerCtrl.Instance.CoinEffect.transform.parent = transform.parent.parent;
                            PlayerCtrl.Instance.CoinEffect.SetActive(false);
                            PlayerCtrl.Instance.CoinDisappearEffect.SetActive(true);
                            TimeManager.DelayCallBack(1, delegate { PlayerCtrl.Instance.CoinDisappearEffect.SetActive(false); });

                            var TmpCoin = (int)(CurrentEnemy.currentEnemyInfo.coin * Random.Range(0.8f, 1.2f));
                            PlayerTable.Instance.coin += TmpCoin;
                            GameManager.Instance.ShowMissonTips("¹§Ï²»ñµÃ<color=yellow>" + TmpCoin + "</color>¿ÅÑýµ¤");
                            Messenger.Broadcast("UpdateCoin");
                        });                                                          
                }
            }
        }
    }
   
    #region ¼õËÙ
    public void SpeedChangeAni(float interval)//¼õËÙ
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

    #region ¶ÙÖ¡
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

    #region ½üÕ½ÐÞÕý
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

    #region ÍÌÊÉ¼ì²â
    bool isIn = false;
    bool isCanEat = false;
    EnemyAi tmpEnemyAi = null;
    BossAI tmpBossAI = null;
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("EnemyDie"))
        {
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
        }
        if (other.gameObject.layer == LayerMask.NameToLayer("EggDie"))
        {          
            isCanEat = true;
            Messenger.Broadcast("CanEat", true);
        }
        if (other.gameObject.layer == LayerMask.NameToLayer("Item"))
        {
            TmpItem = other.gameObject.GetComponent<Item>();
            Messenger.Broadcast("ShowItemInfo", true, TmpItem);
        }
    }

    Item TmpItem;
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

    #region ÒôÆµÒôÐ§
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
