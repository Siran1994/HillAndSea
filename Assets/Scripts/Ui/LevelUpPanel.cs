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

    public void LvUp(int count = 1)
    {
        gameObject.SetActive(true);
        CurrentLv.text = PlayerTable.Instance.lv.ToString();
        CurrentMaxHp.text = ((int)PlayerTable.Instance.maxHp).ToString();
        CurrentLifeBack.text = ((int)PlayerTable.Instance.hpReceiveRate).ToString();
        CurrentAtk.text = ((int)PlayerTable.Instance.atkValue).ToString();
        CurrentDef.text = ((int)PlayerTable.Instance.def).ToString();

        PlayerTable.Instance.lv += count;
        PlayerTable.Instance.LvUp(PlayerTable.Instance.lv);

        NextLv.text = PlayerTable.Instance.lv.ToString();

        if (PlayerTable.Instance.lv > 50)
        {
            NextMaxHp.text = "Max";
            NextLifeBack.text = "Max";
            NextAtk.text = "Max";
            NextDef.text = "Max";
        }
        else
        {
            NextMaxHp.text = ((int)PlayerTable.Instance.maxHp).ToString();
            NextLifeBack.text = ((int)PlayerTable.Instance.hpReceiveRate).ToString();
            NextAtk.text = ((int)PlayerTable.Instance.atkValue).ToString();
            NextDef.text = ((int)PlayerTable.Instance.def).ToString();
        }
        Messenger.Broadcast("UpDatePlayerInfo");        
        if (PlayerTable.Instance.IsCanBig(PlayerTable.Instance.lv))
            Messenger.Broadcast("CanBigUp");

        SceneCtrl.Instance.LvEvent(PlayerTable.Instance.lv);
    }   

    private void OnEnable()
    {
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }    
}
