using UnityEngine;
using UnityEngine.UI;
public class GDModeUi : MonoBehaviour
{
    public Button ExitModeBtn;//退出GD模式
    public Text MonsterCount;//剩余怪物数量

    private void Start()
    {
        ExitModeBtn.onClick.AddListener(delegate
        {
            GameManager.Instance.isGodWarMode = false;
            Messenger.Broadcast("EnterGDMode", false);

            gameObject.SetActive(false);
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance.ShowLoadingPanel();
            SceneCtrl.Instance.BigScene.SetActive(true);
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

            PlayerCtrl.Instance.transform.parent.position = SceneCtrl.Instance.GetBornPoint(PlayerTable.Instance.lv).position;

            TimeManager.DelayCallBack(1f, delegate
            {
                SceneCtrl.Instance.skybox.material = SceneCtrl.Instance.skyboxMate[0];
                PlayerCtrl.Instance.transform.localPosition = Vector3.zero;
                PlayerCtrl.Instance.transform.localRotation = SceneCtrl.Instance.GetBornPoint(PlayerTable.Instance.lv).rotation;
            });
        });

        MonsterCount.text = GDModeData.Instance.MonsterCount + "/" + GDModeData.Instance.MonsterCount;
    }
}
