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
    [Header("½µÂä¸ß¶ÈY")]
    public float RangY;   
    [Header("½µÂäÆµÂÊ/s")]
    public float rate;
    [Header("½µÂä´ÎÊý")]
    public float count;
    List<Vector3> posList = new List<Vector3>();
    public void Start()
    {       
        Dragon.SetActive(false);
        for (int i = 0; i < LinePos.Length; i++)
        {
            posList.Add(LinePos[i].position);
        }
        if (LevelMgr.Instance.playerTable.lv > 6)
            InvokeRepeating("BossComing", 120, 120);
        else
            Messenger.AddListener("BossComingEvent", delegate { BossComing(); });//¾ÞÁúÀ´Ï®¶¯»­

        Messenger.AddListener("BossComing", delegate { StartCoroutine(HandDown()); });//Ìì½µÁú½Å
    }
    private void OnDestroy()
    {       
        if (LevelMgr.Instance.playerTable.lv > 6)
            CancelInvoke("BossComing");
        else
            Messenger.RemoveListener("BossComingEvent", delegate { BossComing(); });//¾ÞÁúÀ´Ï®¶¯»­
        Messenger.RemoveListener("BossComing", delegate { StartCoroutine(HandDown()); });//Ìì½µÁú½Å
    }
    void BossComing()
    {
        Dragon.transform.localPosition = posList[0];
        Dragon.SetActive(true);
        Dragon.transform
            .DOPath(posList.ToArray(), 40)
            .SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                Dragon.SetActive(false);
            });
        TipManager.Instance.ShowWarningImg(sprite, delegate
        {
            ADManager._instance.onEvent("20secondsAfterFirstGragonAttack");
            Messenger.Broadcast("BossComing");
            MusicManager.Instance.PlayMusic(4, 0);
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
        Destroy(obj, 7f);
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

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            BossComing();
        }
    }
#endif
}
