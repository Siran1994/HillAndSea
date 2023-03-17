using DG.Tweening;
using UnityEngine;

public class SceneInfo : MonoBehaviour
{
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

        if (PlayerPrefs.GetInt("ScoIsDead", 0) == 0
           || PlayerPrefs.GetInt("ApeIsDead", 0) == 0
           || PlayerPrefs.GetInt("DarIsDead", 0) == 0
           || PlayerPrefs.GetInt("KunIsDead", 0) == 0
           || PlayerPrefs.GetInt("FoxIsDead", 0) == 0
           || PlayerTable.Instance.lv >= 51
           || PlayerTable.Instance.lv >= 55)
            NextSceneDoor.SetActive(true);
        else
            NextSceneDoor.SetActive(false);

        //巨龙降临事件
        Messenger.AddListener("BossComing", delegate
        {
            SkyBoxAni();
        });
    }
    #region 天空盒设置
    public void SkyBoxAni()
    {
        TimeManager.DelayCallBack(0.5f, delegate
        {
            Speed += 1;
            MusicManager.Instance.PlaySound(18);

            MyTools.DoTweenTo(1, 0.3f, 3, (float v) =>
            {
                skyboxMat.SetFloat("_Exposure", v);
            }, delegate
            {
                skyboxMat.SetFloat("_Exposure", 0.3f);
                MusicManager.Instance.PlaySound(18);
            });

            dirLight.DOColor(new Color(0.25f, 0.25f, 0.25f), 3);

            TimeManager.DelayCallBack(23, delegate
            {
                Speed = 0.5f;

                MusicManager.Instance.PlaySound(18);
                MyTools.DoTweenTo(0.3f, 1, 3, (float v) =>
                {
                    skyboxMat.SetFloat("_Exposure", v);
                }, delegate
                {
                    skyboxMat.SetFloat("_Exposure", 1);
                });

                dirLight.DOColor(new Color(1, 1, 1), 3);
                MusicManager.Instance.PlayMusic(1, 0);

                TipManager.Instance.ShowMissonTips("巨龙离去,天空恢复正常!");
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 500;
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
