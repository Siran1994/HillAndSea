using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class HatchSystem : MonoBehaviour
{
    public static HatchSystem Instance;
    public EggSelectPanel EggSelectPanel;
    public EggHatchPanel EggHatchPanel;
    public Sprite[] BtnSprs;
    public int EggIndex;  
    private void Awake()
    {
        Instance = this;
    }

    public Button CloseBtn;
    void Start()
    {
        CloseBtn.onClick.AddListener(delegate
        {
            transform.DOScale(Vector3.zero, 0.3f).OnComplete(delegate { gameObject.SetActive(false); });
            PlayerCtrl.Instance.isGod = false;
        });       
    }

    private void OnEnable()
    {
        transform.localScale = Vector3.one * 0.1f;
        transform.DOScale(Vector3.one, 0.3f);
    }
}
