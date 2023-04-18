using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class BagSystem : MonoBehaviour
{
    [Header("背包物品栏分类")]
    public Toggle[] ClassifyBtns;

    [Header("背包视图")]
    public ScrollRect BagView;
    public RectTransform[] Contents;

    [Header("物品模版")]
    public GameObject ItemGo;

    [Header("主属性词条")]
    public string[] mainTags;

    [Header("获取途径词条")]
    public string[] getTaps;   

    [Header("物品属性")]
    public GameObject ItmeInfo;
    public Image ItmeIcon;
    public Text ItemName;
    public Text MainTag;
    public Text ItemDesc;
    public Text ItemGetTags;
    public Button ItemUseBtn;

    int selectIndex = 0;
    List<GameObject> eggList = new List<GameObject>();
    List<GameObject> clipList = new List<GameObject>();    
    List<GameObject> otherList = new List<GameObject>();

    public Button CloseBtn;
    void Start()
    {
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
            PlayerCtrl.Instance.isGod = false;
        });
        for (int i = 0; i < ClassifyBtns.Length; i++)
        {
            ClassifyBtns[i].onValueChanged.AddListener(OnChoose);
        }
        ItemUseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            switch (selectIndex)
            {
                case 0:
                    GameManager.Instance.hatchPanel.gameObject.SetActive(true);
                    GameManager.Instance.hatchPanel.EggSelectPanel.gameObject.SetActive(true);
                    GameManager.Instance.hatchPanel.EggSelectPanel.FindEggByName(ItemName.text);
                    gameObject.SetActive(false);
                    break;
                case 1:
                    GameManager.Instance.bookPanel.gameObject.SetActive(true);
                    GameManager.Instance.bookPanel.FindCilpByName(ItemName.text);
                    gameObject.SetActive(false);
                    break;
            }            
        });
        Messenger.AddListener("CurrentItem", (string itemName,Sprite itemIcon) =>
        {
            ItemName.text = itemName;
            ItmeIcon.sprite = itemIcon;
            switch (selectIndex)
            {
                case 0:
                    ItemDesc.text = DataManager.Instance.eggTable.GetEggDescByName(itemName);
                    ItemGetTags.text = getTaps[0] + getTaps[4];
                    break;
                case 1:
                    // ItemDesc.text = "集齐" + DataManager.Instance.eggTable.GetClipMaxCountByName(ItemName.text) + "个碎片可解锁该异兽";
                    ItemDesc.text = "搜集指定数量即可在图鉴界面解锁'" + itemName + "'";
                    ItemGetTags.text = getTaps[0] + getTaps[2] + getTaps[4];
                    break;
                case 2:
                    ItemDesc.text = "任务道具用品";
                    ItemGetTags.text = getTaps[0] + getTaps[1] + getTaps[4];
                    break;
            }           
        });

        ShowAllEggs();
        ClassifyBtns[0].isOn = true;
    }

    void OnChoose(bool isOn)
    {
        MusicManager.Instance.PlaySound(12);
        for (var i = 0; i < ClassifyBtns.Length; i++)
        {
            if (ClassifyBtns[i].isOn)
            {               
                switch (i)
                {
                    case 0:
                        ShowAllEggs();
                        break;
                    case 1:
                        ShowAllClips();
                        break;
                    case 2:
                        ShowOthers();
                        break;                    
                }
                selectIndex = i;
            }
        }
    }

    private void OnEnable()
    {
        if (ADManager._instance.isNotTapTap)
        {
            ADManager._instance.showInsertDelay(0.6f, 21);
        }
        switch (selectIndex)
        {
            case 0:
                ShowAllEggs();
                break;
            case 1:
                ShowAllClips();
                break;
            case 2:
                ShowOthers();
                break;
        }
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }
    private void OnDisable()
    {
        if (eggList.Count > 0)
        {
            for (int i = eggList.Count - 1; i >= 0; i--)
            {
                Destroy(eggList[i]);
                eggList.Remove(eggList[i]);
            }
        }
        if (clipList.Count > 0)
        {
            for (int i = clipList.Count - 1; i >= 0; i--)
            {
                Destroy(clipList[i]);
                clipList.Remove(clipList[i]);
            }
        }
        if (otherList.Count > 0)
        {
            for (int i = otherList.Count - 1; i >= 0; i--)
            {
                Destroy(otherList[i]);
                otherList.Remove(otherList[i]);
            }
        }
        ClassifyBtns[0].isOn = true;
    }

    void ShowAllEggs()//展示所有异兽蛋
    {
        BagView.content = GetContent(0);
        if (eggList.Count > 0)
        {
            eggList[0].GetComponent<BagItem>().itemBtn.isOn = true;
            ItemName.text = eggList[0].gameObject.name;
            ItmeIcon.sprite = eggList[0].GetComponent<BagItem>().itemIcon.sprite;
            ItemDesc.text = DataManager.Instance.eggTable.GetEggDescByName(ItemName.text);
            ItemGetTags.text = getTaps[0] + getTaps[4];
        }
        else
        {
            for (int i = 0; i < DataManager.Instance.eggTable.eggInfos.Length; i++)
            {
                if (DataManager.Instance.eggTable.GetEggCount(DataManager.Instance.eggTable.eggInfos[i].eggType.ToString()) > 0)
                {
                    var go = Instantiate(ItemGo, BagView.content);
                    go.name = DataManager.Instance.eggTable.eggInfos[i].eggType.ToString();
                    go.SetActive(true);
                    var item = go.GetComponent<BagItem>();
                    item.itemIcon.sprite = DataManager.Instance.eggTable.eggInfos[i].EggSmallIcon;
                    item.qualityType = DataManager.Instance.eggTable.eggInfos[i].qualityType;
                    item.NewIcon.gameObject.SetActive(true);
                    item.itemBtn.group = BagView.content.GetComponent<ToggleGroup>();
                   
                    item.itemCount.text = DataManager.Instance.eggTable.GetEggCount(DataManager.Instance.eggTable.eggInfos[i].eggType.ToString()).ToString();
                    eggList.Add(go);
                }
            }
            if (eggList.Count > 0)
            {
                eggList[0].GetComponent<BagItem>().itemBtn.isOn = true;
                ItemName.text = eggList[0].gameObject.name;
                ItmeIcon.sprite = eggList[0].GetComponent<BagItem>().itemIcon.sprite;
                ItemDesc.text = DataManager.Instance.eggTable.GetEggDescByName(ItemName.text);
                ItemGetTags.text = getTaps[0] + getTaps[4];
            }
        }
        if (eggList.Count <= 0)
            ItmeInfo.SetActive(false);
        else
        {
            //蛋排序,按品质升序
            eggList = eggList.OrderByDescending(x => x.GetComponent<BagItem>().qualityType).ToList();
            for (int i = 0; i < eggList.Count; i++)
            {
                eggList[i].transform.SetSiblingIndex(i);//自动排列
            }
            ItmeInfo.SetActive(true);
        }
           
        ItemUseBtn.gameObject.SetActive(true);
        MainTag.text = mainTags[0];      
    }

    void ShowAllClips()//展示所有碎片
    {
        BagView.content = GetContent(1);
        if (clipList.Count > 0)
        {
            clipList[0].GetComponent<BagItem>().itemBtn.isOn = true;
            ItemName.text = clipList[0].gameObject.name;
            ItmeIcon.sprite = clipList[0].GetComponent<BagItem>().itemIcon.sprite;
            ItemDesc.text = "搜集指定数量即可在图鉴界面解锁'" + ItemName.text + "'";
           // ItemDesc.text = "集齐" + DataManager.Instance.eggTable.GetClipMaxCountByName(ItemName.text) + "个碎片可解锁该异兽";
            ItemGetTags.text = getTaps[0] + getTaps[2] + getTaps[4];
        }
        else
        {
            for (int i = 0; i < DataManager.Instance.eggTable.eggInfos.Length; i++)
            {
                for (int j = 0; j < DataManager.Instance.eggTable.eggInfos[i].clipInfos.Length; j++)
                {
                    if (DataManager.Instance.eggTable.GetClipCount(DataManager.Instance.eggTable.eggInfos[i].clipInfos[j].monsterId.ToString()) >0)
                    {
                        var go = Instantiate(ItemGo, BagView.content);
                        go.name = DataManager.Instance.eggTable.eggInfos[i].clipInfos[j].monsterId.ToString();
                        go.SetActive(true);
                        var item = go.GetComponent<BagItem>();
                        item.itemIcon.sprite = DataManager.Instance.eggTable.eggInfos[i].clipInfos[j].clipIcon;
                        item.NeedCount = DataManager.Instance.eggTable.eggInfos[i].clipInfos[j].MaxCount;
                        item.qualityType = DataManager.Instance.eggTable.eggInfos[i].clipInfos[j].qualityType;
                        item.clipIcon.gameObject.SetActive(true);
                        item.NewIcon.gameObject.SetActive(true);
                        item.itemBtn.group = BagView.content.GetComponent<ToggleGroup>();
                        item.itemCount.text = DataManager.Instance.eggTable.GetClipCount(DataManager.Instance.eggTable.eggInfos[i].clipInfos[j].monsterId.ToString()).ToString();
                        clipList.Add(go);
                    }
                }               
            }
            if (clipList.Count > 0)
            {
                clipList[0].GetComponent<BagItem>().itemBtn.isOn = true;
                ItemName.text = clipList[0].gameObject.name;
                ItmeIcon.sprite = clipList[0].GetComponent<BagItem>().itemIcon.sprite;
                ItemDesc.text = "搜集指定数量即可在图鉴界面解锁'" + ItemName.text + "'";
                //ItemDesc.text = "集齐" + DataManager.Instance.eggTable.GetClipMaxCountByName(ItemName.text) + "个碎片可解锁该异兽";
                ItemGetTags.text = getTaps[0] + getTaps[2] + getTaps[4];
            }
        }
        //碎片排序 按需求数量 按品质降序
        clipList = clipList.OrderByDescending(x=>x.GetComponent<BagItem>().NeedCount).
            OrderByDescending(x => x.GetComponent<BagItem>().qualityType).ToList();

        for (int i = 0; i < clipList.Count; i++)
        {
            clipList[i].transform.SetSiblingIndex(i);//自动排列
        }

        if (clipList.Count <= 0)
            ItmeInfo.SetActive(false);
        else
            ItmeInfo.SetActive(true);
        ItemUseBtn.gameObject.SetActive(true);
        MainTag.text = mainTags[1];       
    }

    void ShowOthers()//展示其他物品
    {        
        BagView.content = GetContent(2);

        if (otherList.Count <= 0)
            ItmeInfo.SetActive(false);
        else
            ItmeInfo.SetActive(true);
        ItemUseBtn.gameObject.SetActive(false);
        MainTag.text = mainTags[2];         
    }

    RectTransform GetContent(int index)
    {
        for (int i = 0; i < Contents.Length; i++)
        {
            if (index == i)
                Contents[i].gameObject.SetActive(true);
            else
                Contents[i].gameObject.SetActive(false);
        }
        return Contents[index];
    }
}
