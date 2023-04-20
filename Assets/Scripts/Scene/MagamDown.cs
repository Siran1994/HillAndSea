using UnityEngine;
using DG.Tweening;
using System.Collections;

public class MagamDown : MonoBehaviour
{
    public GameObject Magam,Border;
    public Sprite sprite;
    public GameObject SkyStone, SkyStone1;
    public GameObject HandArea;
    [Header("降落频率/s")]
    public float rate;
    [Header("降落次数")]
    public float count;
    bool isMagamFall = false;
    private void Start()
    {
        isMagamFall = false;
        Magam.transform.localPosition = new Vector3(-349f, 182, 892);
        Border.gameObject.SetActive(true);

        if (LevelMgr.Instance.playerTable.lv > 33)
            InvokeRepeating("StoneRain", 120, 120);
        else
            Messenger.AddListener("StoneRainComing", delegate { InvokeRepeating("StoneRain", 0, 120); });
        Messenger.AddListener("MagamFallComing", delegate { isMagamFall = true; });
    }
    private void OnDestroy()
    {
        if (LevelMgr.Instance.playerTable.lv > 33)
            CancelInvoke("StoneRain");
        else
            Messenger.RemoveListener("StoneRainComing", delegate { InvokeRepeating("StoneRain", 0, 120); });
        Messenger.RemoveListener("MagamFallComing", delegate { isMagamFall = true; });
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
    IEnumerator MagamFallDown()//岩浆下降
    {
        yield return new WaitForSeconds(120);
        TipManager.Instance.ShowMissonTips("火山熔岩正在下降,神密洞口出现...");
        Magam.transform.DOLocalMoveY(128, 8).SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                Border.gameObject.SetActive(false);
            });
    }

    IEnumerator SkyStoneDown()
    {     
        count -= 1;
        CreateStone();      
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        CreateStone();
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        CreateStone();
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        CreateStone();
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));     
        CreateStone();
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        CreateStone();
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        CreateStone();
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        CreateStone();
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        CreateStone();
        yield return new WaitForSeconds(rate);
        if (PlayerCtrl.Instance.isDie || count <= 0)
        {
            count = 4;
            StopCoroutine(SkyStoneDown());
            if (isMagamFall)
                StartCoroutine(MagamFallDown());
            yield return null;
        }
        else
            StartCoroutine(SkyStoneDown());
    }



    void CreateStone()//创建指示和陨石
    {
        var go = Instantiate(HandArea);
        go.transform.position = PlayerCtrl.Instance.transform.position + new Vector3(Random.Range(-15, 15), 0, Random.Range(-15, 15));
        var targetPos = go.transform.position;
        go.GetComponentInChildren<Projector>().orthographicSize = 4;
        Destroy(go, 3f);
        TimeManager.Instance.DelayCallBack(1.5f, delegate
        {
            Destroy(Instantiate(SkyStone, targetPos, Quaternion.identity), 3);
        });
    }
}
