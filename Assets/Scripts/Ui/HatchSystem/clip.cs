using UnityEngine;
using UnityEngine.EventSystems;

public class clip : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
{
    public QualityType qualityType;
    public Sprite ItemIcon;
    public string ItemName;
    public string ItemType;
    public string ItemDesc;

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log(gameObject.name);
        //HatchSystem.Instance.EggSelectPanel.clipInfoPanel.gameObject.SetActive(true);
        HatchSystem.Instance.EggSelectPanel.clipInfoPanel.transform.localPosition =
            transform.localPosition + new Vector3(-330, -60, 0);
        HatchSystem.Instance.EggSelectPanel.clipInfoPanel.ShowInfo(
            qualityType,
            ItemIcon,
            ItemName,
            ItemType,
            ItemDesc);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        HatchSystem.Instance.EggSelectPanel.clipInfoPanel.gameObject.SetActive(false);
    }
}
