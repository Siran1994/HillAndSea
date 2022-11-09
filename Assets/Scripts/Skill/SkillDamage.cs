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
    private void OnEnable()
    {
        if (isDes)
            return;
        #region 吃鸡模式
        if (SceneManager.GetActiveScene().buildIndex != 1)
        {
            if (GameManager.Instance.isGodWarMode)
                addArea = 10;
            else
                addArea = 0;
        }        
        #endregion
        if (isDelay)
            TimeManager.DelayCallBack(delayTime, delegate { SkillDamageCheck(damageRate); });
        else
            SkillDamageCheck(damageRate);
    }
    public void OnDrawGizmos()
    {
        if (isDes)
            return;
        Gizmos.DrawWireSphere(transform.position, SkillArea + addArea);
    }

    public void SkillDamageCheck(float count = 1)
    {
        if (isDes)
            return;
        if (isPlayer)
        {
            CheckEnemy(count);
            CheckEgg(count);
            CheckHand(count);
            CheckBoss(count);
        }
        else
            CheckPlayer(count);
    }
    void CheckBoss(float count = 1)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea, 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Boss"))
                {
                    var tmpBossAI = colliders[i].transform.GetComponent<BossAI>();
                    var damage = (PlayerTable.Instance.atkValue - tmpBossAI.currentEnemyInfo.def) * PlayerTable.Instance.skillDamage * Random.Range(0.85f, 1.15f) * count;
                    if (tmpBossAI.currentEnemyInfo.hp <= 0)
                        return;
                    tmpBossAI.UpdateEnemyHp(damage);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.5f);
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, tmpBossAI.transform, Color.yellow, 4, 20f, -1f, 4f, bl_Guidance.Damage);
                    Messenger.Broadcast("ShowEnemyInfo", tmpBossAI.currentEnemyInfo, true);
                    if (tmpBossAI.currentEnemyInfo.hp <= 0)
                        tmpBossAI.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                    return;
                }
            }
        }        
    }

    void CheckEnemy(float count = 1)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea + addArea, 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Enemy"))
                {                    
                    var CurrentEnemy = colliders[i].transform.GetComponent<EnemyAi>();
                    #region 吃鸡模式
                    float damage = 0;
                    if (GameManager.Instance.isGodWarMode)
                        damage = (PlayerTable.Instance.atkValue - CurrentEnemy.currentEnemyInfo.def) * GDModeData.Instance.SkillDamageRate * Random.Range(0.85f, 1.15f) * count;
                    else
                        damage = (PlayerTable.Instance.atkValue - CurrentEnemy.currentEnemyInfo.def) * PlayerTable.Instance.skillDamage * Random.Range(0.85f, 1.15f) * count;
                    #endregion
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                        return;
                    CurrentEnemy.UpdateEnemyHp(damage);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.5f);
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEnemy.transform, Color.yellow, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                    Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                    {
                        #region 吃鸡模式
                        if (GameManager.Instance.isGodWarMode)
                        {
                            if (CurrentEnemy.enemyType == EnemyType.刑天)
                            {
                                CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                            }
                            else
                            {
                                GameManager.Instance.ShowMissonTips("击败了<color=blue>" + CurrentEnemy.currentEnemyInfo.aiName + "</color>!");
                                Messenger.Broadcast("UpdateCountUi", CurrentEnemy.currentEnemyInfo.aiName);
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
                                    DropManager.Instance.DropItemOut(colliders[0].transform.position);//掉落系统 
                                });
                            }                            
                        }
                        else
                        {                          
                            if (DropManager.Instance.isEnableNorMode)
                                DropManager.Instance.DropItemOut(colliders[0].transform.position);//掉落系统 
                            CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                        }
                        #endregion
                    }
                    TimeManager.DelayCallBack(5f, delegate { Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, false); });                   
                }
            }
        }
    }

    void CheckEgg(float count = 1)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea, 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Prop"))
                {
                    var CurrentEgg = colliders[i].transform.GetComponent<Egg>();
                    var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * PlayerTable.Instance.skillDamage * Random.Range(0.85f, 1.15f) * count;
                    if (CurrentEgg.hp <= 0)
                        return;
                    CurrentEgg.hp -= damage;
                    CurrentEgg.headHPPanel.ShowEnemyInfo(damage / CurrentEgg.maxhp);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.5f);
                    CurrentEgg.HatchEffect.SetActive(true);
                    CurrentEgg.tweenAnimation.DOPlay();
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEgg.transform, Color.yellow, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                    if (CurrentEgg.hp <= 0)
                        CurrentEgg.gameObject.layer = LayerMask.NameToLayer("EggDie");
                    return;
                }
            }
        }
    }
    void CheckHand(float count = 1)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea, 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Hand"))
                {
                    var CurrentTrap = colliders[0].transform.GetComponent<Trap>();
                    var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * PlayerTable.Instance.skillDamage * Random.Range(0.85f, 1.15f);
                    if (CurrentTrap.hp <= 0)
                        return;
                    CurrentTrap.hp -= damage;
                    CurrentTrap.headHPPanel.ShowEnemyInfo(damage / CurrentTrap.maxhp);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.5f);
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentTrap.transform, Color.yellow, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                    if (CurrentTrap.hp <= 0)
                        CurrentTrap.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                    return;
                }
            }
        }
    }

    void CheckPlayer(float count = 1)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea + addArea, 1 << LayerMask.NameToLayer("Player") | 1 << LayerMask.NameToLayer("Player"));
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
                    float damage = 0;
                    if (1000 < PlayerTable.Instance.def)
                        damage = 1000 * Random.Range(0.85f, 1.15f);
                    else
                        damage = (1000 - PlayerTable.Instance.def) * 1 * Random.Range(0.85f, 1.15f);
                    PlayerCtrl.Instance.UpdatePlayerHp(damage);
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
