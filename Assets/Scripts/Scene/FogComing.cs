using System.Collections;
using UnityEngine;
public class FogComing : MonoBehaviour
{
    public Sprite sprite;//毒雾降临
    public AudioSource 猫头鹰, 蛙虫声, 沼气升起;

    void Start()
    {
        if (LevelMgr.Instance.playerTable.lv > 14)
            InvokeRepeating("PoisonFogComing", 120, 360);
        Messenger.AddListener("FogComing", delegate { InvokeRepeating("PoisonFogComing", 0, 120); });

        猫头鹰.gameObject.SetActive(true);
        蛙虫声.gameObject.SetActive(true);
        沼气升起.gameObject.SetActive(false);
    }

#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            PoisonFogComing();
        }
    }
#endif   

    void PoisonFogComing()
    {
        TipManager.Instance.ShowWarningImg(sprite, delegate
        {
            TipManager.Instance.ShowMissonTips("<color=#ffff00>毒雾</color>降临,沼泽里的食人花苏醒了!");
            StartCoroutine(FogChange());
        });
    }
    Color color;
    IEnumerator FogChange()//设置雾的颜色
    {
        yield return new WaitForSeconds(2);
        猫头鹰.gameObject.SetActive(false);
        蛙虫声.gameObject.SetActive(false);
        沼气升起.gameObject.SetActive(true);
        ColorUtility.TryParseHtmlString("#3f4b2a", out color);
        RenderSettings.fogColor = color;
        Messenger.Broadcast("PoisonFogComing", true);
        yield return new WaitForSeconds(40);
        ColorUtility.TryParseHtmlString("#d1d1d1", out color);
        RenderSettings.fogColor = color;
        Messenger.Broadcast("PoisonFogComing", false);
        猫头鹰.gameObject.SetActive(true);
        蛙虫声.gameObject.SetActive(true);
        沼气升起.gameObject.SetActive(false);
    }
}
