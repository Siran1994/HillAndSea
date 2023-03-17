using UnityEngine;

public class Item : MonoBehaviour
{
    public ItemType ItemType;
    public string ItemName;
    public string ItemDesc;
    public GameObject HideNode;
    public BoxCollider boxCollider;
    public void BeEat()
    {
        boxCollider.enabled = false;
        HideNode.SetActive(false);
        TimeManager.Instance.DelayCallBack(60, delegate
         {
             HideNode.SetActive(true);
             boxCollider.enabled = true;
         });
    }
}
