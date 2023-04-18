using DG.Tweening;
using System.Collections;
using UnityEngine;

public class FogComing : MonoBehaviour
{
    public Sprite sprite;//¶¾Îí½µÁÙ


    void Start()
    {
        InvokeRepeating("PoisonFogComing", 10, 120);
    }

    void PoisonFogComing()
    {
        TipManager.Instance.ShowWarningImg(sprite, delegate
        {
            TipManager.Instance.ShowMissonTips("<color=#ffff00>¶¾Îí</color>½µÁÙ,Çë×¢Òâ!");
            StartCoroutine(FogChange());
        });
    }

    Color color;

    IEnumerator FogChange()//ÉèÖÃÎíµÄÑÕÉ«
    {
        yield return new WaitForSeconds(2);

        ColorUtility.TryParseHtmlString("#3f4b2a", out color);
        RenderSettings.fogColor = color;
        Messenger.Broadcast("PoisonFogComing", true);
        yield return new WaitForSeconds(25);
        ColorUtility.TryParseHtmlString("#d1d1d1", out color);
        RenderSettings.fogColor = color;
        Messenger.Broadcast("PoisonFogComing", false);
    }

}
