using DG.Tweening;
using System.Collections;
using UnityEngine;
public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance;
    public GameObject[] Eggs;
    public Sprite sprite;

    [Header("降落范围X")]
    public float RangX = 0.3f;
    [Header("降落高度Y")]
    public float RangY;
    [Header("降落范围Z")]
    public float RangZ = 0.3f;
    [Header("降落频率/s")]
    public float rate;
    [Header("降落次数")]
    public float count;

    private void Awake()
    {
        Instance = this; 
    }

    private void Start()
    {
        Messenger.AddListener("LvEvent", (int lv) => { LvEvent(lv); });
        Messenger.AddListener("EggComingEvent", delegate { EggComing(); });
        CheckTransDoor(PlayerTable.Instance.lv);
    }
    public void CheckTransDoor(int lv)//检查传送门
    {
        var SceneInfo = GetSceneInfo();
        if (SceneInfo.NextSceneDoor)
        {
            switch (SceneInfo.sceneId)
            {
                case SceneId.始龙之地:
                    if (PlayerTable.Instance.lv >= 10)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.黄金沙漠:
                    if (PlayerTable.Instance.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.九黎沼泽:
                    if (PlayerTable.Instance.lv >= 20)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.狂野森林:
                    if (PlayerTable.Instance.lv >= 20 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.大荒之地:
                    if (PlayerTable.Instance.lv >= 30)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.炎热地狱:
                    if (PlayerTable.Instance.lv >= 30 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.无尽大海:
                    if (PlayerTable.Instance.lv >= 40 && PlayerPrefs.GetInt("KunIsDead", 0) == 0)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.青丘之山:
                    if (PlayerTable.Instance.lv >= 50 && PlayerPrefs.GetInt("FoxIsDead", 0) == 0)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.神魔战场:
                    if (PlayerTable.Instance.lv >= 51)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
                case SceneId.失落天宫:
                    if (PlayerTable.Instance.lv >= 55)
                        SceneInfo.NextSceneDoor.SetActive(true);
                    else
                        SceneInfo.NextSceneDoor.SetActive(false);
                    break;
            }
        }
    }
    public void EnterBossRoom(SceneId SceneId)
    {             
        PlayerCtrl.Instance._controller.enabled = false;
        switch (SceneId)
        {
            case SceneId.始龙之地:
            case SceneId.九黎沼泽:
            case SceneId.大荒之地:
                BossSceneSet((int)SceneId, 1);
                break;
            case SceneId.黄金沙漠:
                BossSceneSet((int)SceneId, 3);
                ADManager._instance.onEvent("enterFirstBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case SceneId.狂野森林:
                BossSceneSet((int)SceneId, 3);
                ADManager._instance.onEvent("enterSecondBossRoom");             
                break;
            case SceneId.炎热地狱:
                BossSceneSet((int)SceneId, 3);
                ADManager._instance.onEvent("enterThirdBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case SceneId.无尽大海:
                BossSceneSet((int)SceneId, 3);
                ADManager._instance.onEvent("enterFourthBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case SceneId.青丘之山:
                BossSceneSet((int)SceneId, 1);
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                ADManager._instance.onEvent("EnterFoxScene");
                break;
            case SceneId.神魔战场:
                BossSceneSet((int)SceneId, 6);
                GameManager.Instance.isGodWarMode = true;
                Messenger.Broadcast("EnterGDMode", true);
                ADManager._instance.onEvent("EnterGDScene");
                break;
            case SceneId.失落天宫:
                BossSceneSet((int)SceneId, 7);
                ADManager._instance.onEvent("EnterSkyScene");
                //传送到天宫任务
                TaskSystem.Instance.CheckTask(1020, 20);
                break;
            case SceneId.云顶天宫:
                BossSceneSet((int)SceneId, 8);
                CameraCtrl.Instance._cinemachineTargetYaw = 180;               
                ADManager._instance.onEvent("EnterTreeBossScene");
                break;
        }
    }
    void BossSceneSet(int sceneId, int BgMusicId)
    {
        LevelMgr.Instance.LoadScene(sceneId, delegate
        {
            var SceneInfo = GetSceneInfo();
           
            if (SceneInfo != null)
            {
                PlayerCtrl.Instance.transform.parent.position = SceneInfo.SceneStartPos.position;
                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                PlayerCtrl.Instance.transform.localRotation = SceneInfo.SceneStartPos.localRotation;
                CameraCtrl.Instance._cinemachineTargetYaw = PlayerCtrl.Instance.transform.parent.eulerAngles.y - 360;
                PlayerCtrl.Instance._controller.enabled = true;
                PlayerCtrl.Instance.isGod = false;
                PlayerCtrl.Instance.canMove = true;
                MusicManager.Instance.PlayMusic(BgMusicId, 0);

                switch (SceneInfo.sceneId)
                {
                    case SceneId.黄金沙漠:
                    case SceneId.炎热地狱:
                    case SceneId.无尽大海:
                    case SceneId.青丘之山:
                        CameraCtrl.Instance._cinemachineTargetYaw = 90;
                        break;
                    case SceneId.神魔战场:
                    case SceneId.失落天宫:
                    case SceneId.云顶天宫:
                        CameraCtrl.Instance._cinemachineTargetYaw = 180;
                        break;
                }
            }            
        });
    }
    public SceneInfo GetSceneInfo()
    {
        return GameObject.FindGameObjectWithTag("Scene").GetComponent<SceneInfo>();
    }
#if UNITY_EDITOR
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Messenger.Broadcast("BossComingEvent");
        }
    }
#endif

    #region 天降神蛋
    void EggComing()
    {
        TipManager.Instance.ShowWarningImg(sprite, delegate
        {
            StartCoroutine(EggDown());
            TipManager.Instance.ShowMissonTips("天降<color=#ffff00>神蛋</color>,吞噬可获得大量经验值!");
        });
    }
    IEnumerator EggDown() //掉蛋
    {
        yield return new WaitForSeconds(1);
        GameObject obj = Instantiate(Eggs[Random.Range(0, Eggs.Length)], PlayerCtrl.Instance.transform.parent);
        obj.transform.localPosition = PlayerCtrl.Instance.transform.localPosition + new Vector3(Random.Range(-RangX, RangX), RangY, Random.Range(-RangZ, RangZ));
        obj.transform.localScale = Vector3.zero;
        obj.transform.DOScale(Vector3.one * 10, 2f);
        obj.transform.parent = PlayerCtrl.Instance.transform.parent.parent;
    }
    #endregion

    #region 特殊事件系统   

    void LvEvent(int lv)//等级事件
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
            EggComing();
            ADManager._instance.onEvent("eggEventTrigger");
        }
    }
    public void ShowBossChallgePanel(int lv)//Boss挑战主动弹窗
    {
        GetSceneInfo().NextSceneDoor.SetActive(true);
        switch (lv)
        {
            case 11:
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
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(1);
                });
                break;
            case 31:
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(2);
                });
                break;
            case 41:
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(3);
                });
                break;
            case 51:
                TimeManager.Instance.DelayCallBack(6f, delegate
                {
                    GameManager.Instance.BossFightPanel.ShowBossChallengePanel(4);
                });
                break;
        }
    }
    #endregion
}
