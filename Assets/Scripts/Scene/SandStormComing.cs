using DG.Tweening;
using System.Collections;
using UnityEngine;

public class SandStormComing : MonoBehaviour
{
    public GameObject SandStorm; //É³±©
    public Sprite sprite;
    [Header("Éú³É·¶Î§X")]
    public float RangX = 10f;
    [Header("½µÂä·¶Î§Z")]
    public float RangZ = 10f;
    private void Start()
    {
        if (LevelMgr.Instance.playerTable.lv > 24)
            InvokeRepeating("SandStormAppear", 120, 120);
        else
            Messenger.AddListener("SandStormComing", delegate { InvokeRepeating("SandStormAppear", 0, 120); });
    }

    private void OnDestroy()
    {
        if (LevelMgr.Instance.playerTable.lv > 24)
            CancelInvoke("SandStormAppear");
        else
            Messenger.RemoveListener("SandStormComing", delegate { InvokeRepeating("SandStormAppear", 0, 120); });
        
    }
    void SandStormAppear()
    {
        SkyBoxAni();      
    }
    void FogAni(bool isComing)//ÉèÖÃÎíµÄÇ¿¶È
    {
        if (isComing)
        {
            RenderSettings.fog = true;
            float v = 0;
            DOTween.To(() => v, x => v = x, 0.02f, 3f)
                .OnStart(delegate
                {
                    MusicManager.Instance.PlaySound(18);
                })
                .OnUpdate(delegate
                {
                    RenderSettings.fogDensity = v;
                })
                .OnComplete(delegate
                {
                    RenderSettings.fogDensity = 0.02f;
                    MusicManager.Instance.PlaySound(18);
                });
        }
        else
        {
            RenderSettings.fog = true;
            float v = 0.02f;
            DOTween.To(() => v, x => v = x, 0f, 3f)
                .OnStart(delegate
                {
                    MusicManager.Instance.PlaySound(18);
                })
                .OnUpdate(delegate
                {
                    RenderSettings.fogDensity = v;
                })
                .OnComplete(delegate
                {
                    RenderSettings.fogDensity = 0;
                    RenderSettings.fog = false;
                    MusicManager.Instance.PlaySound(18);
                });
        }
    }
    void SkyBoxAni()//Ìì¿ÕºÐ¶¯»­
    {
        var Info = LevelMgr.Instance.GetSceneInfo();

        TimeManager.Instance.DelayCallBack(0.5f, delegate
        {           
            Info.Speed += 1;
            float v = 1;
            DOTween.To(() => v, x => v = x, 0.5f, 3f)
                .SetEase(Ease.Linear)
                .OnStart(delegate
                {
                    FogAni(true);
                    CreateSandStorm();
                    MusicManager.Instance.PlaySound(18);
                })
                .OnUpdate(delegate
                {
                    Info.skyboxMat.SetFloat("_Exposure", v);
                    Info.dirLight.intensity = v;
                })
                .OnComplete(delegate
                {
                    Info.skyboxMat.SetFloat("_Exposure", 0.5f);
                    MusicManager.Instance.PlaySound(18);
                    Info.dirLight.intensity = 0.2f;
                });           

            TimeManager.Instance.DelayCallBack(23, delegate
            {
                FogAni(false);
                Info.Speed = 0.5f;
                float v1 = 0.5f;
                DOTween.To(() => v1, x => v1 = x, 1, 3f)
                     .SetEase(Ease.Linear)
                     .OnStart(delegate
                     {
                         MusicManager.Instance.PlaySound(18);
                     })
                    .OnUpdate(delegate
                    {
                        Info.skyboxMat.SetFloat("_Exposure", v);
                        Info.dirLight.intensity = v;
                    })
                    .OnComplete(delegate
                    {
                        Info.skyboxMat.SetFloat("_Exposure", 1);
                        Info.dirLight.intensity = 1;
                    });
               
                MusicManager.Instance.PlayMusic(1, 0);
                TipManager.Instance.ShowMissonTips("É³±©ÏûÊ§,Ìì¿Õ»Ö¸´Õý³£!");
            });
        });
    }

    #region É³±©½µÁÙ
    void CreateSandStorm()
    {
        TipManager.Instance.ShowWarningImg(sprite, delegate
        {
            TipManager.Instance.ShowMissonTips("<color=#ffff00>É³±©</color>½µÁÙ,Çë×¢Òâ¶ã±Ü!");
            StartCoroutine(SandStormDown());
        });
    }
    IEnumerator SandStormDown() //É³±©Éú³É
    {
        yield return new WaitForSeconds(2);
        GameObject obj = Instantiate(SandStorm, PlayerCtrl.Instance.transform.parent);
        obj.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + new Vector3(Random.Range(-RangX, RangX), 0, Random.Range(-RangZ, RangZ));
        obj.transform.localScale = Vector3.zero;
        obj.transform.DOScale(Vector3.one * 2, 2f);
        obj.transform.parent = PlayerCtrl.Instance.transform.parent.parent.parent;
        Destroy(obj, 18f);
    }
    #endregion
}
