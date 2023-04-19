using System.Collections;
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
            GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                          new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                          Quaternion.identity);

            var damage = HUDText.Instance.DamageCounter
                        (FoxAtk,
                        LevelMgr.Instance.playerTable.def,
                        ArmorType.»ð,
                        LevelMgr.Instance.playerTable.armorType,
                        false,
                        1.5f,
                        0);           
            PlayerCtrl.Instance.UpdatePlayerHp(damage);

            //if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                //DataManager.Instance.buffTable.SetBuff(BuffType.ÉÕ×Æ, other.GetComponentInChildren<PlayerModelCtrl>());
        }
    }

    void OnEnable()
    {
        Init();
        TimeManager.Instance.DelayCallBack(2, delegate
         {
             SkillArea.SetActive(false);
             Skill.SetActive(true);
             StartCoroutine(MultDamage());
             TimeManager.Instance.DelayCallBack(2f, delegate
             {
                 boxCollider.enabled = false;
                 gameObject.SetActive(false);
             });
         });      
    }
    IEnumerator MultDamage()
    {
        boxCollider.enabled = false;
        yield return new WaitForSeconds(.25f);
        boxCollider.enabled = true;
        yield return new WaitForSeconds(.25f);
        boxCollider.enabled = false;
        yield return new WaitForSeconds(.25f);
        boxCollider.enabled = true;
        yield return new WaitForSeconds(.25f);
        boxCollider.enabled = false;
        yield return new WaitForSeconds(.25f);
        boxCollider.enabled = true;
        yield return new WaitForSeconds(.25f);
        boxCollider.enabled = false;
        yield return new WaitForSeconds(.25f);
        boxCollider.enabled = true;
        yield return new WaitForSeconds(.25f);
        boxCollider.enabled = false;          
    }
    private void OnDisable()
    {
        Init();
    }
}
