using System.Collections;
using UnityEngine;

public class BeeHive : MonoBehaviour
{
    public GameObject Bees,Effect;
    public BoxCollider boxCollider1;
    public SphereCollider boxCollider;
    public MeshCollider meshCollider;
    public new Rigidbody rigidbody;  
    Vector3 OriPos;
    Quaternion rotation;   
    private void Start()
    {
        OriPos = transform.position;
        rotation = transform.rotation;
    }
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
        boxCollider.enabled = false;
        rigidbody.useGravity = true;
        yield return new WaitForSeconds(0.5f);
        boxCollider1.enabled = true;
        yield return new WaitForSeconds(1.5f);
        Instantiate(Bees).transform.localPosition = transform.localPosition;//蜂群出动
        rigidbody.useGravity = false;      
        Effect.SetActive(false);
        meshCollider.enabled = false;       
        yield return new WaitForSeconds(58);
        rigidbody.isKinematic = true;
        transform.position = OriPos;
        transform.rotation = rotation;
        boxCollider.enabled = true;
        meshCollider.enabled = true;
        boxCollider1.enabled = false;
        Effect.SetActive(true);
        rigidbody.isKinematic = false;
    }    
}
