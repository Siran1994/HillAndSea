using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class DragonFly : MonoBehaviour
{
    public Transform[] LinePos;
    public GameObject Dragon;
    public Sprite sprite;

    public GameObject Hand;
    [Header("½µÂä·¶Î§X")]
    public float RangX = 0.3f;
    [Header("½µÂä¸ß¶ÈY")]
    public float RangY;
    [Header("½µÂä·¶Î§Z")]
    public float RangZ = 0.3f;
    [Header("½µÂäÆµÂÊ/s")]
    public float rate;
    [Header("½µÂä´ÎÊı")]
    public float count;
    List<Vector3> posList = new List<Vector3>();
    public void Start()
    {
        GameManager.Instance.DragonWarning.gameObject.SetActive(false);
        Dragon.SetActive(false);
        for (int i = 0; i < LinePos.Length; i++)
        {
            posList.Add(LinePos[i].position);
        }

        Messenger.AddListener("BossComingEvent", delegate { BossComing(); });//¾ŞÁúÀ´Ï®¶¯»­

        Messenger.AddListener("BossComing", delegate
        {
            StartCoroutine(HandDown());//Ìì½µÁú½Å
        });
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Messenger.Broadcast("BossComingEvent");
        }
    }
#endif

    void BossComing()
    {
        Dragon.transform.localPosition = posList[0];
        Dragon.SetActive(true);
        Dragon.transform
            .DOPath(posList.ToArray(), 30)
            .SetEase(Ease.Linear)
            .OnComplete(delegate 
            {
                Dragon.SetActive(false);
            });
        TimeManager.DelayCallBack(3, delegate
        {          
            GameManager.Instance.DragonWarning.sprite = sprite;
            GameManager.Instance.DragonWarning.gameObject.SetActive(true);
            GameManager.Instance.DragonWarning.DOFade(1, 1)
            .OnComplete(delegate
            {
                MusicManager.Instance.PlaySound(20);
                GameManager.Instance.DragonWarning.DOFade(0, 0.7f)
                .OnComplete(delegate
                {
                    GameManager.Instance.DragonWarning.DOFade(1, 0.7f)
                   .OnComplete(delegate
                   {
                       MusicManager.Instance.PlaySound(20);
                       GameManager.Instance.DragonWarning.DOFade(0, 0.7f).OnComplete(delegate
                       {
                           GameManager.Instance.DragonWarning.DOFade(1, 0.7f)
                           .OnComplete(delegate
                           {
                               MusicManager.Instance.PlaySound(20);
                               GameManager.Instance.DragonWarning.DOFade(0, 1).OnComplete(delegate
                               {
                                   ADManager._instance.onEvent("20secondsAfterFirstGragonAttack");
                                   Messenger.Broadcast("BossComing");
                                   GameManager.Instance.DragonWarning.gameObject.SetActive(false);
                                   MusicManager.Instance.PlayMusic(4, 0);
                               });
                           });
                       });
                   });
                });
            });
        });
    }

    IEnumerator HandDown()
    {
        count -= 1;
        yield return new WaitForSeconds(rate);
        GameObject obj = Instantiate(Hand,
                PlayerCtrl.Instance.transform.position + new Vector3(0, RangY, 0),
                Quaternion.Euler(0, -138f, 0));

        obj.transform.localScale = Vector3.zero;
        obj.transform.DOScale(Vector3.one * 5, 2f);
        Destroy(obj, 6f);
        yield return new WaitForSeconds(rate);
        if (PlayerCtrl.Instance.isDie || count <= 0)
        {
            count = 3;
            StopCoroutine(HandDown());
            yield return null;
        }
        else
            StartCoroutine(HandDown());
    }

}
