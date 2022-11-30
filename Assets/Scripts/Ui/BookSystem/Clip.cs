using UnityEngine;
using UnityEngine.UI;

public class Clip : MonoBehaviour
{
    public Toggle clipBtn;
    public Image clipIcon;
    void Start()
    {
        clipBtn.onValueChanged.AddListener(delegate 
        {
            if (clipBtn.isOn)
            {               
                Messenger.Broadcast("CurrentClip", gameObject.name);
            }
        });
    }

    
}
