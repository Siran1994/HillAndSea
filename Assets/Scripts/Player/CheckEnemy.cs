using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckEnemy : MonoBehaviour
{
    EnemyAi enemyAi;
    bool isIn = false;
    SphereCollider sphereCollider;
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
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemyAi.hpPanel.SetActive(false);
            isIn = false;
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
        }
    }

    //int frameCount = 2;

    //private void FixedUpdate()
    //{
    //    if (Time.frameCount% frameCount==0)
    //    {
    //        Collider[] colliders = Physics.OverlapSphere(new Vector3(transform.position.x, transform.position.y, transform.position.z), 20, 1 << LayerMask.NameToLayer("Enemy"));
    //        for (int i = 0; i < colliders.Length; i++)
    //        {
    //            enemyAi = colliders[i].GetComponent<EnemyAi>();
    //            if (enemyAi.currentEnemyInfo.hp <= 0)
    //            {
    //                enemyAi.hpPanel.SetActive(false);
    //                return;
    //            }
    //            enemyAi.hpPanel.SetActive(true);
    //        }
    //    }
    //}
}
