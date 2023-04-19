using UnityEngine;

public class SmallTree : MonoBehaviour
{
    public GameObject SkillInstance; 
    public int Atk = 5000;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                            new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                            Quaternion.identity);
            var damage = HUDText.Instance.DamageCounter
                         (Atk,
                         LevelMgr.Instance.playerTable.def,
                         ArmorType.Ë®,
                         LevelMgr.Instance.playerTable.armorType,
                         false,
                         1.5f,
                         0);
            PlayerCtrl.Instance.UpdatePlayerHp(damage);

            //if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
               // DataManager.Instance.buffTable.SetBuff(BuffType.ÖÐ¶¾, other.GetComponentInChildren<PlayerModelCtrl>());
        }
    }

    void OnEnable()
    {
        SkillInstance.SetActive(true);       
    }
}
