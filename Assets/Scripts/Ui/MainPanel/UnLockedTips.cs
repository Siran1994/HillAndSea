using UnityEngine;
using UnityEngine.UI;

public class UnLockedTips : MonoBehaviour
{
    public Image bg;
    public Image Icon;
    public Text title;
    public Text content;


    public void ShowUnLockedTips(string _title, string _content)
    {
        gameObject.SetActive(true);
        title.text = _title;
        content.text = _content;
        TimeManager.DelayCallBack(2, delegate
        {
            gameObject.SetActive(false);
        });
    }
}
