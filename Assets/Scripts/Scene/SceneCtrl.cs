using DG.Tweening;
using UnityEngine;
public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance;

    [Header("玩家")]
    public Transform Player;
    public Transform SunNode;
    public CharacterController characterController;

    [Header("场景副本")]
    public GameObject BigScene;    //大世界场景
    public GameObject DesertScene; //巨蝎场景
    public GameObject ForestScene; //巨猿场景
    public GameObject VolcanoScene;//火龙场景
    public GameObject SeaScene;   //巨鲲场景
    public GameObject FoxScene;  //九尾场景
    public GameObject GAndDScene;//神魔场景
    public GameObject SkyScene;  //天宫场景
    public GameObject TreeBossScene;//树精Boss场景

    [Header("副本传送门")]
    public GameObject DesertSceneDoor;
    public GameObject ForestSceneDoor;
    public GameObject VolcanoSceneDoor;
    public GameObject SeaSceneDoor;
    public GameObject FoxSceneDoor;
    public GameObject GandDSceneDoor;
    public GameObject SkySceneDoor;
    public GameObject TreeBossSceneDoor;

    [Header("副本场景起点(Boos房落脚点)")]
    public Transform DesertStartPos;
    public Transform ForestStartPos;
    public Transform VolcanoStartPos;
    public Transform SeaStartPos;
    public Transform FoxStartPos;
    public Transform GandDStartPos;
    public Transform SkyStartPos;
    public Transform TreeBossStartPos;

    [Header("场景天空盒")]
    public Skybox skybox;
    public Material[] skyboxMate;
    public Light dirLight;
    float v = 176f;
    float Speed = 0.5f;
    private void Awake()
    {
        Instance = this;       
    }
    private void Start()
    {
        InitData();
        //巨龙降临事件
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
    private void FixedUpdate()
    {
        v += Time.fixedDeltaTime * Speed;
        if (v >= 360)
            v = 0;
        skybox.material.SetFloat("_Rotation", v);
    }
    private void InitData()
    {
        skybox.material.SetFloat("_Exposure", 1);
        dirLight.color = new Color(1, 1, 1);
        skybox.material.SetFloat("_Rotation", v);
        InitScene(true);
        TimeManager.DelayCallBack(2, delegate
        {
            MusicManager.Instance.PlayMusic(1, 0);
        });
    }
    public void EnterBossRoom(BossSceneId SceneId)
    {       
        if (SceneId == BossSceneId.刑天)  //加载界面
            LevelMgr.Instance.loadingPanel.ShowLoadingPanel("吃鸡模式");
        else
            LevelMgr.Instance.loadingPanel.ShowLoadingPanel();      
        characterController.enabled = false;          
        switch (SceneId)
        {
            case BossSceneId.大世界:
                BossSceneSet(BigScene, GetBornPoint(PlayerTable.Instance.lv), 1, true, 1);
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 100;
                RenderSettings.fog = false;
                break;
            case BossSceneId.巨蝎:
                BossSceneSet(DesertScene, DesertStartPos, 1, false, 3);
                ADManager._instance.onEvent("enterFirstBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                RenderSettings.fog = false;
                break;
            case BossSceneId.白猿:
                BossSceneSet(ForestScene, ForestStartPos, 1, false, 3);
                ADManager._instance.onEvent("enterSecondBossRoom");
                RenderSettings.fog = false;
                break;
            case BossSceneId.火龙:
                BossSceneSet(VolcanoScene, VolcanoStartPos, 0, false, 3);
                ADManager._instance.onEvent("enterThirdBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                RenderSettings.fog = false;
                break;
            case BossSceneId.巨鲲:
                BossSceneSet(SeaScene, SeaStartPos, 2, false, 3);
                ADManager._instance.onEvent("enterFourthBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                RenderSettings.fog = false;
                break;
            case BossSceneId.九尾狐:
                BossSceneSet(FoxScene, FoxStartPos, 3);
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 200;
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                RenderSettings.fog = false;
                break;
            case BossSceneId.刑天:
                BossSceneSet(GAndDScene, GandDStartPos, 4, false, 6);
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 200;
                GameManager.Instance.isGodWarMode = true;
                Messenger.Broadcast("EnterGDMode", true);               
                RenderSettings.fog = false;
                break;
            case BossSceneId.天宫:
                BossSceneSet(SkyScene, SkyStartPos, 5, false, 7);
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 200;
                RenderSettings.fog = false;
                break;
            case BossSceneId.人参果树精:
                BossSceneSet(TreeBossScene, TreeBossStartPos, 5, false, 7);
                CameraCtrl.Instance._cinemachineTargetYaw = 180;
                RenderSettings.fog = true;
                break;
        }       
    }

    void BossSceneSet(GameObject targetScene, Transform startPos, int skyBoxId, bool isBack = false, int BgMusicId = 1)
    {
        InitScene(isBack);
        targetScene.SetActive(true);
        Player.position = startPos.position;
        SunNode.localPosition = Vector3.zero;
        SunNode.localRotation = startPos.localRotation;       
        CameraCtrl.Instance._cinemachineTargetYaw = Player.eulerAngles.y - 360;       
        skybox.material = skyboxMate[skyBoxId];
        characterController.enabled = true;
        PlayerCtrl.Instance.isGod = false;
        PlayerCtrl.Instance.canMove = true;
        TimeManager.DelayCallBack(2, delegate
        {
            MusicManager.Instance.PlayMusic(BgMusicId, 0);
        });
    }    
    public void InitScene(bool isBack = true)
    {
        BigScene.SetActive(isBack);
        DesertScene.SetActive(false);
        ForestScene.SetActive(false);
        VolcanoScene.SetActive(false);
        SeaScene.SetActive(false);
        FoxScene.SetActive(false);
        GAndDScene.SetActive(false);
        SkyScene.SetActive(false);
        TreeBossScene.SetActive(false);

        if (PlayerTable.Instance.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
            DesertSceneDoor.SetActive(true);
        else
            DesertSceneDoor.SetActive(false);
        if (PlayerTable.Instance.lv >= 20 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
            ForestSceneDoor.SetActive(true);
        else
            ForestSceneDoor.SetActive(false);
        if (PlayerTable.Instance.lv >= 30 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
            VolcanoSceneDoor.SetActive(true);
        else
            VolcanoSceneDoor.SetActive(false);
        if (PlayerTable.Instance.lv >= 40 && PlayerPrefs.GetInt("KunIsDead", 0) == 0)
            SeaSceneDoor.SetActive(true);
        else
            SeaSceneDoor.SetActive(false);
        if (PlayerTable.Instance.lv >= 50 && PlayerPrefs.GetInt("FoxIsDead", 0) == 0)
            FoxSceneDoor.SetActive(true);
        else
            FoxSceneDoor.SetActive(false);

        //正式版记得修改
        if (PlayerTable.Instance.lv >= 51 && PlayerPrefs.GetInt("FireSwordEnable", 0) == 1)
            GandDSceneDoor.SetActive(true);
        else
            GandDSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 55 && PlayerPrefs.GetInt("SkyHitIsDead", 0) == 1)
            SkySceneDoor.SetActive(true);
        else
            SkySceneDoor.SetActive(true);
    }  

    #region 地标提示系统
    public Transform XLY, JXHA, ZHD, HKPY, FYP, SSY, PYG, WLY;
    public Transform GetBornPoint(int lv)
    {
        if (lv > 0 && lv <= 10)
            return XLY;
        if (lv > 10 && lv <= 15)
            return JXHA;
        if (lv > 15 && lv <= 20)
            return ZHD;
        if (lv > 20 && lv <= 25)
            return HKPY;
        if (lv > 25 && lv <= 30)
            return FYP;
        if (lv > 30 && lv <= 35)
            return SSY;
        if (lv > 35 && lv <= 40)
            return PYG;
        if (lv > 40)
            return WLY;
        return WLY;
    }
    public void ShowLandTip(int lv)
    {
        if (lv >= 11 && lv < 16)
        {
            if (PlayerPrefs.GetInt("JXHA", 0) == 0)
            {
                JXHA.GetComponent<BornPoint>().HudTip.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>苣薢海岸</color>的怪物已刷新,击败将获得更多经验!",3);
            }
        }
        if (lv >= 16 && lv < 21)
        {
            if (PlayerPrefs.GetInt("ZHD", 0) == 0)
            {
                ZHD.GetComponent<BornPoint>().HudTip.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>征皇岛</color>的怪物已刷新,击败将获得更多经验!",3);
            }
        }
        if (lv >= 21 && lv < 26)
        {
            if (PlayerPrefs.GetInt("HKPY", 0) == 0)
            {
                HKPY.GetComponent<BornPoint>().HudTip.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>壶口平原</color>的怪物已刷新,击败将获得更多经验!",3);
            }
        }
        if (lv >= 26 && lv < 31)
        {
            if (PlayerPrefs.GetInt("FYP", 0) == 0)
            {
                FYP.GetComponent<BornPoint>().HudTip.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>枫叶坡</color>的怪物已刷新,击败将获得更多经验!",3);
            }
        }
        if (lv >= 31 && lv < 41)
        {
            if (PlayerPrefs.GetInt("PYG", 0) == 0)
            {
                PYG.GetComponent<BornPoint>().HudTip.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>泙源港</color>的怪物已刷新,击败将获得更多经验!",3);
            }
        }
        if (lv >= 41)
        {
            if (PlayerPrefs.GetInt("WLY", 0) == 0)
            {
                WLY.GetComponent<BornPoint>().HudTip.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>卧龙崖</color>的怪物已刷新,击败将获得更多经验!",3);
            }
        }
    }
    #endregion

    #region 特殊事件系统
    public void LvEvent(int lv)
    {
        if (BigScene.activeInHierarchy)
        {
            ShowLandTip(lv);
            ShowBossComing(lv);
            ShowEggComing(lv);            
            ShowBossChallgePanel(lv);
        }       
    }
    public void ShowBossComing(int lv)
    {
        if ((lv == 6 || lv == 14 || lv == 24 || lv == 34 || lv == 44 || lv == 54 || lv == 64 || lv == 74 || lv == 84 || lv == 94) && PlayerPrefs.GetInt("InBossRoom", 0) == 0)
        {
            Messenger.Broadcast("BossComingEvent");
            ADManager._instance.onEvent("firstGragonAttack");
        }
    }
    public void ShowEggComing(int lv)
    {
        if ((lv == 16 || lv == 26 || lv == 36 || lv == 46 || lv == 56 || lv == 66 || lv == 76 || lv == 86 || lv == 96) && PlayerPrefs.GetInt("InBossRoom", 0) == 0)
        {
            Messenger.Broadcast("EggComingEvent");
            ADManager._instance.onEvent("eggEventTrigger");
        }
    }   
    public void ShowBossChallgePanel(int lv)
    {
        switch (lv)
        {
            case 11:
                DesertSceneDoor.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>魔鏖巨蝎</color>已出现,请前往传送门挑战!");
                Messenger.Broadcast("BossChallenge");
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(0);
                    //新手引导部分
                    TimeManager.DelayCallBack(0.8f, delegate
                     {
                         if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                             Messenger.Broadcast("EnterUserGuide", GameManager.Instance.BossFightPanel.EnterBtn, false);
                     });                   
                });
                break;
            case 21:
                ForestSceneDoor.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>齐天巨猿</color>已出现,请前往传送门挑战!");
                Messenger.Broadcast("BossChallenge");
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(1);
                });
                break;
            case 31:
                VolcanoSceneDoor.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>炼狱魔龙</color>已出现,请前往传送门挑战!");
                Messenger.Broadcast("BossChallenge");
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(2);
                });
                break;
            case 41:
                SeaSceneDoor.SetActive(true); 
                GameManager.Instance.ShowMissonTips("<color=#ffff00>噬月巨鲲</color>已出现,请前往传送门挑战!");
                Messenger.Broadcast("BossChallenge");
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(3);
                });
                break;
            case 51:
                FoxSceneDoor.SetActive(true);
                GameManager.Instance.ShowMissonTips("<color=#ffff00>涂山九尾</color>已出现,请前往传送门挑战!");
                Messenger.Broadcast("BossChallenge");
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(4);
                });
                break;
        }
    }
    #endregion
}
