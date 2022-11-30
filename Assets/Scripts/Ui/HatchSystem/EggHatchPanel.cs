using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EggHatchPanel : MonoBehaviour
{
    public Button CloseBtn;
    [Header("角色碎片信息")]
    public Transform RoleInfo;
    public Image clipIcon;
    public Text clipName;
    public Image Quality;
    public Image collectProgress;
    public Text collectProgressTxt;
    public Sprite[] sprites;

    [Header("角色碎片列表")]
    public Transform RoleClipList;
    public Image[] clips;
    public Text[] clipCounts;

    [Header("Tips")]
    public Transform Tips;
    public Text tip;

    void Start()
    {
        Messenger.AddListener("ShowClipsReward", (int eggIndex,bool isOver) => 
        {
            ShowReward(eggIndex, isOver);
        });

        Init();
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            gameObject.SetActive(false);
            Messenger.Broadcast("ResetEgg");
        });
    }


    void Init()
    {
        Tips.gameObject.SetActive(false);
        RoleInfo.gameObject.SetActive(false);
        RoleClipList.gameObject.SetActive(false);
        CloseBtn.gameObject.SetActive(false);
    }
    void InitData()
    {      
        clipIcon.sprite = null;
        clipName.text = string.Empty;
        collectProgress.fillAmount = 0;
        collectProgressTxt.text = string.Empty;
    }

    private void OnEnable()
    {
        Init();
    }

    List<Sprite> TmpClipList = new List<Sprite>(4);
    int TotalCoin = 0;
    void ShowReward(int eggIndex, bool isOver)
    {
        InitData();

        RoleInfo.gameObject.SetActive(true);
        int index = Random.Range(0, EggTable.Instance.eggInfos[eggIndex].clipInfos.Length);
        clipIcon.sprite = EggTable.Instance.eggInfos[eggIndex].clipInfos[index].clipIcon;
        TmpClipList.Add(clipIcon.sprite);

        var _clipName = EggTable.Instance.eggInfos[eggIndex].clipInfos[index].clipName;
        clipName.text = _clipName;
        ShowQuality(EggTable.Instance.eggInfos[eggIndex].clipInfos[index].qualityType);
        EggTable.Instance.eggInfos[eggIndex].clipInfos[index].SetClipCount(_clipName, 1);

        var currentCount = EggTable.Instance.eggInfos[eggIndex].clipInfos[index].GetClipCount(_clipName);
        var maxCount = EggTable.Instance.eggInfos[eggIndex].clipInfos[index].MaxCount;
        collectProgress.fillAmount = currentCount / maxCount;
        collectProgressTxt.text = currentCount + "/" + maxCount;

        TimeManager.DelayCallBack(0.8f, delegate {RoleInfo.gameObject.SetActive(false);});

        if (currentCount > maxCount)
        {
            TotalCoin += (currentCount - maxCount) * EggTable.Instance.eggInfos[eggIndex].clipInfos[index].clipPrice;

            EggTable.Instance.eggInfos[eggIndex].clipInfos[index].SetClipCount(_clipName, -(currentCount - maxCount));
        }
        if (isOver)
        {
            TimeManager.DelayCallBack(1.5f, delegate
            {
                ShowClipList();
                TimeManager.DelayCallBack(1, delegate
                {
                    if (TotalCoin > 0)
                    {
                        Tips.gameObject.SetActive(true);
                        PlayerTable.Instance.coin += TotalCoin;
                        Messenger.Broadcast("UpdateCoin");
                        tip.text = "已将多余妖兽碎片炼化\n" + "获得<color=#ffb761>" + TotalCoin + "</color>妖丹";
                        TotalCoin = 0;
                    }
                });
                TimeManager.DelayCallBack(2.5f, delegate
                {
                    CloseBtn.gameObject.SetActive(true);                   
                });
                TimeManager.DelayCallBack(4f, delegate
                {                  
                    Tips.gameObject.SetActive(false);
                });
            });
        }
    }

    void ShowQuality(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.普通:
                Quality.sprite = sprites[0];
                break;
            case QualityType.稀有:
                Quality.sprite = sprites[1];
                break;
            case QualityType.神话:
                Quality.sprite = sprites[3];
                break;
            case QualityType.史诗:
                Quality.sprite = sprites[2];
                break;            
        }
    }

    void ShowClipList()
    {
        RoleClipList.gameObject.SetActive(true);

        for (int i = 0; i < clips.Length; i++)
        {
            clips[i].sprite = TmpClipList[i];
            clipCounts[i].text = "1";
        }
        TmpClipList.Clear();       
    }

}
