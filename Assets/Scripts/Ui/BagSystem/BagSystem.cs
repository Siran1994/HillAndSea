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
    public Image ItmeIcon;
    public Text ItemName;
    public Text MainTag;
    public Text ItemDesc;
    public Text ItemGetTags;
    public Button ItemUseBtn;

    public List<GameObject> eggList = new List<GameObject>();
    public List<GameObject> clipList = new List<GameObject>();
    public List<GameObject> otherList = new List<GameObject>();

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
        });

        Messenger.AddListener("CurrentItem", (string itemName,Sprite itemIcon) =>
        {
            ItemName.text = itemName;
            ItmeIcon.sprite = itemIcon;
        });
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
            }
        }
    }

    private void OnEnable()
    {
        ShowAllEggs();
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
    }

    void ShowAllEggs()//展示所有异兽蛋
    {
        BagView.content = GetContent(0);
        if (eggList.Count > 0)
        {
            eggList[0].GetComponent<BagItem>().itemBtn.isOn = true;
            ItemName.text = eggList[0].gameObject.name;
            ItmeIcon.sprite = eggList[0].GetComponent<BagItem>().itemIcon.sprite;
        }
        else
        {
            for (int i = 0; i < EggTable.Instance.eggInfos.Length; i++)
            {
                if (EggTable.Instance.GetEggCount(EggTable.Instance.eggInfos[i].name) > 0)
                {
                    var go = Instantiate(ItemGo, BagView.content);
                    go.name = EggTable.Instance.eggInfos[i].name;
                    go.SetActive(true);
                    var item = go.GetComponent<BagItem>();
                    item.itemIcon.sprite = EggTable.Instance.eggInfos[i].EggSmallIcon;
                    item.qualityType = EggTable.Instance.eggInfos[i].qualityType;
                    item.itemBtn.group = BagView.content.GetComponent<ToggleGroup>();
                    item.itemCount.text = EggTable.Instance.GetEggCount(EggTable.Instance.eggInfos[i].name).ToString();
                    eggList.Add(go);
                }
            }
            if (eggList.Count > 0)
            {
                eggList[0].GetComponent<BagItem>().itemBtn.isOn = true;
                ItemName.text = eggList[0].gameObject.name;
                ItmeIcon.sprite = eggList[0].GetComponent<BagItem>().itemIcon.sprite;
            }
        }

       
        eggList = eggList.OrderBy(x => x.GetComponent<BagItem>().qualityType).ToList();
      

        MainTag.text = mainTags[0];
        ItemDesc.text = "异兽蛋";
        ItemGetTags.text = getTaps[0] + getTaps[4];
    }

    void ShowAllClips()//展示所有碎片
    {
        BagView.content = GetContent(1);
        if (clipList.Count > 0)
        {
            clipList[0].GetComponent<BagItem>().itemBtn.isOn = true;
            ItemName.text = clipList[0].gameObject.name;
            ItmeIcon.sprite = clipList[0].GetComponent<BagItem>().itemIcon.sprite;
        }
        else
        {
            for (int i = 0; i < EggTable.Instance.eggInfos.Length; i++)
            {
                for (int j = 0; j < EggTable.Instance.eggInfos[i].clipInfos.Length; j++)
                {
                    if (EggTable.Instance.GetClipCount(EggTable.Instance.eggInfos[i].clipInfos[j].clipName) >0)
                    {
                        var go = Instantiate(ItemGo, BagView.content);
                        go.name = EggTable.Instance.eggInfos[i].clipInfos[j].clipName;
                      //  go.SetActive(true);
                        var item = go.GetComponent<BagItem>();
                        item.itemIcon.sprite = EggTable.Instance.eggInfos[i].clipInfos[j].clipIcon;
                        item.qualityType = EggTable.Instance.eggInfos[i].clipInfos[j].qualityType;
                        item.itemBtn.group = BagView.content.GetComponent<ToggleGroup>();
                        item.itemCount.text = EggTable.Instance.GetClipCount(EggTable.Instance.eggInfos[i].clipInfos[j].clipName).ToString();
                        clipList.Add(go);
                    }
                }               
            }
            if (clipList.Count > 0)
            {
                clipList[0].GetComponent<BagItem>().itemBtn.isOn = true;
                ItemName.text = clipList[0].gameObject.name;
                ItmeIcon.sprite = clipList[0].GetComponent<BagItem>().itemIcon.sprite;
            }
        }

        clipList = clipList.OrderBy(x => x.GetComponent<BagItem>().qualityType).ToList();

        for (int i = 0; i < clipList.Count; i++)
        {
            clipList[i].SetActive(true);

            
        }

        MainTag.text = mainTags[1];
        ItemDesc.text = "异兽碎片";
        ItemGetTags.text = getTaps[0] + getTaps[2]+ getTaps[4];
    }

    void ShowOthers()//展示其他物品
    {
        BagView.content = GetContent(2);
        MainTag.text = mainTags[2];
        ItemDesc.text = "任务道具用品";
        ItemGetTags.text = getTaps[0] + getTaps[1] + getTaps[4];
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
