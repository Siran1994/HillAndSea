using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HeadHPPanel : MonoBehaviour
{    
    public Text LvAndName;
    public Image hp;
    public Image hurt;
    public Image HeadPortrait;


    private void Start()
    {
        this.gameObject.SetActive(false);
        hurt.fillAmount = hp.fillAmount = 1f;
    }
    public void InitData(int lv, string name,Sprite sprite)
    {
        LvAndName.text = string.Format("Lv{0} {1}", lv, name);
       // HeadPortrait.sprite = sprite;
    }   
    public void ShowEnemyInfo(float hp)
    {
        if (!gameObject.activeInHierarchy)
            gameObject.SetActive(true);       
        this.hp.fillAmount -= hp;
        if (hurt.fillAmount != this.hp.fillAmount)
            hurt.DOFillAmount(this.hp.fillAmount, 1f).SetEase(Ease.OutCubic);
        if (this.hp.fillAmount <= 0)
            gameObject.SetActive(false);
    }   
    
    private void HideHeadPanel()
    {
        gameObject.SetActive(false);
    }      
   
    void Update()
    {
        transform.rotation=Camera.main.transform.rotation;       
    }
}
