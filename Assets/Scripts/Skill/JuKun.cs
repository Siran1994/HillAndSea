using System.Collections;
using UnityEngine;


public class JuKun : MonoBehaviour
{
    public static JuKun Instance;

    public EnemyAi bossAI;

    public AudioClip[] audioClips;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        isDestroy = false;

        bossAI.PlaySound(audioClips[0]);

        TimeManager.Instance.DelayCallBack(5, delegate
        {
            if (isDestroy)
                return;
            bossAI.PlaySound(audioClips[1]);
            if (gameObject.activeSelf)
                StartCoroutine(Skill1());
            GameManager.Instance.ShowMissonTips("噬月巨鲲正在释放水龙卷攻击,请注意躲避!");
        });
        TimeManager.Instance.DelayCallBack(35, delegate
        {
            if (isDestroy)
                return;
            bossAI.PlaySound(audioClips[1]);
            if (gameObject.activeSelf)
                StartCoroutine(Skill2());
            GameManager.Instance.ShowMissonTips("噬月巨鲲正在释放浪花冲击,请注意躲避!");
        });
        TimeManager.Instance.DelayCallBack(45, delegate
        {
            if (isDestroy)
                return;
            bossAI.PlaySound(audioClips[1]);
            if (gameObject.activeSelf)
                StartCoroutine(Skill3());
            GameManager.Instance.ShowMissonTips("场上出现水护盾,进入躲避可免疫伤害!");
        });
    }

    IEnumerator Skill1()
    {
        if (isDestroy)
            StopCoroutine(Skill1());
        bossAI.PlaySound(audioClips[4]);
        Messenger.Broadcast("Skill1", bossAI.player.transform.position);
        yield return new WaitForSeconds(5);
        bossAI.PlaySound(audioClips[2]);
        yield return new WaitForSeconds(5);
        if (PlayerCtrl.Instance.isDie|| bossAI.isDying)
        {
            StopCoroutine(Skill1());
            yield return null;
        }
        else
            StartCoroutine(Skill1());
    }

    IEnumerator Skill2()
    {
        if (isDestroy)
            StopCoroutine(Skill2());
        bossAI.PlaySound(audioClips[5]);
        Messenger.Broadcast("Skill2", bossAI.player.transform.position);
        yield return new WaitForSeconds(3);
        bossAI.PlaySound(audioClips[3]);
        yield return new WaitForSeconds(3);

        if (PlayerCtrl.Instance.isDie || bossAI.isDying)
        {
            StopCoroutine(Skill2());
            yield return null;
        }
        else
            StartCoroutine(Skill2());
    }

    IEnumerator Skill3()
    {
        if (isDestroy)
            StopCoroutine(Skill3());
        bossAI.PlaySound(audioClips[6]);
        Messenger.Broadcast("Skill3", bossAI.player.transform.position);
        yield return new WaitForSeconds(5);
        bossAI.PlaySound(audioClips[3]);
        yield return new WaitForSeconds(15);

        if (PlayerCtrl.Instance.isDie || bossAI.isDying)
        {
            StopCoroutine(Skill3());
            yield return null;
        }
        else
            StartCoroutine(Skill3());
    }
    bool isDestroy = false;
    private void OnDestroy()
    {
        isDestroy = true;
    }
}
