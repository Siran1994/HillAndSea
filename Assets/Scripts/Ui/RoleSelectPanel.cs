using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RoleSelectPanel : MonoBehaviour
{
    public Button DefaultBtn;
    public Button SelectBtn1;
    public Button SelectBtn2;
    public Button RefashBtn;

    public RoleItem[] roleItems;

    private void Start()
    {
        InitRoleItem();

        DefaultBtn.onClick.AddListener(delegate
        {
            Messenger.Broadcast("StartBigUp", 0);
            ClosePanel();
        });
        SelectBtn1.onClick.AddListener(delegate
        {
            Messenger.Broadcast("StartBigUp", roleItems[1].index);
            ClosePanel();
        });
        SelectBtn2.onClick.AddListener(delegate
        {
            Messenger.Broadcast("StartBigUp", roleItems[2].index);
            ClosePanel();
        });
        RefashBtn.onClick.AddListener(delegate
        {
            switch (PlayerTable.Instance.stateType)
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
            }
        });
    }

    void InitRoleItem()
    {
        PlayerTable.Instance.stateType += 1;
        if ((int)PlayerTable.Instance.stateType == 4)
            GameManager.Instance.ShowMissonTips("已进阶最高阶段!");

        switch (PlayerTable.Instance.stateType)
        {           
            case StateType.猛兽:
                for (int i = 0; i < 3; i++)
                {
                    roleItems[i].RoleName.text = PlayerTable.Instance.M_Pool.Monsters[i].name;
                    roleItems[i].RoleIcon.sprite = PlayerTable.Instance.M_Pool.Monsters[i].headPortrait;
                    roleItems[i].RoleDesc.text = PlayerTable.Instance.M_Pool.Monsters[i].describe;
                    roleItems[i].index = i;
                }                
                break;
            case StateType.荒兽:
                for (int i = 0; i < 3; i++)
                {
                    roleItems[i].RoleName.text = PlayerTable.Instance.H_Pool.Monsters[i].name;
                    roleItems[i].RoleIcon.sprite = PlayerTable.Instance.H_Pool.Monsters[i].headPortrait;
                    roleItems[i].RoleDesc.text = PlayerTable.Instance.H_Pool.Monsters[i].describe;
                    roleItems[i].index = i;
                }
                break;
            case StateType.幻兽:
                for (int i = 0; i < 3; i++)
                {
                    roleItems[i].RoleName.text = PlayerTable.Instance.A_Pool.Monsters[i].name;
                    roleItems[i].RoleIcon.sprite = PlayerTable.Instance.A_Pool.Monsters[i].headPortrait;
                    roleItems[i].RoleDesc.text = PlayerTable.Instance.A_Pool.Monsters[i].describe;
                    roleItems[i].index = i;
                }
                break;
            case StateType.神兽:
                for (int i = 0; i < 3; i++)
                {
                    roleItems[i].RoleName.text = PlayerTable.Instance.S_Pool.Monsters[i].name;
                    roleItems[i].RoleIcon.sprite = PlayerTable.Instance.S_Pool.Monsters[i].headPortrait;
                    roleItems[i].RoleDesc.text = PlayerTable.Instance.S_Pool.Monsters[i].describe;
                    roleItems[i].index = i;
                }
                break;             
        }
    }


    private void OnEnable()
    {
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }

    void ClosePanel()
    {
        transform.DOScale(Vector3.zero, 0.3f);
        gameObject.SetActive(false);
        PlayerCtrl.Instance.isGod = false;
    }

    public void DisPlayRoleInfo(MonsterPool monsterPool)
    {
        int[] indexs = GetRandomSequence2(monsterPool.Monsters.Length, 2);
        for (int i = 0; i < indexs.Length; i++)
        {
            roleItems[i + 1].RoleName.text = monsterPool.Monsters[indexs[i]].name;
            roleItems[i + 1].RoleIcon.sprite = monsterPool.Monsters[indexs[i]].headPortrait;
            roleItems[i + 1].RoleDesc.text = monsterPool.Monsters[indexs[i]].describe;
            roleItems[i + 1].index = indexs[i];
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
}
