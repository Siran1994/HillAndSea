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
            int damage = 0;
            if (Atk < PlayerTable.Instance.def)
                damage = (int)(Atk * Random.Range(0.85f, 1.15f));
            else
                damage = (int)((Atk - PlayerTable.Instance.def) * 1 * Random.Range(0.85f, 1.15f));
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
