using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    [Header("玩家属性")]
    public Image hpProgress;
    public Image expProgress;
    public Text hpText;
    public Text expText;
    public Text nameText;
    public Text lvText;

    [Header("怪物属性")]
    public GameObject MonsterInfoObj;
    public Image MonsterHeadIcon;
    public Image MonsterHPProgress;
    public Text MonsterName;    

    public Animation hitAnim;   

    public void Awake()
    {
        MonsterInfoObj.SetActive(false);        
    }

    private void Start()
    {
        InitData();
        Messenger.AddListener("ShowHitImgAni", delegate { hitAnim.Play("hit_img_anim");});
        Messenger.AddListener("UpdatePlayerInfo", () => { UpdatePlayerInfo(); });
        Messenger.AddListener("UpdateEnemyInfo", () => { UpdatePlayerInfo(); });
    }

    void InitData()
    {
        nameText.text = PlayerCtrl.Instance.currentPlayerData.name;
        lvText.text = PlayerCtrl.Instance.currentPlayerData.lv.ToString();
        hpProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.hp / PlayerCtrl.Instance.currentPlayerData.maxHp;
        expProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.exp / 1000;
        hpText.text = PlayerCtrl.Instance.currentPlayerData.hp + "/" + PlayerCtrl.Instance.currentPlayerData.maxHp;
        expText.text = PlayerCtrl.Instance.currentPlayerData.exp + "/" + 1000;
    }
   
    private void UpdatePlayerInfo()
    {        
        hpProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.hp / PlayerCtrl.Instance.currentPlayerData.maxHp;
        expProgress.fillAmount = PlayerCtrl.Instance.currentPlayerData.exp / 1000;
        hpText.text = PlayerCtrl.Instance.currentPlayerData.hp + "/" + PlayerCtrl.Instance.currentPlayerData.maxHp;
        expText.text = PlayerCtrl.Instance.currentPlayerData.exp + "/" + 1000;
    }
    
}
