using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using Tangzx.ABSystem;

public class BtnWave : MonoBehaviour, IPointerDownHandler
{
    [Header("播放效果持续时间")]
    public float AnimatorTime = 0.5f;
    [SerializeField, Header("波纹的颜色")]
    private Color waveColor = new Color(1,1,1,150f/255f);
    private RectTransform imageRect;
    private RectTransform rectTrans;

    public void PlayAni()
    {
        AssetBundleManager.Instance.CreatePrefab("Effects.WaveUi", (GameObject go) =>
        {
            Image image = null;
            go.transform.parent = transform;
            image = go.GetComponent<Image>();
            var imageTrans = image.transform;
            imageTrans.localPosition = Vector3.zero;
            imageTrans.localScale = Vector3.zero;
            imageTrans.localRotation = Quaternion.identity;
            image.color = waveColor;
            imageRect = image.rectTransform;
            float maxHeight = rectTrans.rect.width > rectTrans.rect.height ? rectTrans.rect.width : rectTrans.rect.height;
            imageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxHeight);
            imageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, maxHeight);
            image.transform.position = this.transform.position;
            DoWave(image);
        });
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        AssetBundleManager.Instance.CreatePrefab("Effects.WaveUi", (GameObject go) =>
        {
            Image image = null;
            go.transform.SetParent(transform);
            image = go.GetComponent<Image>();
            var imageTrans = image.transform;
            imageTrans.localPosition = Vector3.zero;
            imageTrans.localScale = Vector3.zero;
            imageTrans.localRotation = Quaternion.identity;
            image.color = waveColor;
            imageRect = image.rectTransform;
            float maxHeight = rectTrans.rect.width > rectTrans.rect.height ? rectTrans.rect.width : rectTrans.rect.height;
            imageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, maxHeight);
            imageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, maxHeight);
            image.transform.position = this.transform.position;
            DoWave(image);
        });       
    }
    public void DoWave(Image image)
    {
        image.transform.DOScale(Vector3.one, AnimatorTime);
        image.DOFade(0, AnimatorTime).OnComplete(()=>
        {
            if(gameObject)
                DestroyImmediate(image.gameObject);
        });
    }
    void Awake()
    {       
        rectTrans = this.transform as RectTransform;
    }    
}
