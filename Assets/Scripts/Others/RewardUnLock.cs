using UnityEngine;
using UnityEngine.UI;

public class RewardUnLock : MonoBehaviour
{
    public Button Items;
    public Button AdToUnLock;
    public string ItemName;
    public static bool[] IsItem = { false, false, false, false, false, false };  

    private void Awake()
    {
        ItemName = transform.parent.gameObject.name;
    }

    void Start()
    {
        AdToUnLock.onClick.AddListener(delegate
        {
            // SDKManager.Instance.ShowAd(ShowAdType.Reward, 1, "���������");
            // PlayerPrefs.SetInt(ItemName, 1);
            //Invoke("IsToUnlock", 0.5f);
            VideoManager.getInstance().showVideo(() =>
            {
                IsToUnlock();
            });
            
        });
    }

    void IsToUnlock()
    {
        PlayerPrefs.SetInt(ItemName, 1);
        ToUnLock();
    }

    public void ToUnLock()
    {
        Items.enabled = true;
        AdToUnLock.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        if (PlayerPrefs.GetInt(ItemName, 0) != 0)
        {
            Items.enabled = true;
            AdToUnLock.gameObject.SetActive(false);
        }
        if (ItemName == "HatchBtn_1" && DataManager.Instance.playerTable.lv >= 20)
        {
            Items.enabled = true;
            AdToUnLock.gameObject.SetActive(false);
        }
        if (ItemName == "HatchBtn_2" && DataManager.Instance.playerTable.lv >= 40)
        {
            Items.enabled = true;
            AdToUnLock.gameObject.SetActive(false);
        }
    }     
}
