using UnityEngine;

public class GDEnemyBorn : MonoBehaviour
{
    public GameObject[] EnemyBornList;
    public GameObject BossBorn;
    public GameObject BossAppear;

    public GameObject[] NorEnemys;

    public CanvasGroup[] canvasGroups;
    public Camera camera;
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
            BossAppear.SetActive(true);//刑天出场
            MusicManager.Instance.audioSource[0].volume = 0;
            CameraPlay.WidescreenH_ON(Color.black, 1, camera);
            for (int i = 0; i < canvasGroups.Length; i++)
            {
                canvasGroups[i].alpha = 0;
            }
            TimeManager.DelayCallBack(7, delegate 
            {
                CameraPlay.WidescreenH_OFF();
                BossAppear.SetActive(false);//刑天退场
                BossBorn.SetActive(true);
                for (int i = 0; i < canvasGroups.Length; i++)
                {
                    canvasGroups[i].alpha = 1;
                }
                for (int i = 0; i < NorEnemys.Length; i++)
                {
                    NorEnemys[i].SetActive(false);
                }
                for (int i = 0; i < EnemyBornList.Length; i++)
                {
                    EnemyBornList[i].SetActive(false);
                }
                MusicManager.Instance.audioSource[0].volume = OtherSetting.Instance.BgmVolume;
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
