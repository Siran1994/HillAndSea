using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;


public class TimerReward : MonoBehaviour
{
    public int finishTime = 300; 

    public Image UnopenBox;

    public Sprite closeSprite;
    public Sprite openSprite;

    public GameObject shines;
    public GameObject ReceivePanel;

    public Text Time;

    public Button OnLineBtn;
    public Button PartGetBtn;
    public Button AllGetBtn;
    public Button CloseBtn;   

    [Header("奖励列表")]
    public Text ExpText;
    public Text CoinText;

    public Image EggIcon;
    public Text EggText;

    public Text AdExpText;
    public Text AdCoinText;

    void Start()
    {
        InvokeRepeating("TimerUpdate" , 1 , 1);

        OnLineBtn.onClick.AddListener(delegate
        {
            ADManager._instance.onEvent("clickReward");
            MusicManager.Instance.PlaySound(12);
            if (finishTime <= 0)
            {
                // 经验奖励窗口
                ReceivePanel.SetActive(true);
                OnPanel();                

                ADManager._instance.showInsertDelay(0.8f, 15);
                finishTime = 300;
                shines.SetActive(false);
                UnopenBox.sprite = closeSprite;
                UnopenBox.SetNativeSize();

                InvokeRepeating("TimerUpdate", 1, 1);
            }
            else
                GameManager.Instance.ShowMissonTips("在线奖励时间未到, 请耐心等待哦");
        });

        // 部分领取
        PartGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);

            var exp = int.Parse(ExpText.text);
            Messenger.Broadcast("UpdatePlayerExp", exp);

            var coin = int.Parse(CoinText.text);
            Messenger.Broadcast("UpdateCoin", coin);

            switch (EggText.text)
            {
                case "熔岩蛋":
                    EggTable.Instance.SetEggCount("熔岩蛋", 1);
                    GameManager.Instance.ShowMissonTips("恭喜获得<t=1,3> <color=#ffffff>熔岩蛋x1</color>!");
                    break;
                case "玄冥蛋":
                    EggTable.Instance.SetEggCount("玄冥蛋", 1);
                    GameManager.Instance.ShowMissonTips("恭喜获得<t=1,4> <color=#3073cf>玄冥蛋x1</color>!");
                    break;
                case "鳞甲蛋":
                    EggTable.Instance.SetEggCount("鳞甲蛋", 1);
                    GameManager.Instance.ShowMissonTips("恭喜获得<t=1,5> <color=#be30cf>鳞甲蛋x1</color>!");
                    break;
                case "火龙蛋":
                    EggTable.Instance.SetEggCount("火龙蛋", 1);
                    GameManager.Instance.ShowMissonTips("恭喜获得<t=1,6> <color=#e3a31b>火龙蛋x1</color>!");
                    break;
                case "碧炎蛋":
                    EggTable.Instance.SetEggCount("碧炎蛋", 1);
                    GameManager.Instance.ShowMissonTips("恭喜获得<t=1,7> <color=#e3a31b>碧炎蛋x1</color>!");
                    break;
                case "结晶蛋":
                    EggTable.Instance.SetEggCount("结晶蛋", 1);
                    GameManager.Instance.ShowMissonTips("恭喜获得<t=1,8> <color=#e3a31b>结晶蛋x1</color>!");
                    break;
            }

