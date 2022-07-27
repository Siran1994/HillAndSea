using UnityEngine;
using DG.Tweening;
/*****************************************
	 文件:   Trap.cs
	 作者:   Siran
	 日期:   2021/6/25 16:50:22
	 功能:   Nothing
 *****************************************/
 [HelpURL("https://github.com/Siran1994")]
public class Trap : MonoBehaviour
{  
    Rigidbody rigidbody;
    public GameObject SmokeEffect;
    private void Start()
    {
        TryGetComponent(out rigidbody);
        rigidbody.useGravity = true;        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerCtrl.Instance.isDie==false)
            {
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.Blood),
              new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
              Quaternion.identity);

                PlayerCtrl.Instance.UpdatePlayerHp(999999);
            }            
        }
        if (other.name == "Terrain")
        {
            rigidbody.isKinematic = true;
            rigidbody.useGravity = false;
            SmokeEffect.SetActive(true);            
        }
    }   
}
