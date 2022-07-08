using UnityEngine;
using UnityEngine.UI;

public class LevelUpPanel : MonoBehaviour
{
    public Text CurrentLv, NextLv;
    public Text CurrentMaxHp, NextMaxHp;
    public Text CurrentLifeBack, NextLifeBack;
    public Text CurrentAtk, NextAtk;
    public Text CurrentDef, NextDef;  

    private void Awake()
    {
        Messenger.AddListener("PlayerLvUp", delegate
        {
            CurrentLv.text = PlayerCtrl.Instance.currentPlayerData.lv.ToString();
            NextLv.text = (PlayerCtrl.Instance.currentPlayerData.lv + 1).ToString();

            CurrentMaxHp.text = PlayerCtrl.Instance.currentPlayerData.maxHp.ToString();
            NextMaxHp.text = (PlayerCtrl.Instance.currentPlayerData.maxHp + 120).ToString();

            CurrentLifeBack.text = PlayerCtrl.Instance.currentPlayerData.hpReceiveRate.ToString();
            NextLifeBack.text = (PlayerCtrl.Instance.currentPlayerData.hpReceiveRate + 6).ToString();

            CurrentAtk.text = PlayerCtrl.Instance.currentPlayerData.atkValue.ToString();
            NextAtk.text = (PlayerCtrl.Instance.currentPlayerData.atkValue + 10).ToString();

            CurrentDef.text = PlayerCtrl.Instance.currentPlayerData.def.ToString();
            NextDef.text = (PlayerCtrl.Instance.currentPlayerData.def + 5).ToString();

            PlayerCtrl.Instance.currentPlayerData.lv += 1;
            PlayerCtrl.Instance.currentPlayerData.maxHp += 120;
            PlayerCtrl.Instance.currentPlayerData.hpReceiveRate += 6;
            PlayerCtrl.Instance.currentPlayerData.atkValue += 10;
            PlayerCtrl.Instance.currentPlayerData.def += 5;
            PlayerCtrl.Instance.currentPlayerData.maxExp += 300;
            PlayerCtrl.Instance.currentPlayerData.hp = PlayerCtrl.Instance.currentPlayerData.maxHp;
            Messenger.Broadcast("UpDatePlayerInfo");

            if (PlayerCtrl.Instance.currentPlayerData.lv >= 10 && PlayerCtrl.Instance.currentPlayerData.exp >= PlayerCtrl.Instance.currentPlayerData.maxExp)//Éý½×Ìõ¼þ
            {
                PlayerCtrl.Instance.currentPlayerData.lv = 10;
                Messenger.Broadcast("CanBigUp");
            }
        });
    }   
}
