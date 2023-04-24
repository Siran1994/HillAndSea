using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LosePanel : MonoBehaviour
{
    public Text failTips;
    public Button ReStartBtn;
    public Button AdReceiveBtn;
    public int deadCount = 0;
    void Start()
    {
        ReStartBtn.onClick.AddListener(delegate  //死亡惩罚
        {
            ADManager._instance.onEvent("clickStartAgainWhendeath");
            Debug.Log("当前死亡次数: " + deadCount);

            CoinRebirth();
        });
        AdReceiveBtn.onClick.AddListener(delegate  //视频复活
        {
            ADManager._instance.onEvent("clickResurrection");
            if (ADManager._instance.isNotTapTap)
            {
                TipManager.Instance.ShowPopup("原地复活", "是否观看视频原地满血复活?", delegate
                {
                    AdRebirth();
                });
            }
            else
                AdRebirth();
        });
    }
    private void OnEnable()
    {
        deadCount += 1;
        CheckDeadCount(deadCount);
        if (deadCount >= 4)
            deadCount = 0;       
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }
    void CoinRebirth()//金币复活
    {
        Messenger.Broadcast("UpdateCoin", -(int)(LevelMgr.Instance.playerTable.coin * 0.5f));
        Rebirth();
    }
    void AdRebirth()//看视频复活
    {       
        VideoManager.getInstance().showVideo(() =>
        {
            Rebirth();
        });
    }
    void Rebirth()//复活
    {
        MusicManager.Instance.PlaySound(1);        
        ClosePanel();
        if (GameManager.Instance.isGodWarMode)
            DataManager.Instance.Hp = DataManager.Instance.MaxHp;
        else
            LevelMgr.Instance.playerTable.hp = LevelMgr.Instance.playerTable.maxHp;

        Instantiate(DataManager.Instance.effectTable.GetEffect(2), PlayerCtrl.Instance.ModelNode);

        MusicManager.Instance.PlaySound(24);
        PlayerCtrl.Instance._animator.Play("Blend Tree");
        PlayerCtrl.Instance.canMove = true;
        PlayerCtrl.Instance.isGod = true;
        Messenger.Broadcast("UpdatePlayerHp");
        PlayerCtrl.Instance.isDie = false;
        TipManager.Instance.ShowMissonTips("重生3秒内处于无敌状态!");
        TimeManager.Instance.DelayCallBack(3, delegate
        {
            PlayerCtrl.Instance.isGod = false;
        });
    }    
    void ClosePanel()
    {
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });        
    }
    void CheckDeadCount(int Count)
    {
        switch (Count)
        {
            case 1:
                failTips.text = "该种复活会损失<color=red>" + (int)(LevelMgr.Instance.playerTable.coin * 0.5f) + "</color>个当前持有金币";
                break;
            case 2:
                break;
            case 3:
                break;
            case 4:
                break;
        }
    }    
}
