using UnityEngine;
using DG.Tweening;
using System.Collections;

public class MagamDown : MonoBehaviour
{
    public GameObject Magam,Border,AniCamera;
    public Sprite sprite;
    public GameObject SkyStone;
    public GameObject HandArea;
    [Header("每轮间隔/s")]
    public float rate;
    [Header("降落轮次")]
    public float count;
    [Header("每轮个数")]
    public float stoneCount;
    [Header("偏移值")]
    public float offset;
   
    private void Start()
    {        
        Magam.transform.localPosition = new Vector3(-349f, 182, 892);
        Border.gameObject.SetActive(true);

        if (LevelMgr.Instance.playerTable.lv > 33)
        {
            InvokeRepeating("StoneRain", 120, 360);           
        }
        if (LevelMgr.Instance.playerTable.lv > 37)
        {
            StartCoroutine(StartMagamFallDown());
        }   

        Messenger.AddListener("StoneRainComing", delegate { InvokeRepeating("StoneRain", 30, 360); });
        Messenger.AddListener("MagamFallComing", delegate 
        {
            if (PlayerPrefs.GetInt("IsDown", 0) == 1)
                return;
            StartCoroutine(MagamFallDown());
        });
    }   



#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TipManager.Instance.ShowWarningImg(sprite, delegate
            {
                StartCoroutine(SkyStoneDown());
            });            
        }
    }
#endif

    void StoneRain()
    {
        TipManager.Instance.ShowWarningImg(sprite, delegate
        {
            StartCoroutine(SkyStoneDown());
        });
    }
    IEnumerator StartMagamFallDown()
    {
        yield return new WaitForSeconds(360);
        if (PlayerPrefs.GetInt("IsDown", 0) == 0)
            StartCoroutine(MagamFallDown());
    }
    IEnumerator MagamFallDown()//岩浆下降
    {        
        yield return new WaitForSeconds(3);
        TipManager.Instance.ShowMissonTips("火山熔岩正在下降,神密洞口出现...");
        yield return new WaitForSeconds(1.5f);
        Magam.transform.DOLocalMoveY(128, 10).SetEase(Ease.Linear)
            .OnStart(delegate 
            {
                GameManager.Instance.eventSystem.enabled = false;
                TipManager.Instance.SetCanvasAlpha(0);
                CameraPlay.WidescreenH_ON(Color.black, 1, AniCamera.GetComponent<Camera>());               
                AniCamera.SetActive(true);
                PlayerCtrl.Instance.isGod = true;
                PlayerCtrl.Instance.canMove = false;
            })
            .OnComplete(delegate
            {
                Border.gameObject.SetActive(false);
                CameraPlay.WidescreenH_OFF();
                TipManager.Instance.SetCanvasAlpha(1);
                TimeManager.Instance.DelayCallBack(2, delegate
                {
                    GameManager.Instance.eventSystem.enabled = true;
                    AniCamera.SetActive(false);
                    PlayerCtrl.Instance.isGod = false;
                    PlayerCtrl.Instance.canMove = true;
                    PlayerPrefs.SetInt("IsDown", 1);
                });                
            });
    }
    IEnumerator SkyStoneDown()
    {
        count -= 1;
        for (int i = 0; i < stoneCount; i++)
        {
            CreateStone();
            yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        }
        yield return new WaitForSeconds(rate);
        if (PlayerCtrl.Instance.isDie || count <= 0)
        {
            count = 3;
            StopCoroutine(SkyStoneDown());
            StartCoroutine(MagamFallDown());
            yield return null;
        }
        else
            StartCoroutine(SkyStoneDown());
    }
    void CreateStone()//创建指示和陨石
    {
        var go = Instantiate(HandArea);
        go.transform.position = PlayerCtrl.Instance.transform.position + new Vector3(Random.Range(-offset, offset), 0, Random.Range(-offset, offset));
        var targetPos = go.transform.position;
        go.GetComponentInChildren<Projector>().orthographicSize = 4;
        Destroy(go, 3f);
        TimeManager.Instance.DelayCallBack(1.5f, delegate
        {
            Destroy(Instantiate(SkyStone, targetPos, Quaternion.identity), 3);
        });
    }
}