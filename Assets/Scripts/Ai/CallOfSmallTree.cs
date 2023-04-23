using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class CallOfSmallTree : MonoBehaviour
{   
    public GameObject TreeBaby;
    public Transform BornPos;
    public static int Count = 0;

    void OnEnable()
    {
        if (Count <= 6)
            StartCoroutine(InitEnemys());
        else
            StopCoroutine(InitEnemys());
    }

    IEnumerator InitEnemys()
    {
        yield return new WaitForSeconds(0.5f);
        Vector3 point;
        for (int i = 0; i < 3; i++)
        {
            CreateEnemy(BornPos.position);
            yield return new WaitForSeconds(0.5f);
        }
    }

    void CreateEnemy(Vector3 pos)
    {
        var go = Instantiate(
                        TreeBaby,
                        pos,
                        Quaternion.identity);
        var index = go.GetComponent<TreeBaby>().ChangeSkin();
        var ai = go.GetComponent<EnemyAi>();
        
        go.transform.SetParent(transform.parent.parent);
        ai.InitData(pos);
        switch (index)
        {
            case 0:
                ai.hpPanel.InitData(ai.currentEnemyInfo.lv, "人参果·鲁莽");                         
                break;
            case 1:
                ai.hpPanel.InitData(ai.currentEnemyInfo.lv, "人参果·勇敢");             
                break;
            case 2:
                ai.hpPanel.InitData(ai.currentEnemyInfo.lv, "人参果·胆小");
                break;
        }       
        Count += 1;
        //Debug.Log("当前树精数量" + Count);
    }   
}
