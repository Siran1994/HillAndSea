using UnityEngine;
public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance; 
    private void Awake()
    {
        Instance = this; 
    }    
    public void EnterBossRoom(SceneId SceneId)
    {             
        PlayerCtrl.Instance._controller.enabled = false;
        switch (SceneId)
        {
            case SceneId.始龙之地:
            case SceneId.九黎沼泽:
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
                TaskSystem.Instance.CheckTask(1020, 19);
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
            }
        });
    }
    public SceneInfo GetSceneInfo()
    {
        return GameObject.FindGameObjectWithTag("Scene").GetComponent<SceneInfo>();
    }
}
