using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BossRewardPanel : MonoBehaviour
{
    public Image NorReward1;
    public Text NorReward1Name;
    public Text YdTxt;

    public Image NorReward2;
    public Text NorReward2Name;
    public Text ExpTxt;

    public Image SpeReward;
    public Text SpeRewardName;
    public Text CoinTxt;

    public Button GetBtn;
    public Button CancelBtn;

    void Start()
    {
        GetBtn.onClick.AddListener(delegate
        {
            ClosePanel();
        });


        CancelBtn.onClick.AddListener(delegate
        {
            ClosePanel();
        });
    }


    private void OnEnable()
    {
        PlayerCtrl.Instance.isGod = true;
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }

    private void OnDisable()
    { 
        //新手引导部分
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
            Messenger.Broadcast("EnableHatchSystem");
    }
    void ClosePanel()
    {
        MusicManager.Instance.PlaySound(12);
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
        PlayerCtrl.Instance.isGod = false;
    }

    public void ShowRewardPanel(EnemyInfo enemyInfo)
    {
        gameObject.SetActive(true);

        switch (enemyInfo.enemyType)
        {
            case EnemyType.巨蝎:

                break;
            case EnemyType.血猿:
                break;
            case EnemyType.火龙:
                break;
            case EnemyType.巨鲲:
                break;
            case EnemyType.九尾:
                break;
            case EnemyType.刑天:
                break;
            case EnemyType.人参果树精:
                break;           
        }
    }
}
