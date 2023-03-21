using UnityEngine;

public class SmallTree : MonoBehaviour
{
    public GameObject SkillInstance; 
    public int Atk = 5000;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            GameObject effct = Instantiate(EffectTable.Instance.GetEffect(0),
                            new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                            Quaternion.identity);
            var damage = HUDText.Instance.DamageCounter
                         (Atk,
                         PlayerTable.Instance.def,
                         ArmorType.Ë®,
                         PlayerTable.Instance.armorType,
                         false,
                         1.5f,
                         0);
            PlayerCtrl.Instance.UpdatePlayerHp(damage);

            if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                GameManager.Instance.buffTable.SetBuff(BuffType.ÖÐ¶¾, other.GetComponentInChildren<PlayerModelCtrl>());
        }
    }

    void OnEnable()
    {
        SkillInstance.SetActive(true);       
    }
}
