using System.Collections;
using UnityEngine;

public class Item : MonoBehaviour
{
    public ItemType ItemType;
    public Sprite ItemIcon;
    public string ItemDesc;
    public GameObject HideNode;
    public BoxCollider boxCollider;
    public void BeEat()
    {
        boxCollider.enabled = false;
        HideNode.SetActive(false);
        StartCoroutine(Receive());     
    }

    IEnumerator Receive()
    {
        yield return new WaitForSeconds(30);
        HideNode.SetActive(true);
        boxCollider.enabled = true;
    }
}
