
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class RoleUnLockPanel : MonoBehaviour
{
    public Text ClassInfo;
    public Text RoleName;
    public GameObject[] stars;
    public Image UnLockImg;
    public Button CloseBtn;

    private void Start()
    {
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });            
        });
    }

    public void ShowInfo(MonsterPool monsterPool, string roleName)//’π æ–«–«
    {
        GameManager.Instance.gamePanel.SetStar(monsterPool.stateType, stars);
        switch (monsterPool.stateType)
        {
            case StateType.”◊ ﬁ:
                ClassInfo.text = "”◊ ﬁ";
                break;
            case StateType.√Õ ﬁ:
                ClassInfo.text = "√Õ ﬁ";
                break;
            case StateType.ªƒ ﬁ:
                ClassInfo.text = "ªƒ ﬁ";
                break;
            case StateType.ª√ ﬁ:
                ClassInfo.text = "ª√ ﬁ";
                break;
            case StateType.…Ò ﬁ:
                ClassInfo.text = "…Ò ﬁ";
                break;
            case StateType.’Ê¡È:
                ClassInfo.text = "’Ê¡È";
                break;           
        }      
        RoleName.text = roleName;
        UnLockImg.DOFade(1, 0.5f).SetDelay(1);
        UnLockImg.transform.DOScale(Vector3.one, 0.5f).SetDelay(1);
    }

    private void OnEnable()
    {
        UnLockImg.transform.localScale = Vector3.one * 3f;
        UnLockImg.DOFade(0, 0);
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
        if (ADManager._instance.isNotTapTap)
        {
            ADManager._instance.showInsertDelay(0.6f, 21);
        }
    }


}
