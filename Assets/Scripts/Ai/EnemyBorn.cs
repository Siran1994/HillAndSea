using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

[Serializable]
public class EnemyCount 
{
    public EnemyType enemyType;
    public int maxCount;
    public int count;
}

public class EnemyBorn : MonoBehaviour
{
    public float radius;
    public List<EnemyCount> enemyBorn=new List<EnemyCount>();
  
    private Coroutine inits;

    public bool isPlayerIn = false;
    EnemyAi chaseAi;
    private void Start()
    {
        Messenger.AddListener("ChaseAiComingEvent", delegate 
        {
            if (isPlayerIn)
            {
                if (transform.GetChild(0).TryGetComponent(out chaseAi))
                {
                    chaseAi.SetFreeChaseAi();
                }
            }
        });
    }
    public void InitEnemy()
    {
        inits= StartCoroutine(InitEnemys());
    }
    IEnumerator InitEnemys()
    {
        Vector3 point;
        for (int i = 0; i < enemyBorn.Count; i++)
        {
            int creteNum = enemyBorn[i].maxCount - enemyBorn[i].count;
            for (int j = 0; j < creteNum; j++)
            {
                if (RandomPoint(transform.position, radius, out point))
                {
                    enemyBorn[i].count++;
                    yield return new WaitForSeconds(0.05f);
                    CreateEnemy(enemyBorn[i].enemyType, point);                    
                }
            }
        }
    }
    bool RandomPoint(Vector3 center, float range, out Vector3 result)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
        {
            result = hit.position;
            return true;
        }
        result = Vector3.zero;
        return RandomPoint(center,range,out result);
    }   
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (transform.childCount <= 0)
                InitEnemy();
            isPlayerIn = true;
            RecycleOrSetFreeEnemy(true);
        }
            
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {            
            if(inits!=null)
                StopCoroutine(inits);
          //  RecycleOrSetFreeEnemy(false);
            isPlayerIn = false;
        }
    }

    void CreateEnemy(EnemyType enemyType,Vector3 pos)
    {
        var go = Instantiate(
                        EnemyTable.Instance.GetEnemyInfo(enemyType).prefab,
                        pos,
                        Quaternion.identity);
        go.transform.SetParent(this.transform);       
        go.GetComponent<EnemyAi>().InitData(pos);
    }

    void RecycleOrSetFreeEnemy(bool isSetFree)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (i!=0)
            {
                transform.GetChild(i).gameObject.SetActive(isSetFree);
            }           
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0,.2f);
        Gizmos.DrawSphere(transform.position, radius);        
    }   
}
