using UnityEngine;

public class GDEnemyBorn : MonoBehaviour
{
    public GameObject[] EnemyBornList;
    public GameObject[] NorEnemys;
    public GameObject BossBorn;
    public GameObject BossCG;
    public CanvasGroup[] canvasGroups;
    public Camera camera;
    public Transform FinalPos;
    int currentIndex = 0;

    void Init()
    {
        BossBorn.SetActive(false);
        BossCG.SetActive(false);
        for (int i = 0; i < NorEnemys.Length; i++)
        {
            if (NorEnemys[i].transform.childCount > 0)
            {
                NorEnemys[i].GetComponent<EnemyBorn>().enemyBorn[0].count = 0;
                Destroy(NorEnemys[i].transform.GetChild(0).gameObject);
            }
            NorEnemys[i].SetActive(false);
        }
        for (int i = 0; i < EnemyBornList.Length; i++)
        {
            if (EnemyBornList[i].transform.childCount > 0)
            {
                EnemyBornList[i].GetComponent<EnemyBorn>().enemyBorn[0].count = 0;
                Destroy(EnemyBornList[i].transform.GetChild(0).gameObject);
            }
            EnemyBornList[i].SetActive(false);
        }
        if (BossBorn.transform.childCount > 0)
        {
            BossBorn.SetActive(false);
            BossBorn.GetComponent<EnemyBorn>().enemyBorn[0].count = 0;
            Destroy(BossBorn.transform.GetChild(0).gameObject);
        }
    }

    private void Start()
    {        
        Messenger.AddListener("BornNext", delegate
        {
            if (GDModeUi.Instance.bossComing == false && EnemyBornList[currentIndex].transform.childCount == 0 && GameManager.Instance.isGodWarMode)
                EnemyBorn();
        });        
        Messenger.AddListener("BossBorn", delegate {
            BossCG.SetActive(true);//刑天出场
            MusicManager.Instance.audioSource[0].volume = 0;
            CameraPlay.WidescreenH_ON(Color.black, 1, camera);
            for (int i = 0; i < canvasGroups.Length; i++)
            {
                canvasGroups[i].alpha = 0;
            }
            TimeManager.DelayCallBack(8, delegate 
            {
                CameraPlay.WidescreenH_OFF();
                BossCG.SetActive(false);//刑天退场
                MusicManager.Instance.PlayMusic(7, 0);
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
            TimeManager.DelayCallBack(6, delegate
             {
                 SceneCtrl.Instance.Player.SetPositionAndRotation(FinalPos.position + Vector3.up * 2f, Quaternion.identity);
                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                 CameraCtrl.Instance.Follow.CameraDistance = 40f;
                 CameraCtrl.Instance.Follow.ShoulderOffset.y = 12f;
                 CameraCtrl.Instance.Arm.m_TrackedObjectOffset.y = 12f;
             });
        });
    }   

    private void OnEnable()
    {
        Init();

        TimeManager.DelayCallBack(4f, delegate 
        {
            if (GameManager.Instance.isGodWarMode)
            {
                EnemyBorn();
            }            
        });
        TimeManager.DelayCallBack(120, delegate
        {
            for (int i = 0; i < NorEnemys.Length - 1; i++)
            {
                NorEnemys[i].SetActive(true);
            }
        });
        TimeManager.DelayCallBack(210, delegate
        {
            NorEnemys[NorEnemys.Length-1].SetActive(true);
        });
    }

   
    void EnemyBorn()
    {
        currentIndex = Random.Range(0, EnemyBornList.Length);
        for (int i = 0; i < EnemyBornList.Length; i++)
        {            
            if (i == currentIndex)
            {
                EnemyBornList[i].SetActive(true);
                EnemyBornList[i].GetComponent<EnemyBorn>().enemyBorn[0].count = 0;
                EnemyBornList[i].GetComponent<SphereCollider>().enabled = false;
                EnemyBornList[i].GetComponent<SphereCollider>().enabled = true;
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
