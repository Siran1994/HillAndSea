using UnityEngine;

public class FoxSkill : MonoBehaviour
{
    public GameObject SkillArea;
    public GameObject Skill;
  //  public MeshRenderer meshRenderer;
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
      //  meshRenderer.material.DOFade(0, 0f);      
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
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

        //meshRenderer.material.DOFade(1, 1f).OnComplete(delegate
        //{
        //    meshRenderer.material.DOFade(0, 1f)
        //    .OnComplete(delegate
        //    {               
        //        SkillArea.SetActive(false);              
        //        Skill.SetActive(true);
        //        MultDamage();
        //        TimeManager.Instance.DelayCallBack(2f, delegate
        //        {
        //            boxCollider.enabled = false;
        //            gameObject.SetActive(false);
        //        });
        //    });
        //});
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
