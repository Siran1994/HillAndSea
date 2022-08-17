using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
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
                TimeManager.DelayCallBack(2f, delegate
                {
                    boxCollider.enabled = false;
                    gameObject.SetActive(false);
                });
            });
        });
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (PlayerCtrl.Instance.isGod == false)
            {
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.Blood),
                           new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                           Quaternion.identity);


                float damage = 0;
                if (JuKun.Instance.bossAI.currentEnemyInfo.atkValue < PlayerTable.Instance.def)
                    damage = JuKun.Instance.bossAI.currentEnemyInfo.atkValue * UnityEngine.Random.Range(0.85f, 1.15f);
                else
                    damage = (JuKun.Instance.bossAI.currentEnemyInfo.atkValue /*- PlayerTable.Instance.def*/) * 1 * UnityEngine.Random.Range(0.85f, 1.15f);
                PlayerCtrl.Instance.UpdatePlayerHp(damage);
            }
        }
    }
}
