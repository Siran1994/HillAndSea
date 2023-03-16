using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance;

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

    private void Awake()
    {
        Instance = this; 
    }
    private void Start()
    {
        skyboxMat = RenderSettings.skybox;
        skyboxMat.SetFloat("_Exposure", 1);
        dirLight.color = new Color(1, 1, 1);
        skyboxMat.SetFloat("_Rotation", v);
       // InitScene();
        //巨龙降临事件
        Messenger.AddListener("BossComing", delegate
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
        skyboxMat.SetFloat("_Rotation", v);
    }
    public void EnterBossRoom(BossSceneId SceneId)
    {
        if (SceneId == BossSceneId.刑天)  //加载界面
            LevelMgr.Instance.loadingPanel.ShowLoadingPanel("吃鸡模式");
        else
            LevelMgr.Instance.loadingPanel.ShowLoadingPanel();
        PlayerCtrl.Instance.GetComponent<CharacterController>().enabled = false;
        switch (SceneId)
        {
            case BossSceneId.大世界:
                BossSceneSet(2, SceneStartPos, 1);               
                break;
            case BossSceneId.巨蝎:
                BossSceneSet(3, SceneStartPos, 3);
                ADManager._instance.onEvent("enterFirstBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case BossSceneId.白猿:
                BossSceneSet(4, SceneStartPos, 3);
                ADManager._instance.onEvent("enterSecondBossRoom");
                RenderSettings.fog = false;
                break;
            case BossSceneId.火龙:
                BossSceneSet(5, SceneStartPos, 3);
                ADManager._instance.onEvent("enterThirdBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case BossSceneId.巨鲲:
                BossSceneSet(6, SceneStartPos, 3);
                ADManager._instance.onEvent("enterFourthBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case BossSceneId.九尾狐:
                BossSceneSet(7, SceneStartPos, 1);              
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                ADManager._instance.onEvent("EnterFoxScene");
                break;
            case BossSceneId.刑天:
                BossSceneSet(8, SceneStartPos, 6);               
                GameManager.Instance.isGodWarMode = true;
                Messenger.Broadcast("EnterGDMode", true);
                ADManager._instance.onEvent("EnterGDScene");
                break;
            case BossSceneId.天宫:
                BossSceneSet(9, SceneStartPos, 7);              
                ADManager._instance.onEvent("EnterSkyScene");
                //传送到天宫任务
                TaskSystem.Instance.CheckTask(1020, 19);
                break;
            case BossSceneId.人参果树精:
                BossSceneSet(10, SceneStartPos, 8);
                CameraCtrl.Instance._cinemachineTargetYaw = 180;
                RenderSettings.fog = true;
                ADManager._instance.onEvent("EnterTreeBossScene");
                break;
        }
    }
    void BossSceneSet(int sceneId, Transform startPos, int BgMusicId)
    {
        LevelMgr.Instance.LoadScene(sceneId, (Scene scene, LoadSceneMode sceneType) =>
        {
            //InitScene();
            PlayerCtrl.Instance.transform.parent.position = startPos.position;
            PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
            PlayerCtrl.Instance.transform.localRotation = startPos.localRotation;
            CameraCtrl.Instance._cinemachineTargetYaw = PlayerCtrl.Instance.transform.parent.eulerAngles.y - 360;
            PlayerCtrl.Instance.GetComponent<CharacterController>().enabled = true;
            PlayerCtrl.Instance.isGod = false;
            PlayerCtrl.Instance.canMove = true;
            MusicManager.Instance.PlayMusic(BgMusicId, 0);
        });
    }
    public void InitScene()
    {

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
    }    

#region 特殊事件系统
    public void LvEvent(int lv)//等级事件
    {
        ShowBossComing(lv);
        ShowEggComing(lv);
        ShowBossChallgePanel(lv);
        GameManager.Instance.gamePanel.lvTips.ShowLvTips(lv);
        GameManager.Instance.btnGroups.ReturnBigWorld();
        TaskSystem.Instance.LvTaskCheck(lv);
    }
    public void ShowBossComing(int lv)//巨龙来袭
    {
        if (lv == 6)
        {
            Messenger.Broadcast("BossComingEvent");
            ADManager._instance.onEvent("firstGragonAttack");
        }
    }
    public void ShowEggComing(int lv)//神蛋降临
    {
        if (lv == 16 || lv == 26 || lv == 36 || lv == 46 || lv == 56 || lv == 66 || lv == 76 || lv == 86 || lv == 96)
        { 
            Messenger.Broadcast("EggComingEvent");
            ADManager._instance.onEvent("eggEventTrigger");
        }
    }   
    public void ShowBossChallgePanel(int lv)//Boss挑战
    {
        NextSceneDoor.SetActive(true);
        switch (lv)
        {
            case 11:                      
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(0);
                    //新手引导部分
                    TimeManager.DelayCallBack(1f, delegate
                     {
                         if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                             Messenger.Broadcast("EnterUserGuide", GameManager.Instance.BossFightPanel.EnterBtn, false);
                     });                   
                });
                break;
            case 21:                           
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(1);
                });
                break;
            case 31:                       
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(2);
                });
                break;
            case 41:                            
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(3);
                });
                break;
            case 51:                          
                TimeManager.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(4);
                });
                break;
        }
    }
#endregion
}
