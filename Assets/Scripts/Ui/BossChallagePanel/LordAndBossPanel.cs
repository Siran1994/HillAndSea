using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class LordAndBossPanel : MonoBehaviour
{
    [Header("按钮列表")]
    public Toggle[] Btns;

    [Header("界面列表")]
    public GameObject[] Panels;

    [Header("副本列表")]
    public Button GDSceneBtn;
    public Button SkySceneBtn;
    public Sprite[] BtnIcons;

    [Header("Boss信息")]
    public Image BossIcon;
    public Text BossName;
    public Sprite[] bossIcons;

    [Header("奖励信息")]
    public GameObject SkyHit;
    public GameObject TreeBoss;

    [Header("传送按钮")]
    public GameObject NoEnterRoomBtn;
    public Button EnterRoomBtn;

    int currentSelectIndex = 0;
    private void Start()
    {
        for (int i = 0; i < Btns.Length; i++)
        {
            Btns[i].onValueChanged.AddListener(OnChoose);
        }     
        SkySceneBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            BossIcon.sprite = bossIcons[0];
            BossIcon.SetNativeSize();
            BossName.text = "不死菩提树";
            SkyHit.SetActive(false);
            TreeBoss.SetActive(true);
            currentSelectIndex = 0;
            if (LevelMgr.Instance.playerTable.lv >= 60)
            {
                NoEnterRoomBtn.SetActive(false);
                EnterRoomBtn.gameObject.SetActive(true);               
            }
            else
            {
                NoEnterRoomBtn.SetActive(true);
                EnterRoomBtn.gameObject.SetActive(false);                
            }
        });
        GDSceneBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            BossIcon.sprite = bossIcons[1];
            BossIcon.SetNativeSize();
            BossName.text = "刑天";
            SkyHit.SetActive(true);
            TreeBoss.SetActive(false);
            currentSelectIndex = 1;
            if (LevelMgr.Instance.playerTable.lv >= 65)
            {
                NoEnterRoomBtn.SetActive(false);
                EnterRoomBtn.gameObject.SetActive(true);
            }
            else
            {
                NoEnterRoomBtn.SetActive(true);
                EnterRoomBtn.gameObject.SetActive(false);
            }
        });
        EnterRoomBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            switch (currentSelectIndex)
            {               
                case 0://进入天宫副本
                    LevelMgr.Instance.EnterBossScene(SceneId.失落天宫);
                    break;
                case 1://进入刑天副本
                    LevelMgr.Instance.EnterBossScene(SceneId.神魔战场);
                    break;
            }
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
            PlayerCtrl.Instance.isGod = false;
        });
    }
    private void OnEnable()
    {
        ShowPanel(0);
    }
    void OnChoose(bool isOn)
    {
        MusicManager.Instance.PlaySound(12);
        for (var i = 0; i < Btns.Length; i++)
        {
            if (Btns[i].isOn)
            {
                ShowPanel(i);
            }
        }
    }
    void ShowPanel(int index)
    {
        switch (index)
        {
            case 0://领主
                Panels[0].SetActive(true);
                Panels[1].SetActive(false);
                Btns[0].isOn = true;
                break;
            case 1://副本
                Btns[1].isOn = true;
                Panels[0].SetActive(false);
                Panels[1].SetActive(true);
                BossIcon.sprite = bossIcons[0];
                BossIcon.SetNativeSize();
                BossName.text = "不死菩提树";
                SkyHit.SetActive(false);
                TreeBoss.SetActive(true);
                currentSelectIndex = 0;
                if (LevelMgr.Instance.playerTable.lv >= 60)
                {
                    NoEnterRoomBtn.SetActive(false);
                    EnterRoomBtn.gameObject.SetActive(true);
                }
                else
                {
                    NoEnterRoomBtn.SetActive(true);
                    EnterRoomBtn.gameObject.SetActive(false);
                }               
                if (LevelMgr.Instance.playerTable.lv >= 60)
                    SkySceneBtn.GetComponent<Image>().sprite = BtnIcons[3];
                else
                    SkySceneBtn.GetComponent<Image>().sprite = BtnIcons[2];
                if (LevelMgr.Instance.playerTable.lv >= 65)
                    GDSceneBtn.GetComponent<Image>().sprite = BtnIcons[1];
                else
                    GDSceneBtn.GetComponent<Image>().sprite = BtnIcons[0];
                break;
        }
    }
}