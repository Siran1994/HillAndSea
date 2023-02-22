using NaughtyAttributes;
using System;
using System.Collections;
using Tangzx.ABSystem;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

[Serializable]
public class LordEnemyInfo
{   
    public int maxCount;
    public int count;  
    public int lv;
    public int hp;
    public int atk;
    public int EggIndex;
}
//æ´”¢π÷…Ë÷√
public class LordEnemyBorn : MonoBehaviour
{
    public float radius;
    public LordEnemyInfo enemyBorn;
    private Coroutine inits;
    public bool isLord = true;   
    public string LordName;
    EnemyAi currentEnemyAi;    
    public void InitEnemy()
    {
        inits = StartCoroutine(InitEnemys());
    }
    IEnumerator InitEnemys()
    {
        Vector3 point;
        if (RandomPoint(transform.position, radius, out point))
        {
            enemyBorn.count++;
            yield return new WaitForSeconds(0.1f);
            CreateEnemy(point);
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
        return RandomPoint(center, range, out result);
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
            if (inits != null)
                StopCoroutine(inits);
        }
    }

    void CreateEnemy(Vector3 pos)
    {
        AssetBundleManager.Instance.CreatePrefab("LordEnemy." + LordName, (GameObject go) =>
        {
            go.transform.localPosition = pos;
            go.transform.localRotation = Quaternion.identity;
            go.transform.SetParent(this.transform);        
            currentEnemyAi = go.GetComponent<EnemyAi>();           
            currentEnemyAi.isLord = isLord;
            currentEnemyAi.InitData(pos, enemyBorn);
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
        Gizmos.color = new Color(1, 0, 0, 0.2f);
        Gizmos.DrawSphere(transform.position, radius);
    }
}
