using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChallengePanel : MonoBehaviour
{
    public Transform[] BossItems;

    public Button ScoBtn;//巨蝎
    public Button ApeBtn;//猿猴
    public Button DarBtn;//猿猴

    public GameObject BossPanel;
    public Text tip1, tip2;
    public Image BossImg;
    public Sprite[] BossIcons;

    public Button ReturnBtn;
    public Button EnterBtn;
    private void Init()
    {
        BossPanel.SetActive(false);

        switch (PlayerTable.Instance.lv)
        {
            case 10:
                BossItems[0].GetChild(1).gameObject.SetActive(false);
                if (PlayerPrefs.GetInt("ScoIsDead", 0) == 1)
                {
                    BossItems[0].GetChild(0).GetChild(1).gameObject.SetActive(true);
                    ScoBtn.enabled = false;
                }                   
                else
                    BossItems[0].GetChild(0).GetChild(1).gameObject.SetActive(false);
                break;
            case 30:
                BossItems[1].GetChild(1).gameObject.SetActive(false);
                if (PlayerPrefs.GetInt("ApeIsDead", 0) == 1)
                {
                    BossItems[1].GetChild(0).GetChild(1).gameObject.SetActive(true);
                    ApeBtn.enabled = false;
                }
                else
                    BossItems[1].GetChild(0).GetChild(1).gameObject.SetActive(false);
                break;
            case 40:
                BossItems[2].GetChild(1).gameObject.SetActive(false);
                if (PlayerPrefs.GetInt("DarIsDead", 0) == 1)
                {
                    BossItems[2].GetChild(0).GetChild(1).gameObject.SetActive(true);
                    DarBtn.enabled = false;
                }                   
                else
                    BossItems[2].GetChild(0).GetChild(1).gameObject.SetActive(false);
                break;

        }
    }

    private void Start()
    {
        Init();

        ScoBtn.onClick.AddListener(delegate 
        {
            MusicManager.Instance.PlaySound(17);
            tip1.text = "推荐等级: 15";
            tip2.text = "是否进入山海里界,挑战魔鏖巨蝎?";
            BossImg.sprite = BossIcons[0];
            BossPanel.SetActive(true);
            EnterBtn.onClick.AddListener(delegate
            {
                MusicManager.Instance.PlaySound(16);
                this.gameObject.SetActive(false);
                Messenger.Broadcast("EnterBossScene", 0);
            });
        });
        ApeBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(17);
            tip1.text = "推荐等级: 35";
            tip2.text = "是否进入山海里界,挑战齐天巨猿?";
            BossImg.sprite = BossIcons[1];
            BossPanel.SetActive(true);
            EnterBtn.onClick.AddListener(delegate
            {
                MusicManager.Instance.PlaySound(16);
                this.gameObject.SetActive(false);
                Messenger.Broadcast("EnterBossScene", 1);
            });
        });
        DarBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(17);
            tip1.text = "推荐等级: 45";
            tip2.text = "是否进入山海里界,挑战炼狱魔龙?";
            BossImg.sprite = BossIcons[2];
            BossPanel.SetActive(true);
            EnterBtn.onClick.AddListener(delegate
            {
                MusicManager.Instance.PlaySound(16);
                this.gameObject.SetActive(false);
                Messenger.Broadcast("EnterBossScene", 2);
            });
        });

        ReturnBtn.onClick.AddListener(delegate 
        {
            MusicManager.Instance.PlaySound(16);
        });
    }
}
