using UnityEngine;
using UnityEngine.SceneManagement;
public class SkillDamage : MonoBehaviour
{
    public float SkillArea = 2.5f;
    public float damageRate = 1;//伤害倍率
    public bool isDelay = false;
    public float delayTime = 0.5f;
    int addArea = 0;
    public bool isPlayer = true;
    [HideInInspector]
    public ArmorType armorType;//属性
    [HideInInspector]
    public BuffType buffType;//Buff类型
    private void Start()
    {
        Messenger.AddListener("isPlayer",(bool isPlayerSetFree)=>
        {
            isPlayer = isPlayerSetFree;
        });
    }
    private void OnEnable()
    {
        if (isDes)
            return;
        #region 吃鸡模式
        if (SceneManager.GetActiveScene().buildIndex != 1)
        {
            if (GameManager.Instance.isGodWarMode)
                addArea = 20;
            else
                addArea = 0;
        }        
        #endregion
        if (isDelay)
            TimeManager.Instance.DelayCallBack(delayTime, delegate { SkillDamageCheck(damageRate); });
        else
            SkillDamageCheck(damageRate);
    }
    public void OnDrawGizmos()
    {
        if (isDes)
            return;
        Gizmos.DrawWireSphere(transform.position, SkillArea + addArea);
    }

    public void SkillDamageCheck(float rate)//伤害检测
    {
        if (isDes)
            return;
        if (isPlayer)
        {
            CheckEnemy(rate);
            CheckEgg(rate);
            CheckHand(rate);
            CheckBoss(rate);
        }
        else
            CheckPlayer(rate);
    }
    void CheckBoss(float rate)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Boss"))
                {
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                    var tmpBossAI = colliders[i].transform.GetComponent<BossAI>();

                    var damage = HUDText.Instance.DamageCounter
                        (LevelMgr.Instance.playerTable.atkValue,
                        /*tmpBossAI.currentEnemyInfo.def*/0,
                        LevelMgr.Instance.playerTable.armorType,
                        tmpBossAI.currentEnemyInfo.armorType,
                        false,
                        rate + PropData.addSkillDamage,
                        0);
                    HUDText.Instance.Add("- " + damage, tmpBossAI.transform.position, AniType.Damage, 0, armorType);

                    tmpBossAI.UpdateEnemyHp(damage);

                    if (tmpBossAI.currentEnemyInfo.hp <= 0)
                        return;
                    if (tmpBossAI.buffGo == null)//上Buff
                        tmpBossAI.buffGo = DataManager.Instance.buffTable.SetBuff(buffType, tmpBossAI);
                    Messenger.Broadcast("ShowEnemyInfo", tmpBossAI.currentEnemyInfo, true);
                    return;
                }
            }
        }        
    }

    void CheckEnemy(float rate)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea + addArea, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Enemy"))
                {
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                    var CurrentEnemy = colliders[i].transform.GetComponent<EnemyAi>();
                    #region 吃鸡模式

                    var damage = HUDText.Instance.DamageCounter
                        (GameManager.Instance.isGodWarMode ? DataManager.Instance.gDModeData.Atk : LevelMgr.Instance.playerTable.atkValue,
                        /*CurrentEnemy.currentEnemyInfo.def*/0,
                        LevelMgr.Instance.playerTable.armorType,
                        CurrentEnemy.currentEnemyInfo.armorType,
                        false,
                        GameManager.Instance.isGodWarMode ? DataManager.Instance.gDModeData.SkillDamageRate : rate + PropData.addSkillDamage,
                        0);

                    HUDText.Instance.Add("- " + damage, CurrentEnemy.transform.position, AniType.Damage, 0, armorType);

                    #endregion
                    CurrentEnemy.UpdateEnemyHp(damage);

                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                        return;
                    if (CurrentEnemy.buffGo == null)//上Buff
                        CurrentEnemy.buffGo = DataManager.Instance.buffTable.SetBuff(buffType, CurrentEnemy);

                    Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);                    
                }
            }
        }
    }

    void CheckEgg(float rate)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea + addArea, 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Prop") && isPlayer)
                {
                    var CurrentEgg = colliders[i].transform.GetComponent<Egg>();
                    #region 吃鸡模式
                    if (GameManager.Instance.isGodWarMode)
                    {
                        CurrentEgg.gameObject.layer = 0;
                        CurrentEgg.animator.Play("EggDie");
                        CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                        CurrentEgg.HatchEffect.SetActive(true);
                        CurrentEgg.PlayShakeAni();
                        DropManager.Instance.DropItemOut(colliders[0].transform.position);//掉落系统
                        TimeManager.Instance.DelayCallBack(0.5f, delegate
                        {   
                            colliders[0].gameObject.SetActive(false);                           
                            return;
                        });
                    }
                    else
                    {  
                        CurrentEgg.count -= 1;
                        CurrentEgg.headHPPanel.ShowEnemyInfo((float)CurrentEgg.count / DataManager.Instance.otherSetting.EggMaxCount);
                        CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                        CurrentEgg.HatchEffect.SetActive(true);
                        CurrentEgg.PlayShakeAni();
                        HUDText.Instance.Add("-1", CurrentEgg.transform.position, AniType.Damage, 0, armorType);
                        if (CurrentEgg.count <= 0)
                        {
                            CurrentEgg.count = 0;
                            CurrentEgg.gameObject.layer = LayerMask.NameToLayer("EggDie");
                            return;
                        }                       
                    }                    
                    #endregion                   
                }
            }
        }
    }
    void CheckHand(float rate)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea, 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Hand"))
                {
                    var CurrentTrap = colliders[0].transform.GetComponent<Trap>();
                    CurrentTrap.count -= 1;
                    PlayerPrefs.SetInt("DragonFootCount", CurrentTrap.count);
                    CurrentTrap.headHPPanel.ShowEnemyInfo((float)CurrentTrap.count / DataManager.Instance.otherSetting.DragonFootCount);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                    HUDText.Instance.Add("-1", colliders[0].transform.position, AniType.Damage, 0, armorType);
                    if (CurrentTrap.count <= 0)
                    {
                        CurrentTrap.count = 0;
                        Destroy(colliders[0].gameObject);

                        //获取金币
                        Messenger.Broadcast("UpdateCoin", LevelMgr.Instance.playerTable.lv * 5 + 30);

                        Messenger.Broadcast("UpdatePlayerExp", (int)(LevelMgr.Instance.playerTable.lv * 80 * Random.Range(0.8f, 1.2f)));

                        DropManager.Instance.EggDropOut(colliders[0].gameObject.transform.position, DataManager.Instance.otherSetting.EggrateList);//蛋掉落系统  

                        PlayerPrefs.SetInt("DragonFootCount", DataManager.Instance.otherSetting.DragonFootCount);
                    }
                    return;
                }
            }
        }
    }

    void CheckPlayer(float rate)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea + addArea, 1 << LayerMask.NameToLayer("Player"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Player"))
                {
                    GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                           new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                           Quaternion.identity);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);

                    var damage = HUDText.Instance.DamageCounter
                       (DataManager.Instance.gDModeData.b_Atk,
                       LevelMgr.Instance.playerTable.def,
                       armorType,
                       LevelMgr.Instance.playerTable.armorType,
                       false,
                       damageRate,
                       0);

                    PlayerCtrl.Instance.UpdatePlayerHp(damage);

                    if (colliders[0].GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                        DataManager.Instance.buffTable.SetBuff(buffType, colliders[0].GetComponentInChildren<PlayerModelCtrl>());
                    return;
                }
            }
        }
    }

    bool isDes = false;
    private void OnDestroy()
    {
        isDes = true;        
    }   
}
