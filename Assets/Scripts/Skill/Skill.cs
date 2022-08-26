using UnityEngine;
public class Skill : MonoBehaviour
{
    public string SkillName;
    public float SkillCD;
    public float SkillArea;
    public float SkillDamageRate = 1.5f;
    public GameObject SkillInstance; 

    private void Start()
    {        
        SkillInstance.SetActive(false);       
    }

    public void SetFree()
    {
        SkillInstance.SetActive(true);      
        SkillInstance.transform.parent = PlayerCtrl.Instance.transform.parent;
        SkillInstance.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + PlayerCtrl.Instance.transform.forward * 2+new Vector3(0,0.2f,0);
        if (SkillName == "µØ±¬" || SkillName == "±ùËª±¬" || SkillName == "±¬ÁÑ½¦")
        {

        }
        else
            SkillInstance.transform.localRotation = PlayerCtrl.Instance.transform.localRotation;

        SkillDamageCheck();
        TimeManager.DelayCallBack(SkillCD, delegate
        {            
            SkillInstance.SetActive(false);
            SkillInstance.transform.SetParent(PlayerCtrl.Instance.PlayerModel.transform);
            SkillInstance.transform.localPosition = Vector3.zero;
        });
    }

    public void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(SkillInstance.transform.position, SkillArea);
    }
    void SkillDamageCheck()
    {
        Collider[] colliders = Physics.OverlapSphere(SkillInstance.transform.position, SkillArea , 1 << LayerMask.NameToLayer("Enemy") | 1 << LayerMask.NameToLayer("Egg"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;          
            if (colliders[0].transform.CompareTag("Prop"))
            {
                var CurrentEgg = colliders[0].transform.GetComponent<Egg>();
                var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * 1.5f * UnityEngine.Random.Range(0.85f, 1.15f);
                if (CurrentEgg.hp <= 0)
                    return;
                CurrentEgg.hp -= damage;
                CurrentEgg.headHPPanel.ShowEnemyInfo(damage / CurrentEgg.maxhp);
                CameraPlay.EarthQuakeShake(0.5f, 30, 2f);
                CurrentEgg.HatchEffect.SetActive(true);
                CurrentEgg.tweenAnimation.DOPlay();
                PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEgg.transform, Color.red, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                if (CurrentEgg.hp <= 0)
                    CurrentEgg.gameObject.layer = LayerMask.NameToLayer("EggDie");
            }
            else if (colliders[0].transform.CompareTag("Hand"))
            {
                var CurrentTrap = colliders[0].transform.GetComponent<Trap>();
                var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * 1.5f * UnityEngine.Random.Range(0.85f, 1.15f);
                if (CurrentTrap.hp <= 0)
                    return;
                CurrentTrap.hp -= damage;
                CurrentTrap.headHPPanel.ShowEnemyInfo(damage / CurrentTrap.maxhp);
                CameraPlay.EarthQuakeShake(0.5f, 30, 2f);
                PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentTrap.transform, Color.red, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                if (CurrentTrap.hp <= 0)
                    CurrentTrap.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
            }
            else if (colliders[0].transform.CompareTag("Enemy"))
            {             
                var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
                var damage = (PlayerTable.Instance.atkValue - CurrentEnemy.currentEnemyInfo.def) * 1.5f * UnityEngine.Random.Range(0.85f, 1.15f);
                if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                    return;              
                CurrentEnemy.UpdateEnemyHp(damage);
                CameraPlay.EarthQuakeShake(0.5f, 30, 2f);
                PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEnemy.transform, Color.red, 100, 20f, -1f, 4f, bl_Guidance.Damage);
                Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, true);
                if (CurrentEnemy.currentEnemyInfo.hp <= 0)
                {                    
                    CurrentEnemy.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                }
                TimeManager.DelayCallBack(5f, delegate { Messenger.Broadcast("ShowEnemyInfo", CurrentEnemy.currentEnemyInfo, false); });
            }
            else
            {
                for (int i = 0; i < colliders.Length; i++)
                {
                    if (colliders[i].transform.CompareTag("Boss"))
                    {                      
                        var  tmpBossAI = colliders[i].transform.GetComponent<BossAI>();
                        var damage = (PlayerTable.Instance.atkValue - tmpBossAI.currentEnemyInfo.def) * 1.5f * UnityEngine.Random.Range(0.85f, 1.15f);
                        if (tmpBossAI.currentEnemyInfo.hp <= 0)
                            return;
                        tmpBossAI.UpdateEnemyHp(damage);
                        CameraPlay.EarthQuakeShake(0.5f, 30, 2f);
                        PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, tmpBossAI.transform, Color.red, 4, 20f, -1f, 4f, bl_Guidance.Damage);
                        Messenger.Broadcast("ShowEnemyInfo", tmpBossAI.currentEnemyInfo, true);
                        if (tmpBossAI.currentEnemyInfo.hp <= 0)
                            tmpBossAI.gameObject.layer = LayerMask.NameToLayer("EnemyDie");                       
                        return;
                    }
                }
            }
        }
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("Prop"))
    //    {
    //        var CurrentEgg = other.GetComponent<Egg>();
    //        var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * 1.5f * UnityEngine.Random.Range(0.85f, 1.15f);
    //        if (CurrentEgg.hp <= 0)
    //            return;
    //        CurrentEgg.hp -= damage;
    //        CurrentEgg.headHPPanel.ShowEnemyInfo(damage / CurrentEgg.maxhp);
    //        CameraPlay.EarthQuakeShake(0.5f, 30, 2f);
    //        CurrentEgg.HatchEffect.SetActive(true);
    //        CurrentEgg.tweenAnimation.DOPlay();
    //        PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentEgg.transform, Color.red, 100, 20f, -1f, 4f, bl_Guidance.Damage);
    //        if (CurrentEgg.hp <= 0)
    //        {
    //            CurrentEgg.gameObject.layer = LayerMask.NameToLayer("EggDie");
    //            gameObject.layer = 2;
    //        }               
    //    }
    //    if (other.CompareTag("Hand"))
    //    {
    //        var CurrentTrap = other.GetComponent<Trap>();
    //        var damage = (PlayerTable.Instance.atkValue - PlayerTable.Instance.def) * 1.5f * UnityEngine.Random.Range(0.85f, 1.15f);
    //        if (CurrentTrap.hp <= 0)
    //            return;
    //        CurrentTrap.hp -= damage;
    //        CurrentTrap.headHPPanel.ShowEnemyInfo(damage / CurrentTrap.maxhp);
    //        CameraPlay.EarthQuakeShake(0.5f, 30, 2f);
    //        PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, CurrentTrap.transform, Color.red, 100, 20f, -1f, 4f, bl_Guidance.Damage);
    //        if (CurrentTrap.hp <= 0)
    //        {
    //            CurrentTrap.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
    //            gameObject.layer = 2;
    //        }               
    //    }
    //    if (other.CompareTag("Enemy"))
    //    {
    //        var enemyAi = other.GetComponent<EnemyAi>();
    //        if (enemyAi.currentEnemyInfo.hp <= 0)
    //        {
    //            enemyAi.hpPanel.gameObject.SetActive(false);
    //            return;
    //        }
    //        enemyAi.hpPanel.gameObject.SetActive(true);

    //        var damage = (PlayerTable.Instance.atkValue - enemyAi.currentEnemyInfo.def) * SkillDamageRate * UnityEngine.Random.Range(0.85f, 1.15f);
    //        if (enemyAi.currentEnemyInfo.hp <= 0)
    //            return;           
    //        enemyAi.UpdateEnemyHp(damage);
    //        CameraPlay.EarthQuakeShake(0.5f, 30, 2f);
    //        PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, enemyAi.transform, Color.red, 100, 20f, -1f, 4f, bl_Guidance.Damage);
    //        Messenger.Broadcast("ShowEnemyInfo", enemyAi.currentEnemyInfo, true);
    //        if (enemyAi.currentEnemyInfo.hp <= 0)
    //        {             
    //            enemyAi.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
    //            gameObject.layer = 2;
    //        }
    //        TimeManager.DelayCallBack(5f, delegate { Messenger.Broadcast("ShowEnemyInfo", enemyAi.currentEnemyInfo, false); });
    //    }
    //    if (other.CompareTag("Boss"))
    //    {
    //        var BossAI = other.GetComponent<BossAI>();
    //        if (BossAI.currentEnemyInfo.hp <= 0)
    //        {
    //            BossAI.hpPanel.gameObject.SetActive(false);
    //            return;
    //        }
    //        BossAI.hpPanel.gameObject.SetActive(true);
    //        var damage = (PlayerTable.Instance.atkValue - BossAI.currentEnemyInfo.def) * SkillDamageRate * UnityEngine.Random.Range(0.85f, 1.15f);
    //        if (BossAI.currentEnemyInfo.hp <= 0)
    //            return;
    //        BossAI.UpdateEnemyHp(damage);
    //        CameraPlay.EarthQuakeShake(0.5f, 30, 2f);
    //        PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)damage, BossAI.transform, Color.red, 4, 20f, -1f, 4f, bl_Guidance.Damage);
    //        Messenger.Broadcast("ShowEnemyInfo", BossAI.currentEnemyInfo, true);
    //        if (BossAI.currentEnemyInfo.hp <= 0)
    //        {
    //            BossAI.gameObject.layer = LayerMask.NameToLayer("EnemyDie");
    //            gameObject.layer = 2;
    //        }                
    //    }
    //}

}
