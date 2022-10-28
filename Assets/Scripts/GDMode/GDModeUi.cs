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
            SceneCtrl.Instance.ReturnBigScene();
        });

        MonsterCount.text = GDModeData.Instance.MonsterCount + "/" + GDModeData.Instance.MonsterCount;
    }
}
