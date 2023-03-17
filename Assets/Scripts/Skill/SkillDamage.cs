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

                    var damage = PlayerTable.Instance.atkValue * PlayerTable.Instance.skillDamage * Random.Range(0.85f, 1.15f) * rate;                  
                    tmpBossAI.UpdateEnemyHp(damage);     

                    HUDText.Instance.Add("- "
                         + (int)(damage * GetDamageRate(PlayerTable.Instance.armorType, tmpBossAI.currentEnemyInfo.armorType)),
                         tmpBossAI.transform.position, AniType.Damage, 0, armorType);

                    if (tmpBossAI.currentEnemyInfo.hp <= 0)
                        return;
                    if (tmpBossAI.buffGo == null)//上Buff
                        tmpBossAI.buffGo = GameManager.Instance.buffTable.SetBuff(buffType, tmpBossAI);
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
                    float damage = 0;
                    if (GameManager.Instance.isGodWarMode)
                        damage = GDModeData.Instance.Atk * GDModeData.Instance.SkillDamageRate * Random.Range(0.85f, 1.15f) * rate;
                    else
                        damage = PlayerTable.Instance.atkValue * PlayerTable.Instance.skillDamage * Random.Range(0.85f, 1.15f) * rate;
                    #endregion    
                    
                    CurrentEnemy.UpdateEnemyHp(damage);

                    HUDText.Instance.Add("- "
                        + (int)(damage * GetDamageRate(armorType, CurrentEnemy.currentEnemyInfo.armorType)),
                        CurrentEnemy.transform.position, AniType.Damage, 0, armorType);

                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                        return;
                    if (CurrentEnemy.buffGo == null)//上Buff
                        CurrentEnemy.buffGo = GameManager.Instance.buffTable.SetBuff(buffType, CurrentEnemy);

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
                        CurrentEgg.tweenAnimation.DOPlay();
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
                        CurrentEgg.headHPPanel.ShowEnemyInfo((float)CurrentEgg.count / OtherSetting.Instance.EggMaxCount);
                        CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                        CurrentEgg.HatchEffect.SetActive(true);
                        CurrentEgg.tweenAnimation.DOPlay();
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
                    CurrentTrap.headHPPanel.ShowEnemyInfo((float)CurrentTrap.count / OtherSetting.Instance.DragonFootCount);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                    HUDText.Instance.Add("-1", colliders[0].transform.position, AniType.Damage, 0, armorType);
                    if (CurrentTrap.count <= 0)
                    {
                        CurrentTrap.count = 0;
                        Destroy(colliders[0].gameObject);

                        //获取金币
                        Messenger.Broadcast("UpdateCoin", PlayerTable.Instance.lv * 5 + 30);

                        Messenger.Broadcast("UpdatePlayerExp", (int)(PlayerTable.Instance.lv * 80 * Random.Range(0.8f, 1.2f)));

                        DropManager.Instance.EggDropOut(colliders[0].gameObject.transform.position, OtherSetting.Instance.EggrateList);//蛋掉落系统  

                        PlayerPrefs.SetInt("DragonFootCount", OtherSetting.Instance.DragonFootCount);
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
                    GameObject effct = Instantiate(EffectTable.Instance.GetEffect(0),
                           new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                           Quaternion.identity);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.8f);
                    int damage = 0;
                    if (GDModeData.Instance.b_Atk < PlayerTable.Instance.def)
                        damage = (int)(2000 * Random.Range(0.85f, 1.15f) * rate);
                    else
                        damage = (int)((GDModeData.Instance.b_Atk - PlayerTable.Instance.def) * Random.Range(0.85f, 1.15f) * rate);
                    PlayerCtrl.Instance.UpdatePlayerHp(damage);
                    if (colliders[0].GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                        GameManager.Instance.buffTable.SetBuff(buffType, colliders[0].GetComponentInChildren<PlayerModelCtrl>());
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

    public static float GetDamageRate(ArmorType self, ArmorType target)//属性相克
    {
        float damage = 1;
        switch (self)
        {
            case ArmorType.金:
                if (target == ArmorType.金 || target == ArmorType.水 || target == ArmorType.土)
                    damage = 1;
                else if (target == ArmorType.木)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.木:
                if (target == ArmorType.木 || target == ArmorType.水 || target == ArmorType.火)
                    damage = 1;
                else if (target == ArmorType.土)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.水:
                if (target == ArmorType.水 || target == ArmorType.金 || target == ArmorType.木)
                    damage = 1;
                else if (target == ArmorType.火)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.火:
                if (target == ArmorType.火 || target == ArmorType.木 || target == ArmorType.土)
                    damage = 1;
                else if (target == ArmorType.金)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
            case ArmorType.土:
                if (target == ArmorType.土 || target == ArmorType.金 || target == ArmorType.火)
                    damage = 1;
                else if (target == ArmorType.水)
                    damage = 1.25f;
                else
                    damage = 0.75f;
                break;
        }
        return damage;
    }
}
