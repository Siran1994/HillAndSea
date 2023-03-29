using System.Collections;
using UnityEngine;

public class BeeHive : MonoBehaviour
{
    public GameObject Bees,Effect;
    public SphereCollider boxCollider;
    public MeshCollider meshCollider;
    public new Rigidbody rigidbody;
    public MeshRenderer renderer;
    Vector3 OriPos;
    Quaternion rotation;
    public void Awake()
    {
        OriPos = transform.position;
        rotation = transform.rotation;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            Debug.Log("玩家进入!");
            StartCoroutine(BeesFight());

            DropDown();
            TimeManager.Instance.DelayCallBack(60, delegate { Receive(); });
        }
    }

    IEnumerator BeesFight() //蜂群出动
    {
        yield return new WaitForSeconds(2);       
        GameObject obj = Instantiate(Bees, transform.parent);
        obj.transform.localPosition = transform.localPosition;
        Destroy(obj, 10f);
    }  

    void DropDown()
    {
        boxCollider.enabled = false;       
        rigidbody.useGravity = true;
        TimeManager.Instance.DelayCallBack(3, delegate
        {         
            rigidbody.useGravity = false;
           
            renderer.enabled = false;
            Effect.SetActive(false);
            meshCollider.enabled = false;
        });
    }

    void Receive()
    {
        rigidbody.isKinematic = true;
        transform.position = OriPos;
        transform.rotation = rotation;
        boxCollider.enabled = true;
        meshCollider.enabled = true;
        renderer.enabled = true;
        Effect.SetActive(true);
        rigidbody.isKinematic = false;
    }
}
