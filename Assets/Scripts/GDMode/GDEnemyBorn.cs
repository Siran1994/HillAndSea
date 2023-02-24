using System.Collections;
using UnityEngine;

public class GDEnemyBorn : MonoBehaviour
{
    //ÆÕÍ¨¹ÖË¢ÐÂ
    public EnemyBorn enemyBorn;
    //¹Ì¶¨¹ÖË¢ÐÂ
    public GameObject[] NorEnemys;
    //BossË¢ÐÂ
    public GameObject BossBorn;
    public GameObject BossCG;   
    public Camera camera;
    public Transform FinalPos;    
    private void Start()
    {
        Init();
        Messenger.AddListener("BornNext", delegate
        {
            if (GDModeUi.Instance.bossComing == false && GameManager.Instance.isGodWarMode)
                EnemyBorn();
        });
        Messenger.AddListener("BossBorn", delegate
        {
            StartCoroutine(BossComing());
        });
    }

    private void OnEnable()
    {
        Init();

        TimeManager.Instance.DelayCallBack(4f, delegate
        {
            if (GDModeUi.Instance.bossComing == false && GameManager.Instance.isGodWarMode)
                EnemyBorn();
        });
        TimeManager.Instance.DelayCallBack(40, delegate
        {
            if (GDModeUi.Instance.bossComing == false)
                NorEnemys[0].SetActive(true);
            TimeManager.Instance.DelayCallBack(40, delegate
            {
                if (GDModeUi.Instance.bossComing == false)
                    NorEnemys[1].SetActive(true);
                TimeManager.Instance.DelayCallBack(40, delegate
                {
                    if (GDModeUi.Instance.bossComing == false)
                        NorEnemys[2].SetActive(true);
                    TimeManager.Instance.DelayCallBack(40, delegate
                    {
                        if (GDModeUi.Instance.bossComing == false)
                            NorEnemys[3].SetActive(true);
                        TimeManager.Instance.DelayCallBack(60, delegate
                        {
                            if (GDModeUi.Instance.bossComing == false)
                            {
                                NorEnemys[4].SetActive(true);
                                NorEnemys[5].SetActive(true);
                            }
                        });
                    });
                });
            });
        });
    }
    void Init()
    {     
        BossCG.SetActive(false);
        BossBorn.SetActive(false);
        InitEnemy();
        if (BossBorn.transform.childCount > 0)
        {
            BossBorn.SetActive(false);
            BossBorn.GetComponent<EnemyBorn>().enemyBorn[0].count = 0;
            Destroy(BossBorn.transform.GetChild(0).gameObject);
        }
    }
    IEnumerator BossComing()
    {       
        MusicManager.Instance.audioSource[0].volume = 0;
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        GameManager.Instance.SetCanvasAlpha(0);
        BossCG.SetActive(true);//ÐÌÌì³ö³¡
        yield return new WaitForSeconds(6);
        SceneCtrl.Instance.Player.SetPositionAndRotation(FinalPos.position + Vector3.up * 2f, Quaternion.identity);
        PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
        CameraCtrl.Instance.Follow.CameraDistance = 40f;
        CameraCtrl.Instance.Follow.ShoulderOffset.y = 12f;
        CameraCtrl.Instance.Arm.m_TrackedObjectOffset.y = 12f;
        InitEnemy();
        yield return new WaitForSeconds(2);
        CameraPlay.WidescreenH_OFF();
        BossCG.SetActive(false);//ÐÌÌìÍË³¡
        MusicManager.Instance.PlayMusic(7, 0);
        BossBorn.SetActive(true);
        GameManager.Instance.SetCanvasAlpha(1);
        MusicManager.Instance.audioSource[0].volume = DataManager.Instance.otherSetting.BgmVolume;
    }
    void InitEnemy()
    {
        for (int i = 0; i < NorEnemys.Length; i++)
        {
            if (NorEnemys[i].transform.childCount > 0)
            {
                NorEnemys[i].GetComponent<EnemyBorn>().enemyBorn[0].count = 0;
                Destroy(NorEnemys[i].transform.GetChild(0).gameObject);
            }
            NorEnemys[i].SetActive(false);
        }       
        if (enemyBorn.transform.childCount > 0)
        {
            enemyBorn.enemyBorn[0].count = 0;
            Destroy(enemyBorn.transform.GetChild(0).gameObject);
        }
        enemyBorn.gameObject.SetActive(false);        
    }
    EnemyType[] enemyTypes =
         {
            EnemyType.ÖìÑá,
            EnemyType.»«Ñ‘,
            EnemyType.»ìãç,
            EnemyType.°ÁØÌ,
            EnemyType.Å­ÐÜ,
            EnemyType.ÏàÁø,
            EnemyType.÷éÄ§,
            EnemyType.¿üÄ¾ÀÇ,
            EnemyType.ÇîÆæ            
         };
    void EnemyBorn()
    {
        if (enemyBorn.transform.childCount > 0)
            return;
        else
        {
            enemyBorn.enemyBorn[0].enemyType = enemyTypes[Random.Range(0, enemyTypes.Length)];
            enemyBorn.gameObject.SetActive(true);
            enemyBorn.enemyBorn[0].count = 0;
            enemyBorn.GetComponent<SphereCollider>().enabled = false;
            enemyBorn.GetComponent<SphereCollider>().enabled = true;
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
