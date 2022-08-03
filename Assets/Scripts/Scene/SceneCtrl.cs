using DG.Tweening;
using UnityEngine;

public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance;

    //四个场景
    public GameObject BigScene;
    public GameObject DesertScene;
    public GameObject ForestScene;
    public GameObject VolcanoScene;

    //主场景返回点
    public Transform DesertSceneReturnPos;
    public Transform ForestSceneReturnPos;
    public Transform VolcanoSceneeturnPos;

    //主场景Boos传送门

    public Transform Player;
    public GameObject DesertSceneDoor;
    public GameObject ForestSceneDoor;
    public GameObject VolcanoSceneDoor;
    private void Awake()
    {
        Instance = this;
    }  
    private void Start()
    {
        if (PlayerTable.Instance.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
            DesertSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 30 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
            ForestSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 40 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
            VolcanoSceneDoor.SetActive(true);

        Messenger.AddListener("BossComing", delegate
        {
            TimeManager.DelayCallBack(0.5f, delegate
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
                        skybox.material.SetFloat("_Exposure", v);
                    })
                    .OnComplete(delegate
                    {
                        skybox.material.SetFloat("_Exposure", 0.3f);
                        MusicManager.Instance.PlaySound(18);
                    });

                dirLight.DOColor(new Color(0.25f, 0.25f, 0.25f), 3);

                TimeManager.DelayCallBack(23, delegate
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
                             skybox.material.SetFloat("_Exposure", v1);
                         })
                         .OnComplete(delegate
                         {
                             skybox.material.SetFloat("_Exposure", 1);                            
                         });

                     dirLight.DOColor(new Color(1, 1, 1), 3);
                     MusicManager.Instance.PlayMusic(1, 0);

                     GameManager.Instance.ShowMissonTips("巨龙离去,天空恢复正常!");
                     CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 100;
                 });
            });
        });
    }

    public Skybox skybox;
    public Light dirLight;
    float v = 176f;
    float Speed = 0.5f;
    private void FixedUpdate()
    {
        v += Time.fixedDeltaTime * Speed;
        if (v >= 360)
            v = 0;
        skybox.material.SetFloat("_Rotation", v);
    }

    public Transform XLY, JXHA,  ZHD, HKPY, FYP, PYG, WLY;

    public Transform GetBornPoint(int lv)
    {
        if (lv >= 0 && lv <= 10)
            return XLY;
        if (lv > 10 && lv <= 15)
            return JXHA;
        if (lv > 15 && lv <= 20)
            return ZHD;
        if (lv > 20 && lv <= 25)
            return HKPY;
        if (lv > 25 && lv <= 30)
            return FYP;
        if (lv > 35 && lv <= 40)
            return PYG;
        if (lv > 40 && lv <= 50)
            return WLY;
        return XLY;
    }

    public void ShowEnemyLandTip(int lv)
    {
        if (lv > 10 && lv <= 15)
        {
            JXHA.GetComponent<BornPoint>().HudTip.SetActive(true);
            GameManager.Instance.ShowMissonTips("苣薢海岸的怪物已刷新,请前往挑战!!!");
        }
        if (lv > 15 && lv <= 20)
        {
            ZHD.GetComponent<BornPoint>().HudTip.SetActive(true);
            GameManager.Instance.ShowMissonTips("征皇岛的怪物已刷新,请前往挑战!!!");
        }
        if (lv > 20 && lv <= 25)
        {
            HKPY.GetComponent<BornPoint>().HudTip.SetActive(true);
            GameManager.Instance.ShowMissonTips("壶口平原的怪物已刷新,请前往挑战!!!");
        }
        if (lv > 25 && lv <= 30)
        {
            FYP.GetComponent<BornPoint>().HudTip.SetActive(true);
            GameManager.Instance.ShowMissonTips("枫叶坡的怪物已刷新,请前往挑战!!!");
        }
        if (lv > 35 && lv <= 40)
        {
            PYG.GetComponent<BornPoint>().HudTip.SetActive(true);
            GameManager.Instance.ShowMissonTips("泙源港的怪物已刷新,请前往挑战!!!");
        }
        if (lv > 40 && lv <= 50)
        {
            WLY.GetComponent<BornPoint>().HudTip.SetActive(true);
            GameManager.Instance.ShowMissonTips("卧龙崖的怪物已刷新,请前往挑战!!!");
        }
    }
}
