using UnityEngine;
using DG.Tweening;
using System.Collections.Generic;

public class CheckEnemy : MonoBehaviour
{
    EnemyAi enemyAi;
    BossAI BossAI;
    bool isIn = false;
    SphereCollider sphereCollider;   
    private void Start()
    {
        TryGetComponent(out sphereCollider);

        sphereCollider.radius = OtherSetting.Instance.CanSeeEnemy;
        Messenger.AddListener("BigUpSuccess", delegate
         {
             transform.DOLocalMoveY(0f, 1);
             transform.DOLocalRotate(new Vector3(0, 0, 0), 1);
             transform.DOScale(Vector3.one, 1);
         });

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {           
            enemyAi = other.GetComponent<EnemyAi>();            
            if (enemyAi.currentEnemyInfo.hp <= 0)
            {
                enemyAi.hpPanel.gameObject.SetActive(false);
                return;
            }
            enemyAi.hpPanel.gameObject.SetActive(true);
        }
        if (other.CompareTag("Boss"))
        {
            BossAI = other.GetComponent<BossAI>();
            if (BossAI.currentEnemyInfo.hp <= 0)
            {
                BossAI.hpPanel.gameObject.SetActive(false);
                return;
            }
            BossAI.hpPanel.gameObject.SetActive(true);
            Messenger.Broadcast("FindBoss", BossAI);
        }        
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (enemyAi)
                enemyAi.hpPanel.gameObject.SetActive(false);
            isIn = false;
            PlayerCtrl.Instance.isAutoRecive = true;           
        }
        if (other.CompareTag("Boss"))
        {
            if (BossAI)
                BossAI.hpPanel.gameObject.SetActive(false);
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
                enemyAi.hpPanel.gameObject.SetActive(false);
                return;
            }
            enemyAi.hpPanel.gameObject.SetActive(true);
            PlayerCtrl.Instance.isAutoRecive = false;
        }
        if (other.CompareTag("Boss") && isIn == false)
        {
            isIn = true;
            BossAI = other.GetComponent<BossAI>();
            if (BossAI.currentEnemyInfo.hp <= 0)
            {
                BossAI.hpPanel.gameObject.SetActive(false);
                return;
            }
            BossAI.hpPanel.gameObject.SetActive(true);
            PlayerCtrl.Instance.isAutoRecive = false;
        }        
    }

    bool BigUpAni = false;   
    private void LateUpdate()
    {
        if (GamePanel.isBigUping && BigUpAni == false)
        {          
            BigUpAni = true;
            transform.DOLocalMoveY(1.5f, 1);
            transform.DOLocalRotate(new Vector3(0, 150, 0), 1);
            transform.DOScale(Vector3.one * 1.5f, 1);

            AdsorbAllEnemy();
        }
        if (GamePanel.isBigUping==false && BigUpAni == true)
        {          
            BigUpAni = false;
            transform.DOLocalMoveY(0f, 1);
            transform.DOLocalRotate(new Vector3(0, 0, 0), 1);
            transform.DOScale(Vector3.one, 1);
        }
    }

    void AdsorbAllEnemy()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 100, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].GetComponent<EnemyAi>().navMeshAgent.enabled = false;
                colliders[i].transform.DOMove(transform.position + Vector3.up * 1.8f, 3);

               // colliders[i].transform.DOScale(Vector3.one * 0.3f, 2.5f);
                colliders[i].GetComponent<EnemyAi>().UpdateEnemyHp(99999);
                PlayerCtrl.Instance.HUDRoot.NewText("- " + (int)99999, colliders[i].transform, Color.red, 100, 20f, -1f, 4f, bl_Guidance.Damage);
            }
        }
    }
}
