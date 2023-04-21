using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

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
    public Text GetCountTxt;
    public Sprite[] sprites;

    [Header("角色碎片列表")]
    public Transform RoleClipList;
    public Image[] clips;
    public Text[] clipCounts;

    [Header("Tips")]
    public Transform Tips;
    public Text tip;
    [HideInInspector]
    public Animator animator;
    void Start()
    {
        Messenger.AddListener("ShowClipsReward", (int eggIndex, bool isOver) =>
        {           
            ShowReward(eggIndex, isOver);
        });

        Init();
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            gameObject.SetActive(false);
            Messenger.Broadcast("ResetEgg");
            TempList.Clear();

            //新手引导部分
            if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
            {
                GameManager.Instance.hatchPanel.gameObject.SetActive(false);
                Messenger.Broadcast("EnableBookSystem");
            }               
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
        MusicManager.Instance.PlayMusic(9, 0);
    }
    private void OnDisable()
    {
        MusicManager.Instance.PlayMusic(1, 0);
    }

    List<Sprite> TmpClipList = new List<Sprite>(4);
    int TotalCoin = 0;
    List<int> TempList = new List<int>();
    void ShowReward(int eggIndex, bool isOver)//碎片抽取展示
    {
        InitData();

        RoleInfo.gameObject.SetActive(true);       
        animator.Play("GetClip");
        //新手引导部分
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
        {
            clipIcon.sprite = DataManager.Instance.eggTable.eggInfos[3].clipInfos[0].clipIcon;
            TmpClipList.Add(clipIcon.sprite);
            clipName.text = "巨蝎";
            ShowQuality(QualityType.神话);
            int getCount = 3;
            GetCountTxt.text = "x" + getCount;
            DataManager.Instance.eggTable.SetClipCount("巨蝎", getCount);
            TempList.Add(getCount);

            if (PlayerPrefs.GetInt("巨蝎" + "UnLocked", 0) == 0)
            {
                var currentCount = DataManager.Instance.eggTable.GetClipCount("巨蝎");
                var maxCount = DataManager.Instance.eggTable.eggInfos[3].clipInfos[0].MaxCount;
                //collectProgress.fillAmount = currentCount / maxCount;
                collectProgress.DOFillAmount((float)currentCount / maxCount, 1.5f);
                collectProgressTxt.text = currentCount + "/" + maxCount;

                if (currentCount > maxCount)
                {
                    var info = DataManager.Instance.eggTable.eggInfos[3].clipInfos[0];
                    TotalCoin += (currentCount - maxCount) * info.GetPrice(info.monsterId);
                    DataManager.Instance.eggTable.SetClipCount("巨蝎", -(currentCount - maxCount));
                }
            }
            else
            {
                collectProgress.fillAmount = 1;
                collectProgressTxt.text = "当前异兽已解锁!";
                var info = DataManager.Instance.eggTable.eggInfos[3].clipInfos[0];
                TotalCoin += getCount * info.GetPrice(info.monsterId);
            }

            TimeManager.Instance.DelayCallBack(1.5f, delegate { RoleInfo.gameObject.SetActive(false); });
            if (isOver)
            {
                TimeManager.Instance.DelayCallBack(1.5f, delegate
                {
                    ShowClipList();
                    TimeManager.Instance.DelayCallBack(1, delegate
                    {
                        if (TotalCoin > 0)
                        {
                            Tips.gameObject.SetActive(true);                           
                            Messenger.Broadcast("UpdateCoin", TotalCoin);
                            tip.text = "已将多余妖兽碎片炼化\n" + "获得<color=#ffb761>" + TotalCoin + "</color>妖丹";
                            TotalCoin = 0;
                        }
                        CloseBtn.gameObject.SetActive(true);
                    });
                    TimeManager.Instance.DelayCallBack(4f, delegate
                    {
                        Tips.gameObject.SetActive(false);
                    });
                });
            }
        }
        else
        {                
            int index = Random.Range(0, DataManager.Instance.eggTable.eggInfos[eggIndex].clipInfos.Length);
            clipIcon.sprite = DataManager.Instance.eggTable.eggInfos[eggIndex].clipInfos[index].clipIcon;
            TmpClipList.Add(clipIcon.sprite);

            var _clipName = DataManager.Instance.eggTable.eggInfos[eggIndex].clipInfos[index].monsterId.ToString();
            clipName.text = _clipName;
            ShowQuality(DataManager.Instance.eggTable.eggInfos[eggIndex].clipInfos[index].qualityType);
            int getCount = Random.Range(3, 6);//单次抽取数量3-6
            GetCountTxt.text = "x" + getCount;
            DataManager.Instance.eggTable.SetClipCount(_clipName, getCount);
            TempList.Add(getCount);

            if (PlayerPrefs.GetInt(_clipName + "UnLocked", 0) == 0)
            {
                var currentCount = DataManager.Instance.eggTable.GetClipCount(_clipName);
                var maxCount = DataManager.Instance.eggTable.eggInfos[eggIndex].clipInfos[index].MaxCount;
                collectProgress.DOFillAmount((float)currentCount / maxCount, 1.5f);
                //collectProgress.fillAmount = currentCount / maxCount;
                collectProgressTxt.text = currentCount + "/" + maxCount;

                if (currentCount > maxCount)
                {
                    var info = DataManager.Instance.eggTable.eggInfos[eggIndex].clipInfos[index];
                    TotalCoin += (currentCount - maxCount) * info.GetPrice(info.monsterId);

                    DataManager.Instance.eggTable.SetClipCount(_clipName, -(currentCount - maxCount));
                }
            }
            else
            {
                collectProgress.fillAmount = 1;
                collectProgressTxt.text = "当前异兽已解锁!";
                var info = DataManager.Instance.eggTable.eggInfos[eggIndex].clipInfos[index];
                TotalCoin += getCount * info.GetPrice(info.monsterId); 
            }

            TimeManager.Instance.DelayCallBack(1.5f, delegate { RoleInfo.gameObject.SetActive(false); });
            if (isOver)
            {
                TimeManager.Instance.DelayCallBack(1.5f, delegate
                {
                    ShowClipList();
                    TimeManager.Instance.DelayCallBack(1, delegate
                    {
                        if (TotalCoin > 0)
                        {
                            GameManager.Instance.bookPanel.RedPoint.SetActive(true);
                            Tips.gameObject.SetActive(true);                           
                            Messenger.Broadcast("UpdateCoin",TotalCoin);
                            tip.text = "已将多余妖兽碎片炼化\n" + "获得<color=#ffb761>" + TotalCoin + "</color>妖丹";
                            TotalCoin = 0;
                        }
                        CloseBtn.gameObject.SetActive(true);
                    });
                    TimeManager.Instance.DelayCallBack(4f, delegate
                    {
                        Tips.gameObject.SetActive(false);
                    });
                });
            }
        }           
    }

    void ShowQuality(QualityType qualityType)//碎片品质展示
    {
        switch (qualityType)
        {
            case QualityType.普通:
                Quality.sprite = sprites[0];
                break;
            case QualityType.稀有:
                Quality.sprite = sprites[1];
                break;           
            case QualityType.史诗:
                Quality.sprite = sprites[2];
                break;
            case QualityType.神话:
                Quality.sprite = sprites[3];
                break;
        }
    }

    void ShowClipList()//展示获得的碎片列表
    {
        RoleClipList.gameObject.SetActive(true);
        ADManager._instance.showInsertDelay(1f, 22);
        animator.Play("GetAllClip");
        for (int i = 0; i < clips.Length; i++)
        {
            clips[i].sprite = TmpClipList[i];
            clipCounts[i].text = TempList[i].ToString();
            MusicManager.Instance.PlaySound(38);
        }
        TmpClipList.Clear();       
    }

}
