using DG.Tweening;
using System.Collections;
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

    public GameObject GDSceneToBigSceneDoor;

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
        StartCoroutine(Init());       
    }
    IEnumerator Init()
    {
        yield return new WaitForSeconds(0.04f);
        //巨龙降临事件
        Messenger.AddListener("BossComing", delegate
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
                        skybox.material.SetFloat("_Exposure", v);
                    })
                    .OnComplete(delegate
                    {
                        skybox.material.SetFloat("_Exposure", 0.3f);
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
        yield return new WaitForSeconds(0.07f);
        InitData();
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
        TimeManager.Instance.DelayCallBack(2, delegate
        {
            MusicManager.Instance.PlayMusic(1, 0);
        });
    }
    public void Test()
    {
        characterController.enabled = false;
        BossSceneSet(BigScene, GetBornPoint(DataManager.Instance.playerTable.lv), 1, true, 1);
        CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 100;
        RenderSettings.fog = false;
        GameManager.Instance.btnGroups.ReturnBigWorld();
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
                BossSceneSet(BigScene, GetBornPoint(DataManager.Instance.playerTable.lv), 1, true, 1);
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 100;
                RenderSettings.fog = false;
                GameManager.Instance.btnGroups.ReturnBigWorld();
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
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 180;
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                RenderSettings.fog = false;
                ADManager._instance.onEvent("EnterFoxScene");
                break;
            case BossSceneId.刑天:
                BossSceneSet(GAndDScene, GandDStartPos, 4, false, 6);
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 180;
                GameManager.Instance.isGodWarMode = true;
                Messenger.Broadcast("EnterGDMode", true);               
                RenderSettings.fog = false;
                ADManager._instance.onEvent("EnterGDScene");
                break;
            case BossSceneId.天宫:
                BossSceneSet(SkyScene, SkyStartPos, 5, false, 7);
                CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 180;
                RenderSettings.fog = false;
                ADManager._instance.onEvent("EnterSkyScene");
                //传送到天宫任务
                TaskSystem.Instance.CheckTask(1020, 19);
                break;
            case BossSceneId.人参果树精:
                BossSceneSet(TreeBossScene, TreeBossStartPos, 5, false, 8);
                CameraCtrl.Instance._cinemachineTargetYaw = 180;
                RenderSettings.fog = true;
                ADManager._instance.onEvent("EnterTreeBossScene");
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
        TimeManager.Instance.DelayCallBack(2, delegate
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

        if (DataManager.Instance.playerTable.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
            DesertSceneDoor.SetActive(true);
        else
            DesertSceneDoor.SetActive(false);
        if (DataManager.Instance.playerTable.lv >= 20 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
            ForestSceneDoor.SetActive(true);
        else
            ForestSceneDoor.SetActive(false);
        if (DataManager.Instance.playerTable.lv >= 30 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
            VolcanoSceneDoor.SetActive(true);
        else
            VolcanoSceneDoor.SetActive(false);
        if (DataManager.Instance.playerTable.lv >= 40 && PlayerPrefs.GetInt("KunIsDead", 0) == 0)
            SeaSceneDoor.SetActive(true);
        else
            SeaSceneDoor.SetActive(false);
        if (DataManager.Instance.playerTable.lv >= 50 && PlayerPrefs.GetInt("FoxIsDead", 0) == 0)
            FoxSceneDoor.SetActive(true);
        else
            FoxSceneDoor.SetActive(false);

        //正式版记得修改
        if (DataManager.Instance.playerTable.lv >= 51)
            GandDSceneDoor.SetActive(true);
        else
            GandDSceneDoor.SetActive(false);

        if (DataManager.Instance.playerTable.lv >= 55)
            SkySceneDoor.SetActive(true);
        else
            SkySceneDoor.SetActive(false);
    }  

    #region 地标提示系统
    public Transform XLY, JXHA, ZHD, HKPY, FYP, SSY, PYG, WLY;
    public Transform GetBornPoint(int lv)
    {
        if (lv > 0 && lv <= 10)
            return XLY;   //0-10
        if (lv > 10 && lv <= 15)
            return JXHA;  //10-15
        if (lv > 15 && lv <= 20)
            return ZHD; //15-25
        if (lv > 20 && lv <= 25)
            return HKPY; //20-25
        if (lv > 25 && lv <= 35)
            return FYP; //25-35       
        if (lv > 35 && lv <= 40)
            return SSY; //35-40
        if (lv > 40 && lv <= 50)
            return PYG; //45-55
        if (lv > 50 && lv <= 60)
            return WLY; //50-60
        return WLY;
    }
    #endregion

#region 特殊事件系统
#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Messenger.Broadcast("BossComingEvent");
        }
    }
#endif
    public void LvEvent(int lv)
    {
        if (BigScene.activeInHierarchy)
        {        
            ShowBossComing(lv);
            ShowEggComing(lv);            
            ShowBossChallgePanel(lv);
            GameManager.Instance.gamePanel.lvTips.ShowLvTips(lv);
            GameManager.Instance.btnGroups.ReturnBigWorld();
        }       
    }
    public void ShowBossComing(int lv)
    {
        if ((lv == 6 || lv == 14 || lv == 24 || lv == 34 || lv == 44 || lv == 54 || lv == 64 || lv == 74 || lv == 84 || lv == 94))
        {
            if (BigScene.activeInHierarchy)
            {
                Messenger.Broadcast("BossComingEvent");
                ADManager._instance.onEvent("firstGragonAttack");
            }           
        }
    }
    public void ShowEggComing(int lv)
    {
        if ((lv == 16 || lv == 26 || lv == 36 || lv == 46 || lv == 56 || lv == 66 || lv == 76 || lv == 86 || lv == 96))
        {
            if (BigScene.activeInHierarchy)
            {
                Messenger.Broadcast("EggComingEvent");
                ADManager._instance.onEvent("eggEventTrigger");
            }               
        }
    }   
    public void ShowBossChallgePanel(int lv)
    {
        switch (lv)
        {
            case 11:
                DesertSceneDoor.SetActive(true);               
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(0);
                    //新手引导部分
                    TimeManager.Instance.DelayCallBack(1f, delegate
                     {
                         if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                             Messenger.Broadcast("EnterUserGuide", GameManager.Instance.BossFightPanel.EnterBtn, false);
                     });                   
                });
                break;
            case 21:
                ForestSceneDoor.SetActive(true);               
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(1);
                });
                break;
            case 31:
                VolcanoSceneDoor.SetActive(true);               
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(2);
                });
                break;
            case 41:
                SeaSceneDoor.SetActive(true);                 
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(3);
                });
                break;
            case 51:
                FoxSceneDoor.SetActive(true);               
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(4);
                });
                break;
        }
    }
#endregion
}
