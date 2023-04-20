using System.Collections;
using UnityEngine;
public class FogComing : MonoBehaviour
{
    public Sprite sprite;//¶¾Îí½µÁÙ


    void Start()
    {
        if (LevelMgr.Instance.playerTable.lv > 14)
            InvokeRepeating("PoisonFogComing", 120, 120);
        else
            Messenger.AddListener("FogComing", delegate { InvokeRepeating("PoisonFogComing", 0, 120); });
    }   
    private void OnDestroy()
    {
        if (LevelMgr.Instance.playerTable.lv > 14)
            CancelInvoke("PoisonFogComing");
        else
            Messenger.RemoveListener("FogComing", delegate { InvokeRepeating("PoisonFogComing", 0, 120); });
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
