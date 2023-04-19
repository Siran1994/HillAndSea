using DG.Tweening;
using UnityEngine;

public class WaterRoll : MonoBehaviour
{
    public GameObject SkillArea;
    public GameObject Skill;
    public MeshRenderer meshRenderer;
    public BoxCollider boxCollider;
    public Vector3 pos;
    public AudioSource audioSource;

    private void OnEnable()
    {
        StartSkill();
    }

    private void Init()
    {
        transform.localPosition = pos;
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
            meshRenderer.material.DOFade(0, 2f)
            .OnComplete(delegate
            {
                audioSource.enabled = true;
                SkillArea.SetActive(false);
                Skill.SetActive(true);
                boxCollider.enabled = true;
                TimeManager.Instance.DelayCallBack(2f, delegate
                {
                    transform.DOLocalMove(Vector3.zero, 3f).OnComplete(delegate
                    {
                        audioSource.enabled = false;
                        boxCollider.enabled = false;
                        gameObject.SetActive(false);
                    });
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
            int damage = 0;
            if (JuKun.Instance.bossAI.currentEnemyInfo.atkValue < LevelMgr.Instance.playerTable.def)
                damage = (int)(JuKun.Instance.bossAI.currentEnemyInfo.atkValue * Random.Range(0.85f, 1.15f));
            else
                damage = (int)((JuKun.Instance.bossAI.currentEnemyInfo.atkValue - LevelMgr.Instance.playerTable.def) * Random.Range(0.85f, 1.15f));
            PlayerCtrl.Instance.UpdatePlayerHp(damage);

           // if (other.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
               // DataManager.Instance.buffTable.SetBuff(BuffType.±ù¶³, other.GetComponentInChildren<PlayerModelCtrl>());
           
        }
    }
}
