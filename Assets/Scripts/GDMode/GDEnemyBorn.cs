using System.Collections;
using UnityEngine;
using UniRx;
using System;
using Random = UnityEngine.Random;

public class GDEnemyBorn : MonoBehaviour
{
    //普通怪刷新
    public EnemyBorn enemyBorn;
    //固定怪刷新
    public GameObject[] NorEnemys;
    //Boss刷新
    public GameObject BossBorn;
    public GameObject BossCG;   
    public Camera camera;
    public Transform FinalPos;    
    private void Start()
    {      
        Messenger.AddListener("BossBorn", delegate
        {
            disposable.Dispose();
            StartCoroutine(BossComing());
        });
    }

    private void OnEnable()
    {
        Init();
        StartCoroutine(EnemyComing());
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
    IDisposable disposable;
    IEnumerator EnemyComing()
    {
        yield return new WaitForSeconds(4);
        if (GDModeUi.Instance.bossComing == false && GameManager.Instance.isGodWarMode)
        {
            EnemyBorn();
            disposable = Observable.Interval(TimeSpan.FromSeconds(15))//每隔15秒刷一只怪
                .Where(_ => GDModeUi.Instance.SurplusCount > 1)
                .Subscribe(delegate
                {
                    EnemyBorn();
                })
                .AddTo(this);
        }           
        yield return new WaitForSeconds(40);
        if (GDModeUi.Instance.bossComing == false)
            NorEnemys[0].SetActive(true);
        yield return new WaitForSeconds(40);
        if (GDModeUi.Instance.bossComing == false)
            NorEnemys[1].SetActive(true);
        yield return new WaitForSeconds(40);
        if (GDModeUi.Instance.bossComing == false)
            NorEnemys[3].SetActive(true);
        yield return new WaitForSeconds(60);
        if (GDModeUi.Instance.bossComing == false)
        {
            NorEnemys[4].SetActive(true);
            NorEnemys[5].SetActive(true);
        }
    }

    IEnumerator BossComing()
    {       
        MusicManager.Instance.audioSource[0].volume = 0;
        CameraPlay.WidescreenH_ON(Color.black, 1, camera);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.SetCanvasAlpha(0);
        yield return new WaitForSeconds(0.05f);
        BossCG.SetActive(true);//刑天出场
        yield return new WaitForSeconds(6);
        PlayerCtrl.Instance.transform.parent.SetPositionAndRotation(FinalPos.position + Vector3.up * 2f, Quaternion.identity);
        PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
        CameraCtrl.Instance.Follow.CameraDistance = 40f;
        CameraCtrl.Instance.Follow.ShoulderOffset.y = 12f;
        CameraCtrl.Instance.Arm.m_TrackedObjectOffset.y = 12f;
        yield return new WaitForSeconds(0.05f);
        InitEnemy();
        yield return new WaitForSeconds(2);
        CameraPlay.WidescreenH_OFF();
        yield return new WaitForSeconds(0.05f);
        BossCG.SetActive(false);//刑天退场
        yield return new WaitForSeconds(0.05f);
        MusicManager.Instance.PlayMusic(7, 0);
        BossBorn.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        TipManager.Instance.SetCanvasAlpha(1);
        MusicManager.Instance.audioSource[0].volume = 0.7f;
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
    
    void EnemyBorn()
    {
        if (enemyBorn.transform.childCount > 0)
            return;
        else
        {
            var index = Random.Range(0, GDModeUi.Instance.gDEnemyInfos.Length);
            enemyBorn.enemyBorn[0].enemyType = GDModeUi.Instance.gDEnemyInfos[index].enemyType;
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
