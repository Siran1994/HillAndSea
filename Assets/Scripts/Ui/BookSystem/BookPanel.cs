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
    public Transform ModelNode;

    [Header("»ñÈ¡ºÍ³öÕ½")]
    public Button FightBtn;
    public Button AdGetBtn;
    public Image progress;
    public Text progressTxt;

    public Button CloseBtn;    

    List<GameObject> clipList = new List<GameObject>();
    MonsterPool TmpmonsterPool;
    GameObject LastGo;
    string currentClipName;
    void Start()
    {
        CloseBtn.onClick.AddListener(delegate
        {
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
            PlayerCtrl.Instance.isGod = false;
        });

        FightBtn.onClick.AddListener(delegate
        {

            Messenger.Broadcast("ChangeModel");
        });

        AdGetBtn.onClick.AddListener(delegate
        {
            if (currentClipName != null)
            {
                EggTable.Instance.SetClipCount(currentClipName, 1);
                UpdateClipCount();
            }
        });

        for (int i = 0; i < ClipBtns.Length; i++)
        {
            ClipBtns[i].onValueChanged.AddListener(OnChoose);
        }

        ShowClipList(0);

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
             Debug.Log("×î´óÊýÁ¿ÊÇ" + EggTable.Instance.GetClipMaxCountByName(clipName));
         });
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
        ShowClipList(0);
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }  

    void ShowClipList(int index)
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
    }

    void ShowClips(MonsterPool monsterPool)
    {
        if (clipList.Count > 0)
        { 
            for (int i = clipList.Count - 1; i >= 0; i--)
            {
                Destroy(clipList[i]);
                clipList.Remove(clipList[i]);
            }           
        }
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

    void SetRoleInfo(MonsterPool monsterPool, int index = 0)
    {
        SetType(monsterPool.Monsters[index].monsterType);
        SetStar(monsterPool.stateType);
        SetModel(monsterPool.Monsters[index].prefab);
        var clipName = monsterPool.Monsters[index].name;
        RoleName.text = clipName;
        currentClipName = clipName;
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

    private void UpdateClipCount()
    {
        var clipCount = EggTable.Instance.GetClipCount(currentClipName);
        var MaxCount = EggTable.Instance.GetClipMaxCountByName(currentClipName);
        if (clipCount >= MaxCount)
        {
            FightBtn.gameObject.SetActive(true);
            AdGetBtn.gameObject.SetActive(false);
        }
        else
        {
            FightBtn.gameObject.SetActive(false);
            AdGetBtn.gameObject.SetActive(true);

            progress.fillAmount = clipCount / MaxCount;
            progressTxt.text = clipCount + "/" + MaxCount;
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
            case QualityType.Éñ»°:
                RoleQuality.sprite = qualitys[3];
                break;
            case QualityType.Ê·Ê«:
                RoleQuality.sprite = qualitys[2];
                break;
        }
    }

    void SetStar(StateType stateType)
    {
        switch (stateType)
        {
            case StateType.Ó×ÊÞ:
                ShowStar(1);
                break;
            case StateType.ÃÍÊÞ:
                ShowStar(2);
                break;
            case StateType.»ÄÊÞ:
                ShowStar(3);
                break;
            case StateType.»ÃÊÞ:
                ShowStar(4);
                break;
            case StateType.ÉñÊÞ:
                ShowStar(5);
                break;
            case StateType.ÕæÁé:
                ShowStar(6);
                break;           
        }
    }

    void ShowStar(int count)
    {
        for (int i = 0; i < starList.Length; i++)
        {
            starList[i].SetActive(false);
        }
        switch (count)
        {
            case 1:
                starList[0].SetActive(true);
                break;
            case 2:
                for (int i = 0; i < starList.Length - 4; i++)
                    starList[i].SetActive(true);
                break;
            case 3:
                for (int i = 0; i < starList.Length - 3; i++)
                    starList[i].SetActive(true);
                break;
            case 4:
                for (int i = 0; i < starList.Length - 2; i++)
                    starList[i].SetActive(true);
                break;
            case 5:
                for (int i = 0; i < starList.Length - 1; i++)
                    starList[i].SetActive(true);
                break;
            case 6:
                for (int i = 0; i < starList.Length; i++)
                    starList[i].SetActive(true);
                break;            
        }
    }

    void SetModel(GameObject go)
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
            case "»«Ñ‘ ":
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
                LastGo.transform.localScale = Vector3.one * 3.4f;
                break;
            case "ÖìÑá":
                LastGo.transform.localScale = Vector3.one * 1.7f;
                break;
            case "»ðÁú":
                LastGo.transform.localScale = Vector3.one * 1.55f;
                break;
            case "ïJÐ·":
                LastGo.transform.localScale = Vector3.one * 3.8f;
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
                LastGo.transform.localScale = Vector3.one * 3.1f;
                break;
            case "ÖìÈ¸":
                LastGo.transform.localScale = Vector3.one * 1.8f;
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
                LastGo.transform.localScale = Vector3.one * 0.4f;
                break;
        }       
    }    
}
