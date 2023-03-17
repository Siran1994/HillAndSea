using DG.Tweening;
using UnityEngine;
public class SceneCtrl : MonoBehaviour
{
    public static SceneCtrl Instance; 
    private void Awake()
    {
        Instance = this; 
    }    
    public void EnterBossRoom(BossSceneId SceneId)
    {
        if (SceneId == BossSceneId.刑天)  //加载界面
            LevelMgr.Instance.loadingPanel.ShowLoadingPanel("吃鸡模式");
        else
            LevelMgr.Instance.loadingPanel.ShowLoadingPanel();
        PlayerCtrl.Instance._controller.enabled = false;
        switch (SceneId)
        {
            case BossSceneId.大世界:
                BossSceneSet(2, 1);
                break;
            case BossSceneId.巨蝎:
                BossSceneSet(3, 3);
                ADManager._instance.onEvent("enterFirstBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case BossSceneId.白猿:
                BossSceneSet(4, 3);
                ADManager._instance.onEvent("enterSecondBossRoom");
                RenderSettings.fog = false;
                break;
            case BossSceneId.火龙:
                BossSceneSet(5, 3);
                ADManager._instance.onEvent("enterThirdBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case BossSceneId.巨鲲:
                BossSceneSet(6, 3);
                ADManager._instance.onEvent("enterFourthBossRoom");
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                break;
            case BossSceneId.九尾狐:
                BossSceneSet(7, 1);
                CameraCtrl.Instance._cinemachineTargetYaw = 90;
                ADManager._instance.onEvent("EnterFoxScene");
                break;
            case BossSceneId.刑天:
                BossSceneSet(8, 6);
                GameManager.Instance.isGodWarMode = true;
                Messenger.Broadcast("EnterGDMode", true);
                ADManager._instance.onEvent("EnterGDScene");
                break;
            case BossSceneId.天宫:
                BossSceneSet(9, 7);
                ADManager._instance.onEvent("EnterSkyScene");
                //传送到天宫任务
                TaskSystem.Instance.CheckTask(1020, 19);
                break;
            case BossSceneId.人参果树精:
                BossSceneSet(10, 8);
                CameraCtrl.Instance._cinemachineTargetYaw = 180;
                RenderSettings.fog = true;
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
