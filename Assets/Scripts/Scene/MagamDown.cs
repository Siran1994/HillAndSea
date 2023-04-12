using UnityEngine;
using DG.Tweening;

public class MagamDown : MonoBehaviour
{
    public GameObject Magam,Border;
  
    private void Start()
    {
        Magam.transform.localPosition = new Vector3(-349f, 182, 892);
        Border.gameObject.SetActive(true);
        MagamFallDown();
    }

    void MagamFallDown()//ÑÒ½¬ÏÂ½µ
    {
        Magam.transform.DOLocalMoveY(128, 8).SetEase(Ease.Linear)
            .OnComplete(delegate
            {
                Border.gameObject.SetActive(false);
            });
    }
}
