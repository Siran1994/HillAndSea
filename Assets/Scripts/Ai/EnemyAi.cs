using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAi : BaseAi
{
    public EnemyType enemyType;
    public EnemyAtkType enemyAtkType;//0:不攻击;1:被动攻击;2:主动攻击   
    public int resetTime;//重置时间
    public int territorialLimits;//领地范围
    public int safeDistance;//安全范围    
    public string message;//描述


    private Vector3 point;
    private Vector3 startPoint;//起始点

    private bool isWalking = false;
    [HideInInspector]
    public Transform dieEnemys;
    private bool isEscapeBack = false;
    private bool canShowHurt = true;
    private bool isCanTrun = false;
    private bool isChaseOver = false;
    private bool isHurtting = false;
    public bool isDying = false;
    public bool isBorn = false;

    public BoxCollider AICollider;
    public BoxCollider AITrigger;
  

    [HideInInspector]  
    public AIState AIState;
    private GameObject attackTarget;

    private Vector3 flyVec;
    private bool waitAnim = false;
    
    private Vector3 colliderPos;  

    public Transform hpPanel;
    [HideInInspector]
    public EnemyBorn enemyBornCtr;

    public float dieTime;
    private float boundSizeY;
    private float scale;
    public GameObject fireEffectObj;
    public Dissolve dissolve;

    public GameObject player;
    public Sprite enemyIcon;
    private void Awake()
    {       
        dissolve.GetMeterials();
        navMeshAgent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();      
        colliderPos = AICollider.center;

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").gameObject;
        }
    }

    public void InitData(Vector3 pos)
    {       
        foreach (var item in EnemyTable.Instance.enemyInfos)
        {
            if (item.enemyType == enemyType)
            {               
                aiName = item.name;
                enemyAtkType = item.enemyAtkType;
                maxHp = item.maxHp;
                hp = item.hp;
                lv = item.lv;                
                resetTime = item.resetTime;                
                territorialLimits = item.territorialLimits;
                safeDistance = item.safeDistance;
                atkValue = item.atkValue;
                atkDis = item.atkDis;//攻击范围 CM     
                walkSpeed = item.walkSpeed;
                runSpeed = item.runSpeed;               
                message = item.describe;
                atkTime = 1;
                enemyIcon = item.headPortrait;
                break;
            }
        }
        isDying = false;

        scale = 1.5f;
        transform.localScale = new Vector3(scale, scale, scale);

        atkDis *= scale + .1f;
        
        if (pos != Vector3.zero)
        {
            navMeshAgent.Warp(pos);
            startPoint = pos;
            dissolve.FadeIn();
        }
        else
            startPoint = transform.position;
        transform.parent = GameObject.Find("EnemyList").transform;

        navMeshAgent.enabled = true;        
       
        boundSizeY = transform.GetChild(1).GetComponent<SkinnedMeshRenderer>().sharedMesh.bounds.size.y * scale;
        SetEnemyState(AIState.Idle);
    }

    public void Reborn()
    {
        Debug.Log("重生");
        StartCoroutine(WaitReborn());
    }

    void FixedUpdate()
    {        
        UpdateStateInfo();
    }

    public void SetEnemyState(AIState state)
    {
        if (hp <= 0 && state != AIState.Die) return;
        AIState = state;
        switch (state)
        {
            case AIState.Idle:
                if (!canFly) anim.Play("Idle_1");
                else anim.Play("Fly_01");
                if (navMeshAgent.isOnNavMesh) SetEnemyState(AIState.Patrol);
                break;
            case AIState.Patrol:
                if (!isChaseOver)
                {
                    var vec = Random.Range(10f, 20f);
                    point = GetRandomPos();
                }
                else
                {
                    point = startPoint;
                }
                isChaseOver = false;
                if (!navMeshAgent.isOnNavMesh) { Debug.Log("====网格外====="); SetEnemyState(AIState.Idle); }
                navMeshAgent.destination = point;
                navMeshAgent.speed = walkSpeed;
                navMeshAgent.stoppingDistance = 0;
                break;
            case AIState.ReadyToChase:
                if (!canFly) anim.Play("Idle_1");
                StartCoroutine(ReadyToChase());
                break;
            case AIState.Chase:
                isCanTrun = false;
                navMeshAgent.speed = runSpeed;
                navMeshAgent.stoppingDistance = atkDis / 100;
                navMeshAgent.isStopped = false;
                break;
            case AIState.ChaseOver:
                StartCoroutine(ChaseOver());
                break;
            case AIState.Attack:

                break;
            case AIState.ReadyToEscape:
                anim.Play("Idle_1");
                StartCoroutine(ReadyToEscape());
                break;
            case AIState.Escape:
                navMeshAgent.speed = runSpeed;
                float randomNum = Random.Range(10f, 20f);
                point = new Vector3(randomNum + transform.position.x, transform.position.y, transform.position.z + randomNum);
                navMeshAgent.destination = point;
                if (CheckClipName("Run_1"))
                    anim.Play("Run_1");
                else
                {
                    anim.Play("Walk_1");
                    anim.speed = runSpeed / 1.5f;
                }
                break;
            case AIState.EscapeOver:
                StartCoroutine(EscapeOver());
                break;
            case AIState.Hurt:
                PlayHurtAnim();
                break;
            case AIState.Die:
                Die();
                break;
        }
    }

    public virtual void UpdateStateInfo()
    {
        switch (AIState)
        {
            case AIState.Idle:
                break;
            case AIState.Patrol:
                if (!navMeshAgent.pathPending && !isWalking)
                {
                    isWalking = true;
                    if (!canFly) anim.Play("Walk_1");
                }
                if (!navMeshAgent.pathPending && navMeshAgent.hasPath)
                {
                    if (!canFly) anim.Play("Walk_1");
                    else anim.Play("Fly_01");
                }
                if (Vector3.Distance(transform.position, new Vector3(startPoint.x, transform.position.y, startPoint.z)) >= territorialLimits * 0.8)
                {
                    navMeshAgent.destination = startPoint;
                }
                if (isWalking && !navMeshAgent.hasPath)
                {
                    isWalking = false;
                    SetEnemyState(AIState.Idle);
                }
                if (canFly && navMeshAgent.baseOffset < 10) navMeshAgent.baseOffset += .05f;
                attackTarget = GetNearTarget(player);
                float dis = GetDistanceWithTarget(DisUnit.M, attackTarget, true);
                if (dis <= safeDistance)
                {
                    if (enemyAtkType == EnemyAtkType.ActiveAtk && Vector3.Distance(attackTarget.transform.position, startPoint) <= territorialLimits * 1.2)//主动攻击
                        SetEnemyState(AIState.ReadyToChase);
                    else if (enemyAtkType == 0)//逃跑
                        SetEnemyState(AIState.ReadyToEscape);
                }
                break;
            case AIState.ReadyToChase:
                if (isCanTrun)
                {
                    Vector3 vec = (player.transform.position - transform.position);
                    Quaternion rotate = Quaternion.LookRotation(vec);
                    transform.localRotation = Quaternion.Lerp(transform.localRotation, rotate, 0.05f);
                }
                break;
            case AIState.Chase:
                attackTarget = GetNearTarget(player);
               // Debug.Log("距离玩家:"+GetDistanceWithTarget(DisUnit.CM, attackTarget));
               // Debug.Log("攻击距离:" + atkDis);
               // Debug.Log("玩家:" + CheckTargetIsForword(attackTarget.transform.position, true));
               // && CheckTargetIsForword(attackTarget.transform.position, true)
                if (GetDistanceWithTarget(DisUnit.CM, attackTarget) <= atkDis )
                {              
                    Debug.Log("攻击开始");
                    SetEnemyState(AIState.Attack);
                    return;
                }
                if (IsChaseOver()) //safeDistance * 1.2
                {
                    SetEnemyState(AIState.ChaseOver);
                    if (!canFly)
                    {
                        if (CheckClipName("Idle_02"))
                            anim.Play("Idle_02");
                        else
                            anim.Play("Idle_1");
                    }
                    navMeshAgent.speed = 0;
                    navMeshAgent.velocity = Vector3.zero;
                    return;
                }
                navMeshAgent.destination = attackTarget.transform.position;
                if (!canFly)
                {
                    if (CheckClipName("Run_1"))
                        anim.Play("Run_1");
                    else
                        anim.Play("Walk_1");
                }
                else
                {
                    if (navMeshAgent.baseOffset > 1.3f && Mathf.Abs(transform.position.y - attackTarget.transform.position.y) > 0.5f) navMeshAgent.baseOffset -= 0.05f;
                    anim.Play("Fly_01");
                }
                break;
            case AIState.Escape:
                if (GetDistanceWithTarget(DisUnit.M, attackTarget) >= safeDistance * 1.2 && !isHurtting)
                {
                    anim.speed = 1;                   
                    SetEnemyState(AIState.EscapeOver);
                    if (CheckClipName("Idle_02"))
                        anim.Play("Idle_02");
                    else
                        anim.Play("Idle_1");
                    navMeshAgent.speed = 0;
                    navMeshAgent.velocity = Vector3.zero;
                }
                if (Vector3.Distance(transform.position, startPoint) >= territorialLimits * 1.2)
                {
                    isEscapeBack = true;
                    navMeshAgent.destination = startPoint;
                }
                if (Vector3.Distance(transform.position, startPoint) <= 10 && isEscapeBack)
                {
                    isEscapeBack = false;
                    navMeshAgent.destination = GetRandomPos();
                }
                break;
            case AIState.Attack:
                Attack();
                break;
            case AIState.Die:
                if (canFly && navMeshAgent.baseOffset > 0)
                {
                    navMeshAgent.baseOffset -= .5f;
                    if (navMeshAgent.baseOffset < 0) navMeshAgent.enabled = false;
                }
                break;
        }
    }

    private bool IsChaseOver()
    {        
        if (Vector3.Distance(attackTarget.transform.position, startPoint) >= territorialLimits * 1.2)
            return true;
        return false;
    }

    public void Attack()
    {
        if (!isAttack && player.GetComponent<PlayerCtrl>().currentState != PlayerState.Die)
        {            
            StartCoroutine(AttackTime());
            canShowHurt = false;
            isAttack = true;
            waitAnim = true;
            if (!canFly)
            {
                navMeshAgent.velocity = Vector3.zero;
                navMeshAgent.isStopped = true;
            }
            if (CheckClipName("Atk_2"))
            {
                var atkString = "Atk_" + Random.Range(1, 3);
                anim.Play(atkString);
            }
            else
                anim.Play("Atk_1");           
        }
    }

    public void AttackEvent()
    {
        if (GetDistanceWithTarget(DisUnit.CM, attackTarget) - PlayerCtrl.Instance.meshRenderer.localBounds.size.y * 100 / 2 <= atkDis && CheckTargetIsForword(attackTarget.transform.position, false))
        {
            Debug.Log("一次攻击");
            PlayerCtrl.Instance.SetHp(-atkValue);
        }
    }

    public void AttackOverEvent()
    {
        canShowHurt = true;
        waitAnim = false;
        if (!canFly)
        {
            if (CheckClipName("Idle_02"))
                anim.Play("Idle_02");
            else
                anim.Play("Idle_1");
        }
        else
            anim.Play("Fly_01");
        if (navMeshAgent.enabled)
            navMeshAgent.isStopped = false;
        SetEnemyState(AIState.Chase);
    }
    private Vector3 GetRandomPos()//获取随机点位
    {
        var randX = Random.Range(-territorialLimits, territorialLimits);
        var randZ = Random.Range(-territorialLimits, territorialLimits);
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

    public virtual void SetHp(int value)
    {
        hp += value;
       
       // GameObject effct = AssetsManager.instance.GetEffect(PathData.Blood, transform.GetChild(transform.childCount - 2).gameObject);
       // var particle = effct.GetComponent<ParticleSystem>().main;
        //if (boundSizeY < 2) particle.startSize = 2;
        //else if (boundSizeY < 10) particle.startSize = 5;
        if (isDying)
        {
            //if (GameScene.instance.player.currentEnemy == this)
            //{
            //    GameScene.instance.gamePanel.tame_bt.SetActive(false);
            //    if (DataManager.instance.saveModuleData.guideStep == 10) GuidanceMananger.instance.fingerImg.gameObject.SetActive(false);
            //}
            //isDying = false;
            //if (AICollider) AICollider.enabled = false;
            //anim.SetBool("isDying", false);
            //hpPanel.GetComponent<HeadHPPanel>().state.text = "已昏迷...";
            //if (GameScene.instance.player.optionalEnemys.Contains(this)) GameScene.instance.player.optionalEnemys.Remove(this);
            return;
        }
      //  hpPanel.GetComponent<HeadHPPanel>().UpdateHeadPanel(this);
        if (hp <= 0 && !isDying)
        {
            anim.SetBool("isDying", true);
            isDying = true;
            SetEnemyState(AIState.Die);
            return;
        }
        if (value < 0)
        {
            dissolve.HurtFade();
            waitAnim = true;            
        }
    }

    private void PlayHurtAnim()
    {
        if (canShowHurt)
        {
            anim.Play("Hurt");
            var randNum = Random.Range(-1, 1);
            if (randNum >= 0 && AIState == AIState.Attack)
            {
                anim.Play("Hurt");
            }
            else if (AIState != AIState.Hurt)
                anim.Play("Hurt");
        }
        else
        {
            if (enemyAtkType == 0)
                SetEnemyState(AIState.Escape);
            else
            {
                SetEnemyState(AIState.Chase);
            }
        }
    }

    public virtual void Die()
    {       
       
        anim.Play("Die");
        if (AITrigger) AITrigger.enabled = true;        
        AICollider.center = AITrigger.center;      
       
        transform.SetParent(dieEnemys);       
        navMeshAgent.velocity = Vector3.zero;       
        if (!canFly) navMeshAgent.enabled = false;
        StopAllCoroutines();
        Reborn();
        
        hpPanel.GetComponent<HeadHPPanel>().ShowResetTimeCount();       
       
        if (fireEffectObj) fireEffectObj.transform.SetParent(null);
    }

    IEnumerator ChaseOver()
    {       
        yield return new WaitForSeconds(1);
        isChaseOver = true;
        SetEnemyState(AIState.Patrol);
    }

    IEnumerator EscapeOver()
    {       
        yield return new WaitForSeconds(1);        
        SetEnemyState(AIState.Patrol);
    }

    IEnumerator ReadyToChase()
    {
        navMeshAgent.speed = 0;
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(TurnToPlayer());
    }
    IEnumerator TurnToPlayer()
    {
        if (!canFly) anim.CrossFade("Walk_1", 0);
        isCanTrun = true;
        yield return new WaitForSeconds(0.5f);
        SetEnemyState(AIState.Chase);

    }
    IEnumerator ReadyToEscape()
    {
        navMeshAgent.speed = 0;
        yield return new WaitForSeconds(0.5f);
        SetEnemyState(AIState.Escape);
    }
    IEnumerator StartPatrol()
    {
        yield return new WaitForSeconds(0.5f);
        SetEnemyState(AIState.Patrol);
    }

    IEnumerator WaitReborn()
    {        
        yield return new WaitForSeconds(resetTime);
        AIState = AIState.Idle;
        if (AITrigger) AITrigger.enabled = false;
        AICollider.enabled = true;
        navMeshAgent.enabled = true;

        enemyBornCtr.ReBorn(enemyType);

        hpPanel.GetComponent<HeadHPPanel>().ResetPanel();
        AICollider.center = colliderPos;
    }

    public void PlayRunSound()
    {
        Debug.Log("PlayRunSound");
    }
}

