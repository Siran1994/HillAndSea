using DG.Tweening;
using UnityEngine;

public class WaterImpact : MonoBehaviour
{
    public GameObject SkillArea;
    public GameObject Skill;
    public MeshRenderer meshRenderer;
    public BoxCollider boxCollider;

    private void OnEnable()
    {
        StartSkill();
    }

    private void Init()
    {       
        Skill.SetActive(false);
        SkillArea.SetActive(true);
        boxCollider.enabled = false;
        meshRenderer.material.DOFade(0, 0f);
    }

    public void StartSkill()
    {
        Init();
        meshRenderer.material.DOFade(1, 2f).OnComplete(delegate
        {
            meshRenderer.material.DOFade(0, 1f)
            .OnComplete(delegate
            {
                SkillArea.SetActive(false);
                Skill.SetActive(true);
                boxCollider.enabled = true;
                TimeManager.Instance.DelayCallBack(2f, delegate
                {
                    boxCollider.enabled = false;
                    gameObject.SetActive(false);
                });
            });
        });
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCtrl.Instance.isGod == false)
        {
            GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                          new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                          Quaternion.identity);

            var damage = HUDText.Instance.DamageCounter
                         ((int)JuKun.Instance.bossAI.currentEnemyInfo.atkValue,
                         LevelMgr.Instance.playerTable.def,
                         ArmorType.Ë®,
                         LevelMgr.Instance.playerTable.armorType,
                         false,
                         1.5f,
                         0);

            PlayerCtrl.Instance.UpdatePlayerHp(damage);

           // if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
             //   DataManager.Instance.buffTable.SetBuff(BuffType.±ù¶³, other.GetComponentInChildren<PlayerModelCtrl>());
        }
    }
}
