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
    public GameObject AdIcon;
    public Text AdGetBtnTxt;
    public Image progress;
    public Text progressTxt;

    [Header("角色解锁面板")]
    public RoleUnLockPanel roleUnLockPanel;
    public Button CloseBtn;    

    List<GameObject> clipList = new List<GameObject>();
    MonsterPool TmpmonsterPool;
    GameObject LastGo;
    string currentClipName;
    int currentIndex;
    Sprite currentMask;
    float lastHp, lastAtk, lastDef, lastHpRes;
    float nextHp, nextAtk, nextDef, nextHpRes;
    void Start()
    {
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
            PlayerCtrl.Instance.isGod = false;
        });
        AdGetBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);           
            if (currentClipName != null)
            {
                if (AdGetBtnTxt.text == "解锁")
                {
                    PlayerPrefs.SetInt(currentClipName + "UnLocked", 1);
                    var MaxCount = EggTable.Instance.GetClipMaxCountByName(currentClipName);
                    EggTable.Instance.SetClipCount(currentClipName, -MaxCount);//扣除碎片

                    FightBtn.gameObject.SetActive(true);
                    AdGetBtn.gameObject.SetActive(false);

                    RoleMask.gameObject.SetActive(false);
                    RoleModel.gameObject.SetActive(true);
                    //播放异兽解锁弹窗
                    roleUnLockPanel.gameObject.SetActive(true);
                    roleUnLockPanel.ShowInfo(TmpmonsterPool, currentClipName);
                }
                else
                {
                    EggTable.Instance.SetClipCount(currentClipName, 1);
                    UpdateClipCount();
                }               
            }
        });        
        FightBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate
            {
                gameObject.SetActive(false);
                PlayerTable.Instance.stateType = TmpmonsterPool.stateType;

                Messenger.Broadcast("ChangeModel", currentIndex);
                nextHp = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).hp;
                nextAtk = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).atkValue;
                nextDef = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).def;
                nextHpRes = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).hpReceiveRate;
                var str3 = "目标怪物血量" + nextHp + "\n" +
                         "目标怪物攻击" + nextAtk + "\n" +
                         "目标怪物防御" + nextDef + "\n" +
                         "目标怪物恢复" + nextHpRes + "\n";
                Debug.Log(str3);

                SetRoleProp();

                var str = "出战后血量" + PlayerTable.Instance.hp + "\n" +
                          "出战后攻击" + PlayerTable.Instance.atkValue + "\n" +
                          "出战后防御" + PlayerTable.Instance.def + "\n" +
                          "出战后恢复" + PlayerTable.Instance.hpReceiveRate + "\n";
                Debug.Log(str);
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
         });

        ShowClipList(0);        
    }

    public void FindCilpByName(string name)
    {
        for (int i = 0; i < PlayerTable.Instance.Y_Pool.Monsters.Length; i++)
        {
            if (PlayerTable.Instance.Y_Pool.Monsters[i].name.Equals(name))
            {
                ClipBtns[0].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(PlayerTable.Instance.Y_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < PlayerTable.Instance.M_Pool.Monsters.Length; i++)
        {
            if (PlayerTable.Instance.M_Pool.Monsters[i].name.Equals(name))
            {
                ClipBtns[1].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(PlayerTable.Instance.M_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < PlayerTable.Instance.H_Pool.Monsters.Length; i++)
        {
            if (PlayerTable.Instance.H_Pool.Monsters[i].name.Equals(name))
            {
                ClipBtns[2].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(PlayerTable.Instance.H_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < PlayerTable.Instance.A_Pool.Monsters.Length; i++)
        {
            if (PlayerTable.Instance.A_Pool.Monsters[i].name.Equals(name))
            {
                ClipBtns[3].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(PlayerTable.Instance.A_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < PlayerTable.Instance.S_Pool.Monsters.Length; i++)
        {
            if (PlayerTable.Instance.S_Pool.Monsters[i].name.Equals(name))
            {
                ClipBtns[4].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(PlayerTable.Instance.S_Pool, i);
                if (i > 5)
                    ClipView.content.localPosition = new Vector3(-90, 1000, 0);
                else
                    ClipView.content.localPosition = new Vector3(-90, 0, 0);
                return;
            }
        }
        for (int i = 0; i < PlayerTable.Instance.Z_Pool.Monsters.Length; i++)
        {
            if (PlayerTable.Instance.Z_Pool.Monsters[i].name.Equals(name))
            {
                ClipBtns[5].isOn = true;
                clipList[i].GetComponent<Clip>().clipBtn.isOn = true;
                SetRoleInfo(PlayerTable.Instance.Z_Pool, i);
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
        var str1 = "当前血量" + PlayerTable.Instance.hp + "\n" +
                    "当前攻击" + PlayerTable.Instance.atkValue + "\n" +
                    "当前防御" + PlayerTable.Instance.def + "\n" +
                    "当前恢复" + PlayerTable.Instance.hpReceiveRate + "\n";
        Debug.Log(str1);
        
        lastHp = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).hp;
        lastAtk = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).atkValue;
        lastDef = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).def;
        lastHpRes = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).hpReceiveRate;

        var str2 = "当前怪物血量" + lastHp + "\n" +
                     "当前怪物攻击" + lastAtk + "\n" +
                     "当前怪物防御" + lastDef + "\n" +
                     "当前怪物恢复" + lastHpRes + "\n";
        Debug.Log(str2);

        CheckPlayerState();
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }

    void SetRoleProp()//出战后设置玩家属性
    {
        PlayerTable.Instance.hp -= nextHp;
        PlayerTable.Instance.atkValue -= nextAtk;
        PlayerTable.Instance.def -= nextDef;
        PlayerTable.Instance.hpReceiveRate -= nextHpRes;

        PlayerTable.Instance.hp += nextHp - lastHp;
        PlayerTable.Instance.atkValue += nextAtk - lastAtk;
        PlayerTable.Instance.def += nextDef - lastDef;
        PlayerTable.Instance.hpReceiveRate += nextHpRes - lastHpRes;
    }

    void ShowClipList(int index)//展示异兽碎片列表
    {
        switch (index)
        {
            case 0: //幼兽               
                ShowClips(PlayerTable.Instance.Y_Pool);
                TmpmonsterPool = PlayerTable.Instance.Y_Pool;
                break;
            case 1: //猛兽
                ShowClips(PlayerTable.Instance.M_Pool);
                TmpmonsterPool = PlayerTable.Instance.M_Pool;
                break;
            case 2: //荒兽
                ShowClips(PlayerTable.Instance.H_Pool);
                TmpmonsterPool = PlayerTable.Instance.H_Pool;
                break;
            case 3: //幻兽
                ShowClips(PlayerTable.Instance.A_Pool);
                TmpmonsterPool = PlayerTable.Instance.A_Pool;
                break;
            case 4: //神兽
                ShowClips(PlayerTable.Instance.S_Pool);
                TmpmonsterPool = PlayerTable.Instance.S_Pool;
                break;
            case 5: //真灵                
                ShowClips(PlayerTable.Instance.Z_Pool);
                TmpmonsterPool = PlayerTable.Instance.Z_Pool;
                break;
        }
        ClipBtns[index].isOn = true;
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
            go.name = monsterPool.Monsters[i].name;
            go.SetActive(true);
            var clip = go.GetComponent<Clip>();           
            clip.clipIcon.sprite = monsterPool.Monsters[i].clipIcon;
            clip.clipBtn.group = ClipView.content.GetComponent<ToggleGroup>();            
            go.transform.localPosition = new Vector3(90, -i * 165, 0);
            ClipView.content.sizeDelta = new Vector2(0, monsterPool.Monsters.Length * 200);
            clipList.Add(go);           
        }
       
        clipList[0].GetComponent<Clip>().clipBtn.isOn = true;
        SetRoleInfo(monsterPool);
    }

    void SetRoleInfo(MonsterPool monsterPool, int index = 0)//展示当前碎片信息
    {
        currentIndex = index;
       
        SetType(monsterPool.Monsters[index].monsterType);
        GameManager.Instance.gamePanel.SetStar(monsterPool.stateType, starList);
        SetModel(monsterPool.Monsters[index].prefab);
        var clipName = monsterPool.Monsters[index].name;
        RoleName.text = clipName;
        currentClipName = clipName;
        currentMask = monsterPool.Monsters[index].Mask;
        RoleHp.text = monsterPool.Monsters[index].hp.ToString();
        RoleAtk.text = monsterPool.Monsters[index].atkValue.ToString();
        RoleDef.text = monsterPool.Monsters[index].def.ToString();
        RoleSpeed.text = monsterPool.Monsters[index].runSpeed.ToString();
        if (monsterPool.Monsters[index].skill != null)
        {
            Skill.SetActive(true);
            SkillIcon.sprite = monsterPool.Monsters[index].skill.GetComponent<Skill>().SkillImg;
            SkillName.text = monsterPool.Monsters[index].skill.GetComponent<Skill>().SkillName;
            SkillDesc.text = monsterPool.Monsters[index].skillDesc;
        }
        else
            Skill.SetActive(false);

        UpdateClipCount();
    }

    private void UpdateClipCount()//更新碎片数量
    {
        var clipCount = EggTable.Instance.GetClipCount(currentClipName);
        
        var MaxCount = EggTable.Instance.GetClipMaxCountByName(currentClipName);

        if (PlayerPrefs.GetInt(currentClipName + "UnLocked", 0) == 0)
        {
            if (clipCount >= MaxCount)
            {
                AdIcon.gameObject.SetActive(false);
                AdGetBtnTxt.text = "解锁";
            }
            else
            {
                RoleMask.gameObject.SetActive(true);
                RoleMask.sprite = currentMask;//阴影遮罩
                RoleModel.gameObject.SetActive(false);
                RoleMask.SetNativeSize();
                AdIcon.gameObject.SetActive(true);
                AdGetBtnTxt.text = "免费获取";
            }
            FightBtn.gameObject.SetActive(false);
            AdGetBtn.gameObject.SetActive(true);
            progress.fillAmount = clipCount / MaxCount;
            progressTxt.text = clipCount + "/" + MaxCount;

        }
        else
        {
            RoleMask.gameObject.SetActive(false);
            RoleModel.gameObject.SetActive(true);
            FightBtn.gameObject.SetActive(true);
            AdGetBtn.gameObject.SetActive(false);
        }
    }

    void SetType(QualityType qualityType)
    {
        switch (qualityType)
        {
            case QualityType.普通:
                RoleQuality.sprite = qualitys[0];
                break;
            case QualityType.稀有:
                RoleQuality.sprite = qualitys[1];
                break;           
            case QualityType.史诗:
                RoleQuality.sprite = qualitys[2];
                break;
            case QualityType.神话:
                RoleQuality.sprite = qualitys[3];
                break;
        }
    }

    void CheckPlayerState()
    {
        switch (PlayerTable.Instance.stateType)
        {
            case StateType.幼兽:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 2)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.猛兽:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 3)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.荒兽:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 4)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.幻兽:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 5)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.神兽:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 6)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.真灵:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 7)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;            
        }
    }
    void SetModel(GameObject go)//模型展示
    {
        if (LastGo != null)
        {
            Destroy(LastGo);
            LastGo = null;
        }
        LastGo = Instantiate(go, ModelNode);
        LastGo.name = go.name;
        LastGo.transform.localPosition = new Vector3(0, -4, 0);
        switch (LastGo.name)
        {
            case "爪蛙":
                LastGo.transform.localScale = Vector3.one * 17.5f;
                LastGo.transform.localPosition = new Vector3(0.78f, -4f, 0);
                break;
            case "仙羊":
                LastGo.transform.localScale = Vector3.one * 4.23f;
                break;
            case "巨甲虫":
                LastGo.transform.localScale = Vector3.one * 4f;
                break;
            case "寄居蟹":
                LastGo.transform.localScale = Vector3.one * 12f;
                break;
            case "盘瓠":
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case "鸡蛇兽":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "猪刚鬣":
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case "白鵺":
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case "当康":
                LastGo.transform.localScale = Vector3.one * 9.5f;
                break;
            case "举父":
                LastGo.transform.localScale = Vector3.one * 1.8f;
                break;
            case "狡":
                LastGo.transform.localScale = Vector3.one * 3.6f;
                break;
            case "讙":
                LastGo.transform.localScale = Vector3.one * 3.6f;
                break;
            case "翼虎":
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case "麒麟":
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case "厉诡":
                LastGo.transform.localScale = Vector3.one * 2.8f;
                break;
            case "恐蚁":
                LastGo.transform.localScale = Vector3.one * 2.3f;
                break;
            case "猾褢":
                LastGo.transform.localScale = Vector3.one * 1.6f;
                break;
            case "精卫":
                LastGo.transform.localScale = Vector3.one * 1.77f;
                break;
            case "巨蝎":
                LastGo.transform.localScale = Vector3.one * 1.3f;
                break;
            case "螃蟹":
                LastGo.transform.localScale = Vector3.one * 2.2f;
                break;
            case "白猿":
                LastGo.transform.localScale = Vector3.one * 1.55f;
                break;
            case "合枳":
                LastGo.transform.localScale = Vector3.one * 2.1f;
                break;
            case "豪蚣":
                LastGo.transform.localScale = Vector3.one * 3.3f;
                break;
            case "怒熊":
                LastGo.transform.localScale = Vector3.one * 2f;
                break;
            case "蛊雕":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "鳍牛":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "朱厌":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case "火龙":
                LastGo.transform.localScale = Vector3.one * 1.25f;
                break;
            case "颙蟹":
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case "金乌":
                LastGo.transform.localScale = Vector3.one * 4.8f;
                break;
            case "白虎":
                LastGo.transform.localScale = Vector3.one * 2.4f;
                break;
            case "玄武":
                LastGo.transform.localScale = Vector3.one * 2.2f;
                break;
            case "混沌":
                LastGo.transform.localScale = Vector3.one * 3.6f;
                break;
            case "烛龙":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "朱雀":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case "青龙":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "巨鲲":
                LastGo.transform.localScale = Vector3.one * 2.4f;
                LastGo.transform.localPosition = new Vector3(0, -1.5f, 0);
                break;
            case "九尾狐":
                LastGo.transform.localScale = Vector3.one * 0.58f;
                break;
            case "相柳":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case "刑天":
                LastGo.transform.localScale = Vector3.one * 0.45f;
                LastGo.transform.localPosition = new Vector3(0, -5f, 0);
                break;
            case "傲靥":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -3f, 0);
                break;
            case "奎木狼":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case "鼉神":
                LastGo.transform.localScale = Vector3.one * 1.8f;
                LastGo.transform.localPosition = new Vector3(.53f, -4f, 0);
                break;
            case "穷奇":
                LastGo.transform.localScale = Vector3.one * 1.8f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case "年兽":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case "不化骨":
                LastGo.transform.localScale = Vector3.one;
                LastGo.transform.localPosition = new Vector3(0, -5f, 0);
                break;
        }       
    }    
}
