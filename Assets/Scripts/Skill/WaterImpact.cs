using DG.Tweening;
using Tangzx.ABSystem;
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
        if (other.CompareTag("Player"))
        {
            AssetBundleManager.Instance.CreatePrefab("Effects.Blood", (GameObject go) =>//¹¥»÷³öÑªÌØÐ§
            {
                go.transform.localPosition = new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward;
                go.transform.localRotation = Quaternion.identity;
            });

            int damage = 0;
            if (JuKun.Instance.bossAI.currentEnemyInfo.atkValue < DataManager.Instance.playerTable.def)
                damage = (int)(JuKun.Instance.bossAI.currentEnemyInfo.atkValue * Random.Range(0.85f, 1.15f));
            else
                damage = (int)((JuKun.Instance.bossAI.currentEnemyInfo.atkValue - DataManager.Instance.playerTable.def) * 1 * Random.Range(0.85f, 1.15f));
            PlayerCtrl.Instance.UpdatePlayerHp(damage);
        }
    }
}
