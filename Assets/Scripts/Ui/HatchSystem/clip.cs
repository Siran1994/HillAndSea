using UnityEngine;
using UnityEngine.EventSystems;

public class clip : MonoBehaviour,IPointerDownHandler
{   

    public void OnPointerDown(PointerEventData eventData)
    {
        Debug.Log(gameObject.name);
    }    
}
