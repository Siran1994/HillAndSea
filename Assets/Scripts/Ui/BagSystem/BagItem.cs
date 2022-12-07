using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BagItem : MonoBehaviour
{
    public Toggle itemBtn;
    public Image itemIcon;
    public Text itemCount;
    public QualityType qualityType;
    public float NeedCount;
    public GameObject clipIcon, NewIcon;


    void Start()
    {
        if (PlayerPrefs.GetInt(gameObject.name + "isNew", 0) == 0)
            NewIcon.gameObject.SetActive(true);
        else
            NewIcon.gameObject.SetActive(false);

        itemBtn.onValueChanged.AddListener(delegate
        {
            if (itemBtn.isOn)
            {
                Messenger.Broadcast("CurrentItem", gameObject.name, itemIcon.sprite);
                NewIcon.gameObject.SetActive(false);
                PlayerPrefs.SetInt(gameObject.name + "isNew", 1);
            }
        });
    }

}
