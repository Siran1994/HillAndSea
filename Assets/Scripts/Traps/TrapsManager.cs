using DG.Tweening;
using System.Collections;
using UnityEngine;
/*****************************************
	 文件:   TrapsManager.cs
	 作者:   Siran
	 日期:   2021/6/25 17:56:44
	 功能:   Nothing
 *****************************************/
[HelpURL("https://github.com/Siran1994")]
public class TrapsManager : MonoBehaviour
{
    public GameObject[] Eggs;
    public Sprite sprite;

    [Header("降落范围X")]
    public float RangX = 0.3f;
    [Header("降落高度Y")]
    public float RangY;
    [Header("降落范围Z")]
    public float RangZ = 0.3f;
    [Header("降落频率/s")]   
    public float rate;
    [Header("降落次数")]
    public float count;
    private void Start()
    {
        Messenger.AddListener("EggComing", delegate
        {
            StartCoroutine(EggDown());
        });
        Messenger.AddListener("EggComingEvent", delegate { EggComing(); });
    }
    IEnumerator EggDown() //掉蛋
    {
        yield return new WaitForSeconds(1);
        GameObject obj = Instantiate(Eggs[Random.Range(0, Eggs.Length)],PlayerCtrl.Instance.transform.parent);
        obj.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + new Vector3(Random.Range(-RangX, RangX), RangY, Random.Range(-RangZ, RangZ));
        obj.transform.localScale = Vector3.zero;
        obj.transform.DOScale(Vector3.one * 10, 2f);
        obj.transform.parent = PlayerCtrl.Instance.transform.parent.parent;
    }

    void EggComing()
    {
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
                                   Messenger.Broadcast("EggComing");
                                   GameManager.Instance.DragonWarning.gameObject.SetActive(false);
                                   GameManager.Instance.ShowMissonTips("天降<color=#ffff00>神蛋</color>,吞噬可获得大量经验值!");
                               });
                           });
                       });
                   });
                });
            });
        });
    }
}
