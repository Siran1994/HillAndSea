using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;
public class LosePanel : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public Text failTips;
    public Button ReStartBtn;
    public Button AdReceiveBtn;
    public Text AdText;
    bool isCoinReceive = true;

    public GameObject NorReceive, SpecialReceive;
    public Image Icon;
    public Text Tips;
    [ShowAssetPreview(64, 64)]
    public Sprite[] sprites;
    string targetMonster = string.Empty;
    void Start()
    {
        canvasGroup.alpha = 0;
        ReStartBtn.onClick.AddListener(delegate  //死亡惩罚
        {
            ADManager._instance.onEvent("clickStartAgainWhendeath");           
            if (isCoinReceive)
                CoinRebirth();
            else
                ExpRebirth();
        });
        AdReceiveBtn.onClick.AddListener(delegate  //视频复活
        {
            ADManager._instance.onEvent("clickResurrection");
            if (ADManager._instance.isNotTapTap)
            {
                TipManager.Instance.ShowPopup("原地复活", "是否观看视频原地满血复活?", delegate
                {
                    AdRebirth();
                });
            }
            else
                AdRebirth();
        });
    }
   
    private void OnEnable()
    {
        CanvasAni();//渐显           
    }
    void CoinRebirth()//金币复活
    {
        Messenger.Broadcast("UpdateCoin", -(int)(LevelMgr.Instance.playerTable.coin * 0.5f));
        Rebirth();
    }
    void ExpRebirth()//经验值复活
    {
        Messenger.Broadcast("UpdatePlayerExp", -LevelMgr.Instance.playerTable.exp);
        Rebirth();
    }
    void AdRebirth()//看视频复活
    {       
        VideoManager.getInstance().showVideo(() =>
        {           
            if (Icon.sprite == sprites[0])
            {              
                var oriAtk = LevelMgr.Instance.playerTable.atkValue;              
                LevelMgr.Instance.playerTable.atkValue *= 2;
                TimeManager.Instance.DelayCallBack(30, delegate
                 {
                     switch (LevelMgr.Instance.playerTable.stateType)
                     {
                         case StateType.幼兽:
                         case StateType.猛兽:
                             LevelMgr.Instance.playerTable.runSpeed = 6;
                             break;
                         case StateType.荒兽:
                             LevelMgr.Instance.playerTable.runSpeed = 7;
                             break;
                         case StateType.幻兽:
                             LevelMgr.Instance.playerTable.runSpeed = 8;
                             break;
                         case StateType.神兽:
                             LevelMgr.Instance.playerTable.runSpeed = 9;
                             break;
                         case StateType.真灵:
                             LevelMgr.Instance.playerTable.runSpeed = 10;
                             break;
                     }
                     LevelMgr.Instance.playerTable.atkValue = oriAtk;
                 });
                TipManager.Instance.ShowMissonTips("恭喜您,成功获得复活奖励!");
            }
            else
            {
                if (targetMonster != string.Empty)
                {
                    Debug.Log(targetMonster);
                    PlayerPrefs.SetInt(targetMonster + "UnLocked", 1);
                    TipManager.Instance.ShowMissonTips("恭喜您,成功获得复活奖励,请在图鉴界面点击更换当前异兽!");
                }
            }
            Rebirth();
        });
    }
    void Rebirth()//复活
    {
        MusicManager.Instance.PlaySound(1);        
        ClosePanel();
        LevelMgr.Instance.playerTable.hp = LevelMgr.Instance.playerTable.maxHp;

        Instantiate(DataManager.Instance.effectTable.GetEffect(2), PlayerCtrl.Instance.ModelNode);

        MusicManager.Instance.PlaySound(24);
        PlayerCtrl.Instance._animator.Play("Blend Tree");
        PlayerCtrl.Instance.canMove = true;
        PlayerCtrl.Instance.isGod = true;
        Messenger.Broadcast("UpdatePlayerHp");
        PlayerCtrl.Instance.isDie = false;
        TipManager.Instance.ShowMissonTips("重生3秒内处于无敌状态!");
        TimeManager.Instance.DelayCallBack(3, delegate
        {
            PlayerCtrl.Instance.isGod = false;
        });       
    }    
    void ClosePanel()
    {
        transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { canvasGroup.alpha = 0; gameObject.SetActive(false); });
    }

    void CanvasAni()
    {
        Debug.Log("当前死亡次数: " + PropData.deadCount);
        canvasGroup.alpha = 0;
        transform.localScale = Vector3.one;
        float v = 0;
        DOTween.To(() => v, x => v = x, 1, 2.5f)
            .OnStart(delegate 
            {                
                CheckDeadCount(PropData.deadCount);
                if (LevelMgr.Instance.playerTable.lv % 10 == 0)
                    PropData.deadCount = 0;
            })
            .OnUpdate(delegate
            {
                canvasGroup.alpha = v;
            })
            .OnComplete(delegate
            {
                canvasGroup.alpha = 1;
            });
    }

    void CheckDeadCount(int Count)
    {
        if (Count <= 2)
        {
            NorReceive.gameObject.SetActive(true);
            SpecialReceive.gameObject.SetActive(false);
            AdText.fontSize = 46;
            AdText.text = "立即复活";
            Tips.gameObject.SetActive(false);
        }
        if (Count == 3 || Count >= 5)
        {
            NorReceive.gameObject.SetActive(false);
            SpecialReceive.gameObject.SetActive(true);
            Icon.sprite = sprites[0];
            Tips.text = "看视频复活时获得30s的狂暴状态,\n提供40%的移动速度和200%的攻击力";
            AdText.fontSize = 35;
            AdText.text = "领取复活礼包";
            Tips.gameObject.SetActive(true);
        }
        if (Count == 4)
        {
            NorReceive.gameObject.SetActive(false);
            SpecialReceive.gameObject.SetActive(true);
            AdText.fontSize = 35;
            AdText.text = "领取复活礼包";
            Tips.gameObject.SetActive(true);
            if (LevelMgr.Instance.playerTable.lv >= 10 && LevelMgr.Instance.playerTable.lv <= 19)
            {
                if (PlayerPrefs.GetInt("狡" + "UnLocked", 0) == 1)
                {
                    if (PlayerPrefs.GetInt("举父" + "UnLocked", 0) == 1)
                    {
                        if (PlayerPrefs.GetInt("麒麟" + "UnLocked", 0) == 1)
                        {
                            Icon.sprite = sprites[0];
                            Tips.text = "看视频复活时获得30s的狂暴状态,\n提供40%的移动速度和200%的攻击力";
                        }
                        else
                        {
                            targetMonster = "麒麟";
                            Icon.sprite = sprites[3];
                        }                            
                    }
                    else
                    {
                        targetMonster = "举父";
                        Icon.sprite = sprites[2];
                    }                       
                }
                else
                {
                    targetMonster = "狡";
                    Icon.sprite = sprites[1];
                }                    
            }
            if (LevelMgr.Instance.playerTable.lv >= 20 && LevelMgr.Instance.playerTable.lv <= 29)
            {
                if (PlayerPrefs.GetInt("精卫" + "UnLocked", 0) == 1)
                {
                    if (PlayerPrefs.GetInt("豪蚣" + "UnLocked", 0) == 1)
                    {
                        if (PlayerPrefs.GetInt("怒熊" + "UnLocked", 0) == 1)
                        {
                            Icon.sprite = sprites[0];
                            Tips.text = "看视频复活时获得30s的狂暴状态,\n提供40%的移动速度和200%的攻击力";
                        }
                        else
                        {
                            targetMonster = "怒熊";
                            Icon.sprite = sprites[6];
                        }                           
                    }
                    else
                    {
                        targetMonster = "豪蚣";
                        Icon.sprite = sprites[5];
                    }                       
                }
                else
                {
                    targetMonster = "精卫";
                    Icon.sprite = sprites[4];
                }
                   
            }
            if (LevelMgr.Instance.playerTable.lv >= 30 && LevelMgr.Instance.playerTable.lv <= 39)
            {
                if (PlayerPrefs.GetInt("怒熊" + "UnLocked", 0) == 1)
                {
                    if (PlayerPrefs.GetInt("蛊雕" + "UnLocked", 0) == 1)
                    {
                        if (PlayerPrefs.GetInt("朱厌" + "UnLocked", 0) == 1)
                        {
                            Icon.sprite = sprites[0];
                            Tips.text = "看视频复活时获得30s的狂暴状态,\n提供40%的移动速度和200%的攻击力";
                        }
                        else
                        {
                            targetMonster = "朱厌";
                            Icon.sprite = sprites[8];
                        }                           
                    }
                    else
                    {
                        targetMonster = "蛊雕";
                        Icon.sprite = sprites[7];
                    }                       
                }
                else
                {
                    targetMonster = "怒熊";
                    Icon.sprite = sprites[6];
                }
                    
            }
            if (LevelMgr.Instance.playerTable.lv >= 40 && LevelMgr.Instance.playerTable.lv <= 49)
            {
                if (PlayerPrefs.GetInt("炎龙" + "UnLocked", 0) == 1)
                {
                    if (PlayerPrefs.GetInt("白虎" + "UnLocked", 0) == 1)
                    {
                        if (PlayerPrefs.GetInt("鼉神" + "UnLocked", 0) == 1)
                        {
                            Icon.sprite = sprites[0];
                            Tips.text = "看视频复活时获得30s的狂暴状态,\n提供40%的移动速度和200%的攻击力";
                        }
                        else
                        {
                            targetMonster = "鼉神";
                            Icon.sprite = sprites[11];
                        }                           
                    }
                    else
                    {
                        targetMonster = "白虎";
                        Icon.sprite = sprites[10];
                    }                        
                }
                else
                {
                    targetMonster = "炎龙";
                    Icon.sprite = sprites[9];
                }                   
            }
            if (LevelMgr.Instance.playerTable.lv >= 50 && LevelMgr.Instance.playerTable.lv <= 99)
            {
                if (PlayerPrefs.GetInt("朱雀" + "UnLocked", 0) == 1)
                {
                    if (PlayerPrefs.GetInt("相柳" + "UnLocked", 0) == 1)
                    {
                        if (PlayerPrefs.GetInt("穷奇" + "UnLocked", 0) == 1)
                        {
                            Icon.sprite = sprites[0];
                            Tips.text = "看视频复活时获得30s的狂暴状态,\n提供40%的移动速度和200%的攻击力";
                        }
                        else
                        {
                            targetMonster = "穷奇";
                            Icon.sprite = sprites[14];
                        }                            
                    }
                    else
                    {
                        targetMonster = "相柳";
                        Icon.sprite = sprites[13];
                    }                        
                }
                else
                {
                    targetMonster = "朱雀";
                    Icon.sprite = sprites[12];
                }                    
            }
            Tips.text = "看视频复活时将获得并解锁当前异兽";
        }
        if (LevelMgr.Instance.playerTable.coin >= 1000)
        {
            failTips.text = "该种复活会损失<color=red>" + (int)(LevelMgr.Instance.playerTable.coin * 0.5f) + "</color>个当前持有金币";
            isCoinReceive = true;
        }
        else
        {
            failTips.text = "该种复活会清空<color=red>当前已获得的经验值</color>!";
            isCoinReceive = false;
        }
    }
}