using DG.Tweening;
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
            CurrentLv.text = PlayerTable.Instance.lv.ToString();
            CurrentMaxHp.text = ((int)PlayerTable.Instance.maxHp).ToString();
            CurrentLifeBack.text = ((int)PlayerTable.Instance.hpReceiveRate).ToString();
            CurrentAtk.text = ((int)PlayerTable.Instance.atkValue).ToString();
            CurrentDef.text = ((int)PlayerTable.Instance.def).ToString();

            PlayerTable.Instance.lv += 1;
            PlayerTable.Instance.LvUp(PlayerTable.Instance.lv);

            NextLv.text = PlayerTable.Instance.lv.ToString();
            NextMaxHp.text = ((int)PlayerTable.Instance.maxHp).ToString();
            NextLifeBack.text = ((int)PlayerTable.Instance.hpReceiveRate).ToString();
            NextAtk.text = ((int)PlayerTable.Instance.atkValue).ToString();
            NextDef.text = ((int)PlayerTable.Instance.def).ToString();         

            Messenger.Broadcast("UpDatePlayerInfo");
            if (PlayerTable.Instance.IsCanBig())
            {
                Messenger.Broadcast("CanBigUp");
            }
        });
    }

    private void OnEnable()
    {
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }
}
