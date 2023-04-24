using UnityEngine;
using UnityEngine.UI;

public class Clip : MonoBehaviour
{
    public Toggle clipBtn;
    public Image clipIcon;
    public GameObject mask;
    void Start()
    {
        ShowMask();
        clipBtn.onValueChanged.AddListener(delegate
        {
            if (clipBtn.isOn)
            {
                Messenger.Broadcast("CurrentClip", gameObject.name);
            }
        });       
    }    
    public void ShowMask()
    {
        if (PlayerPrefs.GetInt(gameObject.name + "UnLocked", 0) == 1)
            mask.SetActive(false);
        else
            mask.SetActive(true);
    }
}
