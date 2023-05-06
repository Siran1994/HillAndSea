using DG.Tweening;
using UnityEngine;

public class SceneInfo : MonoBehaviour
{
    [Header("场景ID")]
    public SceneId sceneId;
    [Header("当前场景怪物信息表")]
    public EnemyInfo[] enemyInfos;
    [Header("场景起始点")]
    public Transform SceneStartPos;
    [Header("副本传送门")]
    public GameObject NextSceneDoor;
    [Header("场景天空盒")]
    [HideInInspector]
    public Material skyboxMat;
    public Light dirLight;
    public float v = 176f;
    public float Speed = 0.5f;
    public Color color;    
    private void OnEnable()
    {
        skyboxMat = RenderSettings.skybox;
        skyboxMat.SetFloat("_Exposure", 1);      
        color = dirLight.color;
        skyboxMat.SetFloat("_Rotation", v);
        if (NextSceneDoor)
            NextSceneDoor.SetActive(false);
        CheckTransDoor(sceneId);//传送门检测
        Messenger.AddListener("OpenDoor", delegate 
        {
            if (NextSceneDoor)
                NextSceneDoor.SetActive(true);
        });
        //巨龙降临事件
        Messenger.AddListener("BossComing", delegate { SkyBoxAni(); });//天空盒动画        
    }
    private void OnDestroy()
    {
        Messenger.RemoveListener("BossComing", delegate { SkyBoxAni(); });//天空盒动画    
        Messenger.RemoveListener("OpenDoor", delegate
        {
            if (NextSceneDoor)
                NextSceneDoor.SetActive(true);
        });
    }
    public void CheckTransDoor(SceneId sceneId)//传送门检测
    {
        switch (sceneId)
        {
            case SceneId.始龙之地:
                if (LevelMgr.Instance.playerTable.lv >= 10 && NextSceneDoor)
                    NextSceneDoor.SetActive(true);
                break;
            case SceneId.九黎沼泽:
                if (LevelMgr.Instance.playerTable.lv >= 20 && NextSceneDoor)
                    NextSceneDoor.SetActive(true);
                break;
            case SceneId.大荒之地:
                if (LevelMgr.Instance.playerTable.lv >= 30 && NextSceneDoor)
                    NextSceneDoor.SetActive(true);
                break;
            case SceneId.劫烬火山:
                if (LevelMgr.Instance.playerTable.lv >= 40 && NextSceneDoor)
                    NextSceneDoor.SetActive(true);
                break;
            case SceneId.蓬莱仙岛:
                if (LevelMgr.Instance.playerTable.lv >= 50 && NextSceneDoor)
                    NextSceneDoor.SetActive(true);
                break;
            case SceneId.失落天宫:
                if (LevelMgr.Instance.playerTable.lv >= 60 && NextSceneDoor)
                    NextSceneDoor.SetActive(true);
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

            TimeManager.Instance.DelayCallBack(40, delegate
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

                dirLight.DOColor(color, 3);               
                TipManager.Instance.ShowMissonTips("巨龙离去,天空恢复正常!");                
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
    #endregion

    public EnemyInfo GetEnemyInfo(EnemyType enemyType)
    {
        for (int i = 0; i < enemyInfos.Length; i++)
        {
            if (enemyInfos[i].enemyType == enemyType)
            {
                return enemyInfos[i];
            }
        }
        return enemyInfos[0];
    }
}
