using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class EggSelectPanel : MonoBehaviour
{
    public Transform SelectBg;
    [Header("蛋大图标")]
    public Image EggIcon;

    [Header("蛋信息")]
    public Image EggSmallIcon;
    public Text EggName;
    public Text HatchTime;
    public Text EggCount;
    public Text EggPrice;

    [Header("蛋列表")]
    public Toggle[] Eggs;

    [Header("碎片列表")]
    public Image[] ClipList;
    public Text Tip;

    [Header("碎片介绍")]
    public ClipInfoPanel clipInfoPanel;

    public Button AdGetBtn;//广告获得
    public Button CoinGetBtn;//金币获得
    public Button ConfirmBtn;//确认选择
    public Button CloseBtn;//取消选择
    public int CurrentIndex;//目标蛋ID
    private void Start()
    {
        //新手引导部分
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
            SetEggInfo(3);
        else
            SetEggInfo(0);

        for (int i = 0; i < Eggs.Length; i++)
        {
            Eggs[i].onValueChanged.AddListener(OnChoose);           
        }

        AdGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            VideoManager.getInstance().showVideo(() =>
            {
                AddEggCount(CurrentIndex, 1);
                AdGetBtn.gameObject.SetActive(false);
                CoinGetBtn.gameObject.SetActive(false);
                ConfirmBtn.gameObject.SetActive(true);
            });
            

        });
        CoinGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            if (LevelMgr.Instance.playerTable.coin >= DataManager.Instance.eggTable.eggInfos[CurrentIndex].eggPrice)
            {
                AddEggCount(CurrentIndex, 1);               
                Messenger.Broadcast("UpdateCoin", -DataManager.Instance.eggTable.eggInfos[CurrentIndex].eggPrice);
                AdGetBtn.gameObject.SetActive(false);
                CoinGetBtn.gameObject.SetActive(false);
                ConfirmBtn.gameObject.SetActive(true);
            }
            else
            {
                TipManager.Instance.ShowPopup("金币不足", "当前金币不足,是否看视频获得?",delegate 
                {
                    VideoManager.getInstance().showVideo(() =>
                    {
                        AddEggCount(CurrentIndex, 1);
                        AdGetBtn.gameObject.SetActive(false);
                        CoinGetBtn.gameObject.SetActive(false);
                        ConfirmBtn.gameObject.SetActive(true);
                    });                   
                }); 
            }                
        });
        ConfirmBtn.onClick.AddListener(delegate
        {           
            ClosePanel();
            if (!EggCount.text.Equals("持有数量: 0"))
                Messenger.Broadcast("CurrentEgg", CurrentIndex);

            AddEggCount(CurrentIndex, -1, false);
            if (EggCount.text.Equals("持有数量: 0"))
            {
                AdGetBtn.gameObject.SetActive(true);
                CoinGetBtn.gameObject.SetActive(true);
                CoinGetBtn.GetComponentInChildren<Text>().text = DataManager.Instance.eggTable.eggInfos[CurrentIndex].eggPrice.ToString();
                ConfirmBtn.gameObject.SetActive(false);
            }
            else
            {
                AdGetBtn.gameObject.SetActive(false);
                CoinGetBtn.gameObject.SetActive(false);
                ConfirmBtn.gameObject.SetActive(true);
            }
        });
        CloseBtn.onClick.AddListener(delegate
        {
            PlayerPrefs.SetInt(PlayerPrefs.GetInt("CurrentBtnIndex") + "HaveEgg", 0);
            ClosePanel();
        });
        //新手引导部分
        TimeManager.Instance.DelayCallBack(0.8f, delegate
        {
            if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
                Messenger.Broadcast("EnterUserGuide", ConfirmBtn, false);
        });
    }

    public void FindEggByName(string name)
    {
        switch (name)
        {
            case "熔岩蛋":
                SetEggInfo(0);
                break;
            case "玄冥蛋":
                Eggs[1].isOn = true;
                SetEggInfo(1);
                break;
            case "鳞甲蛋":
                Eggs[2].isOn = true;
                SetEggInfo(2);
                break;
            case "火龙蛋":
                Eggs[3].isOn = true;
                SetEggInfo(3);
                break;
            case "碧炎蛋":
                Eggs[4].isOn = true;
                SetEggInfo(4);
                break;
            case "结晶蛋":
                Eggs[5].isOn = true;
                SetEggInfo(5);
                break;
        }
    }

    void OnChoose(bool isOn)
    {
        MusicManager.Instance.PlaySound(12);
        for (var i = 0; i < Eggs.Length; i++)
        {
            if (Eggs[i].isOn)
            {
                SetEggInfo(i);
                CurrentIndex = i;
            }            
        }
    }

    void SetEggInfo(int index)//展示当前蛋宝箱的信息
    {
        ShowClipRate(index);
        EggIcon.sprite = DataManager.Instance.eggTable.eggInfos[index].EggIcon;
        EggSmallIcon.sprite = DataManager.Instance.eggTable.eggInfos[index].EggSmallIcon;
        //新手引导部分
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
        {
            EggName.text = "砂纹蛋";
            if (DataManager.Instance.eggTable.GetEggCount("火龙蛋") <= 0)
                DataManager.Instance.eggTable.SetEggCount("火龙蛋", 1);
        }           
        else
            EggName.text = DataManager.Instance.eggTable.eggInfos[index].eggType.ToString();
        HatchTime.text = "消耗时间: " + DataManager.Instance.eggTable.eggInfos[index].hatchTime + "秒";
        EggPrice.text = DataManager.Instance.eggTable.eggInfos[index].eggPrice.ToString();

        AddEggCount(index, 0, true);

        if (EggCount.text.Equals("持有数量: 0"))
        {
            AdGetBtn.gameObject.SetActive(true);
            CoinGetBtn.gameObject.SetActive(true);
            CoinGetBtn.GetComponentInChildren<Text>().text = DataManager.Instance.eggTable.eggInfos[index].eggPrice.ToString();
            ConfirmBtn.gameObject.SetActive(false);
        }
        else
        {
            AdGetBtn.gameObject.SetActive(false);
            CoinGetBtn.gameObject.SetActive(false);
            ConfirmBtn.gameObject.SetActive(true);
        }
        for (int i = 0; i < DataManager.Instance.eggTable.eggInfos[index].clipInfos.Length; i++)//展示当前宝箱的所有碎片
        {
            ClipList[i].sprite = DataManager.Instance.eggTable.eggInfos[index].clipInfos[i].clipIcon;
            ClipList[i].gameObject.name = DataManager.Instance.eggTable.eggInfos[index].clipInfos[i].monsterId.ToString();
            ClipList[i].gameObject.SetActive(true);

            SetClipInfo(ClipList[i].gameObject, DataManager.Instance.eggTable.eggInfos[index].clipInfos[i]);
        }
        if (ClipList.Length > DataManager.Instance.eggTable.eggInfos[index].clipInfos.Length)
        {
            for (int i = DataManager.Instance.eggTable.eggInfos[index].clipInfos.Length; i < ClipList.Length; i++)
            {
                ClipList[i].gameObject.SetActive(false);
            }
        }
    }

    void ShowClipRate(int eggIndex)
    {
        switch (eggIndex)
        {
            case 0:              
            case 1:              
            case 2:                
            case 3:
                Tip.text = "·当前所有异兽碎片获得概率为:<color=#d07704>12.50%</color>";
                break;
            case 4:          
            case 5:
                Tip.text = "·当前所有异兽碎片获得概率为:<color=#d07704>14.28%</color>";
                break;         
        }
    }

    void SetClipInfo(GameObject go,ClipInfo clipInfo)
    {
        var currentClip = go.GetComponent<clip>();
        currentClip.qualityType = clipInfo.qualityType;
        currentClip.ItemIcon = clipInfo.clipIcon;
        currentClip.ItemName = clipInfo.monsterId.ToString() + "碎片";
        currentClip.ItemType = "异兽碎片";
        currentClip.ItemDesc = "搜集指定数量即可在图鉴界面解锁'" + clipInfo.monsterId.ToString() + "'";
        //currentClip.ItemDesc = "集齐" + DataManager.Instance.eggTable.GetClipMaxCountByName(clipInfo.clipName) + "个碎片可解锁该异兽"; 
    }

    private void OnEnable()
    {       
        SelectBg.DOLocalMoveX(Screen.width / 2, 0.5f);
    }

    public void ClosePanel()
    {
        MusicManager.Instance.PlaySound(12);      
        SelectBg.DOLocalMoveX(Screen.width, 0.5f).OnComplete(delegate
        {
            gameObject.SetActive(false);           
        });
    }

    public void AddEggCount(int index, int count = 1, bool isOnlyShow = false)//更新蛋的数量
    {
        switch (index)
        {
            case 0://熔岩蛋
                if (isOnlyShow == false)
                    DataManager.Instance.eggTable.SetEggCount("熔岩蛋", count);
                else
                {
                    DataManager.Instance.eggTable.SetEggCount("熔岩蛋", count);
                    if (DataManager.Instance.eggTable.GetEggCount("熔岩蛋") <= 0)
                        DataManager.Instance.eggTable.SetEggCount("熔岩蛋", 0);
                }               
                EggCount.text = "持有数量: " + DataManager.Instance.eggTable.GetEggCount("熔岩蛋");
                break;
            case 1://玄冥蛋
                if (isOnlyShow == false)
                    DataManager.Instance.eggTable.SetEggCount("玄冥蛋", count);
                else
                {
                    DataManager.Instance.eggTable.SetEggCount("玄冥蛋", count);
                    if (DataManager.Instance.eggTable.GetEggCount("玄冥蛋") <= 0)
                        DataManager.Instance.eggTable.SetEggCount("玄冥蛋", 0);
                }               
                EggCount.text = "持有数量: " + DataManager.Instance.eggTable.GetEggCount("玄冥蛋");
                break;
            case 2://鳞甲蛋
                if (isOnlyShow == false)
                    DataManager.Instance.eggTable.SetEggCount("鳞甲蛋", count);
                else
                {
                    DataManager.Instance.eggTable.SetEggCount("鳞甲蛋", count);
                    if (DataManager.Instance.eggTable.GetEggCount("鳞甲蛋") <= 0)
                        DataManager.Instance.eggTable.SetEggCount("鳞甲蛋", 0);
                }               
                EggCount.text = "持有数量: " + DataManager.Instance.eggTable.GetEggCount("鳞甲蛋");
                break;
            case 3://火龙蛋
                if (isOnlyShow == false)
                    DataManager.Instance.eggTable.SetEggCount("火龙蛋", count);
                else
                {
                    DataManager.Instance.eggTable.SetEggCount("火龙蛋", count);
                    if (DataManager.Instance.eggTable.GetEggCount("火龙蛋") <= 0)
                        DataManager.Instance.eggTable.SetEggCount("火龙蛋", 0);
                }                
                EggCount.text = "持有数量: " + DataManager.Instance.eggTable.GetEggCount("火龙蛋");
                break;
            case 4://碧炎蛋
                if (isOnlyShow == false)
                    DataManager.Instance.eggTable.SetEggCount("碧炎蛋", count);
                else
                {
                    DataManager.Instance.eggTable.SetEggCount("碧炎蛋", count);
                    if (DataManager.Instance.eggTable.GetEggCount("碧炎蛋") <= 0)
                        DataManager.Instance.eggTable.SetEggCount("碧炎蛋", 0);
                }               
                EggCount.text = "持有数量: " + DataManager.Instance.eggTable.GetEggCount("碧炎蛋");
                break;
            case 5://结晶蛋
                if (isOnlyShow == false)
                    DataManager.Instance.eggTable.SetEggCount("结晶蛋", count);
                else
                {
                    DataManager.Instance.eggTable.SetEggCount("结晶蛋", count);
                    if (DataManager.Instance.eggTable.GetEggCount("结晶蛋") <= 0)
                        DataManager.Instance.eggTable.SetEggCount("结晶蛋", 0);
                }               
                EggCount.text = "持有数量: " + DataManager.Instance.eggTable.GetEggCount("结晶蛋");
                break;
        }
    }
}
