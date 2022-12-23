using UnityEngine;

public class SmallTree : MonoBehaviour
{
    public GameObject SkillInstance; 
    public int FoxAtk = 5000;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject effct = Instantiate(EffectTable.Instance.GetEffect(0),
                            new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                            Quaternion.identity);
            int damage = 0;
            if (FoxAtk < PlayerTable.Instance.def)
                damage = (int)(FoxAtk * Random.Range(0.85f, 1.15f));
            else
                damage = (int)((FoxAtk - PlayerTable.Instance.def) * 1 * Random.Range(0.85f, 1.15f));
            PlayerCtrl.Instance.UpdatePlayerHp(damage);
        }
    }

    void OnEnable()
    {
        SkillInstance.SetActive(true);       
    }
}
