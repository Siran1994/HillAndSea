using UnityEngine;

public class CheckEnemy : MonoBehaviour
{
    EnemyAi enemyAi;
    BossAI BossAI;
    bool isIn = false;
    SphereCollider sphereCollider;
    bool isFindDoor = false;
    private void Start()
    {
        TryGetComponent(out sphereCollider);

        sphereCollider.radius = OtherSetting.Instance.CanSeeEnemy;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemyAi = other.GetComponent<EnemyAi>();            
            if (enemyAi.currentEnemyInfo.hp <= 0)
            {
                enemyAi.hpPanel.SetActive(false);
                return;
            }
            enemyAi.hpPanel.SetActive(true);
        }
        if (other.CompareTag("Boss"))
        {
            BossAI = other.GetComponent<BossAI>();
            if (BossAI.currentEnemyInfo.hp <= 0)
            {
                BossAI.hpPanel.SetActive(false);
                return;
            }
            BossAI.hpPanel.SetActive(true);
            Messenger.Broadcast("FindBoss", BossAI);
        }        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (enemyAi)
                enemyAi.hpPanel.SetActive(false);
            isIn = false;
            PlayerCtrl.Instance.isAutoRecive = true;
        }
        if (other.CompareTag("Boss"))
        {
            if (BossAI)
                BossAI.hpPanel.SetActive(false);
            isIn = false;
            PlayerCtrl.Instance.isAutoRecive = true;
        }
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Enemy") && isIn == false)
        {
            isIn = true;
            enemyAi = other.GetComponent<EnemyAi>();
            if (enemyAi.currentEnemyInfo.hp <= 0)
            {
                enemyAi.hpPanel.SetActive(false);
                return;
            }
            enemyAi.hpPanel.SetActive(true);
            PlayerCtrl.Instance.isAutoRecive = false;
        }
        if (other.CompareTag("Boss") && isIn == false)
        {
            isIn = true;
            BossAI = other.GetComponent<BossAI>();
            if (BossAI.currentEnemyInfo.hp <= 0)
            {
                BossAI.hpPanel.SetActive(false);
                return;
            }
            BossAI.hpPanel.SetActive(true);
            PlayerCtrl.Instance.isAutoRecive = false;
        }        
    }    
}
