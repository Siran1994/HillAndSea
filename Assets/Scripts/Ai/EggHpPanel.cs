using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EggHpPanel : MonoBehaviour
{
    public Text Name;
    public Image hp;
    public Image hurt;
    void Start()
    {
        hurt.fillAmount = hp.fillAmount = 1f;
    }

    public void InitData(string name)
    {
        Name.text = name;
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
    void Update()
    {
        transform.rotation = Camera.main.transform.rotation;
    }
}
