using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HeadHPPanel : MonoBehaviour
{    
    public Text LvAndName;
    public Image hp;
    public Image hurt;
    private void Start()
    {      
        gameObject.SetActive(false);
        hurt.fillAmount = hp.fillAmount = 1f;      
    }
    public void InitData(int lv, string name)
    {
        if (lv == 0)
            LvAndName.text = name;
        else
            LvAndName.text = string.Format("Lv{0} {1}", lv, name);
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
    bool isDised = false;
    private void OnEnable()
    {
        isDised = false;
    }
    private void OnDisable()
    {
        isDised = true;
    }
    private void OnDestroy()
    {
        isDised = true;
    }
    void Update()
    {
        if (isDised == false)
            transform.rotation = Camera.main.transform.rotation;
    }
}
