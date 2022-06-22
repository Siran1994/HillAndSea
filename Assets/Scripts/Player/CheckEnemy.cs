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
        if (other.CompareTag("Enemy")&& isIn==false)
        {
            isIn = true;
            enemyAi = other.GetComponent<EnemyAi>();
            enemyAi.hpPanel.SetActive(true);            
        }
    }

}
