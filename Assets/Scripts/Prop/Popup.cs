using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.UI;

public class Popup : MonoBehaviour
{
    public Text Title;
    public Text Tips;
    public Button ConfirmBtn;
    public Button CloseBtn;

    private void Start()
    {
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f)
            .OnComplete(delegate { gameObject.SetActive(false); });
            PlayerCtrl.Instance.isGod = false;
        });
    }

    private void OnEnable()
    {
        MusicManager.Instance.PlaySound(29);
        PlayerCtrl.Instance.isGod = true;       
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }

    public void ShowPopup(string title,string tips, Action callBack)
    {
        gameObject.SetActive(true);
        Title.text = title;
        Tips.text = tips;
        ConfirmBtn.onClick.AddListener(delegate 
        {            
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f)
            .OnComplete(delegate { gameObject.SetActive(false); });
            callBack();
            PlayerCtrl.Instance.isGod = false;
            ConfirmBtn.onClick.RemoveAllListeners();
        });
    }
}
