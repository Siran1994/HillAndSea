using DG.Tweening;
using UnityEngine;

public class SceneInfo : MonoBehaviour
{
    [Header("场景ID")]
    public SceneId sceneId;
    [Header("场景起始点")]
    public Transform SceneStartPos;
    [Header("副本传送门")]
    public GameObject NextSceneDoor;
    [Header("场景天空盒")]
    [HideInInspector]
    public Material skyboxMat;
    public Light dirLight;
    float v = 176f;
    float Speed = 0.5f;

    private void Start()
    {
        skyboxMat = RenderSettings.skybox;
        skyboxMat.SetFloat("_Exposure", 1);
        dirLight.color = new Color(1, 1, 1);
        skyboxMat.SetFloat("_Rotation", v);
        NextSceneDoor.SetActive(false);
        //巨龙降临事件
        Messenger.AddListener("BossComing", delegate { SkyBoxAni(); });//天空盒动画
        //等级触发事件
        Messenger.AddListener("LvEvent", (int lv) => { CheckTransDoor(lv); });//检测传送门是否能开启
    }
    void CheckTransDoor(int lv)//检查传送门
    {
        switch (sceneId)
        {
            case SceneId.始龙之地:
                if (PlayerTable.Instance.lv >= 10)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;
            case SceneId.黄金沙漠:
                if (PlayerTable.Instance.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;
            case SceneId.九黎沼泽:
                if (PlayerTable.Instance.lv >= 20)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;
            case SceneId.狂野森林:
                if (PlayerTable.Instance.lv >= 20 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;
            case SceneId.炎热地狱:
                if (PlayerTable.Instance.lv >= 30 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;
            case SceneId.无尽大海:
                if (PlayerTable.Instance.lv >= 40 && PlayerPrefs.GetInt("KunIsDead", 0) == 0)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;
            case SceneId.青丘之山:
                if (PlayerTable.Instance.lv >= 50 && PlayerPrefs.GetInt("FoxIsDead", 0) == 0)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;
            case SceneId.神魔战场:
                if (PlayerTable.Instance.lv >= 51)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;
            case SceneId.失落天宫:
                if (PlayerTable.Instance.lv >= 55)
                    NextSceneDoor.SetActive(true);
                else
                    NextSceneDoor.SetActive(false);
                break;                    
        }
    }

    #region 天空盒设置
    public void SkyBoxAni()
    {
        TimeManager.Instance.DelayCallBack(0.5f, delegate
        {
            Speed += 1;
            float v = 1;
            DOTween.To(() => v, x => v = x, 0.3f, 3f)
                .OnStart(delegate
                {
                    MusicManager.Instance.PlaySound(18);
                })
                .OnUpdate(delegate
                {
                    skyboxMat.SetFloat("_Exposure", v);
                })
                .OnComplete(delegate
                {
                    skyboxMat.SetFloat("_Exposure", 0.3f);
                    MusicManager.Instance.PlaySound(18);
                });           

            dirLight.DOColor(new Color(0.25f, 0.25f, 0.25f), 3);

            TimeManager.Instance.DelayCallBack(23, delegate
            {
                Speed = 0.5f;
                float v1 = 0.3f;
                DOTween.To(() => v1, x => v1 = x, 1, 3f)
                     .OnStart(delegate
                     {
                         MusicManager.Instance.PlaySound(18);
                     })
                    .OnUpdate(delegate
                    {
                        skyboxMat.SetFloat("_Exposure", v);
                    })
                    .OnComplete(delegate
                    {
                        skyboxMat.SetFloat("_Exposure", 1);
                    });

                dirLight.DOColor(new Color(1, 1, 1), 3);
                MusicManager.Instance.PlayMusic(1, 0);

                TipManager.Instance.ShowMissonTips("巨龙离去,天空恢复正常!");
                //CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 1000;
            });
        });
    }

    private void FixedUpdate()
    {
        v += Time.fixedDeltaTime * Speed;
        if (v >= 360)
            v = 0;
        skyboxMat.SetFloat("_Rotation", v);
    }
    private void OnDestroy()
    {
        Messenger.ClearAllDelegate();
    }
    #endregion
}
