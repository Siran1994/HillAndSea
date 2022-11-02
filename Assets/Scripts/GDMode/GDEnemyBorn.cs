using UnityEngine;

public class GDEnemyBorn : MonoBehaviour
{
    public GameObject[] EnemyBornList;

    int index = 0;
    private void Start()
    {
        TimeManager.DelayCallBack(4f, delegate { EnemyBorn(); });
        Messenger.AddListener("BornNext", delegate
        {
            EnemyBorn();
        });
    }

    void EnemyBorn()
    {
        var index = Random.Range(0, EnemyBornList.Length);
        for (int i = 0; i < EnemyBornList.Length; i++)
        {
            if (i == index)
            {
                EnemyBornList[i].SetActive(true);
                EnemyBornList[i].GetComponent<EnemyBorn>().enemyBorn[0].count = 0;
                EnemyBornList[i].GetComponent<SphereCollider>().enabled = false;
                EnemyBornList[i].GetComponent<SphereCollider>().enabled = true;
            }
            else
            {
                EnemyBornList[i].SetActive(false);
            }
        }
    }
}
