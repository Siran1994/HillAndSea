using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PowerUpTips : MonoBehaviour
{
    public Text OriPower;
    public Text AddPower;
    public Image arraw;
    public Sprite[] sprites;

    public void ShowPowerChange(int ori,int tar)
    {
        gameObject.SetActive(true);
        var change = tar - ori;
        if (change >= 0)
            arraw.sprite = sprites[0];
        else
            arraw.sprite = sprites[1];
        AddPower.text = change.ToString();
        DOTween.To(() => ori, x => ori = x, tar, 2.5f)
            .OnUpdate(delegate
            {
                OriPower.text = ori.ToString();
            })
            .OnComplete(delegate
            {
                ori = tar;
                OriPower.text = ori.ToString();
                PlayerPrefs.SetInt("OriPower", tar);
                TimeManager.Instance.DelayCallBack(1.5f, delegate { gameObject.SetActive(false); });
            });

    }

}
