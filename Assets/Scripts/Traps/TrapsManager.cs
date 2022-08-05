using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

/*****************************************
	 文件:   TrapsManager.cs
	 作者:   Siran
	 日期:   2021/6/25 17:56:44
	 功能:   Nothing
 *****************************************/
[HelpURL("https://github.com/Siran1994")]
public class TrapsManager : MonoBehaviour
{
    public GameObject[] Traps;

    public GameObject[] Eggs;
   
    [Header("降落高度Y")]
    public float RangY;  
    [Header("降落频率/s")]
    public float rate;
    [Header("降落次数")]
    public float count;
    private void Start()
    {        
        Messenger.AddListener("BossComing", delegate
        {           
            StartCoroutine(HandDown());
        });

        Messenger.AddListener("EggComing", delegate
        {
            StartCoroutine(EggDown());
        });       
    }

    IEnumerator HandDown()
    {
        count -= 1;
        yield return new WaitForSeconds(rate);
        GameObject obj = Instantiate(Traps[Random.Range(0, Traps.Length)],
                PlayerCtrl.Instance.transform.position + new Vector3(0, RangY, 0),
                Quaternion.Euler(0, -138f, 0));

        obj.transform.localScale = Vector3.zero;
        obj.transform.DOScale(Vector3.one * 5, 2f);
        Destroy(obj, 5f);
        yield return new WaitForSeconds(rate);
        if (PlayerCtrl.Instance.isDie || count <= 0)
        {
            StopCoroutine(HandDown());
            yield return null;
        }
        else
            StartCoroutine(HandDown());
    }

    IEnumerator EggDown() //掉蛋
    {
        yield return new WaitForSeconds(1);
        GameObject obj = Instantiate(Eggs[Random.Range(0, Eggs.Length)],PlayerCtrl.Instance.transform.parent);        
        obj.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + new Vector3(0, RangY, 0);     
        obj.transform.localScale = Vector3.zero;
        obj.transform.DOScale(Vector3.one * 17, 2f);    
    }

    Vector3 RandomPoint(Vector3 center, float range)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return Vector3.zero;
    }
}
