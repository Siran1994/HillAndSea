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
    private void Start()
    {
        Magam.transform.localPosition = new Vector3(-349f, 182, 892);
        Border.gameObject.SetActive(true);
        InvokeRepeating("StoneRain", 120, 120);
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
        var go = Instantiate(HandArea);
        go.transform.position = PlayerCtrl.Instance.transform.position;
        var targetPos = go.transform.position;
        go.GetComponentInChildren<Projector>().orthographicSize = 4;
        Destroy(go, 3f);
        yield return new WaitForSeconds(3);
        Destroy(Instantiate(SkyStone, targetPos, Quaternion.identity), 3);
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        Destroy(Instantiate(SkyStone1, targetPos + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10)), Quaternion.identity), 3);
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        Destroy(Instantiate(SkyStone1, targetPos + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10)), Quaternion.identity), 3);
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));       
        Destroy(Instantiate(SkyStone1, targetPos + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10)), Quaternion.identity), 3);
        yield return new WaitForSeconds(Random.Range(0.5f, 1.8f));
        Destroy(Instantiate(SkyStone1, targetPos + new Vector3(Random.Range(-10, 10), 0, Random.Range(-10, 10)), Quaternion.identity), 3);
        yield return new WaitForSeconds(rate);
        if (PlayerCtrl.Instance.isDie || count <= 0)
        {
            count = 4;
            StopCoroutine(SkyStoneDown());
            StartCoroutine(MagamFallDown());
            yield return null;
        }
        else
            StartCoroutine(SkyStoneDown());
    }
}
