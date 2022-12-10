using UnityEngine;
using UnityEngine.UI;

public class ClipInfoPanel : MonoBehaviour
{
    public Sprite[] qualitys;

    public Image clipInfoBg;
    public Image Icon;
    public Text Name;
    public Text Type;
    public Text Desc;

    public void ShowInfo(QualityType qualityType,Sprite ItemIcon,string ItmeName,string ItemType,string ItemDesc)
    {
        gameObject.SetActive(true);
        switch (qualityType)
        {
            case QualityType.普通:
                clipInfoBg.sprite = qualitys[0];
                break;
            case QualityType.稀有:
                clipInfoBg.sprite = qualitys[1];
                break;
            case QualityType.史诗:
                clipInfoBg.sprite = qualitys[2];
                break;
            case QualityType.神话:
                clipInfoBg.sprite = qualitys[3];
                break;
        }
        Icon.sprite = ItemIcon;
        Name.text = ItmeName;
        Type.text = ItemType;
        Desc.text = ItemDesc;
    }
}
