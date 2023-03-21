using UnityEngine;

public class FoxSkill : MonoBehaviour
{
    public GameObject SkillArea;
    public GameObject Skill; 
    public BoxCollider boxCollider;

    public int FoxAtk = 5000;
    
    private void Start()
    {
        Init();       
    }

    private void Init()
    {        
        Skill.SetActive(false);
        SkillArea.SetActive(true);
        boxCollider.enabled = false;         
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            GameObject effct = Instantiate(EffectTable.Instance.GetEffect(0),
                          new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                          Quaternion.identity);

            var damage = HUDText.Instance.DamageCounter
                        (FoxAtk,
                        PlayerTable.Instance.def,
                        ArmorType.»ð,
                        PlayerTable.Instance.armorType,
                        false,
                        1.5f,
                        0);           
            PlayerCtrl.Instance.UpdatePlayerHp(damage);

            if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                GameManager.Instance.buffTable.SetBuff(BuffType.ÉÕ×Æ, other.GetComponentInChildren<PlayerModelCtrl>());
        }
    }

    void OnEnable()
    {
        Init();
        TimeManager.Instance.DelayCallBack(2, delegate
         {

             SkillArea.SetActive(false);
             Skill.SetActive(true);
             MultDamage();
             TimeManager.Instance.DelayCallBack(2f, delegate
             {
                 boxCollider.enabled = false;
                 gameObject.SetActive(false);
             });
         });      
    }

    void MultDamage()
    {
        boxCollider.enabled = false;
        TimeManager.Instance.DelayCallBack(0.25f, delegate
        {
            boxCollider.enabled = true;
            TimeManager.Instance.DelayCallBack(0.25f, delegate
            {
                boxCollider.enabled = false;
                TimeManager.Instance.DelayCallBack(0.25f, delegate
                {
                    boxCollider.enabled = true;
                    TimeManager.Instance.DelayCallBack(0.25f, delegate
                    {
                        boxCollider.enabled = false;
                        TimeManager.Instance.DelayCallBack(0.25f, delegate
                        {
                            boxCollider.enabled = true;
                            TimeManager.Instance.DelayCallBack(0.25f, delegate
                            {
                                boxCollider.enabled = false;
                                TimeManager.Instance.DelayCallBack(0.25f, delegate
                                {
                                    boxCollider.enabled = true;
                                    TimeManager.Instance.DelayCallBack(0.25f, delegate
                                    {
                                        boxCollider.enabled = false;
                                    });
                                });
                            });
                        });
                    });
                });
            });
        });
    }

    private void OnDisable()
    {
        Init();
    }
}
