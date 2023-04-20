using System.Collections;
using UnityEngine;

public class CryStal : MonoBehaviour
{
    public Animator animator;  

    public void CryStalBreak()
    {
        StartCoroutine(DropDown());
    }
    IEnumerator DropDown()
    {           
        animator.SetBool("isRecive", true);
        yield return new WaitForSeconds(2f);
        transform.parent.GetComponent<Item>().boxCollider.enabled = false;
        transform.parent.GetComponent<Item>().HideNode.SetActive(false);
        yield return new WaitForSeconds(57);        
        animator.SetBool("isRecive", false);
    }
}
