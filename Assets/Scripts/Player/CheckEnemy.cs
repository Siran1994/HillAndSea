using UnityEngine;
using DG.Tweening;
using cakeslice;

public class CheckEnemy : MonoBehaviour
{ 
    bool isIn = false;
    SphereCollider sphereCollider;   
    private void Start()
    {
        TryGetComponent(out sphereCollider);
        sphereCollider.radius = DataManager.Instance.otherSetting.CanSeeEnemy;

        Messenger.AddListener("StartBigUp", (int index) =>
        {
            CameraCtrl.Instance.Follow.CameraDistance = 7f;
            CameraCtrl.Instance.Follow.ShoulderOffset.y = 3;
            transform.DOLocalMoveY(1f, 1);
            transform.DOLocalRotate(new Vector3(0, 150, 0), 1);
            transform.DOScale(Vector3.one * 1.1f, 0.2f).OnComplete(delegate
            {
                transform.DOScale(Vector3.one * 0.7f, 0.2f).OnComplete(delegate
                {
                    transform.DOScale(Vector3.one * 1.4f, 0.3f).OnComplete(delegate
                    {
                        transform.DOScale(Vector3.one, 0.3f).OnComplete(delegate
                        {
                            transform.DOScale(Vector3.one * 1.8f, 0.4f).OnComplete(delegate 
                            {
                                TimeManager.Instance.DelayCallBack(2f, delegate
                                 {
                                     transform.DOLocalMoveY(0f, 1).OnComplete(delegate { CameraCtrl.Instance.CameraAdjust(); });
                                     transform.DOLocalRotate(new Vector3(0, 0, 0), 1);
                                     transform.DOScale(Vector3.one, 1);
                                 });                              
                            });
                            CameraPlay.Radial(0.52f, 0.48f, 2f, 0.25f);
                            CameraPlay.Zoom(0.51f, 0.5f, 2f, 0.5f);
                        });
                    });
                });
            }).SetDelay(1.1f);
            AdsorbAllEnemy();          
        });       
    }
    void AdsorbAllEnemy()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 30, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].CompareTag("Enemy"))
                {
                    var currentEnemyAi = colliders[i].GetComponent<EnemyAi>();
                    currentEnemyAi.AICollider.enabled = false;
                    currentEnemyAi.AITrigger.enabled = false;
                 
                    if (currentEnemyAi.currentEnemyInfo.enemyType == EnemyType.¾Þöï|| currentEnemyAi.currentEnemyInfo.enemyType == EnemyType.¾ÅÎ²)
                        return;
                    currentEnemyAi.navMeshAgent.enabled = false;                   
                    currentEnemyAi.transform.DOMove(transform.position + Vector3.up * 1.8f, 2)
                        .OnComplete(delegate
                        {
                            if (currentEnemyAi.dissolve)
                            {
                                currentEnemyAi.dissolve.FadeOut();
                                currentEnemyAi.gameObject.SetActive(false);
                            }
                            else
                                currentEnemyAi.gameObject.SetActive(false);
                            Destroy(currentEnemyAi.OutLineNode.GetComponent<Outline>());
                            Messenger.Broadcast("CanEat", false);
                        });
                    currentEnemyAi.hpPanel.gameObject.SetActive(false);
                    currentEnemyAi.UpdateEnemyHp(99999);
                    HUDText.Instance.Add("- " + 99999, colliders[i].transform.position, AniType.Damage, 2);                   
                }               
            }           
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {           
            var enemyAi = other.GetComponent<EnemyAi>();            
            if (enemyAi.currentEnemyInfo.hp <= 0)
            {
                enemyAi.hpPanel.gameObject.SetActive(false);
                return;
            }
            enemyAi.hpPanel.gameObject.SetActive(true);
        }
        if (other.CompareTag("Boss"))
        {
            var  BossAI = other.GetComponent<BossAI>();
            if (BossAI.currentEnemyInfo.hp <= 0)
            {
                BossAI.hpPanel.gameObject.SetActive(false);
                return;
            }
            BossAI.hpPanel.gameObject.SetActive(true);           
        }       
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            var enemyAi = other.GetComponent<EnemyAi>();
            enemyAi.hpPanel.gameObject.SetActive(false);
            isIn = false;          
            PlayerCtrl.Instance.isAutoRecive = true;           
        }
        if (other.CompareTag("Boss"))
        {
            var BossAI = other.GetComponent<BossAI>();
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
            var enemyAi = other.GetComponent<EnemyAi>();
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
            var BossAI = other.GetComponent<BossAI>();
            if (BossAI.currentEnemyInfo.hp <= 0)
            {
                BossAI.hpPanel.gameObject.SetActive(false);
                return;
            }
            BossAI.hpPanel.gameObject.SetActive(true);
            PlayerCtrl.Instance.isAutoRecive = false;
        }        
    }      
}
