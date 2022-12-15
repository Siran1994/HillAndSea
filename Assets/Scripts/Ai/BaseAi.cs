using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public enum AIState
{
    Idle,//站立   
    Patrol,//巡逻
    ReadyToChase,//准备追击
    Chase,//追击
    ChaseOver,//追击结束
    Attack,//攻击
    Escape,//逃离
    ReadyToEscape,//准备逃离    
    EscapeOver,
    Hurt,//受伤
    Die,//死亡

    Dizzy,
    FlyIdle,
    TakeOff,
    Land,
    Move,
    Skill,

    Trudge,//暴走
}
public enum DisUnit
{
    CM,
    M
}

public class BaseAi : MonoBehaviour
{ 
    public float atkTime = 1f;
    public bool canFly = false;//飞行生物
    public bool isAttack = false;      
   
    [HideInInspector]
    public NavMeshAgent navMeshAgent;
    [HideInInspector]
    public Animator anim;
    public HeadHPPanel hpPanel;
    public Dissolve dissolve;
    [HideInInspector]
    public AudioSource audioSource;
    public AudioClip atk, hurt, die, skill,bellow;

    public void Awake()
    {
        if (dissolve != null)
            dissolve.GetMeterials();
        TryGetComponent(out navMeshAgent);
        TryGetComponent(out anim);
    }

    public bool CheckTargetIsForword(Vector3 target, bool isLookAt)//前方目标物检测
    {
        Vector3 dir = new Vector3(target.x - transform.position.x, 0, target.z - transform.position.z); //位置差，方向  无视高度                                                                                                        //方式1   点乘  
                                                                                                        //点积的计算方式为: a·b =| a |·| b | cos < a,b > 其中 | a | 和 | b | 表示向量的模 。  
        float dot = Vector3.Dot(transform.forward, dir.normalized);//点乘判断前后：dot >0在前，<0在后
        if (dot > 0.98)
        {
            return true;
        }
        else
        {
            if (isLookAt)
            {
                Vector3 vec;
                if (!canFly)
                    vec = (target - transform.position);
                else
                    vec = new Vector3(target.x - transform.position.x, target.y - transform.position.y + 1.2f, target.z - transform.position.z);
                Quaternion rotate = Quaternion.LookRotation(vec);
                transform.localRotation = Quaternion.Slerp(transform.localRotation, new Quaternion(transform.localRotation.x, rotate.y, rotate.z, rotate.w), 0.1f);
            }
            return false;
        }
    }

    public float GetDistanceWithTarget(DisUnit disUnit, GameObject target, bool isFly = false)//获取与目标距离
    {
        float dis;
        if (!isFly)
            dis = Vector3.Distance(transform.position, target.transform.position);
        else
            dis = Vector3.Distance(new Vector3(transform.position.x, 0, transform.position.z), new Vector3(target.transform.position.x, 0, target.transform.position.z));
        if (disUnit == DisUnit.CM)
            return dis * 100;
        else
            return dis;
    }    

   
    /// <summary>
    /// 遍历是否存在某一动画
    /// </summary>
    public bool CheckClipName(string clipName)
    {
        AnimationClip[] clips = anim.runtimeAnimatorController.animationClips;
        for (int i = 0; i < clips.Length; i++)
        {
            if (clipName == clips[i].name)
                return true;
        }
        return false;
    }
    /// <summary>
    /// 攻击间隔协程
    /// </summary>
    public IEnumerator AttackTime()
    {
        yield return new WaitForSeconds(atkTime * 2);
        isAttack = false;
    }

    public void PlaySound(AudioClip clip)
    {
        if (audioSource == null && gameObject.activeInHierarchy)
            audioSource = gameObject.AddComponent<AudioSource>();

        if (clip != null && audioSource != null)
        {
            if (PlayerPrefs.GetInt("SoundMute", 0) == 0)
                audioSource.volume = OtherSetting.Instance.SoundVolume;
            else
                audioSource.volume = 0;
            if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
                return;
            audioSource.PlayOneShot(clip);
        }           
    }
}
