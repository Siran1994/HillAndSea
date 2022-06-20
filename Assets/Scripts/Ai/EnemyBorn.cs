using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[System.Serializable]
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

    private BoxCollider areaTrigger;
    private float cameraDis;
    private Coroutine inits;
    private void OnEnable()
    {
        areaTrigger = GetComponent<BoxCollider>();
        areaTrigger.size = new Vector3(radius*2,radius*2,radius*2);
        cameraDis = 120;        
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
                    yield return null;
                    EnemyTable.Instance.GetEnemy(enemyBorn[i].enemyType, point, this);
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
    public void ReBorn(EnemyType enemyType)
    {
        Vector3 point;
        if (RandomPoint(transform.position, radius, out point))
        {
            EnemyTable.Instance.GetEnemy(enemyType, point, this);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player")) InitEnemy();
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            
            if(inits!=null) StopCoroutine(inits);
            //for (int i = 0; i < GameScene.instance.enemyList.childCount; i++)
            //{
            //    if (cameraDis < Vector3.Distance(GameScene.instance.enemyList.GetChild(i).transform.position, GameScene.instance.player.transform.position))
            //    {
            //        AssetsManager.instance.RecycleEnemy(GameScene.instance.enemyList.GetChild(i).name,GameScene.instance.enemyList.GetChild(i).gameObject);
            //        EnemyAI enemy = GameScene.instance.enemyList.GetChild(i).GetComponent<EnemyAI>();
            //        if (!enemy.enemyBornCtr) return;
            //        for (int j = 0; j <enemy.enemyBornCtr.enemyBorn.Count; j++)
            //        {
            //            if (enemy.enemyBornCtr.enemyBorn[j].propID.ToString() == enemy.name)
            //            {
            //                if(enemy.enemyBornCtr.enemyBorn[j].count>0)
            //                    enemy.enemyBornCtr.enemyBorn[j].count--;
            //            }
            //        }
            //    }
            //}
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1, 0, 0,.2f);
        Gizmos.DrawSphere(transform.position, radius);
        
    }
}
