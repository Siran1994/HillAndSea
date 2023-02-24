using Tangzx.ABSystem;
using UnityEngine;

public class Lightting : MonoBehaviour
{
    public int FoxAtk = 5000;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {            
            AssetBundleManager.Instance.CreatePrefab("Effects.Blood", (GameObject go) =>
            {
                go.transform.localPosition = new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward;
                go.transform.localRotation = Quaternion.identity;
            });

            int damage = 0;
            if (FoxAtk < DataManager.Instance.playerTable.def)
                damage = (int)(FoxAtk * Random.Range(0.85f, 1.15f));
            else
                damage = (int)((FoxAtk - DataManager.Instance.playerTable.def) * 1 * Random.Range(0.85f, 1.15f));
            PlayerCtrl.Instance.UpdatePlayerHp(damage);
        }
    }

    void OnEnable()
    {
        TimeManager.Instance.DelayCallBack(1.5f, delegate { gameObject.SetActive(false); });
    }
}
