using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class BookPanel : MonoBehaviour
{
    [Header("ËéÆ¬ÁÐ±í")]
    public Toggle[] ClipBtns;

    [Header("ËéÆ¬ÊÓÍ¼")]
    public ScrollRect ClipView;

    [Header("ËéÆ¬Ä£°æ")]
    public GameObject clipGo;

    [Header("½ÇÉ«ÐÅÏ¢")]
    public Text RoleName;
    public Image RoleQuality;
    public Image RoleMask;
    public Sprite[] qualitys;
    public GameObject[] starList;

    [Header("½ÇÉ«ÊôÐÔ")]
    public Text RoleHp;
    public Text RoleAtk;
    public Text RoleDef;
    public Text RoleSpeed;

    [Header("½ÇÉ«¼¼ÄÜ")]
    public GameObject Skill;
    public Image SkillIcon;
    public Text SkillName;
    public Text SkillDesc;

    [Header("½ÇÉ«Õ¹Ê¾")]
    public GameObject RoleModel;
    public Transform ModelNode;

    [Header("»ñÈ¡ºÍ³öÕ½")]
    public Button FightBtn;
    public Button AdGetBtn;
    public GameObject AdIcon;
    public Text AdGetBtnTxt;
    public Image progress;
    public Text progressTxt;

    [Header("½ÇÉ«½âËøÃæ°å")]
    public RoleUnLockPanel roleUnLockPanel;
    public Button CloseBtn;    

    List<GameObject> clipList = new List<GameObject>();
    MonsterPool TmpmonsterPool;
    GameObject LastGo;
    string currentClipName;
    int currentIndex;
    Sprite currentMask;
    int currentHp, currentAtk, currentDef;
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
                if (AdGetBtnTxt.text == "½âËø")
                {
                    PlayerPrefs.SetInt(currentClipName + "UnLocked", 1);
                    var MaxCount = EggTable.Instance.GetClipMaxCountByName(currentClipName);
                    EggTable.Instance.SetClipCount(currentClipName, -MaxCount);//¿Û³ýËéÆ¬

                    FightBtn.gameObject.SetActive(true);
                    AdGetBtn.gameObject.SetActive(false);

                    RoleMask.gameObject.SetActive(false);
                    RoleModel.gameObject.SetActive(true);
                    //²¥·ÅÒìÊÞ½âËøµ¯´°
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
                PlayerPrefs.SetInt("OriPower", (int)(PlayerTable.Instance.maxHp * 0.7f + PlayerTable.Instance.atkValue * 0.9f + PlayerTable.Instance.def * 1));             
                currentHp = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).hp;
                currentAtk = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).atkValue;
                currentDef = PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).def;
                PlayerTable.Instance.hp -= currentHp;
                PlayerTable.Instance.atkValue -= currentAtk;
                PlayerTable.Instance.def -= currentDef;
                PlayerTable.Instance.maxHp -= currentHp;

                PlayerTable.Instance.stateType = TmpmonsterPool.stateType;

                Messenger.Broadcast("ChangeModel", currentIndex);//½ÇÉ«³öÕ½ 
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

        //ÐÂÊÖÒýµ¼²¿·Ö
        if (PlayerPrefs.GetInt("EnterUserGuide", 0) == 0)
        {
            FindCilpByName("¾ÞÐ«");
            RoleMask.sprite= PlayerTable.Instance.H_Pool.Monsters[6].Mask;
            TimeManager.DelayCallBack(0.5f, delegate
             {
                 Messenger.Broadcast("EnterUserGuide", AdGetBtn, true);
             });            
        }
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
        CheckPlayerState();
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }   

    void ShowClipList(int index)//Õ¹Ê¾ÒìÊÞËéÆ¬ÁÐ±í
    {
        switch (index)
        {
            case 0: //Ó×ÊÞ               
                ShowClips(PlayerTable.Instance.Y_Pool);
                TmpmonsterPool = PlayerTable.Instance.Y_Pool;
                break;
            case 1: //ÃÍÊÞ
                ShowClips(PlayerTable.Instance.M_Pool);
                TmpmonsterPool = PlayerTable.Instance.M_Pool;
                break;
            case 2: //»ÄÊÞ
                ShowClips(PlayerTable.Instance.H_Pool);
                TmpmonsterPool = PlayerTable.Instance.H_Pool;
                break;
            case 3: //»ÃÊÞ
                ShowClips(PlayerTable.Instance.A_Pool);
                TmpmonsterPool = PlayerTable.Instance.A_Pool;
                break;
            case 4: //ÉñÊÞ
                ShowClips(PlayerTable.Instance.S_Pool);
                TmpmonsterPool = PlayerTable.Instance.S_Pool;
                break;
            case 5: //ÕæÁé                
                ShowClips(PlayerTable.Instance.Z_Pool);
                TmpmonsterPool = PlayerTable.Instance.Z_Pool;
                break;
        }
        ClipBtns[index].isOn = true;
    }

    void ShowClips(MonsterPool monsterPool)//Õ¹Ê¾µ±Ç°Î»½×ÒìÊÞËéÆ¬ÁÐ±í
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

    void SetRoleInfo(MonsterPool monsterPool, int index = 0)//Õ¹Ê¾µ±Ç°ËéÆ¬ÐÅÏ¢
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

    private void UpdateClipCount()//¸üÐÂËéÆ¬ÊýÁ¿
    {
        var clipCount = EggTable.Instance.GetClipCount(currentClipName);
        
        var MaxCount = EggTable.Instance.GetClipMaxCountByName(currentClipName);

        if (PlayerPrefs.GetInt(currentClipName + "UnLocked", 0) == 0)
        {
            if (clipCount >= MaxCount)
            {
                AdIcon.gameObject.SetActive(false);
                AdGetBtnTxt.text = "½âËø";
            }
            else
            {
                RoleMask.gameObject.SetActive(true);
                RoleMask.sprite = currentMask;//ÒõÓ°ÕÚÕÖ
                RoleModel.gameObject.SetActive(false);
                RoleMask.SetNativeSize();
                AdIcon.gameObject.SetActive(true);
                AdGetBtnTxt.text = "Ãâ·Ñ»ñÈ¡";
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
            case QualityType.ÆÕÍ¨:
                RoleQuality.sprite = qualitys[0];
                break;
            case QualityType.Ï¡ÓÐ:
                RoleQuality.sprite = qualitys[1];
                break;           
            case QualityType.Ê·Ê«:
                RoleQuality.sprite = qualitys[2];
                break;
            case QualityType.Éñ»°:
                RoleQuality.sprite = qualitys[3];
                break;
        }
    }

    void CheckPlayerState()
    {
        switch (PlayerTable.Instance.stateType)
        {
            case StateType.Ó×ÊÞ:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 2)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.ÃÍÊÞ:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 3)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.»ÄÊÞ:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 4)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.»ÃÊÞ:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 5)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.ÉñÊÞ:
                for (int i = 0; i < ClipBtns.Length; i++)
                {
                    if (i < 6)
                        ClipBtns[i].gameObject.SetActive(true);
                    else
                        ClipBtns[i].gameObject.SetActive(false);
                }
                break;
            case StateType.ÕæÁé:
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
    void SetModel(GameObject go)//Ä£ÐÍÕ¹Ê¾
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
            case "×¦ÍÜ":
                LastGo.transform.localScale = Vector3.one * 17.5f;
                LastGo.transform.localPosition = new Vector3(0.78f, -4f, 0);
                break;
            case "ÏÉÑò":
                LastGo.transform.localScale = Vector3.one * 4.23f;
                break;
            case "¾Þ¼×³æ":
                LastGo.transform.localScale = Vector3.one * 4f;
                break;
            case "¼Ä¾ÓÐ·":
                LastGo.transform.localScale = Vector3.one * 12f;
                break;
            case "ÅÌð­":
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case "¼¦ÉßÊÞ":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "Öí¸Õ÷à":
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case "°×ùw":
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case "µ±¿µ":
                LastGo.transform.localScale = Vector3.one * 9.5f;
                break;
            case "¾Ù¸¸":
                LastGo.transform.localScale = Vector3.one * 1.8f;
                break;
            case "½Æ":
                LastGo.transform.localScale = Vector3.one * 3.6f;
                break;
            case "×’":
                LastGo.transform.localScale = Vector3.one * 3.6f;
                break;
            case "Òí»¢":
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case "÷è÷ë":
                LastGo.transform.localScale = Vector3.one * 3.5f;
                break;
            case "À÷¹î":
                LastGo.transform.localScale = Vector3.one * 2.8f;
                break;
            case "¿ÖÒÏ":
                LastGo.transform.localScale = Vector3.one * 2.3f;
                break;
            case "»«Ñ‘":
                LastGo.transform.localScale = Vector3.one * 1.6f;
                break;
            case "¾«ÎÀ":
                LastGo.transform.localScale = Vector3.one * 1.77f;
                break;
            case "¾ÞÐ«":
                LastGo.transform.localScale = Vector3.one * 1.3f;
                break;
            case "ó¦Ð·":
                LastGo.transform.localScale = Vector3.one * 2.2f;
                break;
            case "°×Ô³":
                LastGo.transform.localScale = Vector3.one * 1.55f;
                break;
            case "ºÏè×":
                LastGo.transform.localScale = Vector3.one * 2.1f;
                break;
            case "ºÀò¼":
                LastGo.transform.localScale = Vector3.one * 3.3f;
                break;
            case "Å­ÐÜ":
                LastGo.transform.localScale = Vector3.one * 2f;
                break;
            case "¹Æµñ":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "÷¢Å£":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "ÖìÑá":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case "»ðÁú":
                LastGo.transform.localScale = Vector3.one * 1.25f;
                break;
            case "ïJÐ·":
                LastGo.transform.localScale = Vector3.one * 3f;
                break;
            case "½ðÎÚ":
                LastGo.transform.localScale = Vector3.one * 4.8f;
                break;
            case "°×»¢":
                LastGo.transform.localScale = Vector3.one * 2.4f;
                break;
            case "ÐþÎä":
                LastGo.transform.localScale = Vector3.one * 2.2f;
                break;
            case "»ìãç":
                LastGo.transform.localScale = Vector3.one * 3.6f;
                break;
            case "ÖòÁú":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "ÖìÈ¸":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case "ÇàÁú":
                LastGo.transform.localScale = Vector3.one * 2.5f;
                break;
            case "¾Þöï":
                LastGo.transform.localScale = Vector3.one * 2.4f;
                LastGo.transform.localPosition = new Vector3(0, -1.5f, 0);
                break;
            case "¾ÅÎ²ºü":
                LastGo.transform.localScale = Vector3.one * 0.58f;
                break;
            case "ÏàÁø":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                break;
            case "ÐÌÌì":
                LastGo.transform.localScale = Vector3.one * 0.45f;
                LastGo.transform.localPosition = new Vector3(0, -5f, 0);
                break;
            case "°ÁØÌ":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -3f, 0);
                break;
            case "¿üÄ¾ÀÇ":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case "üƒÉñ":
                LastGo.transform.localScale = Vector3.one * 1.8f;
                LastGo.transform.localPosition = new Vector3(.53f, -4f, 0);
                break;
            case "ÇîÆæ":
                LastGo.transform.localScale = Vector3.one * 1.8f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case "ÄêÊÞ":
                LastGo.transform.localScale = Vector3.one * 1.5f;
                LastGo.transform.localPosition = new Vector3(0, -4f, 0);
                break;
            case "²»»¯¹Ç":
                LastGo.transform.localScale = Vector3.one;
                LastGo.transform.localPosition = new Vector3(0, -5f, 0);
                break;
        }       
    }    
}
