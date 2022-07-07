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
            IsToUnlock();
        });
    }

    void IsToUnlock()
    {
        PlayerPrefs.SetInt(ItemName, 1);
    }

    public void ToUnLock()
    {
        Items.enabled = true;
        AdToUnLock.gameObject.SetActive(false);

    }


    void Update()
    {
        if (PlayerPrefs.GetInt(ItemName, 0) != 0)
        {
            Items.enabled = true;
            AdToUnLock.gameObject.SetActive(false);
        }
    }    
}
