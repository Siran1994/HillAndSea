using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class TimerReward : MonoBehaviour
{
    private int finishTime = 300; 

    public Image UnopenBox;

    public Sprite closeSprite;
    public Sprite openSprite;

    public GameObject shines;
    public GameObject ReceivePanel;

    public Text Time;
    public Text RewardPanelText;

    public Button NormalGetBtn;
    public Button DoubleGetBtn;

    private float RewardExp;

    // Start is called before the first frame update
    void Start()
    {
        InvokeRepeating("TimerUpdate" , 1 , 1);

        // ReceivePanel 的普通领取按钮
        NormalGetBtn.onClick.AddListener(delegate
        {
            NormalReward();
        });
        // ReceivePanel 的双倍领取按钮
        DoubleGetBtn.onClick.AddListener(delegate
        {
            DoubleReward();
        });
    }

    // Update is called once per frame
    void Update()
    {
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

    // 在编辑器界面的按钮事件绑定
    public void OnButtonClick()
    {
        ADManager._instance.onEvent("clickReward");
        MusicManager.Instance.PlaySound(12);
        if (finishTime <= 0)
        {
            // 经验奖励窗口
            ReceivePanel.SetActive(true);
            RewardExp = PlayerTable.Instance.lv * 50 * Random.Range(0.8f, 1.2f);
            RewardPanelText.text = "获得 " + (int)RewardExp + " 经验";
            ADManager._instance.showInsertDelay(0.8f, 15);
            finishTime = 300;
            shines.SetActive(false);
            UnopenBox.sprite = closeSprite;
            UnopenBox.SetNativeSize();

            InvokeRepeating("TimerUpdate", 1, 1);
            
        }
        else
        {
            GameManager.Instance.ShowMissonTips("在线奖励时间未到, 请耐心等待哦");
        }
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
    
    public void NormalReward()
    {
        MusicManager.Instance.PlaySound(12);
        PlayerTable.Instance.exp += RewardExp;
        PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
        Messenger.Broadcast("UpdatePlayerExp", RewardExp);
    }

    public void DoubleReward()
    {
        MusicManager.Instance.PlaySound(12);
        PlayerCtrl.Instance.isGod = true;
        ADManager._instance.showVideo(() =>
        {
            PlayerCtrl.Instance.isGod = false;
            PlayerTable.Instance.exp += RewardExp * 2;
            PlayerCtrl.Instance.ExperienceEffect.SetActive(true);
            Messenger.Broadcast("UpdatePlayerExp", RewardExp * 2);
        });
    }

}
