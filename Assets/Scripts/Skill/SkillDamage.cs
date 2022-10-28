using DG.Tweening;
using UnityEngine;

public class SkillDamage : MonoBehaviour
{
    public float SkillArea = 2.5f;
    public float damageRate = 1;//ÉËº¦±¶ÂÊ
    public bool isDelay = false;
    public float delayTime = 0.5f;
    private void OnEnable()
    {
        if (isDelay)
            TimeManager.DelayCallBack(delayTime, delegate { SkillDamageCheck(damageRate); });
        else
            SkillDamageCheck(damageRate);
    }
    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, SkillArea);
    }

    public void SkillDamageCheck(float count = 1)
    {
        CheckEnemy(count);
        CheckEgg(count);
        CheckHand(count);
        CheckBoss(count);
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
        Collider[] colliders = Physics.OverlapSphere(transform.transform.position, SkillArea, 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].transform.CompareTag("Enemy"))
                {                    
                    var CurrentEnemy = colliders[i].transform.GetComponent<EnemyAi>();
                    var damage = (PlayerTable.Instance.atkValue - CurrentEnemy.currentEnemyInfo.def) * PlayerTable.Instance.skillDamage * Random.Range(0.85f, 1.15f) * count;
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                        return;
                    CurrentEnemy.UpdateEnemyHp(damage);
                    CameraPlay.EarthQuakeShake(0.2f, 15, 0.5f);
                    PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEnemy.transform, Color.yellow, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                    Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);
                    if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                    {
                        #region ³Ô¼¦Ä£Ê½
                        if (GameManager.Instance.isGodWarMode)
                        {
                            CurrentEnemy.transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                            {
                                Destroy(CurrentEnemy.gameObject);
                                //×°±¸µôÂä
                                Debug.Log("µôÂä!!!!!!!!!!!!!!!!!!!!!");
                                DropManager.Instance.DropItemOut(colliders[0].transform.position);//µôÂäÏµÍ³ 
                            });
                        }
                        else
                        {
                            Debug.Log("µôÂä!!!!!!!!!!!!!!!!!!!!!");
                            if (DropManager.Instance.isEnableNorMode)
                                DropManager.Instance.DropItemOut(colliders[0].transform.position);//µôÂäÏµÍ³ 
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
}
