using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RoleSelectPanel : MonoBehaviour
{
    public Button DefaultBtn;
    public Button SelectBtn1;
    public Button AdSelectBtn1;
    public Button SelectBtn2;
    public Button AdSelectBtn2;
    public Button RefashBtn;
    public Button CloseBtn;

    public RoleItem[] roleItems;

    public RoleCard roleCard;

    public GameObject AdIcon;
    public Text RefashBtnText;

    bool isCanReFrash = true;
    [HideInInspector]
    public Animator animator;
    private void Start()
    {
        animator.enabled = true;

        CloseBtn.gameObject.SetActive(false);

        if (PlayerTable.Instance.lv >= 60)
            CloseBtn.gameObject.SetActive(true);

        DefaultBtn.onClick.AddListener(delegate
        {
            isCanReFrash = true;
            MusicManager.Instance.PlaySound(28);
            Messenger.Broadcast("StartBigUp", 0);
            ShowSelectUi(0);            
        });
        SelectBtn1.onClick.AddListener(delegate
        {
            isCanReFrash = true;
            MusicManager.Instance.PlaySound(28);
            if (PlayerTable.Instance.coin >= roleItems[1].price)
            {
                PlayerTable.Instance.coin -= roleItems[1].price;
                Messenger.Broadcast("UpdateCoin");                
                Messenger.Broadcast("StartBigUp", roleItems[1].index);
                ShowSelectUi(1);
            }
            else
            {
                GameManager.Instance._Popup.ShowPopup("金币不足?", "当前金币不足,是否观看视频解锁异兽进阶?", delegate 
                {
                    RoleEvolve(1);
                });               
            }                       
        });

        SelectBtn2.onClick.AddListener(delegate
        {
            isCanReFrash = true;
            MusicManager.Instance.PlaySound(28);
            if (PlayerTable.Instance.coin >= roleItems[2].price)
            {
                PlayerTable.Instance.coin -= roleItems[2].price;
                Messenger.Broadcast("UpdateCoin");                
                Messenger.Broadcast("StartBigUp", roleItems[2].index);
                ShowSelectUi(2);
            }
            else
            {
                GameManager.Instance._Popup.ShowPopup("金币不足?", "当前金币不足,是否观看视频解锁异兽进阶?", delegate 
                {
                    RoleEvolve(2);                   
                });                
            }                    
        });

        AdSelectBtn1.onClick.AddListener(delegate
        {
            RoleEvolve(1);
        });
        AdSelectBtn2.onClick.AddListener(delegate
        {
            RoleEvolve(2);
        });

        RefashBtn.onClick.AddListener(delegate
        {
            isCanReFrash = true;
            if (PlayerPrefs.GetInt("FreeCount", 2) > 0)
            {
                RefreshRole();
            }
            else
            {
                if (ADManager._instance.isNotTapTap)
                {
                    GameManager.Instance._Popup.ShowPopup("刷新列表", "是否观看视频刷新进化列表?", delegate
                    {
                        RefreshRole();
                    });
                }
                else
                {
                    RefreshRole();
                }
            }
 
        });
        
        CloseBtn.onClick.AddListener(delegate 
        {
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });            
            PlayerCtrl.Instance.canMove = true;
            Messenger.Broadcast("CanBigUp");
            if (PlayerTable.Instance.lv >= 60)
                isCanReFrash = false;
        });
    }

    StateType TmpStateType;
    void InitRoleItem()
    {
        //旧进化逻辑
        //TmpStateType += 1;
        //if ((int)TmpStateType > 5)
        //    TmpStateType = StateType.真灵;

        //新进化逻辑
        if (PlayerTable.Instance.lv <= 10 && PlayerTable.Instance.lv >= 1)
            TmpStateType = StateType.幼兽;
        else if (PlayerTable.Instance.lv <= 20 && PlayerTable.Instance.lv >= 11)
            TmpStateType = StateType.猛兽;
        else if (PlayerTable.Instance.lv <= 30 && PlayerTable.Instance.lv >= 21)
            TmpStateType = StateType.荒兽;
        else if (PlayerTable.Instance.lv <= 40 && PlayerTable.Instance.lv >= 31)
            TmpStateType = StateType.幻兽;
        else if (PlayerTable.Instance.lv <= 50 && PlayerTable.Instance.lv >= 41)
            TmpStateType = StateType.神兽;
        else if (PlayerTable.Instance.lv <= 60 && PlayerTable.Instance.lv >= 51)
            TmpStateType = StateType.真灵;

        //if ((int)TmpStateType > 5)//重复进化
        //TmpStateType = StateType.神兽;    

        switch (TmpStateType)
        {
            case StateType.猛兽:
                DisPlayRoleInfo(PlayerTable.Instance.M_Pool, true);
                break;
            case StateType.荒兽:
                DisPlayRoleInfo(PlayerTable.Instance.H_Pool, true);
                break;
            case StateType.幻兽:
                DisPlayRoleInfo(PlayerTable.Instance.A_Pool, true);
                break;
            case StateType.神兽:
                DisPlayRoleInfo(PlayerTable.Instance.S_Pool, true);
                break;
            case StateType.真灵:
                DisPlayRoleInfo(PlayerTable.Instance.Z_Pool, true);
                break;
        }
    }
    private void OnEnable()
    {
        animator.enabled = true;
        PlayerCtrl.Instance.isGod = true;
        MusicManager.Instance.PlaySound(29);        
        if (ADManager._instance.isNotTapTap)
        {
            ADManager._instance.showInsertDelay(0.8f, 13);
        }
        if (PlayerTable.Instance.lv >= 60)
            CloseBtn.gameObject.SetActive(true);
        TmpStateType = PlayerTable.Instance.stateType;

        if (PlayerPrefs.GetInt("FreeCount", 2) > 0)
        {
            AdIcon.SetActive(false);
            RefashBtnText.text = "免费刷新(" + PlayerPrefs.GetInt("FreeCount", 2) + "/2)";
        }
        else
        {
            AdIcon.SetActive(true);
            RefashBtnText.text = "立即刷新";
        }        

        MusicManager.Instance.PlaySound(29);
        if (PlayerTable.Instance.lv >= 60)
            CloseBtn.gameObject.SetActive(true);

        InitRoleItem();      
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }
    private void OnDisable()
    {
        PlayerCtrl.Instance.isGod = false;
    }
    public void ShowSelectUi(int index)
    {
        animator.enabled = false;
        for (int i = 0; i < roleItems.Length; i++)
        {
            if (index == i)
            {
                roleItems[i].SelectUi.gameObject.SetActive(true);
                roleItems[i].transform.DOScale(1.2f, 0.2f);
                roleItems[i].transform.DOScale(1f, 0.2f).SetDelay(0.2f).OnComplete(delegate { ClosePanel(); });
            }
            else
                roleItems[i].SelectUi.gameObject.SetActive(false);
        }
        PlayerTable.Instance.stateType = TmpStateType;
    }
    void ClosePanel()
    {
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });       
        for (int i = 0; i < roleItems.Length; i++)
        {
            roleItems[i].SelectUi.gameObject.SetActive(false);
            roleItems[i].transform.localScale = Vector3.one;
        }
    }

    public void DisPlayRoleInfo(MonsterPool monsterPool, bool isNeedChange = false)
    {
        if (isCanReFrash == false)
            return;
        if (isNeedChange)
        {
            roleItems[0].ItmeBg.sprite = roleCard.ItemBgs[0];
            roleItems[0].NameBg.sprite = roleCard.NameBgs[0];
            roleItems[0].DescBg.sprite = roleCard.DescBgs[0];
            roleItems[0].SelectBg.sprite = roleCard.SelectBgs[0];

            roleItems[0].RoleName.text = monsterPool.Monsters[0].name;
            roleItems[0].RoleIcon.sprite = monsterPool.Monsters[0].BigIcon;
            roleItems[0].RoleDesc.text = monsterPool.Monsters[0].describe;
            roleItems[0].index = 0;
        }
        int[] indexs;

        if (PlayerPrefs.GetInt("SkyHitIsUnLock", 0) == 0 && monsterPool == PlayerTable.Instance.Z_Pool)
            indexs = GetRandomSequence2(monsterPool.Monsters.Length - 1, 2);
        else
            indexs = GetRandomSequence2(monsterPool.Monsters.Length, 2);

        for (int i = 0; i < indexs.Length; i++)
        {
            switch (monsterPool.Monsters[indexs[i]].monsterType)
            {               
                case QualityType.稀有:
                    roleItems[i + 1].ItmeBg.sprite = roleCard.ItemBgs[1];
                    roleItems[i + 1].NameBg.sprite = roleCard.NameBgs[1];
                    roleItems[i + 1].DescBg.sprite = roleCard.DescBgs[1];
                    roleItems[i + 1].SelectBg.sprite = roleCard.SelectBgs[1];
                    break;               
                case QualityType.史诗:
                    roleItems[i + 1].ItmeBg.sprite = roleCard.ItemBgs[2];
                    roleItems[i + 1].NameBg.sprite = roleCard.NameBgs[2];
                    roleItems[i + 1].DescBg.sprite = roleCard.DescBgs[2];
                    roleItems[i + 1].SelectBg.sprite = roleCard.SelectBgs[2];
                    break;
                case QualityType.神话:
                    roleItems[i + 1].ItmeBg.sprite = roleCard.ItemBgs[3];
                    roleItems[i + 1].NameBg.sprite = roleCard.NameBgs[3];
                    roleItems[i + 1].DescBg.sprite = roleCard.DescBgs[3];
                    roleItems[i + 1].SelectBg.sprite = roleCard.SelectBgs[3];
                    break;
            }
            roleItems[i + 1].RoleName.text = monsterPool.Monsters[indexs[i]].name;
            roleItems[i + 1].RoleIcon.sprite = monsterPool.Monsters[indexs[i]].BigIcon;
            roleItems[i + 1].RoleDesc.text = monsterPool.Monsters[indexs[i]].describe;
            roleItems[i + 1].index = indexs[i];
            roleItems[i + 1].price = monsterPool.Monsters[indexs[i]].price;
            roleItems[i + 1].CoinObj.GetComponentInChildren<Text>().text = roleItems[i + 1].price.ToString();
        }        
    }
    public int[] GetRandomSequence2(int total, int n)
    {
        //随机总数组
        int[] sequence = new int[total];
        //取到的不重复数字的数组长度
        int[] output = new int[n];
        for (int i = 1; i < total; i++)
        {
            sequence[i] = i;
        }
        int end = total - 1;
        for (int i = 0; i < n; i++)
        {
            //随机一个数，每随机一次，随机区间-1
            int num = Random.Range(1, end + 1);
            output[i] = sequence[num];
            //将区间最后一个数赋值到取到数上
            sequence[num] = sequence[end];
            end--;
            //执行一次效果如：1，2，3，4，5 取到2
            //则下次随机区间变为1,5,3,4;
        }
        return output;
    }

    // 视频回调奖励，进化成稀有异兽
    private void RoleEvolve(int index)
    {        
        ADManager._instance.showVideo(() =>
        {            
            Messenger.Broadcast("StartBigUp", roleItems[index].index);
            ShowSelectUi(index);
        });
    }

    // 视频回调奖励，刷新选择列表
    private void RefreshRole()
    {
        if (PlayerPrefs.GetInt("FreeCount", 2) > 0)
        {
            switch (TmpStateType)
            {
                case StateType.猛兽:
                    DisPlayRoleInfo(PlayerTable.Instance.M_Pool);
                    break;
                case StateType.荒兽:
                    DisPlayRoleInfo(PlayerTable.Instance.H_Pool);
                    break;
                case StateType.幻兽:
                    DisPlayRoleInfo(PlayerTable.Instance.A_Pool);
                    break;
                case StateType.神兽:
                    DisPlayRoleInfo(PlayerTable.Instance.S_Pool);
                    break;
                case StateType.真灵:
                    DisPlayRoleInfo(PlayerTable.Instance.Z_Pool);
                    break;
            }
        }
        else
        {            
            ADManager._instance.showVideo(() =>
            {
                switch (TmpStateType)
                {
                    case StateType.猛兽:
                        DisPlayRoleInfo(PlayerTable.Instance.M_Pool);
                        break;
                    case StateType.荒兽:
                        DisPlayRoleInfo(PlayerTable.Instance.H_Pool);
                        break;
                    case StateType.幻兽:
                        DisPlayRoleInfo(PlayerTable.Instance.A_Pool);
                        break;
                    case StateType.神兽:
                        DisPlayRoleInfo(PlayerTable.Instance.S_Pool);
                        break;
                    case StateType.真灵:
                        DisPlayRoleInfo(PlayerTable.Instance.Z_Pool);
                        break;
                }
            });
        }
        PlayerPrefs.SetInt("FreeCount", (PlayerPrefs.GetInt("FreeCount", 2) - 1));
        RefashBtnText.text = "免费刷新(" + PlayerPrefs.GetInt("FreeCount", 2) + "/2)";

        if (PlayerPrefs.GetInt("FreeCount") <= 0)
        {
            AdIcon.SetActive(true);
            RefashBtnText.text = "立即刷新";
        }       
    }

    // 编辑器界面调用，看视频刷新列表
    public void WatchVideoToRefresh()
    {
        RefreshRole();
    }
}
