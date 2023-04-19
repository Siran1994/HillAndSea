using UnityEngine;

public class Lightting : MonoBehaviour
{
    public int FoxAtk = 5000;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                            new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                            Quaternion.identity);


            var damage = HUDText.Instance.DamageCounter
                         (FoxAtk,
                         LevelMgr.Instance.playerTable.def,
                         ArmorType.½ð,
                         LevelMgr.Instance.playerTable.armorType,
                         false,
                         1.5f,
                         0);
            PlayerCtrl.Instance.UpdatePlayerHp(damage);

            //if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
              //  DataManager.Instance.buffTable.SetBuff(BuffType.³Ù»º, other.GetComponentInChildren<PlayerModelCtrl>());
        }
    }

    void OnEnable()
    {
        TimeManager.Instance.DelayCallBack(1.5f, delegate { gameObject.SetActive(false); });
    }
}
