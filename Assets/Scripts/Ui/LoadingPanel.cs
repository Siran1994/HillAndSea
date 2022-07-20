using UnityEngine;
using UnityEngine.UI;

public class LoadingPanel : MonoBehaviour
{
    public Text title;
    public Text tip;


    private void OnEnable()
    {
        title.text = OtherSetting.Instance.Stories[Random.Range(0, OtherSetting.Instance.Stories.Length)];
        tip.text = "Tips:" + OtherSetting.Instance.Tips[Random.Range(0, OtherSetting.Instance.Tips.Length)];
    }
}
