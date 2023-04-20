using System.Collections;
using UnityEngine;

public class Item : MonoBehaviour
{
    public ItemType ItemType;  
    public string ItemDesc;
    public GameObject HideNode;
    public BoxCollider boxCollider;
    public void BeEat()
    {      
        StartCoroutine(Receive());     
    }

    IEnumerator Receive()
    {
        yield return new WaitForSeconds(60);
        HideNode.SetActive(true);
        boxCollider.enabled = true;
    }
}
