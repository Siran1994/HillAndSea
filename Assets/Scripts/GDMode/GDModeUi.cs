using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class GDModeUi : MonoBehaviour
{
    public Button ExitModeBtn;//退出GD模式
    public Text SurplusCountText;//剩余怪物数量
    public Text WeedOutCountText;//淘汰怪物数量   
    public GameObject MiniMap;
    public Text KilledInfo;

    Coroutine inits;

    public int SurplusCount = 40;//剩余数
    public int WeedOutCount = 0;//淘汰数
    public static bool bossComing = false;
    private void Start()
    {
        bossComing = false;
        SurplusCountText.text = SurplusCount.ToString();

        ExitModeBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            GameManager.Instance._Popup.ShowPopup("退出副本", "退出副本将不会保留当前数据,确定?", delegate 
            {
                Messenger.Broadcast("EnterGDMode", false);
                GameManager.Instance.isGodWarMode = false;
                LevelMgr.Instance.settingPanel.IsEnterGDMode();
                MiniMap.SetActive(false);
                gameObject.SetActive(false);
                SceneCtrl.Instance.ReturnBigScene();
                if (inits != null)
                    StopCoroutine(inits);
            },false);            
        });
        Messenger.AddListener("UpdateCountUi", (string AiName) =>
        {
            SurplusCount -= 1;
            WeedOutCount += 1;
            if (SurplusCount <= 1)
            {
                SurplusCount = 1;
                Messenger.Broadcast("BossBorn");
                bossComing = true;
            }
            SurplusCountText.text = SurplusCount.ToString();
            WeedOutCountText.text = WeedOutCount.ToString();
            ShowKillInfo("你", AiName);
        });
    }

    private void OnEnable()
    {
        SurplusCount = 40;
        WeedOutCount = 0;
        SurplusCountText.text = SurplusCount.ToString();
        WeedOutCountText.text = WeedOutCount.ToString();
        MiniMap.SetActive(true);

        TimeManager.DelayCallBack(7f, delegate
        {
            if (GameManager.Instance.isGodWarMode)
                inits = StartCoroutine(UpdateInfo());
            else
            {
                if (inits != null)
                    StopCoroutine(inits);
            }
        });
        LevelMgr.Instance.settingPanel.IsEnterGDMode();
    }
    
    IEnumerator UpdateInfo()//Ai击杀
    {
        yield return new WaitForSeconds(Random.Range(6, 8));

        SurplusCount -= 1;
        if (SurplusCount <= 1)
        {
            SurplusCount = 1;
            StopCoroutine(inits);            
        }
           
        SurplusCountText.text = SurplusCount.ToString();
        var TmpAiInfo1 = EnemyTable.Instance.GetEnemyInfo((EnemyType)Random.Range(11, 41));
        var TmpAiInfo2 = EnemyTable.Instance.GetEnemyInfo((EnemyType)Random.Range(11, 41));
        ShowKillInfo(TmpAiInfo1.aiName, TmpAiInfo2.aiName);
        GameManager.Instance.ShowMissonTips(
            "<color=white>" + TmpAiInfo1.aiName + "</color>"
             + "淘汰了"
             + "<color=white>" + TmpAiInfo2.aiName + "</color>"
             + "!");

        if (WeedOutCount >= 10 || WeedOutCount + SurplusCount <= 10)
            StopCoroutine(inits);
        else
            StartCoroutine(UpdateInfo());
    }
    public void ShowKillInfo(string killer, string beKiller)
    {
        KilledInfo.text =
            "<color=white>" + killer + "</color>"
            + "淘汰了"
            + "<color=white>" + beKiller + "</color>"
            + "!";
        KilledInfo.DOFade(0, 1)
            .SetEase(Ease.Linear)
            .SetDelay(1f)
            .OnComplete(delegate
            {
                KilledInfo.text = null;
                KilledInfo.color = new Color(1, 1, 1, 1);
            });
    }
}
