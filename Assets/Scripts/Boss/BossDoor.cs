using UnityEngine;

public class BossDoor : MonoBehaviour
{
    public Animator animator;
    public GameObject Effect;

    private void Awake()
    {
        Messenger.AddListener("EnterBossScene", (int SceneId) => 
        {
            InitScene(false);
            Transform startPos = null;
            switch (SceneId)
            {
                case 0:
                    SceneCtrl.Instance.DesertScene.SetActive(true);
                    startPos = SceneCtrl.Instance.DesertScene.transform.Find("startPos").transform;
                    SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);                  
                    TimeManager.DelayCallBack(1f, delegate 
                    {
                        PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                        PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                    });
                    break;
                case 1:
                    SceneCtrl.Instance.ForestScene.SetActive(true);
                    startPos = SceneCtrl.Instance.ForestScene.transform.Find("startPos").transform;
                    SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                    TimeManager.DelayCallBack(1f, delegate
                    {
                        PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                        PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                    });
                    break;
                case 2:
                    SceneCtrl.Instance.VolcanoScene.SetActive(true);
                    startPos = SceneCtrl.Instance.VolcanoScene.transform.Find("startPos").transform;
                    SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                    TimeManager.DelayCallBack(1f, delegate
                    {
                        PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                        PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                    });
                    break;
            }
            TimeManager.DelayCallBack(3, delegate
            {
                MusicManager.Instance.PlayMusic(3, 0);
            });
        });
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Íæ¼Ò½øÈë");
            string bs_name = "";
            string sc_name = "";
            string hint = "";         
            switch (transform.name)
            {
                case "DesertScene": bs_name = "Ä§÷é¾ÞÐ«"; sc_name = "»Æ½ðÉ³Ä®"; PlayerPrefs.SetInt("SceneId", 0); break;
                case "ForestScene": bs_name = "ÆëÌì¾ÞÔ³"; sc_name = "¿õÒ°É­ÁÖ"; PlayerPrefs.SetInt("SceneId", 1); break;
                case "VolcanoScene": bs_name = "Á¶ÓüÄ§Áú"; sc_name = "Ñ×ÈÈµØÓü"; PlayerPrefs.SetInt("SceneId", 2); break;
            }
            if (transform.name == "BigScene")
            {
                MusicManager.Instance.PlaySound(15);
                hint = "ÊÇ·ñ·µ»ØÂù»Ä´óÂ½£¿";               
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
                                      if (PlayerPrefs.GetInt("ScoIsDead") == 1)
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
                                     if (PlayerPrefs.GetInt("ApeIsDead") == 1)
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
                                     if (PlayerPrefs.GetInt("DarIsDead") == 1)
                                         SceneCtrl.Instance.VolcanoSceneDoor.SetActive(false);
                                 });
                                 break;
                         }                        
                     });
                    TimeManager.DelayCallBack(3, delegate
                    {
                        MusicManager.Instance.PlayMusic(1, 0);
                    });
                });
            }               
            else               
            {
                MusicManager.Instance.PlaySound(15);
                hint = "ÊÇ·ñ½øÈë" + sc_name + "ÌôÕ½Boss" + bs_name+"?";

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
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                });
                                break;
                            case 1:
                                SceneCtrl.Instance.ForestScene.SetActive(true);
                                startPos = SceneCtrl.Instance.ForestScene.transform.Find("startPos").transform;
                                SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                });
                                break;
                            case 2:
                                SceneCtrl.Instance.VolcanoScene.SetActive(true);
                                startPos = SceneCtrl.Instance.VolcanoScene.transform.Find("startPos").transform;
                                SceneCtrl.Instance.Player.SetPositionAndRotation(startPos.position, startPos.rotation);
                                TimeManager.DelayCallBack(1f, delegate
                                {
                                    PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                                    PlayerCtrl.Instance.transform.localRotation = startPos.rotation;
                                });
                                break;
                        }
                        TimeManager.DelayCallBack(3, delegate
                        {
                            MusicManager.Instance.PlayMusic(3, 0);
                        });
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

        if (PlayerTable.Instance.lv >= 10 && PlayerPrefs.GetInt("ScoIsDead", 0) == 0)
            SceneCtrl.Instance.DesertSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 30 && PlayerPrefs.GetInt("ApeIsDead", 0) == 0)
            SceneCtrl.Instance.ForestSceneDoor.SetActive(true);
        if (PlayerTable.Instance.lv >= 40 && PlayerPrefs.GetInt("DarIsDead", 0) == 0)
            SceneCtrl.Instance.VolcanoSceneDoor.SetActive(true);
    }

}
