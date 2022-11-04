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
    public GameObject VideoIcon;

    private void Start()
    {
        CloseBtn.onClick.AddListener(delegate
        {
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f)
            .OnComplete(delegate { gameObject.SetActive(false); });            
        });
    }

    private void OnEnable()
    {
        MusicManager.Instance.PlaySound(29);
        PlayerCtrl.Instance.isGod = true;       
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }

    private void OnDisable()
    {
        PlayerCtrl.Instance.isGod = false;
    }
    public void ShowPopup(string title,string tips, Action callBack, bool isVideo = true, bool hasCloseBtn = true)
    {
        // 关闭或开启看视频的Icon
        VideoIcon.SetActive(isVideo);
        // 如果是没有closeBtn的界面
        CloseBtn.transform.gameObject.SetActive(hasCloseBtn);

        gameObject.SetActive(true);
        ADManager._instance.showInsertDelay(0.8f, 20);
        Title.text = title;
        Tips.text = tips;
        ConfirmBtn.onClick.AddListener(delegate 
        {            
            MusicManager.Instance.PlaySound(12);
            transform.DOScale(Vector3.zero, 0.3f)
            .OnComplete(delegate { gameObject.SetActive(false); });
            callBack();           
            ConfirmBtn.onClick.RemoveAllListeners();
        });
    }
}
