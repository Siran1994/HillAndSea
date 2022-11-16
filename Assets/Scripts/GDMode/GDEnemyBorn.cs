using UnityEngine;

public class GDEnemyBorn : MonoBehaviour
{
    public GameObject[] EnemyBornList;
    public GameObject BossBorn;
    public GameObject BossAppear;

    public GameObject[] NorEnemys;
    private void Start()
    {
        Init();

        TimeManager.DelayCallBack(4f, delegate { EnemyBorn(); });
        Messenger.AddListener("BornNext", delegate
        {
            if (GDModeUi.bossComing==false)
                EnemyBorn();
        });
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {
            if (isGDMode)
            {
                EnemyBorn();
            }
            else
            {
                for (int i = 0; i < EnemyBornList.Length; i++)
                {
                    if (EnemyBornList[i].transform.childCount > 0)
                    {
                        Destroy(EnemyBornList[i].transform.GetChild(0).gameObject);
                    }
                    EnemyBornList[i].SetActive(false);
                }
            }
        });
        Messenger.AddListener("BossBorn", delegate {          
            BossAppear.SetActive(true);
            TimeManager.DelayCallBack(7, delegate 
            {
                BossAppear.SetActive(false);
                BossBorn.SetActive(true);
                for (int i = 0; i < NorEnemys.Length; i++)
                {
                    NorEnemys[i].SetActive(false);
                }
                for (int i = 0; i < EnemyBornList.Length; i++)
                {
                    EnemyBornList[i].SetActive(false);
                }
            });
        });
    }

    private void Init()
    {
        BossBorn.SetActive(false);
        BossAppear.SetActive(false);
        for (int i = 0; i < NorEnemys.Length; i++)
        {
            NorEnemys[i].SetActive(true);
        }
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

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Messenger.Broadcast("BossBorn");
        }
    }
}
