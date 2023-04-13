using UnityEngine;
using DG.Tweening;
using System.Collections;

public class MagamDown : MonoBehaviour
{
    public GameObject Magam,Border;
  
    private void Start()
    {
        Magam.transform.localPosition = new Vector3(-349f, 182, 892);
        Border.gameObject.SetActive(true);
        StartCoroutine(MagamFallDown());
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
}
