using UnityEngine;
using UnityEngine.UI;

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
        MyTools.DoTweenTo(ori, tar, 2.5f, (float v) =>
        {
            OriPower.text = ((int)v).ToString();
        }, delegate
        {
            ori = tar;
            OriPower.text = ori.ToString();
            PlayerPrefs.SetInt("OriPower", tar);
            TimeManager.DelayCallBack(1.5f, delegate { gameObject.SetActive(false); });
        });
    }
}
