using UnityEngine;

public class BossDoor : MonoBehaviour
{

    public Animator animator;
    public GameObject Effect;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("玩家进入");
            string bs_name = "";
            string sc_name = "";
            string hint = "";         
            switch (transform.name)
            {
                case "DesertScene": bs_name = "巨蝎"; sc_name = "黄金沙漠"; PlayerPrefs.SetInt("SceneId", 0); break;
                case "ForestScene": bs_name = "猿王"; sc_name = "旷野森林"; PlayerPrefs.SetInt("SceneId", 1); break;
                case "VolcanoScene": bs_name = "火龙"; sc_name = "炎热地狱"; PlayerPrefs.SetInt("SceneId", 2); break;
            }
            if (transform.name == "BigScene")
            {
                MusicManager.Instance.PlaySound(15);
                hint = "是否进入返回蛮荒大陆？";               
                GameManager.Instance.ShowBossTipPanel(true, hint, delegate
                {
                    ShowEffect();
                    TimeManager.DelayCallBack(3f, delegate
                     {
                         InitScene(true);
                         MusicManager.Instance.PlaySound(16);
                         Transform startPos = null;
                         switch (PlayerPrefs.GetInt("SceneId"))
                         {
                             case 0:
                                 startPos = SceneCtrl.Instance.DesertSceneReturnPos;
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                  {
                                      SceneCtrl.Instance.DesertSceneDoor.SetActive(false);
                                  });
                                 break;
                             case 1:
                                 startPos = SceneCtrl.Instance.ForestSceneReturnPos;
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                 {
                                     SceneCtrl.Instance.ForestSceneDoor.SetActive(false);
                                 });
                                 break;
                             case 2:
                                 startPos = SceneCtrl.Instance.VolcanoSceneeturnPos;
                                 SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                                 PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                 PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                 TimeManager.DelayCallBack(2f, delegate
                                 {
                                     SceneCtrl.Instance.VolcanoSceneDoor.SetActive(false);
                                 });
                                 break;
                         }
                     });                   
                });
            }               
            else               
            {
                MusicManager.Instance.PlaySound(15);
                hint = "是否进入 " + sc_name + " 挑战Boss " + bs_name;

                GameManager.Instance.ShowBossTipPanel(true, hint, delegate
                {
                    ShowEffect();
                    TimeManager.DelayCallBack(3f, delegate 
                    {
                        InitScene(false);
                        MusicManager.Instance.PlaySound(16);
                        Transform startPos = null;
                        switch (PlayerPrefs.GetInt("SceneId"))
                        {
                            case 0:
                                SceneCtrl.Instance.DesertScene.SetActive(true);
                                startPos = SceneCtrl.Instance.DesertScene.transform.Find("startPos").transform;
                                SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                break;
                            case 1:
                                SceneCtrl.Instance.ForestScene.SetActive(true);
                                startPos = SceneCtrl.Instance.ForestScene.transform.Find("startPos").transform;
                                SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                break;
                            case 2:
                                SceneCtrl.Instance.VolcanoScene.SetActive(true);
                                startPos = SceneCtrl.Instance.VolcanoScene.transform.Find("startPos").transform;
                                SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                break;
                        }
                    });                    
                });
            }
        }           
    }

    void ShowEffect()
    {
        animator.CrossFade("Chuansng", 0, 0, 0);
        Effect.SetActive(true);
        PlayerCtrl.Instance.canMove = false;
        // SoundManager.instance.PlaySound("transfer");
    }

    void InitScene(bool IsBack)
    {
        Effect.SetActive(false);
        GameManager.Instance.ShowLoadingPanel();
        SceneCtrl.Instance.BigScene.SetActive(IsBack);
        SceneCtrl.Instance.DesertScene.SetActive(false);
        SceneCtrl.Instance.ForestScene.SetActive(false);
        SceneCtrl.Instance.VolcanoScene.SetActive(false);
        PlayerCtrl.Instance.canMove = true;
    }

}
