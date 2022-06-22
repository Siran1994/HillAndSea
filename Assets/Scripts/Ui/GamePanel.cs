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

        InitView();
    }

    private void Start()
    {       
        Messenger.AddListener("ShowHitImgAni", delegate { ShowHintImageAnim(); });
        Messenger.AddListener("UpdatePlayerInfo", (PlayerType playerType) => { UpdatePlayerInfo(playerType); });
        Messenger.AddListener("ShowEnemyInfo", (string name,int hp,Sprite headIcon)=> 
        {
            MonsterInfoObj.SetActive(true);
            MonsterName.text = name;
            MonsterHPProgress.fillAmount = hp;
            MonsterHeadIcon.sprite = headIcon;
        });
        Messenger.AddListener("HideEnemyInfo", (bool isShow)=> { MonsterInfoObj.SetActive(isShow); });

        Messenger.AddListener("UpdateEnemyInfo", (float hp,float maxHp) =>
        {           
            MonsterHPProgress.fillAmount = hp/ maxHp;            
        });
    }

    public void InitView()
    {
        UpdatePlayerInfo(PlayerType.小红);   
        
    }
    private void UpdatePlayerInfo(PlayerType playerType)
    {
        nameText.text = PlayerData.Instance.GetPlayerInfo(playerType).name;
        lvText.text = PlayerData.Instance.GetPlayerInfo(playerType).lv.ToString();
        float hp = (float)PlayerData.Instance.GetPlayerInfo(playerType).hp / PlayerData.Instance.GetPlayerInfo(playerType).maxHp;
        float exp = (float)PlayerData.Instance.GetPlayerInfo(playerType).exp / 100;
        hpProgress.fillAmount = hp;
        expProgress.fillAmount = exp;
        hpText.text = PlayerData.Instance.GetPlayerInfo(playerType).hp + "/" + PlayerData.Instance.GetPlayerInfo(playerType).maxHp;
        expText.text = PlayerData.Instance.GetPlayerInfo(playerType).exp + "/" + 100;        

    }

    private void ShowHintImageAnim()
    {
        hitAnim.Play("hit_img_anim");
    }

  
}
