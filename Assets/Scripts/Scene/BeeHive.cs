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
            StartCoroutine(DropDown());
            StartCoroutine(Receive());
            Messenger.Broadcast("UpdatePlayerExp", 1000);
        }
    }

    IEnumerator BeesFight() //蜂群出动
    {
        yield return new WaitForSeconds(2);       
        GameObject obj = Instantiate(Bees, transform.parent);
        obj.transform.localPosition = transform.localPosition;
        Destroy(obj, 10f);
    }

    IEnumerator DropDown()
    {
        boxCollider.enabled = false;
        rigidbody.useGravity = true;
        yield return new WaitForSeconds(3);
        rigidbody.useGravity = false;
        renderer.enabled = false;
        Effect.SetActive(false);
        meshCollider.enabled = false;
    }

    IEnumerator Receive()
    {
        yield return new WaitForSeconds(60);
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
