using UnityEngine;
using UnityEngine.UI;

public class UserGuideManager : MonoBehaviour
{
    [Header("是否开启新手引导系统")]
    public bool isEnableGuideSystem = true;
    public GameObject GuidePanel;
    public RecGuidence recGuidence;
    public Image Hand;
    Button currBtn;
    bool isFinish = false;
    private void Awake()
    {
        if (PlayerTable.Instance.lv >= 12 || PlayerPrefs.GetInt("ScoIsDead", 0) == 1)
        {
            PlayerPrefs.SetInt("EnterUserGuide", 1);
            //-------------新手引导结束-----------
        }
    }
    private void Start()
    {
        Hand.gameObject.SetActive(false);

        Messenger.AddListener("EnterUserGuide", (Button btn, bool isFinishGuide) =>
        {
            TimeManager.Instance.DelayCallBack(0.8f, delegate
            {
                Hand.gameObject.SetActive(true);
                Hand.transform.SetParent(btn.transform);
                Hand.transform.localPosition = new Vector3(0, -60f, 0);
                Hand.transform.SetParent(recGuidence.transform);
            });

            currBtn = btn;
            isFinish = isFinishGuide;
            recGuidence.Target = btn.GetComponent<Image>();
            GuidePanel.SetActive(true);
            btn.onClick.AddListener(CallBack);

            if (TipManager.Instance.gameObject.activeInHierarchy)
                TipManager.Instance.gameObject.SetActive(false);
        });
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 1)
        {
            DestroyImmediate(GuidePanel);
            Destroy(GameManager.Instance.GetComponent<UserGuideManager>());
        }
    }

    void CallBack()
    {
        Hand.gameObject.SetActive(false);
        recGuidence.Target = null;       
        currBtn.onClick.RemoveListener(CallBack);
        GuidePanel.SetActive(false);
        if (isFinish)
        {
            PlayerPrefs.SetInt("EnterUserGuide", 1);
            DestroyImmediate(GuidePanel);
            Destroy(GameManager.Instance.GetComponent<UserGuideManager>());
        }
    }

}
