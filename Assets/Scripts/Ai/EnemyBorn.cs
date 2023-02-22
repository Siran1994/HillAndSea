using System;
using System.Collections;
using System.Collections.Generic;
using Tangzx.ABSystem;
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
    public List<EnemyCount> enemyBorn = new List<EnemyCount>();

    private Coroutine inits;

    private void OnDisable()
    {
        if (enemyBorn.Count > 0)
        {
            for (int i = 0; i < enemyBorn.Count; i++)
            {
                enemyBorn[i].count = 0;
            }
        }
        for (int i = 0; i < transform.childCount; i++)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
    }
    public void InitEnemy()
    {
        inits = StartCoroutine(InitEnemys());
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
                    yield return new WaitForSeconds(0.2f);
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
            RecycleOrSetFreeEnemy(true);
        }            
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {            
            if(inits!=null)
                StopCoroutine(inits);           
        }
    }

    void CreateEnemy(EnemyType enemyType,Vector3 pos)
    {
        AssetBundleManager.Instance.CreatePrefab("Enemy."+ enemyType.ToString(), (GameObject go) =>
        {
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.SetParent(this.transform);
            go.GetComponent<EnemyAi>().InitData(pos);
        });       
    }

    void RecycleOrSetFreeEnemy(bool isSetFree)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (i != 0)
                transform.GetChild(i).gameObject.SetActive(isSetFree);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0,0.2f);
        Gizmos.DrawSphere(transform.position, radius);        
    }   
}