            ClosePanel();
        });
        // 全部领取
        AllGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);           
            VideoManager.getInstance().showVideo(() =>
            {
                PlayerCtrl.Instance.isGod = false;
                var exp = int.Parse(ExpText.text) + int.Parse(AdExpText.text);
                Messenger.Broadcast("UpdatePlayerExp", exp);

                var coin = int.Parse(CoinText.text) + int.Parse(AdCoinText.text);
                Messenger.Broadcast("UpdateCoin", coin);

                switch (EggText.text)
                {
                    case "熔岩蛋":
                        EggTable.Instance.SetEggCount("熔岩蛋", 1);
                        GameManager.Instance.ShowMissonTips("恭喜获得<t=1,3> <color=#ffffff>熔岩蛋x1</color>!");
                        break;
                    case "玄冥蛋":
                        EggTable.Instance.SetEggCount("玄冥蛋", 1);
                        GameManager.Instance.ShowMissonTips("恭喜获得<t=1,4> <color=#3073cf>玄冥蛋x1</color>!");
                        break;
                    case "鳞甲蛋":
                        EggTable.Instance.SetEggCount("鳞甲蛋", 1);
                        GameManager.Instance.ShowMissonTips("恭喜获得<t=1,5> <color=#be30cf>鳞甲蛋x1</color>!");
                        break;
                    case "火龙蛋":
                        EggTable.Instance.SetEggCount("火龙蛋", 1);
                        GameManager.Instance.ShowMissonTips("恭喜获得<t=1,6> <color=#e3a31b>火龙蛋x1</color>!");
                        break;
                    case "碧炎蛋":
                        EggTable.Instance.SetEggCount("碧炎蛋", 1);
                        GameManager.Instance.ShowMissonTips("恭喜获得<t=1,7> <color=#e3a31b>碧炎蛋x1</color>!");
                        break;
                    case "结晶蛋":
                        EggTable.Instance.SetEggCount("结晶蛋", 1);
                        GameManager.Instance.ShowMissonTips("恭喜获得<t=1,8> <color=#e3a31b>结晶蛋x1</color>!");
                        break;
                }
                ClosePanel();
            });
        });
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            ClosePanel();
        });
    }

    private void OnPanel()
    {
        PlayerCtrl.Instance.isGod = true;
        MusicManager.Instance.PlaySound(29);
        UpdateRewardList();
        ReceivePanel.transform.localScale = Vector3.one * 0.1f;
        ReceivePanel.transform.DOScale(Vector3.one, 0.3f);
    }
    void ClosePanel()
    {
        PlayerCtrl.Instance.isGod = false;
        ReceivePanel.transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
        { ReceivePanel.gameObject.SetActive(false); });
    }
    private void TimerUpdate()
    {
        if(finishTime <= 0)
        {
            shines.SetActive(true);
            UnopenBox.sprite = openSprite;
            Time.text = "点击领取";
            Time.color = Color.yellow;
            CancelInvoke("TimerUpdate");
            return;
        }
        finishTime--;
        Time.text = NumberToMinute(finishTime);
        Time.color = Color.white;
    }
    public static string NumberToMinute(int num)
    {
        string timeStr = "";
        if (num <= 0) return "0分0秒";
        if (num / 60 > 0) timeStr += Mathf.Floor(num / 60).ToString() + "分";
        else timeStr += "0分";
        if (num % 60 < 10) timeStr += "0" + (num % 60) + "秒";
        else timeStr += (num % 60).ToString() + "秒";
        return timeStr;
    }

    void UpdateRewardList()
    {
        ExpText.text = (PlayerTable.Instance.lv * 80).ToString();
        CoinText.text = (PlayerTable.Instance.lv * 90).ToString();

        if (PlayerTable.Instance.lv >= 1 && PlayerTable.Instance.lv <= 10)
        {
            EggIcon.sprite = EggTable.Instance.GetEggInfo(EggType.熔岩蛋).EggSmallIcon;
            EggText.text = "熔岩蛋";
        }
        if (PlayerTable.Instance.lv >= 11 && PlayerTable.Instance.lv <= 20)
        {
            EggIcon.sprite = EggTable.Instance.GetEggInfo(EggType.玄冥蛋).EggSmallIcon;
            EggText.text = "玄冥蛋";
        }
        if (PlayerTable.Instance.lv >= 21 && PlayerTable.Instance.lv <= 30)
        {
            EggIcon.sprite = EggTable.Instance.GetEggInfo(EggType.鳞甲蛋).EggSmallIcon;
            EggText.text = "鳞甲蛋";
        }
        if (PlayerTable.Instance.lv >= 31 && PlayerTable.Instance.lv <= 40)
        {
            EggIcon.sprite = EggTable.Instance.GetEggInfo(EggType.火龙蛋).EggSmallIcon;
            EggText.text = "火龙蛋";
        }
        if (PlayerTable.Instance.lv >= 41 && PlayerTable.Instance.lv <= 50)
        {
            EggIcon.sprite = EggTable.Instance.GetEggInfo(EggType.碧炎蛋).EggSmallIcon;
            EggText.text = "碧炎蛋";
        }
        if (PlayerTable.Instance.lv >= 51)
        {
            EggIcon.sprite = EggTable.Instance.GetEggInfo(EggType.结晶蛋).EggSmallIcon;
            EggText.text = "结晶蛋";
        }

        AdExpText.text = (PlayerTable.Instance.lv * 170).ToString();
        AdCoinText.text = (PlayerTable.Instance.lv * 180).ToString();
    }
}
