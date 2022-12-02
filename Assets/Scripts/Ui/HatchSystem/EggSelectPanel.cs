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

    public Button AdGetBtn;//广告获得
    public Button CoinGetBtn;//金币获得
    public Button ConfirmBtn;//确认选择
    public int CurrentIndex;//目标蛋ID
    private void Start()
    {
        SetEggInfo(0);

        for (int i = 0; i < Eggs.Length; i++)
        {
            Eggs[i].onValueChanged.AddListener(OnChoose);           
        }

        AdGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            AddEggCount(CurrentIndex);
            AdGetBtn.gameObject.SetActive(false);
            CoinGetBtn.gameObject.SetActive(false);
            ConfirmBtn.gameObject.SetActive(true);

        });
        CoinGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            if (PlayerTable.Instance.coin >= EggTable.Instance.eggInfos[CurrentIndex].eggPrice)
            {
                AddEggCount(CurrentIndex);
                PlayerTable.Instance.coin -= EggTable.Instance.eggInfos[CurrentIndex].eggPrice;
                Messenger.Broadcast("UpdateCoin");
                AdGetBtn.gameObject.SetActive(false);
                CoinGetBtn.gameObject.SetActive(false);
                ConfirmBtn.gameObject.SetActive(true);
            }
            else
            {
                GameManager.Instance._Popup.ShowPopup("金币不足", "当前金币不足,是否看视频获得?",delegate 
                {
                    AddEggCount(CurrentIndex);
                    AdGetBtn.gameObject.SetActive(false);
                    CoinGetBtn.gameObject.SetActive(false);
                    ConfirmBtn.gameObject.SetActive(true);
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
                CoinGetBtn.GetComponentInChildren<Text>().text = EggTable.Instance.eggInfos[CurrentIndex].eggPrice.ToString();
                ConfirmBtn.gameObject.SetActive(false);
            }
            else
            {
                AdGetBtn.gameObject.SetActive(false);
                CoinGetBtn.gameObject.SetActive(false);
                ConfirmBtn.gameObject.SetActive(true);
            }
        });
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

    void SetEggInfo(int index)
    {
        EggIcon.sprite = EggTable.Instance.eggInfos[index].EggIcon;
        EggSmallIcon.sprite = EggTable.Instance.eggInfos[index].EggSmallIcon;
        EggName.text = EggTable.Instance.eggInfos[index].name;
        HatchTime.text = "消耗时间: " + EggTable.Instance.eggInfos[index].hatchTime + "秒";
        EggPrice.text = EggTable.Instance.eggInfos[index].eggPrice.ToString();

        AddEggCount(index, 1, true);

        if (EggCount.text.Equals("持有数量: 0"))
        {
            AdGetBtn.gameObject.SetActive(true);
            CoinGetBtn.gameObject.SetActive(true);
            CoinGetBtn.GetComponentInChildren<Text>().text = EggTable.Instance.eggInfos[index].eggPrice.ToString();
            ConfirmBtn.gameObject.SetActive(false);
        }
        else
        {
            AdGetBtn.gameObject.SetActive(false);
            CoinGetBtn.gameObject.SetActive(false);
            ConfirmBtn.gameObject.SetActive(true);
        }

        for (int i = 0; i < EggTable.Instance.eggInfos[index].clipInfos.Length; i++)
        {
            if (index == 3 && i == 0)//剔除刑天
            {
                ClipList[i].sprite = EggTable.Instance.eggInfos[index].clipInfos[i].clipIcon;
                ClipList[i].gameObject.SetActive(false);
            }
            else
            {
                ClipList[i].sprite = EggTable.Instance.eggInfos[index].clipInfos[i].clipIcon;
                ClipList[i].gameObject.SetActive(true);
            }
           
        }
        if (ClipList.Length > EggTable.Instance.eggInfos[index].clipInfos.Length)
        {
            for (int i = EggTable.Instance.eggInfos[index].clipInfos.Length; i < ClipList.Length; i++)
            {
                ClipList[i].gameObject.SetActive(false);
            }
        }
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

    public void AddEggCount(int index, int count = 1, bool isOnlyShow = false)
    {
        switch (index)
        {
            case 0://熔岩蛋
                if (isOnlyShow == false)
                    EggTable.Instance.RY_Count += count;
                if (EggTable.Instance.RY_Count <= 0)
                    EggTable.Instance.RY_Count = 0;
                EggCount.text = "持有数量: " + EggTable.Instance.RY_Count;
                break;
            case 1://玄冥蛋
                if (isOnlyShow == false)
                    EggTable.Instance.XM_Count += count;
                if (EggTable.Instance.XM_Count <= 0)
                    EggTable.Instance.XM_Count = 0;
                EggCount.text = "持有数量: " + EggTable.Instance.XM_Count;
                break;
            case 2://鳞甲蛋
                if (isOnlyShow == false)
                    EggTable.Instance.LJ_Count += count;
                if (EggTable.Instance.LJ_Count <= 0)
                    EggTable.Instance.LJ_Count = 0;
                EggCount.text = "持有数量: " + EggTable.Instance.LJ_Count;
                break;
            case 3://火龙蛋
                if (isOnlyShow == false)
                    EggTable.Instance.HL_Count += count;
                if (EggTable.Instance.HL_Count <= 0)
                    EggTable.Instance.HL_Count = 0;
                EggCount.text = "持有数量: " + EggTable.Instance.HL_Count;
                break;
        }
    }
}
