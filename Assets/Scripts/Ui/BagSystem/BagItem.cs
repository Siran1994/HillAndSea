using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BagItem : MonoBehaviour
{
    public Toggle itemBtn;
    public Image itemIcon;
    public Text itemCount;
    public QualityType qualityType;
    void Start()
    {
        itemBtn.onValueChanged.AddListener(delegate
        {
            if (itemBtn.isOn)
            {
                Messenger.Broadcast("CurrentItem", gameObject.name, itemIcon.sprite);
            }
        });
    }

}
