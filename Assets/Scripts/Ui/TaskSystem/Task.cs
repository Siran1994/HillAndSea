using UnityEngine;
using UnityEngine.UI;

public class Task : MonoBehaviour
{
    public Toggle clipBtn;
    public Text taskName;
    void Start()
    {
        clipBtn.onValueChanged.AddListener(delegate
        {
            if (clipBtn.isOn)
            {
                Messenger.Broadcast("TaskId", int.Parse(gameObject.name));
            }
        });
    }
}
