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
        LvAndName.text = string.Format("Lv{0} {1}", lv, name);
        switch (name)
        {
            case "巨蝎":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "领主·魔鏖巨蝎");
                break;
            case "血猿":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "领主·齐天巨猿");
                break;
            case "火龙":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "领主·炼狱魔龙");
                break;
            case "巨鲲":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "领主·噬月巨鲲");
                break;
            case "九尾":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "领主·九尾妖狐");
                break;
            case "刑天":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "领主·魔兵刑天");
                break;
            case "人参果树精":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "领主·不死菩提树");
                break;
            case "豪蚣":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "异虫·豪蚣");
                break;
            case "恐蚁":
                LvAndName.text = string.Format("Lv{0} {1}", lv, "异虫·恐蚁");
                break;
        }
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
    void LateUpdate()
    {
        if (LevelMgr.Instance.GameManagerGo.activeInHierarchy)
            transform.rotation = Camera.main.transform.rotation;
    }
}
