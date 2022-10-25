using UnityEngine;

public class BossDoor : MonoBehaviour
{
    public Animator animator;
    public GameObject Effect;
    public Transform BornPoint;  

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {          
            string bs_name = "";
            string sc_name = "";
            string hint = "";         
            switch (transform.name)
            {
                case "DesertSceneDoor": bs_name = "魔鏖巨蝎"; sc_name = "黄金沙漠"; PlayerPrefs.SetInt("SceneId", 0); break;
                case "ForestSceneDoor": bs_name = "齐天巨猿"; sc_name = "旷野森林"; PlayerPrefs.SetInt("SceneId", 1); break;
                case "VolcanoSceneDoor": bs_name = "炼狱魔龙"; sc_name = "炎热地狱"; PlayerPrefs.SetInt("SceneId", 2); break;
                case "SeaSceneDoor": bs_name = "噬月巨鲲"; sc_name = "无尽大海"; PlayerPrefs.SetInt("SceneId", 3); break;
                case "FoxSceneDoor": bs_name = "涂山九尾"; sc_name = "青丘之山"; PlayerPrefs.SetInt("SceneId", 4); break;
                case "GDSceneDoor": bs_name = "诸神之战"; sc_name = "涿鹿中原"; PlayerPrefs.SetInt("SceneId", 5); break;
            }
            if (transform.name == "BigSceneDoor")
            {
                MusicManager.Instance.PlaySound(15);
                hint = "是否返回蛮荒大陆？";
                GameManager.Instance._Popup.ShowPopup("返回大陆", hint, delegate
                {
                    PlayerPrefs.SetInt("InBossRoom", 0);

                    ShowEffect();
                    TimeManager.DelayCallBack(3f, delegate
                     {
                         InitScene(true);
                         SceneCtrl.Instance.skybox.material = SceneCtrl.Instance.skyboxMate[0];
                         MusicManager.Instance.PlaySound(16);                       
                         switch (PlayerPrefs.GetInt("SceneId"))
                         {
                             case 0:                                
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                  {
                                      if (PlayerPrefs.GetInt("ScoIsDead") == 1)
                                          SceneCtrl.Instance.DesertSceneDoor.SetActive(false);
                                       ADManager._instance.onEvent("firstUsePortal");
                                  });
                                 break;
                             case 1:                                
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                 {
                                     if (PlayerPrefs.GetInt("ApeIsDead") == 1)
                                         SceneCtrl.Instance.ForestSceneDoor.SetActive(false);
                                      ADManager._instance.onEvent("useSecondPortal");
                                 });
                                 break;
                             case 2:
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                 {
                                     if (PlayerPrefs.GetInt("DarIsDead") == 1)
                                         SceneCtrl.Instance.VolcanoSceneDoor.SetActive(false);
                                     ADManager._instance.onEvent("useThirdPortal");
                                 });                                
                                 break;
                             case 3:
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                 {
                                     if (PlayerPrefs.GetInt("KunIsDead") == 1)
                                         SceneCtrl.Instance.SeaSceneDoor.SetActive(false);
                                     ADManager._instance.onEvent("useFourthPortal");                                    
                                 });
                                 break;
                             case 4:
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                 {
                                     CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 80;
                                     if (PlayerPrefs.GetInt("FoxIsDead") == 1)
                                         SceneCtrl.Instance.FoxSceneDoor.SetActive(false);                                     
                                 });
                                 break;
                             case 5://返回大世界
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                 {
                                     CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 80;
                                     GameManager.Instance.isGodWarMode = false;                                     
                                 });
                                 break;
                         }                        
                     });
                    TimeManager.DelayCallBack(3, delegate
                    {
                        MusicManager.Instance.PlayMusic(1, 0);                        
                    });
                }, false, true);
            }               
            else               
            {
                MusicManager.Instance.PlaySound(15);
                hint = "是否进入" + sc_name + "挑战Boss" + bs_name+"?";

                GameManager.Instance._Popup.ShowPopup("Boss挑战", hint, delegate
                {
                    PlayerPrefs.SetInt("InBossRoom", 1);

                    ShowEffect();
                    TimeManager.DelayCallBack(3f, delegate 
                    {
                        InitScene(false);
                        MusicManager.Instance.PlaySound(16);
                        
                        switch (PlayerPrefs.GetInt("SceneId"))
                        {
                            case 0:
                                SceneCtrl.Instance.DesertScene.SetActive(true);                              
                                SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                TimeManager.DelayCallBack(1f, delegate
                                {                                   
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                });
                                 ADManager._instance.onEvent("enterFirstBossRoom");
                                break;
                            case 1:
                                SceneCtrl.Instance.ForestScene.SetActive(true);                              
                                SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                });
                                 ADManager._instance.onEvent("enterSecondBossRoom");
                                break;
                            case 2:
                                SceneCtrl.Instance.VolcanoScene.SetActive(true);
                                SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                });
                                ADManager._instance.onEvent("enterThirdBossRoom");                              
                                break;
                            case 3:
                                SceneCtrl.Instance.SeaScene.SetActive(true);
                                SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    SceneCtrl.Instance.skybox.material = SceneCtrl.Instance.skyboxMate[1];
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                });
                                ADManager._instance.onEvent("enterFourthBossRoom");
                                break;
                            case 4:
                                SceneCtrl.Instance.FoxScene.SetActive(true);
                                SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 200;
                                    SceneCtrl.Instance.skybox.material = SceneCtrl.Instance.skyboxMate[2];
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                });
                               // ADManager._instance.onEvent("enterFourthBossRoom");
                                break;
                            case 5:
                                SceneCtrl.Instance.GAndDScene.SetActive(true);
                                SceneCtrl.Instance.Player.SetPositionAndRotation(BornPoint.position, BornPoint.rotation);
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    CameraCtrl.Instance.VirtualCamera.m_Lens.FarClipPlane = 1000;
                                    GameManager.Instance.isGodWarMode = true;
                                   // SceneCtrl.Instance.skybox.material = SceneCtrl.Instance.skyboxMate[2];
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = BornPoint.rotation;
                                });
                                // ADManager._instance.onEvent("enterFourthBossRoom");
                                break;
                        }
                        TimeManager.DelayCallBack(3, delegate
                        {
                            MusicManager.Instance.PlayMusic(3, 0);                           
                        });
                    });                    
                },false,true);
            }
        }           
    }

    void ShowEffect()
    {
        animator.CrossFade("Chuansng", 0, 0, 0);
        Effect.SetActive(true);
        PlayerCtrl.Instance.canMove = false;
        MusicManager.Instance.PlaySound(25);
    }

    void InitScene(bool IsBack)
    {
        Effect.SetActive(false);
        GameManager.Instance.ShowLoadingPanel();
        SceneCtrl.Instance.BigScene.SetActive(IsBack);
        SceneCtrl.Instance.DesertScene.SetActive(false);
        SceneCtrl.Instance.ForestScene.SetActive(false);
        SceneCtrl.Instance.VolcanoScene.SetActive(false);
        SceneCtrl.Instance.SeaScene.SetActive(false);
        SceneCtrl.Instance.FoxScene.SetActive(false);
        SceneCtrl.Instance.GAndDScene.SetActive(false);

        PlayerCtrl.Instance.canMove = true;

        if (PlayerTable.Instance.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
            SceneCtrl.Instance.DesertSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 20 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
            SceneCtrl.Instance.ForestSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 30 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
            SceneCtrl.Instance.VolcanoSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 40 && PlayerPrefs.GetInt("KunIsDead", 0) == 0)
            SceneCtrl.Instance.SeaSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 50 && PlayerPrefs.GetInt("FoxIsDead", 0) == 0)
            SceneCtrl.Instance.FoxSceneDoor.SetActive(true);
    }

}
