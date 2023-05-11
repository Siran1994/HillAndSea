using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class HatchItem : MonoBehaviour
{
    public Button EggSelectBtn;
    public Image EggIcon;
    public Button ConfirmBtn;
    public Text ConfirmInfo;
    public GameObject AdIcon;
    public GameObject StateInfo;
    public Text Info;
    public int btnIndex;
    public GameObject AdUnLock;   
    Tweener tween;
    public GameObject RedPoint;   
    private void InitCurrentEgg()
    {
        if (PlayerPrefs.GetInt(btnIndex + "HaveEgg", 0) == 1)//有蛋
        {
            EggIcon.sprite = DataManager.Instance.eggTable.eggInfos[PlayerPrefs.GetInt(btnIndex + "EggIndex", 0)].EggIcon;
            EggIcon.gameObject.SetActive(true);
            EggIcon.gameObject.name = DataManager.Instance.eggTable.eggInfos[PlayerPrefs.GetInt(btnIndex + "EggIndex", 0)].eggType.ToString();
            EggSelectBtn.enabled = false;
            if (CheckTime())
            {
                RedPoint.gameObject.SetActive(true);
                Info.text = "距离孵化时间还剩0秒";
                StateInfo.SetActive(false);
                AdIcon.gameObject.SetActive(false);
                ConfirmInfo.text = "孵化";
                ConfirmBtn.GetComponent<Image>().sprite = HatchSystem.Instance.BtnSprs[0];
            }
            else
            {
                ConfirmInfo.text = "快速孵化";
                AdIcon.gameObject.SetActive(true);
                StateInfo.SetActive(true);
                float t = DataManager.Instance.eggTable.eggInfos[PlayerPrefs.GetInt(btnIndex + "EggIndex", 0)].hatchTime - GetSubSeconds(PlayerPrefs.GetInt(btnIndex + "ExitTime"));
                tween = DOTween.To(() => t, x => t = x, 0, t)
                        .SetEase(Ease.Linear)
                        .OnUpdate(delegate
                        {
                            Info.text = "距离孵化时间还剩<color=red>" + (int)t + "</color>秒";
                        })
                        .OnComplete(delegate
                        {
                            RedPoint.gameObject.SetActive(true);
                            Info.text = "距离孵化时间还剩0秒";
                            StateInfo.SetActive(false);
                            AdIcon.gameObject.SetActive(false);
                            ConfirmInfo.text = "孵化";
                            ConfirmBtn.GetComponent<Image>().sprite = HatchSystem.Instance.BtnSprs[0];
                        });
            }
        }      
    }
    private void Start()
    {
        RedPoint.gameObject.SetActive(false);
        ConfirmBtn.GetComponent<Image>().sprite = HatchSystem.Instance.BtnSprs[1];
        Messenger.AddListener("CurrentEgg", (int index) =>
        {           
            if (PlayerPrefs.GetInt("CurrentBtnIndex") == btnIndex)
            {
                PlayerPrefs.SetInt(btnIndex + "HaveEgg", 1);//某某位置有蛋   
                PlayerPrefs.SetInt(btnIndex + "EggIndex", index);//保存当前位置的蛋              
                PlayerPrefs.SetInt(btnIndex + "ExitTime", GetTimeStampSecond()); //存储玩家操作时的时间
                EggIcon.sprite = DataManager.Instance.eggTable.eggInfos[index].EggIcon;
                EggIcon.gameObject.SetActive(true);
                EggIcon.gameObject.name = DataManager.Instance.eggTable.eggInfos[index].eggType.ToString();

                EggSelectBtn.enabled = false;
                ConfirmInfo.text = "快速孵化";
                AdIcon.gameObject.SetActive(true);
                StateInfo.SetActive(true);
                float t = DataManager.Instance.eggTable.eggInfos[index].hatchTime;
                tween = DOTween.To(() => t, x => t = x, 0, t)
                        .SetEase(Ease.Linear)
                        .OnUpdate(delegate
                        {
                            Info.text = "距离孵化时间还剩<color=red>" + (int)t + "</color>秒";
                        })
                        .OnComplete(delegate
                        {
                            RedPoint.gameObject.SetActive(true);
                            Info.text = "距离孵化时间还剩0秒";
                            StateInfo.SetActive(false);
                            AdIcon.gameObject.SetActive(false);
                            ConfirmInfo.text = "孵化";
                            ConfirmBtn.GetComponent<Image>().sprite = HatchSystem.Instance.BtnSprs[0];
                        });
            }           
        });
        EggSelectBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            PlayerPrefs.SetInt("CurrentBtnIndex", btnIndex);
            HatchSystem.Instance.EggSelectPanel.gameObject.SetActive(true);            
        });
        ConfirmBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            switch (ConfirmInfo.text)
            {
                case "放置":
                    PlayerPrefs.SetInt("CurrentBtnIndex", btnIndex);
                    HatchSystem.Instance.EggSelectPanel.gameObject.SetActive(true);
                    ConfirmBtn.GetComponent<Image>().sprite = HatchSystem.Instance.BtnSprs[1];
                    break;
                case "快速孵化":
                    VideoManager.getInstance().showVideo(() =>
                    {
                        RedPoint.gameObject.SetActive(true);
                        ConfirmInfo.text = "孵化";
                        StateInfo.SetActive(false);
                        AdIcon.gameObject.SetActive(false);
                        ConfirmBtn.GetComponent<Image>().sprite = HatchSystem.Instance.BtnSprs[0];
                        tween.Rewind();
                    });
                    break;
                case "孵化":
                    RedPoint.gameObject.SetActive(false);
                    ConfirmInfo.text = "放置";
                    EggSelectBtn.enabled = true;
                    HatchSystem.Instance.EggIndex = GetCurrentEggIndex();                   
                    HatchSystem.Instance.EggHatchPanel.gameObject.SetActive(true);                     
                    EggIcon.sprite = null;
                    EggIcon.gameObject.SetActive(false);
                    ConfirmBtn.GetComponent<Image>().sprite = HatchSystem.Instance.BtnSprs[1];
                    PlayerPrefs.SetInt(btnIndex + "EggIndex", -1);//没有蛋
                    PlayerPrefs.SetInt(btnIndex + "HaveEgg", 0);//某某位置无蛋    
                    break;
            }                              
        });
        //新手引导部分
        TimeManager.Instance.DelayCallBack(0.8f, delegate
        {
            if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0 && btnIndex == 0)
                Messenger.Broadcast("EnterUserGuide", ConfirmBtn, false);
        });
    }

    int GetCurrentEggIndex()
    {
        int tmpIndex = 0;
        switch (EggIcon.gameObject.name)
        {
            case "熔岩蛋":
                tmpIndex = 0;
                    break;
            case "玄冥蛋":
                tmpIndex = 1;
                break;
            case "鳞甲蛋":
                tmpIndex = 2;
                break;
            case "火龙蛋":
                tmpIndex = 3;
                break;
            case "碧炎蛋":
                tmpIndex = 4;
                break;
            case "结晶蛋":
                tmpIndex = 5;
                break;
        }
        return tmpIndex;
    }
    private void OnEnable()
    {
        InitCurrentEgg();

        if (AdUnLock)
        {
            switch (btnIndex)
            {
                case 1:
                    if (LevelMgr.Instance.playerTable.lv >= 20 || PlayerPrefs.GetInt("HatchBtn_1", 0) != 0)
                        AdUnLock.gameObject.SetActive(false);
                    else
                        AdUnLock.gameObject.SetActive(true);
                    break;
                case 2:
                    if (LevelMgr.Instance.playerTable.lv >= 40 || PlayerPrefs.GetInt("HatchBtn_2", 0) != 0)
                        AdUnLock.gameObject.SetActive(false);
                    else
                        AdUnLock.gameObject.SetActive(true);
                    break;
            }            
        }
    }    
    public bool CheckTime()
    {
        Debug.Log("时差: " + GetSubSeconds(PlayerPrefs.GetInt(btnIndex + "ExitTime")));
        if (GetSubSeconds(PlayerPrefs.GetInt(btnIndex + "ExitTime")) > DataManager.Instance.eggTable.eggInfos[PlayerPrefs.GetInt(btnIndex + "EggIndex", 0)].hatchTime)
            return true;
        else
            return false;
    }

    public int GetTimeStampSecond()//时间戳
    {
        TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
        try
        {
            return Convert.ToInt32(ts.TotalSeconds);
        }
        catch (Exception ex)
        {
            Debug.Log($"GetTimeStampSecond Error = {ex}");
            return 0;
        }
    }
    public int GetSubSeconds(int startTimer)//计算时差
    {
        DateTime startTime = TimeZoneInfo.ConvertTime(new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc), TimeZoneInfo.Local);
        DateTime dt = startTime.AddSeconds(startTimer);       

        TimeSpan startSpan = new TimeSpan(dt.Ticks);

        TimeSpan nowSpan = new TimeSpan(DateTime.Now.Ticks);

        TimeSpan subTimer = nowSpan.Subtract(startSpan).Duration();

        //返回间隔秒数（不算差的分钟和小时等，仅返回秒与秒之间的差）
        //return subTimer.Seconds;

        //返回相差时长（算上分、时的差值，返回相差的总秒数）
        return (int)subTimer.TotalSeconds;
    }
}
