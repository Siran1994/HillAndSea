using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LosePanel : MonoBehaviour
{
    public Text failTips;
    public Button ReStartBtn;
    public Button AdReceiveBtn;
    void Start()
    {
        ReStartBtn.onClick.AddListener(delegate  //从零开始,死亡惩罚
        {
            ADManager._instance.onEvent("clickStartAgainWhendeath");
            MusicManager.Instance.PlaySound(1);
            Debug.Log("死亡时等级: " + LevelMgr.Instance.playerTable.lv);

            // DeadPunishment(LevelMgr.Instance.playerTable.lv);   
            if (LevelMgr.Instance.playerTable.coin <= 0)
            {
                TipManager.Instance.ShowPopup("金币不足?", "是否观看视频原地满血复活?", delegate
                {
                    Revive();
                });
            }
            else
            {
                Messenger.Broadcast("UpdateCoin", -(int)(LevelMgr.Instance.playerTable.coin * 0.5f));
            }
            gameObject.SetActive(false);
            if (GameManager.Instance.isGodWarMode)
                DataManager.Instance.Hp = DataManager.Instance.MaxHp;
            else
                LevelMgr.Instance.playerTable.hp = LevelMgr.Instance.playerTable.maxHp;

            Instantiate(DataManager.Instance.effectTable.GetEffect(2), PlayerCtrl.Instance.ModelNode);
            MusicManager.Instance.PlaySound(24);
            PlayerCtrl.Instance._animator.Play("Blend Tree");
            PlayerCtrl.Instance.canMove = true;
            Messenger.Broadcast("UpdatePlayerHp");
            Messenger.Broadcast("UpDatePlayerInfo");
            PlayerCtrl.Instance.isDie = false;
            TipManager.Instance.ShowMissonTips("重生3秒内处于无敌状态!");
            TimeManager.Instance.DelayCallBack(3, delegate
            {
                PlayerCtrl.Instance.isGod = false;
            });
        });
        AdReceiveBtn.onClick.AddListener(delegate  //立即复活
        {
            ADManager._instance.onEvent("clickResurrection");
            if (ADManager._instance.isNotTapTap)
            {
                TipManager.Instance.ShowPopup("原地复活", "是否观看视频原地满血复活?", delegate
                {
                    Revive();
                });
            }
            else
                Revive();
        });
    }
    private void OnEnable()
    {
        failTips.text = "该种复活会损失<color=red>" + (int)(LevelMgr.Instance.playerTable.coin * 0.5f) + "</color>个当前持有金币";
    }
    // 看视频复活
    public void Revive()
    {
        PlayerCtrl.Instance.isGod = true;
        VideoManager.getInstance().showVideo(() =>
        {
            MusicManager.Instance.PlaySound(1);
            gameObject.SetActive(false);
            if (GameManager.Instance.isGodWarMode)
                DataManager.Instance.Hp = DataManager.Instance.MaxHp;
            else
                LevelMgr.Instance.playerTable.hp = LevelMgr.Instance.playerTable.maxHp;

            Instantiate(DataManager.Instance.effectTable.GetEffect(2), PlayerCtrl.Instance.ModelNode);

            MusicManager.Instance.PlaySound(24);
            PlayerCtrl.Instance._animator.Play("Blend Tree");
            PlayerCtrl.Instance.canMove = true;
            Messenger.Broadcast("UpdatePlayerHp");
            PlayerCtrl.Instance.isDie = false;
            TipManager.Instance.ShowMissonTips("重生3秒内处于无敌状态!");
            TimeManager.Instance.DelayCallBack(3, delegate
            {
                PlayerCtrl.Instance.isGod = false;
            });
        });
    }
    public void DeadPunishment(int lv)//死亡惩罚
    {
        LevelMgr.Instance.playerTable.exp = 0;
        if (lv >= 1 && lv <= 10)
            LevelMgr.Instance.playerTable.lv = 1;
        else if (lv >= 11 && lv <= 20)
            LevelMgr.Instance.playerTable.lv = 11;
        else if (lv >= 21 && lv <= 30)
            LevelMgr.Instance.playerTable.lv = 21;
        else if (lv >= 31 && lv <= 40)
            LevelMgr.Instance.playerTable.lv = 31;
        else if (lv >= 41 && lv <= 50)
            LevelMgr.Instance.playerTable.lv = 41;
        else
        {
            if (LevelMgr.Instance.playerTable.lv - 10 <= 51)
                LevelMgr.Instance.playerTable.lv = 51;
            else
                LevelMgr.Instance.playerTable.lv -= 10;
        }
        LevelMgr.Instance.playerTable.LvUp(LevelMgr.Instance.playerTable.lv);
    }
}
