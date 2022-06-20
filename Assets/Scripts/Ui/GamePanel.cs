using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : MonoBehaviour
{
    [Header("玩家属性")]
    public Transform hpProgress;
    public Transform expProgress;
    public Text nameText;
    public Text lvText;

    [Header("怪物属性")]
    public GameObject MonsterInfoObj;
    public Image MonsterHeadIcon;
    public Image MonsterHPProgress;
    public Text MonsterName;

    float width;
    int tempHpValue; //临时的  判断重复进入刷新
    int tempExpValue;
   

    public Animation hitAnim;
   

    public void Awake()
    {      
        width = hpProgress.Find("value").GetComponent<RectTransform>().rect.width;

        MonsterInfoObj.SetActive(false);
    }

    private void Start()
    {
        InitView();
        Messenger.AddListener("ShowHitImgAni", delegate { ShowHintImageAnim(); });
        Messenger.AddListener("UpdatePlayerProperty", delegate { UpdatePlayerProperty(); });
        Messenger.AddListener("ShowEnemyInfo", (string name,int hp,Sprite headIcon)=> 
        {
            MonsterInfoObj.SetActive(true);
            MonsterName.text = name;
            MonsterHPProgress.fillAmount = hp;
            MonsterHeadIcon.sprite = headIcon;
        });
        Messenger.AddListener("UpdateEnemyInfo", (bool isShow)=> { MonsterInfoObj.SetActive(isShow); });
    }

    public void InitView()
    {
        UpdatePlayerProperty();   
        
    }
    private void UpdatePlayerProperty()
    {
        float hpWidth = Mathf.Round(width * ((float)PlayerCtrl.Instance.currentPlayerData.hp / PlayerCtrl.Instance.currentPlayerData.maxHp));
        float expWidth = Mathf.Round(width * ((float)PlayerCtrl.Instance.currentPlayerData.exp / 100));       

        hpProgress.Find("value").GetComponent<RectTransform>().sizeDelta = new Vector2(hpWidth, hpProgress.Find("value").GetComponent<RectTransform>().rect.height);
        expProgress.Find("value").GetComponent<RectTransform>().sizeDelta = new Vector2(expWidth, expProgress.Find("value").GetComponent<RectTransform>().rect.height);
       

        hpProgress.Find("progress").GetComponent<Text>().text = PlayerCtrl.Instance.currentPlayerData.hp + "/" + PlayerCtrl.Instance.currentPlayerData.maxHp;
        expProgress.Find("progress").GetComponent<Text>().text = PlayerCtrl.Instance.currentPlayerData.exp + "/" + 100;        

        //生命值提示
        if (tempHpValue != PlayerCtrl.Instance.currentPlayerData.hp)
        {
            tempHpValue = PlayerCtrl.Instance.currentPlayerData.hp;
            if (PlayerCtrl.Instance.currentPlayerData.hp <= 20)
            {
                Transform property_value = hpProgress.Find("value");
                Transform property_hint_img = hpProgress.Find("property_hint_img");
                property_value.GetComponent<Animation>().Play("property_value_loop");
                property_hint_img.gameObject.SetActive(true);
            }
            else
            {
                Transform property_value = hpProgress.Find("value");
                Transform property_hint_img = hpProgress.Find("property_hint_img");
                property_hint_img.gameObject.SetActive(false);
                property_value.GetComponent<Animation>().Play("property_value_once");
            }
        }

        //经验提示
        if (tempExpValue != PlayerCtrl.Instance.currentPlayerData.exp)
        {
            tempExpValue = PlayerCtrl.Instance.currentPlayerData.exp;
            if (PlayerCtrl.Instance.currentPlayerData.exp <= 20)
            {               
                Transform property_value = expProgress.Find("value");
                Transform property_hint_img = expProgress.Find("property_hint_img");
                property_value.GetComponent<Animation>().Play("property_value_loop");
                property_hint_img.gameObject.SetActive(true);
            }
            else
            {
                Transform property_value = expProgress.Find("value");
                Transform property_hint_img = expProgress.Find("property_hint_img");
                property_hint_img.gameObject.SetActive(false);
                property_value.GetComponent<Animation>().Play("property_value_once");               
            }
        }

    }


    private void ShowHintImageAnim()
    {
        hitAnim.Play("hit_img_anim");
    }

  
}
