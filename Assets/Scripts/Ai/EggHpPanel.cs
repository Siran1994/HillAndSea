using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class EggHpPanel : MonoBehaviour
{
    public Text Name;
    public Image hpProgress;    
    public bool isHand = false;
    public Material material;
    void Start()
    {
        if (isHand)
        {
            hpProgress.fillAmount = (float)PlayerPrefs.GetInt("DragonFootCount", DataManager.Instance.otherSetting.DragonFootCount) / DataManager.Instance.otherSetting.DragonFootCount;
            material.SetFloat("PerSplitWidth", 10);
        }           
        else
        {
            hpProgress.fillAmount = 1f;
            material.SetFloat("PerSplitWidth", 24.85f);
        }            
    }

    public void InitData(string name)
    {
        Name.text = name;
    }
    public void ShowEnemyInfo(float hp)
    {
        if (!gameObject.activeInHierarchy)
            gameObject.SetActive(true);
        hpProgress.fillAmount = hp;        
        if (hpProgress.fillAmount <= 0)
            gameObject.SetActive(false);
    }
    void Update()
    {
        transform.rotation = Camera.main.transform.rotation;
    }
}
