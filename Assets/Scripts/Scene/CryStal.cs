using System.Collections;
using UnityEngine;

public class CryStal : MonoBehaviour
{
    public Animator animator;   

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            Debug.Log("玩家进入!");
            StartCoroutine(DropDown());
        }
    }

    IEnumerator DropDown()
    {       
        yield return new WaitForSeconds(1f);      
        animator.SetBool("isRecive", true);
        yield return new WaitForSeconds(58);        
        animator.SetBool("isRecive", false);
    }
}
