using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lightting : MonoBehaviour
{
    public float FoxAtk = 5000f;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerCtrl.Instance.isGod == false)
            {
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.Blood),
                           new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                           Quaternion.identity);


                float damage = 0;
                if (FoxAtk < PlayerTable.Instance.def)
                    damage = FoxAtk * Random.Range(0.85f, 1.15f);
                else
                    damage = (FoxAtk - PlayerTable.Instance.def) * 1 * Random.Range(0.85f, 1.15f);
                PlayerCtrl.Instance.UpdatePlayerHp(damage);
            }
        }
    }

    void OnEnable()
    {
        TimeManager.DelayCallBack(1.5f, delegate { gameObject.SetActive(false); });
    }
}
