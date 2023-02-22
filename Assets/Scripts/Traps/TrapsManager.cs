using DG.Tweening;
using System.Collections;
using Tangzx.ABSystem;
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
        Messenger.AddListener("BossComing", delegate
        {           
            StartCoroutine(HandDown());
        });

        Messenger.AddListener("EggComing", delegate
        {
            StartCoroutine(EggDown());
        });       
    }

    IEnumerator HandDown()
    {
        count -= 1;
        yield return new WaitForSeconds(rate);
        AssetBundleManager.Instance.CreatePrefab("Traps.龙爪", (GameObject go) =>
        {
            go.transform.localPosition = PlayerCtrl.Instance.transform.position + new Vector3(0, RangY, 0);
            go.transform.localRotation = Quaternion.Euler(0, -138f, 0);
            go.transform.localScale = Vector3.zero;
            go.transform.DOScale(Vector3.one * 5, 2f);
            Destroy(go, 6f);
        });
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

    IEnumerator EggDown() //掉蛋
    {
        yield return new WaitForSeconds(1);
        string EggName = "Traps.Egg" + Random.Range(0, 5);
        Debug.Log(EggName);
        AssetBundleManager.Instance.CreatePrefab(EggName, (GameObject go) =>
        {
            go.transform.SetParent(PlayerCtrl.Instance.transform.parent);
            go.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + new Vector3(Random.Range(-RangX, RangX), RangY, Random.Range(-RangZ, RangZ));
            go.transform.localScale = Vector3.zero;
            go.transform.DOScale(Vector3.one * 10, 2f);
            go.transform.SetParent(PlayerCtrl.Instance.transform.parent.parent);
        });
    }    
}
