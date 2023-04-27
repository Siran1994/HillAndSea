using NaughtyAttributes;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

public class BaseAi : MonoBehaviour
{
    [HideInInspector]
    public GameObject player;
    [HideInInspector]
    public AudioSource audioSource;
    [HideInInspector]
    public NavMeshAgent navMeshAgent;
    [HideInInspector]
    public Animator anim;
    [HideInInspector]
    public Dissolve dissolve;
    [HideInInspector]
    public HeadHPPanel hpPanel;
    [HideInInspector]
    public EnemyInfo currentEnemyInfo;
    [HideInInspector]
    public AIState AIState;
    [HideInInspector]
    public EnemyAtkType TmpatkType;
    [HideInInspector]
    public Vector3 colliderPos;
    [HideInInspector]
    public bool isFocusPlayer = false;
    [HideInInspector]
    public bool isLord = false;
    [Header("怪物类型")]
    public EnemyType enemyType;
    public float walkSpeed = 6;
    public float runSpeed = 10;
    public int resetTime = 60;
    [Header("描边")]
    public Transform OutLineNode;
    public BoxCollider AICollider;
    public BoxCollider AITrigger;
    [Header("攻击CD")]
    public float atkTime = 1f;
    public bool canFly = false;//飞行生物
    public bool isAttack = false;
    public bool isDying = false;
    public bool isBorn = false;
    public AudioClip atk, hurt, die, skill, bellow;
    public GameObject buffGo;
    public Transform EffectPos;//特效挂点   
    public bl_MiniMapEntity bl_MiniMapEntity;
    public void Awake()
    {

        if (TryGetComponent(out dissolve))
            dissolve.GetMeterials();
        if (TryGetComponent(out bl_MiniMapEntity))
        {
            if (LevelMgr.Instance.GetSceneInfo().sceneId == SceneId.神魔战场)
                bl_MiniMapEntity.enabled = true;
            else
                Destroy(bl_MiniMapEntity);
        }
           
        hpPanel = GetComponentInChildren<HeadHPPanel>();
        TryGetComponent(out navMeshAgent);
        TryGetComponent(out anim);
        player = PlayerCtrl.Instance.transform.gameObject;       
    }
    public Vector3 GetRandomPos(int range)//获取随机点位
    {
        var randX = Random.Range(-range, range);
        var randZ = Random.Range(-range, range);
        float randY = transform.position.y;
        Vector3 v1 = new Vector3(transform.position.x + randX * 0.8f, randY, transform.position.z + randZ * 0.8f);
        Ray ray = new Ray(v1, Vector3.down);
        RaycastHit hitInfo;
        if (Physics.Raycast(ray, out hitInfo, 50, 1 << LayerMask.NameToLayer("Terrain")))
        {
            randY = hitInfo.point.y;
        }
        Vector3 point = new Vector3(transform.position.x + randX * 0.8f, randY, transform.position.z + randZ * 0.8f);
        return point;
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
    public void FocusPlayer()
    {
        Quaternion landRotation = Quaternion.LookRotation(PlayerCtrl.Instance.transform.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, landRotation, Time.deltaTime * 2f);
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
                audioSource.volume = 0.5f;
            else
                audioSource.volume = 0;
            if (PlayerPrefs.GetInt("SoundMute", 0) == 1)
                return;
            audioSource.PlayOneShot(clip);
        }
    }
    public void EnemyDieEvent()//击杀Boss任务检测
    {
        Messenger.Broadcast("ShowEnemyInfo", currentEnemyInfo, false);
        switch (enemyType)
        {
            case EnemyType.巨蝎:
                PlayerPrefs.SetInt("ScoIsDead", 1);
                //打败Boss任务
                TaskSystem.Instance.CheckTask(1003, 3);
                break;
            case EnemyType.血猿:
                PlayerPrefs.SetInt("ApeIsDead", 1);
                //打败Boss任务
                TaskSystem.Instance.CheckTask(1007, 7);
                break;
            case EnemyType.火龙:
                PlayerPrefs.SetInt("DarIsDead", 1);
                //打败Boss任务
                TaskSystem.Instance.CheckTask(1010, 10);
                break;
            case EnemyType.巨鲲:
                PlayerPrefs.SetInt("KunIsDead", 1);
                //打败Boss任务
                TaskSystem.Instance.CheckTask(1013, 13);
                break;
            case EnemyType.九尾:
                PlayerPrefs.SetInt("FoxIsDead", 1);
                //打败Boss任务
                TaskSystem.Instance.CheckTask(1017, 17);
                break;
            case EnemyType.刑天:
                PlayerPrefs.SetInt("SkyHitIsDead", 1);
                //打败Boss任务
                TaskSystem.Instance.CheckTask(1016, 16);
                break;
            case EnemyType.人参果树精:
                PlayerPrefs.SetInt("TreeBossIsDead", 1);
                if (PlayerPrefs.GetInt("AllTaskComplete", 0) == 0)
                {
                    //打败Boss任务
                    TaskSystem.Instance.CheckTask(1020, 20);
                }                
                break;
        }
    }   
}
[Serializable]
public struct EnemyInfo
{
    public EnemyType enemyType;
    public ArmorType armorType;//怪物属性
    public EnemyAtkType enemyAtkType;
    public bool isWillFlee;
    public int lv;
    public float hp;
    public float maxHp;
    public float atkValue;
    public int exp;
    public int territorialLimits;
    public int safeDistance;
    public float atkDis;
    [ShowAssetPreview(32, 32)]
    public GameObject prefab;
}