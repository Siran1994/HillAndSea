using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BookPanel : MonoBehaviour
{
    [Header("碎片列表")]
    public Toggle[] ClipBtns;

    [Header("碎片视图")]
    public ScrollRect ClipView;

    [Header("碎片模版")]
    public GameObject clipGo;

    [Header("角色信息")]
    public Text RoleName;
    public Image RoleQuality;
    public Image RoleMask;
    public Sprite[] qualitys;
    public GameObject[] starList;

    [Header("角色属性")]
    public Text RoleHp;
    public Text RoleAtk;
    public Text RoleDef;
    public Text RoleSpeed;

    [Header("角色技能")]
    public GameObject Skill;
    public Image SkillIcon;
    public Text SkillName;
    public Text SkillDesc;

    [Header("角色展示")]
    public GameObject RoleModel;
    public Transform ModelNode;

    [Header("获取和出战")]
    public Button FightBtn;
    public Button AdGetBtn;
    public Button CoinGetBtn;
    public GameObject AdIcon,ProgressBg;
    public Text AdGetBtnTxt;
    public Text CoinGetBtnTxt;
    public Image progress;
    public Text progressTxt;

    [Header("角色解锁面板")]
    public RoleUnLockPanel roleUnLockPanel;
    public Button CloseBtn;
    public GameObject RedPoint;

    List<GameObject> clipList = new List<GameObject>();
    MonsterPool TmpmonsterPool;
    GameObject LastGo;
    string currentClipName;
    int currentIndex;
    Sprite currentMask;
    int currentHp, currentAtk, currentDef;

    // 第一次教学的时候不弹插屏
    private static bool firstTime = true;
    
    void Start()
    {
        RedPoint.SetActive(false);
        //界面关闭
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
            PlayerCtrl.Instance.isGod = false;
        });
        //金币获取
        CoinGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(28);
            var price = int.Parse(CoinGetBtnTxt.text);
            if (LevelMgr.Instance.playerTable.coin >= price && price != 0)
            {
                if (currentClipName != null)
                {
                    Messenger.Broadcast("UpdateCoin", -int.Parse(CoinGetBtnTxt.text));
                    DataManager.Instance.eggTable.SetClipCount(currentClipName, 1);
                    UpdateClipCount();
                }                
            }
            else
            {
                TipManager.Instance.ShowPopup("金币不足?", "当前金币不足,是否观看视频解锁当前碎片?", delegate
                {
                    VideoManager.getInstance().showVideo(() =>
                    {
                        DataManager.Instance.eggTable.SetClipCount(currentClipName, 10);
                        UpdateClipCount();
                    });
                });
            }
        });

        //视频获取
        AdGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            if (currentClipName != null)
            {
                if (AdGetBtnTxt.text == "解锁")//解锁
                {
                    //巨蝎解锁任务
                    if (currentClipName == "巨蝎")
                        TaskSystem.Instance.CheckTask(1004, 4);

                    PlayerPrefs.SetInt(currentClipName + "UnLocked", 1);
                    var MaxCount = DataManager.Instance.eggTable.GetClipMaxCountByName(currentClipName);
                    DataManager.Instance.eggTable.SetClipCount(currentClipName, -MaxCount);//扣除碎片

                    FightBtn.gameObject.SetActive(true);
                    AdGetBtn.gameObject.SetActive(false);
                    CoinGetBtn.gameObject.SetActive(false);
                    ProgressBg.gameObject.SetActive(false);

                    RoleMask.gameObject.SetActive(false);
                    RoleModel.gameObject.SetActive(true);
                    //播放异兽解锁弹窗
                    roleUnLockPanel.gameObject.SetActive(true);
                    roleUnLockPanel.ShowInfo(TmpmonsterPool, currentClipName);
                    transform.Find("ClipView/Viewport/Content/" + currentClipName).gameObject.GetComponent<Clip>().ShowMask();
                }
                else
                {
                    VideoManager.getInstance().showVideo(() =>
                    {
                        DataManager.Instance.eggTable.SetClipCount(currentClipName, 10);
                        UpdateClipCount();
                    });
                }
            }
            RedPoint.SetActive(false);
           
        });   
        //出战
        FightBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
            {
                gameObject.SetActive(false);
                PlayerPrefs.SetInt("OriPower", (int)(LevelMgr.Instance.playerTable.maxHp * 0.7f + LevelMgr.Instance.playerTable.atkValue * 0.9f + LevelMgr.Instance.playerTable.def * 1));
                var data = LevelMgr.Instance.playerTable.GetLvDataByMonsterId(LevelMgr.Instance.playerTable.lv);
                currentHp = data.hp;
                currentAtk = data.atk;
                currentDef = data.def;
                LevelMgr.Instance.playerTable.hp -= currentHp;
                LevelMgr.Instance.playerTable.atkValue -= currentAtk;
                LevelMgr.Instance.playerTable.def -= currentDef;
                LevelMgr.Instance.playerTable.maxHp -= currentHp;

                LevelMgr.Instance.playerTable.stateType = TmpmonsterPool.stateType;               

                Messenger.Broadcast("ChangeModel", currentIndex);//角色出战               

                RedPoint.SetActive(false);

                if (LevelMgr.Instance.playerTable.stateType != StateType.幼兽)
                    GameManager.Instance.btnGroups.SkillSelectBtn.gameObject.SetActive(true);
                else
                    GameManager.Instance.btnGroups.SkillSelectBtn.gameObject.SetActive(false);
            });
            PlayerCtrl.Instance.isGod = false;            
        });
        for (int i = 0; i < ClipBtns.Length; i++)
        {
            ClipBtns[i].onValueChanged.AddListener(OnChoose);
        }              

        Messenger.AddListener("CurrentClip", (string clipName) =>
         {
             for (int i = 0; i < clipList.Count; i++)
             {
                 if (clipList[i].name.Equals(clipName))
                 {
                     SetRoleInfo(TmpmonsterPool, i);
                 }
             }
             currentClipName = clipName;
             var info = DataManager.Instance.eggTable.GetClipInfoByName(currentClipName);
             CoinGetBtnTxt.text = ((int)(info.GetPrice(info.monsterId) * 1.5f)).ToString();
         });

        ShowClipList(0);

        //新手引导部分
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
        {
            FindCilpByName("巨蝎");
            RoleMask.sprite= LevelMgr.Instance.playerTable.H_Pool.Monsters[6].Mask;
            TimeManager.Instance.DelayCallBack(0.5f, delegate
             {
                 Messenger.Broadcast("EnterUserGuide", AdGetBtn, true);
             });            
        }
    }

    public void FindCilpByName(string name)//快速定位
    {
        for (int i = 0; i < LevelMgr.Instance.playerTable.Y_Pool.Monsters.Length; i++)
        {
            if (LevelMgr.Instance.playerTable.Y_Pool.Monsters[i].monsterId.ToString() == name)
            {
                ClipBtns[0].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(LevelMgr.Instance.playerTable.Y_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < LevelMgr.Instance.playerTable.M_Pool.Monsters.Length; i++)
        {
            if (LevelMgr.Instance.playerTable.M_Pool.Monsters[i].monsterId.ToString() == name)
            {
                ClipBtns[1].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(LevelMgr.Instance.playerTable.M_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < LevelMgr.Instance.playerTable.H_Pool.Monsters.Length; i++)
        {
            if (LevelMgr.Instance.playerTable.H_Pool.Monsters[i].monsterId.ToString() == name)
            {
                ClipBtns[2].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(LevelMgr.Instance.playerTable.H_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < LevelMgr.Instance.playerTable.A_Pool.Monsters.Length; i++)
        {
            if (LevelMgr.Instance.playerTable.A_Pool.Monsters[i].monsterId.ToString() == name)
            {
                ClipBtns[3].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(LevelMgr.Instance.playerTable.A_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < LevelMgr.Instance.playerTable.S_Pool.Monsters.Length; i++)
        {
            if (LevelMgr.Instance.playerTable.S_Pool.Monsters[i].monsterId.ToString() == name)
            {
                ClipBtns[4].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(LevelMgr.Instance.playerTable.S_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < LevelMgr.Instance.playerTable.Z_Pool.Monsters.Length; i++)
        {
            if (LevelMgr.Instance.playerTable.Z_Pool.Monsters[i].monsterId.ToString() == name)
            {
                ClipBtns[5].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(LevelMgr.Instance.playerTable.Z_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }        
    }


    void OnChoose(bool isOn)
    {
        MusicManager.Instance.PlaySound(12);
        for (var i = 0; i < ClipBtns.Length; i++)
        {
            if (ClipBtns[i].isOn)
            {
                ShowClipList(i);               
            }
        }
    }

    private void OnEnable()
    {
        CheckPlayerState();
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);

        if (firstTime)
        {
            firstTime = false;
        }
        else
        {
            if (ADManager._instance.isNotTapTap)
            {
                ADManager._instance.showInsertDelay(0.6f, 21);
            }
        }
    }   

    void ShowClipList(int index)//展示异兽碎片列表
    {
        switch (index)
        {
            case 0: //幼兽               
                ShowClips(LevelMgr.Instance.playerTable.Y_Pool);
                TmpmonsterPool = LevelMgr.Instance.playerTable.Y_Pool;
                break;
            case 1: //猛兽
                ShowClips(LevelMgr.Instance.playerTable.M_Pool);
                TmpmonsterPool = LevelMgr.Instance.playerTable.M_Pool;
                break;
            case 2: //荒兽
                ShowClips(LevelMgr.Instance.playerTable.H_Pool);
                TmpmonsterPool = LevelMgr.Instance.playerTable.H_Pool;
                break;
            case 3: //幻兽
                ShowClips(LevelMgr.Instance.playerTable.A_Pool);
                TmpmonsterPool = LevelMgr.Instance.playerTable.A_Pool;
                break;
            case 4: //神兽
                ShowClips(LevelMgr.Instance.playerTable.S_Pool);
                TmpmonsterPool = LevelMgr.Instance.playerTable.S_Pool;
                break;
            case 5: //真灵                
                ShowClips(LevelMgr.Instance.playerTable.Z_Pool);
                TmpmonsterPool = LevelMgr.Instance.playerTable.Z_Pool;
                break;
        }
        ClipBtns[index].isOn = true;
        var info = DataManager.Instance.eggTable.GetClipInfoByName(currentClipName);
        CoinGetBtnTxt.text = ((int)(info.GetPrice(info.monsterId) * 1.5f)).ToString();
    }

    void ShowClips(MonsterPool monsterPool)//展示当前位阶异兽碎片列表
    {
        if (clipList.Count > 0)
        { 
            for (int i = clipList.Count - 1; i >= 0; i--)
            {
                Destroy(clipList[i]);
                clipList.Remove(clipList[i]);
            }           
        }
        ClipView.content.localPosition = new Vector3(ClipView.content.localPosition.x, 0, 0);
        for (int i = 0; i < monsterPool.Monsters.Length; i++)
        {
            var go = Instantiate(clipGo, ClipView.content);            
            go.name = monsterPool.Monsters[i].monsterId.ToString();
            go.SetActive(true);
            var clip = go.GetComponent<Clip>();           
            clip.clipIcon.sprite = monsterPool.Monsters[i].clipIcon;
            clip.clipBtn.group = ClipView.content.GetComponent<ToggleGroup>();            
            go.transform.localPosition = new Vector3(90, -i * 165, 0);
            ClipView.content.sizeDelta = new Vector2(0, monsterPool.Monsters.Length * 200);
            if (PlayerPrefs.GetInt(go.name + "UnLocked", 0) == 1)
                clip.mask.SetActive(false);
            else
                clip.mask.SetActive(true);
            clipList.Add(go);           
        }
       
        clipList[0].GetComponent<Clip>().clipBtn.isOn = true;
        SetRoleInfo(monsterPool);
    }

    void SetRoleInfo(MonsterPool monsterPool, int index = 0)//展示当前碎片信息
    {
        currentIndex = index;
        SetArmorType(monsterPool.Monsters[index].armorType);
        RoleDesc.SetStar(monsterPool.stateType, starList);
        SetModel(monsterPool.Monsters[index]);
        var clipName = monsterPool.Monsters[index].monsterId.ToString();
        RoleName.text = clipName;
        currentClipName = clipName;
        currentMask = monsterPool.Monsters[index].Mask;

        var data = LevelMgr.Instance.playerTable.GetLvDataByMonsterId(LevelMgr.Instance.playerTable.lv);
        RoleHp.text = data.hp.ToString();
        RoleAtk.text = data.atk.ToString();
        RoleDef.text = data.def.ToString();
        RoleSpeed.text = monsterPool.runSpeed.ToString();
        if (monsterPool.Monsters[index].skillType != SkillType.None)
        {
            Skill.SetActive(true);
            var skillInfo = DropManager.Instance.skillTable.GetSkillInfoById(monsterPool.Monsters[index].skillType);//技能信息

            SkillIcon.sprite = skillInfo.skillIcon;
            SkillName.text = skillInfo.skillType.ToString();
            SkillDesc.text = skillInfo.skillDesc;
        }
        else
            Skill.SetActive(false);

        UpdateClipCount();
    }

    private void UpdateClipCount()//更新碎片数量
    {
        var clipCount = DataManager.Instance.eggTable.GetClipCount(currentClipName);
        
        var MaxCount = DataManager.Instance.eggTable.GetClipMaxCountByName(currentClipName);

        if (PlayerPrefs.GetInt(currentClipName + "UnLocked", 0) == 0)
        {
            if (clipCount >= MaxCount)
            {
                AdIcon.gameObject.SetActive(false);
                AdGetBtnTxt.text = "解锁";
                CoinGetBtn.gameObject.SetActive(false);                
            }
            else
            {
                RoleMask.gameObject.SetActive(true);
                RoleMask.sprite = currentMask;//阴影遮罩
                RoleModel.gameObject.SetActive(false);
                RoleMask.SetNativeSize();
                AdIcon.gameObject.SetActive(true);
                AdGetBtnTxt.text = "免费获取";
                CoinGetBtn.gameObject.SetActive(true);
            }
            FightBtn.gameObject.SetActive(false);           
            AdGetBtn.gameObject.SetActive(true);
            ProgressBg.gameObject.SetActive(true);
            progress.fillAmount = (float)clipCount / MaxCount;
            progressTxt.text = clipCount + "/" + MaxCount;

        }
        else
        {
            RoleMask.gameObject.SetActive(false);
            RoleModel.gameObject.SetActive(true);
            FightBtn.gameObject.SetActive(true);
            CoinGetBtn.gameObject.SetActive(false);
            AdGetBtn.gameObject.SetActive(false);
            ProgressBg.gameObject.SetActive(false);
        }
    }
    void SetArmorType(ArmorType armorType)
    {
        switch (armorType)
        {
            case ArmorType.金:
                RoleQuality.sprite = qualitys[0];
                break;
            case ArmorType.木:
                RoleQuality.sprite = qualitys[1];
                break;
            case ArmorType.水:
                RoleQuality.sprite = qualitys[2];
                break;
            case ArmorType.火:
                RoleQuality.sprite = qualitys[3];
                break;
            case ArmorType.土:
                RoleQuality.sprite = qualitys[4];
                break;            
        }
    }
    void CheckPlayerState()//等级解锁
    {

        if (LevelMgr.Instance.playerTable.lv >= 1 && LevelMgr.Instance.playerTable.lv <= 10)
        {
            for (int i = 0; i < ClipBtns.Length; i++)
            {
                if (i < 2)
                    ClipBtns[i].gameObject.SetActive(true);
                else
                    ClipBtns[i].gameObject.SetActive(false);
            }
        }
        else if (LevelMgr.Instance.playerTable.lv >= 11 && LevelMgr.Instance.playerTable.lv <= 20)
        {
            for (int i = 0; i < ClipBtns.Length; i++)
            {
                if (i < 3)
                    ClipBtns[i].gameObject.SetActive(true);
                else
                    ClipBtns[i].gameObject.SetActive(false);
            }
        }
        else if (LevelMgr.Instance.playerTable.lv >= 21 && LevelMgr.Instance.playerTable.lv <= 30)
        {
            for (int i = 0; i < ClipBtns.Length; i++)
            {
                if (i < 4)
                    ClipBtns[i].gameObject.SetActive(true);
                else
                    ClipBtns[i].gameObject.SetActive(false);
            }
        }
        else if (LevelMgr.Instance.playerTable.lv >= 31 && LevelMgr.Instance.playerTable.lv <= 40)
        {
            for (int i = 0; i < ClipBtns.Length; i++)
            {
                if (i < 5)
                    ClipBtns[i].gameObject.SetActive(true);
                else
                    ClipBtns[i].gameObject.SetActive(false);
            }
        }
        else if (LevelMgr.Instance.playerTable.lv >= 41 && LevelMgr.Instance.playerTable.lv <= 50)
        {
            for (int i = 0; i < ClipBtns.Length; i++)
            {
                if (i < 6)
                    ClipBtns[i].gameObject.SetActive(true);
                else
                    ClipBtns[i].gameObject.SetActive(false);
            }
        }
        else if (LevelMgr.Instance.playerTable.lv >= 51)
        {
            for (int i = 0; i < ClipBtns.Length; i++)
            {
                if (i < 7)
                    ClipBtns[i].gameObject.SetActive(true);
                else
                    ClipBtns[i].gameObject.SetActive(false);
            }
        }       
    }
    void SetModel(MonsterData data)//模型展示
    {
        if (LastGo != null)
        {
            Destroy(LastGo);
            LastGo = null;
        }
        LastGo = Instantiate(data.prefab, ModelNode);
        LastGo.name = data.monsterId.ToString();
        LastGo.transform.localPosition = new Vector3(0, -4, 0);
        switch (data.monsterId)
        {
            case MonsterId.爪蛙:
                LastGo.transform.localScale = Vector3.one * 17.5f;
                LastGo.transform.localPosition = new Vector3(0.78f, -4f, 0);
                break;
            case MonsterId.耆鹿:
                LastGo.transform.localScale = Vector3.one * 4.23f;
                break;
            case MonsterId.寄居蟹:
                LastGo.transform.localScale = Vector3.one * 12f;
                break;
            case MonsterId.盘瓠:
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case MonsterId.渚象:
                LastGo.transform.localScale = Vector3.one * 4f;
                break;
            case MonsterId.鸡蛇兽:
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case MonsterId.猪刚鬣:
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case MonsterId.白鵺:
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case MonsterId.当康:
                LastGo.transform.localScale = Vector3.one * 9.5f;
                break;
            case MonsterId.举父:
                LastGo.transform.localScale = Vector3.one * 1.8f;
                break;
            case MonsterId.狡:              
            case MonsterId.讙:
                LastGo.transform.localScale = Vector3.one * 3.6f;
                break;
            case MonsterId.翼虎:
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case MonsterId.麒麟:
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case MonsterId.厉诡:
                LastGo.transform.localScale = Vector3.one * 2.8f;
                break;
            case MonsterId.恐蚁:
                LastGo.transform.localScale = Vector3.one * 2.3f;
                break;
            case MonsterId.猾褢:
                LastGo.transform.localScale = Vector3.one * 1.6f;
                break;
            case MonsterId.精卫:
                LastGo.transform.localScale = Vector3.one * 1.77f;
                break;
            case MonsterId.巨蝎:
                LastGo.transform.localScale = Vector3.one * 1.3f;
                break;
            case MonsterId.山蟹:
                LastGo.transform.localScale = Vector3.one * 2.2f;
                break;
            case MonsterId.白猿:
                LastGo.transform.localScale = Vector3.one * 1.55f;
                break;
            case MonsterId.合枳:
                LastGo.transform.localScale = Vector3.one * 2.1f;
                break;
            case MonsterId.豪蚣:
                LastGo.transform.localScale = Vector3.one * 3.3f;
                break;
            case MonsterId.怒熊:
                LastGo.transform.localScale = Vector3.one * 2f;
                break;
            case MonsterId.傲靥:
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -3f, 0);
                break;
            case MonsterId.蛊雕:
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case MonsterId.鳍牛:
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case MonsterId.朱厌:
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case MonsterId.炎龙:
                LastGo.transform.localScale = Vector3.one * 1.25f;
                break;
            case MonsterId.颙蟹:
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case MonsterId.金乌:
                LastGo.transform.localScale = Vector3.one * 4.8f;
                break;
            case MonsterId.白虎:
                LastGo.transform.localScale = Vector3.one * 2.4f;
                break;
            case MonsterId.玄武:
                LastGo.transform.localScale = Vector3.one * 2.2f;
                break;
            case MonsterId.奎木狼:
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case MonsterId.混沌:
                LastGo.transform.localScale = Vector3.one * 3.6f;
                break;
            case MonsterId.烛龙:
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case MonsterId.鼉神:
                LastGo.transform.localScale = Vector3.one * 1.8f;
                LastGo.transform.localPosition = new Vector3(.53f, -4f, 0);
                break;
            case MonsterId.朱雀:
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case MonsterId.青龙:
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case MonsterId.巨鲲:
                LastGo.transform.localScale = Vector3.one * 2.4f;
                LastGo.transform.localPosition = new Vector3(0, -1.5f, 0);
                break;
            case MonsterId.九尾狐:
                LastGo.transform.localScale = Vector3.one * 0.58f;
                break;
            case MonsterId.相柳:
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case MonsterId.刑天:
                LastGo.transform.localScale = Vector3.one * 0.45f;
                LastGo.transform.localPosition = new Vector3(0, -5f, 0);
                break;
            case MonsterId.穷奇:
                LastGo.transform.localScale = Vector3.one * 1.8f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case MonsterId.年兽:
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case MonsterId.不化骨:
                LastGo.transform.localScale = Vector3.one;
                LastGo.transform.localPosition = new Vector3(0, -5f, 0);
                break;            
        }         
    }    
}
