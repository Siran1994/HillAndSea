using UnityEngine;
using cakeslice;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class PlayerModelCtrl : MonoBehaviour
{  
    public Transform AtkPos;
    public float AtkRadius = 2.5f;  
    [HideInInspector]
    public GameObject buffGo;
    int addArea = 0;
    public Transform EffectPos;//特效挂点
    private void Start()
    {
        //检测玩家技能
        if (SceneManager.GetActiveScene().buildIndex != 1)
        {
            PlayerCtrl.Instance.EnablePlayerSkill();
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
                    if (PlayerCtrl.Instance.SkillGoList.Count > 0)
                    {
                        for (int i = 0; i < PlayerCtrl.Instance.SkillGoList.Count; i++)
                        {
                            Destroy(PlayerCtrl.Instance.SkillGoList[i]);
                            PlayerCtrl.Instance.SkillGoList.RemoveAt(i);
                        }
                    }
                    PlayerCtrl.Instance.EnablePlayerSkill();
                }
            });
            #endregion
        }
    }  

    #region 帧事件
    public void AttackEvent(int index)//玩家开始攻击
    {
        PlayAtkEffect(index);
        PlaySound(atk);//攻击音效
        #region 攻击
        if (PlayerCtrl.Instance.SetFreeSkill)
            PlayerCtrl.Instance.skill.SetFree();
        else
        {
            float _atkRange;
            if (LevelMgr.Instance.playerTable.lv >= 60)
                _atkRange = AtkRadius * (1 + (LevelMgr.Instance.playerTable.lv - 60) * 0.01f) + addArea;
            else
                _atkRange = AtkRadius;

            CheckEnemy(_atkRange);
            CheckEgg(_atkRange);
            CheckHand(_atkRange);
            CheckBoss(_atkRange);
        }
        #endregion
        #region 吞噬
        if (isCanEat)
        {
            if (PlayerCtrl.Instance.SetFreeSkill)
                PlayerCtrl.Instance.skill.SetFree();
            else
            {
                MusicManager.Instance.PlaySound(4);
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
                            TimeManager.Instance.DelayCallBack(1f, delegate
                            {
                                isIn = false;
                                isCanEat = false;
                                var ExpReward = LevelMgr.Instance.playerTable.maxExp * 0.45f;
                                Messenger.Broadcast("UpdatePlayerExp", (int)ExpReward);
                            });
                            DropManager.Instance.EggDropOut(colliders[0].gameObject.transform.position, DataManager.Instance.EggrateList);//蛋掉落系统   
                            break;
                        case "Enemy":
                            var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                            CurrentEnemy.AITrigger.enabled = false;
                            if (CurrentEnemy.dissolve)
                            {
                                colliders[0].gameObject.transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                                {
                                    colliders[0].gameObject.SetActive(false);
                                });
                                CurrentEnemy.dissolve.DoFade(delegate { PlayerCtrl.Instance.outlineEffect.enabled = false; },
                                 delegate
                                 {
                                     Destroy(CurrentEnemy.OutLineNode.GetComponent<Outline>());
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
                                });
                                Destroy(CurrentEnemy.OutLineNode.GetComponent<Outline>());
                            }
                            ShowCoinEffect(CurrentEnemy.transform.position, transform.position, CurrentEnemy.currentEnemyInfo);
                            switch (CurrentEnemy.enemyType)
                            {
                                case EnemyType.巨鲲:
                                    ADManager._instance.onEvent("defeatFourthBoss");
                                    GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentEnemy.currentEnemyInfo.enemyType);
                                    break;
                                case EnemyType.九尾:
                                    ADManager._instance.onEvent("FoxDie");
                                    GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentEnemy.currentEnemyInfo.enemyType);
                                    break;
                                case EnemyType.刑天:
                                    ADManager._instance.onEvent("SkyHitDie");
                                    GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentEnemy.currentEnemyInfo.enemyType);
                                    TimeManager.Instance.DelayCallBack(0.5f, delegate
                                    {
                                        CameraCtrl.Instance.Follow.CameraDistance = DataManager.Instance.CameDis;
                                        CameraCtrl.Instance.Follow.ShoulderOffset.y = DataManager.Instance.ShoulderOffset;
                                        CameraCtrl.Instance.Arm.m_TrackedObjectOffset.y = DataManager.Instance.ArmOffset;
                                    });
                                    break;
                            }
                            break;
                        case "Boss":
                            var CurrentBoss = colliders[0].transform.GetComponent<BossAI>();
                            CurrentBoss.AITrigger.enabled = false;
                            CurrentBoss.transform.DOScale(Vector3.zero, 0.4f);
                            CurrentBoss.dissolve.DoFade(delegate { PlayerCtrl.Instance.outlineEffect.enabled = false; },
                                delegate
                                {
                                    isIn = false;
                                    isCanEat = false;
                                    CurrentBoss.gameObject.SetActive(false);
                                    TimeManager.Instance.DelayCallBack(1f, delegate
                                    {
                                        switch (CurrentBoss.enemyType)
                                        {
                                            case EnemyType.巨蝎:
                                                ADManager._instance.onEvent("defeatFirstBoss");
                                                GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentBoss.currentEnemyInfo.enemyType);
                                                break;
                                            case EnemyType.血猿:
                                                ADManager._instance.onEvent("defeatSecondBoss");
                                                GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentBoss.currentEnemyInfo.enemyType);
                                                break;
                                            case EnemyType.火龙:
                                                ADManager._instance.onEvent("defeatThirdBoss");
                                                GameManager.Instance.bossRewardPanel.ShowRewardPanel(CurrentBoss.currentEnemyInfo.enemyType);
                                                break;
                                        }
                                    });
                                });
                            break;
                    }
                }
            }
        }           
        #endregion
    }
    public void AttackOverEvent()//玩家攻击结束
    {       
        if (GameManager.Instance.isGodWarMode)
            PlayerCtrl.Instance.RunSpeed = DataManager.Instance.runSpeed;
        else
            PlayerCtrl.Instance.RunSpeed = LevelMgr.Instance.playerTable.runSpeed;

        TimeManager.Instance.DelayCallBack(0.5f, delegate { MuteEffect(); });
    }
    public void HurtAnimEvent()//玩家开始受击
    {
        PlaySound(audioHits[Random.Range(0, 3)]);  //受击音效     
        SpeedChangeAni(0.5f);
    }
    public void HurtAnimOverEvent()//玩家受击结束
    {
        if (GameManager.Instance.isGodWarMode)
            PlayerCtrl.Instance.RunSpeed = DataManager.Instance.runSpeed;
        else
            PlayerCtrl.Instance.RunSpeed = LevelMgr.Instance.playerTable.runSpeed;
    }
    public void PlayRunSound()
    {       
        MusicManager.Instance.PlaySound(audioSteps[Random.Range(0, 4)]);
    }
    #endregion

    #region 攻击检测  

    void CheckHand(float atkRange)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, atkRange, 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            AtkVfx(colliders[0].gameObject);
            if (colliders[0].transform.CompareTag("Hand"))
            {
                var CurrentTrap = colliders[0].transform.GetComponent<Trap>();
                CurrentTrap.count -= 1;
                PlayerPrefs.SetInt("DragonFootCount", CurrentTrap.count);
                CurrentTrap.headHPPanel.ShowEnemyInfo((float)CurrentTrap.count / DataManager.Instance.DragonFootCount);
                HUDText.Instance.Add("-1", chaseTarget.transform.position, AniType.Damage);
                if (CurrentTrap.count <= 0)
                {
                    CurrentTrap.count = 0;

                    Destroy(colliders[0].gameObject);
                    //获取金币
                    Messenger.Broadcast("UpdateCoin", LevelMgr.Instance.playerTable.lv * 5 + 30);

                    Messenger.Broadcast("UpdatePlayerExp", (int)(LevelMgr.Instance.playerTable.lv * 80 * Random.Range(0.8f, 1.2f)));

                    DropManager.Instance.EggDropOut(colliders[0].gameObject.transform.position, DataManager.Instance.EggrateList);//蛋掉落系统  
                    
                    PlayerPrefs.SetInt("DragonFootCount", DataManager.Instance.DragonFootCount);
                }                   
            }
        }
    }

    void CheckEgg(float atkRange)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, atkRange, 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            AtkVfx(colliders[0].gameObject);
            if (colliders[0].transform.CompareTag("Prop"))
            {
                var CurrentEgg = colliders[0].transform.GetComponent<Egg>();
                CurrentEgg.HatchEffect.SetActive(true);
                CurrentEgg.PlayShakeAni();
                TimeManager.Instance.DelayCallBack(0.5f, delegate
                {
                    CurrentEgg.HatchEffect.SetActive(false);                  
                });
                #region 吃鸡模式
                if (GameManager.Instance.isGodWarMode)
                {
                    CurrentEgg.gameObject.layer = 0;
                    CurrentEgg.animator.Play("EggDie");
                    HUDText.Instance.Add("-1", chaseTarget.transform.position, AniType.Damage);
                    DropManager.Instance.DropItemOut(colliders[0].transform.position);//掉落系统
                    TimeManager.Instance.DelayCallBack(0.5f, delegate
                    {
                        colliders[0].gameObject.SetActive(false);
                    });
                }
                else
                {                
                    CurrentEgg.count -= 1;
                    CurrentEgg.headHPPanel.ShowEnemyInfo((float)CurrentEgg.count / DataManager.Instance.EggMaxCount);
                    HUDText.Instance.Add("-1", chaseTarget.transform.position, AniType.Damage);
                    if (CurrentEgg.count <= 0)
                    {
                        CurrentEgg.count = 0;
                        CurrentEgg.gameObject.layer = LayerMask.NameToLayer("EggDie");
                    }                        
                }
                #endregion
            }
        }
    }

    bool isFirst = true;
    void CheckEnemy(float atkRange)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, atkRange, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            AtkVfx(colliders[0].gameObject);
            if (colliders[0].transform.CompareTag("Enemy"))
            {
                tmpEnemyAi = colliders[0].transform.GetComponent<EnemyAi>();
               
                bool isBigHit = HUDText.isBigHit();
                var damage = HUDText.Instance.DamageCounter
                    (GameManager.Instance.isGodWarMode ? DataManager.Instance.Atk : LevelMgr.Instance.playerTable.atkValue,
                    /*tmpEnemyAi.currentEnemyInfo.def*/0,
                    LevelMgr.Instance.playerTable.armorType,
                    tmpEnemyAi.currentEnemyInfo.armorType,
                    isBigHit,
                    1,
                    0);

                if (isBigHit)
                    HUDText.Instance.Add("&$" + damage, tmpEnemyAi.transform.position, AniType.Damage, 2);
                else
                    HUDText.Instance.Add("- " + damage, tmpEnemyAi.transform.position, AniType.Damage);

                if (tmpEnemyAi.currentEnemyInfo.hp <= 0)
                    return;
                if (isFirst)
                {
                    tmpEnemyAi.PlaySound(tmpEnemyAi.die);
                    isFirst = false;
                }
                tmpEnemyAi.UpdateEnemyHp(damage);
                Messenger.Broadcast("ShowEnemyInfo", tmpEnemyAi.currentEnemyInfo, true);
            }
        }
    }

    void CheckBoss(float atkRange)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, atkRange, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            AtkVfx(colliders[0].gameObject);
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Boss"))
                {
                    tmpBossAI = colliders[i].transform.GetComponent<BossAI>();

                  
                    bool isBigHit = HUDText.isBigHit();
                    var damage = HUDText.Instance.DamageCounter
                        (GameManager.Instance.isGodWarMode ? DataManager.Instance.Atk : LevelMgr.Instance.playerTable.atkValue,
                        /*tmpBossAI.currentEnemyInfo.def*/0,
                        LevelMgr.Instance.playerTable.armorType,
                        tmpBossAI.currentEnemyInfo.armorType,
                       isBigHit,
                        1,
                        0);

                    if (isBigHit)
                        HUDText.Instance.Add("&$" + damage, tmpBossAI.transform.position, AniType.Damage, 2);
                    else
                        HUDText.Instance.Add("- " + damage, tmpBossAI.transform.position, AniType.Damage);

                    if (tmpBossAI.currentEnemyInfo.hp <= 0)
                        return;
                    tmpBossAI.UpdateEnemyHp(damage);                   
                    Messenger.Broadcast("ShowEnemyInfo", tmpBossAI.currentEnemyInfo, true);
                    return;
                }
            }
        }
    }
    #endregion   

    #region 展示金币特效
    public static void ShowCoinEffect(Vector3 currentPos, Vector3 targetPos, EnemyInfo enemyInfo)
    {
        if (enemyInfo.enemyType == EnemyType.巨蝎 ||
            enemyInfo.enemyType == EnemyType.血猿 ||
            enemyInfo.enemyType == EnemyType.火龙 ||
            enemyInfo.enemyType == EnemyType.巨鲲 ||
            enemyInfo.enemyType == EnemyType.九尾 ||
            enemyInfo.enemyType == EnemyType.刑天 ||
            enemyInfo.enemyType == EnemyType.人参果树精)
            return;
        var CoinEffect = Instantiate(DataManager.Instance.effectTable.GetEffect(16));
        CoinEffect.transform.position = currentPos + Vector3.up;
        CoinEffect.AddComponent<FlyToPlayer>();
        //金币公式  
        int TmpCoin = enemyInfo.lv * 5 + 30;
        //获取金币
        Messenger.Broadcast("UpdateCoin", TmpCoin);
        //获得经验           
        Messenger.Broadcast("UpdatePlayerExp", enemyInfo.exp);
    }
    #endregion

    #region 减速
    public void SpeedChangeAni(float interval)//减速
    {
        PlayerCtrl.Instance.RunSpeed = 0;
        if (GameManager.Instance.isGodWarMode)
        {
            DOTween.To(() => PlayerCtrl.Instance.RunSpeed, x => PlayerCtrl.Instance.RunSpeed = x, DataManager.Instance.runSpeed, interval * 2f)
            .OnComplete(delegate { PlayerCtrl.Instance.RunSpeed = DataManager.Instance.runSpeed; });
        }
        else
        {
            DOTween.To(() => PlayerCtrl.Instance.RunSpeed, x => PlayerCtrl.Instance.RunSpeed = x, LevelMgr.Instance.playerTable.runSpeed, interval * 2f)
           .OnComplete(delegate { PlayerCtrl.Instance.RunSpeed = LevelMgr.Instance.playerTable.runSpeed; });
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

            TimeManager.Instance.DelayCallBack(0.1f, delegate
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
                audioSource.volume = 0.5f;
            else
                audioSource.volume = 0;
            if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
                return;
            audioSource.clip = clip;
            audioSource.Play();
        }
    }
    #endregion

    #region 普攻特效
    public GameObject[] AtkEffects;
    public void PlayAtkEffect(int index)
    {
        if (AtkEffects.Length > 0)
            AtkEffects[index].SetActive(true);
    }

    public void  MuteEffect()
    {
        if (AtkEffects.Length > 0)
        {
            for (int i = 0; i < AtkEffects.Length; i++)
                AtkEffects[i].SetActive(false);
        }
    }
    #endregion

    void AtkVfx(GameObject target)
    {        
        MusicManager.Instance.PlaySound(audioHits[Random.Range(0, 3)]);//攻击音效
        SpeedChangeAni(0.5f);//减速
        FrameFrozen(1f);//顿帧
        Instantiate(DataManager.Instance.effectTable.GetEffect(0), AtkPos.position, Quaternion.identity);//攻击出血特效
        chaseTarget = target;//转向目标
        isFocusEnemy = true;//开始转向
        CameraPlay.EarthQuakeShake(0.25f, 20, 0.9f);//震屏
    }
    public void OnDrawGizmos()//攻击范围渲染
    {
        //if (LevelMgr.Instance.playerTable.lv >= 60)
        //    Gizmos.DrawWireSphere(AtkPos.position, AtkRadius * (1 + (LevelMgr.Instance.playerTable.lv - 60) * 0.01f) + addArea);
        //else
        //    Gizmos.DrawWireSphere(AtkPos.position, AtkRadius + addArea);
    }
}
