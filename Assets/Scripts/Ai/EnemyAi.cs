using cakeslice;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAi : BaseAi
{
    public EnemyType enemyType;
    private Vector3 point;
    private Vector3 startPoint;//起始点

    public EnemyInfo currentEnemyInfo;

    private bool isWalking = false;   
  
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
    
    private Vector3 colliderPos;  

    public Transform hpPanel;
    HeadHPPanel headHPPanel;

    public float dieTime;
    private float boundSizeY;
    private float scale;  
    public Dissolve dissolve;

    public GameObject player;
    public Transform OutLineNode;
  //  SkinnedMeshRenderer[] meshRenderers;
   // bool isIn = true;
    public GameObject OutDoor;
    private void Awake()
    {        
        if (dissolve != null)
            dissolve.GetMeterials();
        TryGetComponent(out navMeshAgent);
        TryGetComponent(out anim);
        TryGetComponent(out navMeshAgent);            
        colliderPos = AICollider.center;
        headHPPanel = hpPanel.GetComponent<HeadHPPanel>();
        player = GameObject.FindGameObjectWithTag("Player").gameObject;
        if (enemyType == EnemyType.巨鲲)
        {
            OutDoor = GameObject.Find("SeaScene/BigSceneDoor").gameObject;
        }
        if (OutDoor)
            OutDoor.SetActive(false);
    }

    private void Start()
    {        
      //  meshRenderers = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
    }   

    public bool isChaseAi = false;
    public void SetFreeChaseAi()//释放追击Ai
    {
        currentEnemyInfo.aiName = "平头哥·" + currentEnemyInfo.aiName;
        currentEnemyInfo.lv = PlayerTable.Instance.lv += 3;
        headHPPanel.InitData(currentEnemyInfo.lv, currentEnemyInfo.aiName);
        currentEnemyInfo.maxHp = PlayerTable.Instance.atkValue * 30f;
        currentEnemyInfo.hp = currentEnemyInfo.maxHp;
        currentEnemyInfo.atkValue = PlayerTable.Instance.hp / 20;
        currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
        currentEnemyInfo.territorialLimits = 600;
        currentEnemyInfo.resetTime = 99999;
        currentEnemyInfo.walkSpeed = 3f;
        currentEnemyInfo.runSpeed = 4.5f;
        SetEnemyState(AIState.Chase);
        isChaseAi = true;
    }

    float[] scales = { 1f, 1.5f, 2f };
    public void InitData(Vector3 pos)
    {
        currentEnemyInfo = EnemyTable.Instance.GetEnemyInfo(enemyType);
        scale = scales[Random.Range(0, scales.Length)];
        switch (scale)
        {
            case 1f:                
                break;
            case 1.5f:
                currentEnemyInfo.lv += 1;
                currentEnemyInfo.hp *= 1.1f;
                currentEnemyInfo.maxHp = currentEnemyInfo.hp;
                currentEnemyInfo.atkValue *= 1.1f;
                currentEnemyInfo.exp *= 1.1f;
                break;
            case 2:
                currentEnemyInfo.lv += 3;
                currentEnemyInfo.hp *= 1.3f;
                currentEnemyInfo.maxHp = currentEnemyInfo.hp;
                currentEnemyInfo.atkValue *= 1.3f;
                currentEnemyInfo.exp *= 1.3f;
                break;
        }

        headHPPanel.InitData(currentEnemyInfo.lv, currentEnemyInfo.aiName);
        isDying = false;       
        transform.localScale *= scale;

        currentEnemyInfo.atkDis *= scale + .1f;

        if (pos != Vector3.zero)
        {
            navMeshAgent.Warp(pos);
            startPoint = pos;
            if (dissolve != null)
                dissolve.FadeIn();
        }
        else
            startPoint = transform.position;
        navMeshAgent.enabled = true;       
        boundSizeY = transform.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh.bounds.size.y * scale;
        SetEnemyState(AIState.Idle);
        currentWSpeed = currentEnemyInfo.walkSpeed;
        currentRSpeed = currentEnemyInfo.runSpeed;
        Messenger.AddListener("BossComing", delegate
        {
            if (isChaseAi == false)
            {
                TimeManager.DelayCallBack(0.5f, delegate
                {
                    SetEnemyState(AIState.Escape);
                    currentEnemyInfo.walkSpeed += 6;
                    currentEnemyInfo.runSpeed += 6;
                    anim.speed *= 2;
                    TimeManager.DelayCallBack(20, delegate
                    {
                        currentEnemyInfo.walkSpeed = currentWSpeed;
                        currentEnemyInfo.runSpeed = currentRSpeed;
                        anim.speed = 1;
                    });
                });
            }
        });       
    }

    //public void ShowAi(bool isShow)
    //{
    //    for (int i = 0; i < meshRenderers.Length; i++)
    //        meshRenderers[i].enabled = isShow;
    //    headHPPanel.gameObject.SetActive(isShow);
    //}

    float currentWSpeed = 0;
    float currentRSpeed = 0;
    void FixedUpdate()
    {
        //if (isIn || isChaseAi || enemyType == EnemyType.巨鲲)
            UpdateStateInfo();
        //if (enemyType == EnemyType.巨鲲)
        //    return;
        //if (isChaseAi == false && isDying == false)
        //{
        //    if (Time.frameCount % 10 == 0)
        //    {
        //        if (Vector3.Distance(player.transform.position, transform.position) >= 40)
        //        {
        //            anim.enabled = false;
        //            if (navMeshAgent.isOnNavMesh)
        //                navMeshAgent.isStopped = true;
        //            ShowAi(false);
        //            isIn = false;
        //        }
        //        else
        //        {
        //            anim.enabled = true;
        //            if (navMeshAgent.isOnNavMesh)
        //                navMeshAgent.isStopped = false;
        //            ShowAi(true);
        //            isIn = true;
        //        }
        //    }
        //}
    }

    public void SetEnemyState(AIState state)
    {
        if (currentEnemyInfo.hp <= 0 && state != AIState.Die) return;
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
                    point = startPoint;
                isChaseOver = false;
                if (!navMeshAgent.isOnNavMesh)
                    SetEnemyState(AIState.Idle);
                if (navMeshAgent.isOnNavMesh)
                    navMeshAgent.destination = point;
                navMeshAgent.speed = currentEnemyInfo.walkSpeed;
                navMeshAgent.stoppingDistance = 0;
                break;
            case AIState.ReadyToChase:
                if (!canFly) anim.Play("Idle_1");
                StartCoroutine(ReadyToChase());
                break;
            case AIState.Chase:
                isCanTrun = false;
                navMeshAgent.speed = currentEnemyInfo.runSpeed;
                navMeshAgent.stoppingDistance = currentEnemyInfo.atkDis / 100;
                if (navMeshAgent.isOnNavMesh)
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
                if (navMeshAgent.enabled && gameObject.activeInHierarchy)
                {
                    navMeshAgent.speed = currentEnemyInfo.runSpeed;
                    float randomNum = Random.Range(10f, 20f);
                    point = new Vector3(randomNum + transform.position.x, transform.position.y, transform.position.z + randomNum);
                    if (navMeshAgent.isOnNavMesh)
                        navMeshAgent.destination = point;
                    if (CheckClipName("Run_1"))
                        anim.Play("Run_1");
                    else
                    {
                        anim.Play("Walk_1");
                        anim.speed = currentEnemyInfo.runSpeed / 1.5f;
                    }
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
            case AIState.Trudge:
                navMeshAgent.speed = currentEnemyInfo.runSpeed;
                float randomNum1 = Random.Range(20f, 30f);
                point = new Vector3(randomNum1 + transform.position.x, transform.position.y, transform.position.z + randomNum1);
                navMeshAgent.destination = point;
                if (CheckClipName("Run_1"))
                    anim.Play("Run_1");
                else
                {
                    anim.Play("Walk_1");
                    anim.speed = currentEnemyInfo.runSpeed / 1.5f;
                }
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
                if (Vector3.Distance(transform.position, new Vector3(startPoint.x, transform.position.y, startPoint.z)) >= currentEnemyInfo.territorialLimits * 0.8)
                {
                    navMeshAgent.destination = startPoint;
                }
                if (isWalking && !navMeshAgent.hasPath)
                {
                    isWalking = false;
                    SetEnemyState(AIState.Idle);
                }
                if (canFly && navMeshAgent.baseOffset < 10) navMeshAgent.baseOffset += .05f;
                attackTarget = player;
                float dis = GetDistanceWithTarget(DisUnit.M, attackTarget, true);
                if (dis <= currentEnemyInfo.safeDistance)
                {
                    if (currentEnemyInfo.enemyAtkType == EnemyAtkType.ActiveAtk && Vector3.Distance(attackTarget.transform.position, startPoint) <= currentEnemyInfo.territorialLimits * 1.2)//主动攻击
                        SetEnemyState(AIState.ReadyToChase);
                    else if (currentEnemyInfo.enemyAtkType == EnemyAtkType.PassiveAtk)//逃跑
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
                attackTarget = player;
                if (GetDistanceWithTarget(DisUnit.CM, attackTarget) <= currentEnemyInfo.atkDis && CheckTargetIsForword(attackTarget.transform.position, true))
                {              
                   // Debug.Log("攻击开始");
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
                if (navMeshAgent.isOnNavMesh)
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
                if (GetDistanceWithTarget(DisUnit.M, attackTarget) >= currentEnemyInfo.safeDistance * 1.2 && !isHurtting)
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
                if (Vector3.Distance(transform.position, startPoint) >= currentEnemyInfo.territorialLimits * 1.2)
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
            case AIState.Trudge:
                TotalTime += Time.deltaTime;
                if (TotalTime >= 15f)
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
                if (Vector3.Distance(transform.position, startPoint) >= currentEnemyInfo.territorialLimits * 2)
                {
                    isEscapeBack = true;
                    navMeshAgent.destination = startPoint;
                }
                if (Vector3.Distance(transform.position, startPoint) <= 15 && isEscapeBack)
                {
                    isEscapeBack = false;
                    navMeshAgent.destination = GetRandomPos();
                }
                break;
        }
    }

    float TotalTime = 0;
    private bool IsChaseOver()
    {        
        if (Vector3.Distance(attackTarget.transform.position, startPoint) >= currentEnemyInfo.territorialLimits * 1.2)
            return true;
        return false;
    }

    public void Attack()
    {
        if (!isAttack && PlayerCtrl.Instance.isDie == false)
        {
            StartCoroutine(AttackTime());
            canShowHurt = false;
            isAttack = true;           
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

    #region 帧事件
    public void AttackEvent()
    {
        PlaySound(atk);
        if (PlayerCtrl.Instance.isGod == false)
        {
            if (GetDistanceWithTarget(DisUnit.CM, attackTarget) - PlayerCtrl.Instance.meshRenderer.localBounds.size.y * 100 / 2 <= currentEnemyInfo.atkDis && CheckTargetIsForword(attackTarget.transform.position, false))
            {
                GameObject effct = Instantiate(EffectTable.Instance.GetEffect(EffectType.Blood),
                       new Vector3(transform.position.x, transform.position.y + 1.0f, transform.position.z) + transform.forward,
                       Quaternion.identity);


                float damage = 0;
                if (currentEnemyInfo.atkValue < PlayerTable.Instance.def)
                    damage = currentEnemyInfo.atkValue * UnityEngine.Random.Range(0.85f, 1.15f);
                else
                    damage = (currentEnemyInfo.atkValue /*- PlayerTable.Instance.def*/) * 1 * UnityEngine.Random.Range(0.85f, 1.15f);
                PlayerCtrl.Instance.UpdatePlayerHp(damage);
            }
        }
    }
    public void AttackOverEvent()
    {
        canShowHurt = true;       
        if (!canFly)
        {
            if (CheckClipName("Idle_02"))
                anim.Play("Idle_02");
            else
                anim.Play("Idle_1");
        }
        else
            anim.Play("Fly_01");
        if (navMeshAgent.isOnNavMesh)
            navMeshAgent.isStopped = false;
        SetEnemyState(AIState.Chase);
    }
    public void PlayRunSound()
    {       
    }
    #endregion

    private Vector3 GetRandomPos()//获取随机点位
    {
        var randX = Random.Range(-currentEnemyInfo.territorialLimits, currentEnemyInfo.territorialLimits);
        var randZ = Random.Range(-currentEnemyInfo.territorialLimits, currentEnemyInfo.territorialLimits);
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

    public void UpdateEnemyHp(float damage)
    {       
        currentEnemyInfo.hp -= damage;        
        headHPPanel.ShowEnemyInfo(damage / currentEnemyInfo.maxHp); 
        if (isDying)
        {
            isDying = false;
            if (AICollider) AICollider.enabled = false;           
            return;
        }       
        if (currentEnemyInfo.hp <= 0 && !isDying)
        {           
            isDying = true;
            SetEnemyState(AIState.Die);
            return;
        }
        if (damage > 0)
        {
            if (dissolve)
            {
                dissolve.HurtFade();
            }             
        }
        if (enemyType == EnemyType.巨鲲)
            return;

        if (isChaseAi == false)
        {
            if (currentEnemyInfo.enemyAtkType == EnemyAtkType.PassiveAtk)
            {
                currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
                SetEnemyState(AIState.Chase);
            }

            if (currentEnemyInfo.hp <= currentEnemyInfo.maxHp / 3)
            {
                if (currentEnemyInfo.enemyAtkType == EnemyAtkType.ActiveAtk)
                {
                    currentEnemyInfo.enemyAtkType = EnemyAtkType.PassiveAtk;
                    SetEnemyState(AIState.Escape);
                }
            }
        }
    }   

    private void PlayHurtAnim()
    {
        if (canShowHurt)
        {
            PlaySound(hurt);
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
            if (currentEnemyInfo.enemyAtkType == EnemyAtkType.PassiveAtk)
                SetEnemyState(AIState.Escape);
            else
                SetEnemyState(AIState.Chase);
        }
    }
    public virtual void Die()
    {
        PlaySound(die);
        anim.Play("Die");
        if (AITrigger) AITrigger.enabled = true;        
        AICollider.center = AITrigger.center;

        AICollider.enabled = false;          
        navMeshAgent.velocity = Vector3.zero;       
        if (!canFly) navMeshAgent.enabled = false;
        StopAllCoroutines();            
       
        CancelInvoke("AutoReceive");
        
            TimeManager.DelayCallBack(currentEnemyInfo.resetTime, delegate
            {
                if (gameObject)
                {
                    gameObject.SetActive(true);
                    gameObject.layer = LayerMask.NameToLayer("Enemy");
                    isDying = false;
                    isAttack = false;
                    AICollider.enabled = true;
                    currentEnemyInfo.hp = currentEnemyInfo.maxHp;
                    headHPPanel.ShowEnemyInfo(-1f);
                    if (dissolve)
                        dissolve.FadeIn();
                    var pos = RandomPoint(transform.position, 40);
                    if (pos != Vector3.zero)
                    {
                        navMeshAgent.Warp(pos);
                        startPoint = pos;
                        if (dissolve != null)
                            dissolve.FadeIn();
                    }
                    else
                        startPoint = transform.position;
                    navMeshAgent.enabled = true;
                    boundSizeY = transform.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh.bounds.size.y * scale;
                    SetEnemyState(AIState.Idle);
                }
            });

        if (OutDoor)
        {
            TimeManager.DelayCallBack(3, delegate
            {
                OutDoor.SetActive(true);
                OutDoor.transform.localPosition = transform.localPosition;
            });
        }        
    }

    Vector3 RandomPoint(Vector3 center, float range)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * range;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, 1.0f, NavMesh.AllAreas))
        {
            return hit.position;          
        }
        
        return Vector3.zero;
    }

    IEnumerator ChaseOver()
    {       
        yield return new WaitForSeconds(1);
        isChaseOver = true;
        SetEnemyState(AIState.Patrol);
        AutoLifeBack();
    }

    IEnumerator EscapeOver()
    {       
        yield return new WaitForSeconds(1);        
        SetEnemyState(AIState.Patrol);
        AutoLifeBack();
    }

    IEnumerator ReadyToChase()
    {
        navMeshAgent.speed = 0;
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(TurnToPlayer());
        CancelInvoke("AutoReceive");
    }
    IEnumerator TurnToPlayer()
    {
        if (!canFly) anim.CrossFade("Walk_1", 0);
        isCanTrun = true;
        yield return new WaitForSeconds(0.5f);
        SetEnemyState(AIState.Chase);
        CancelInvoke("AutoReceive");
    }
    IEnumerator ReadyToEscape()
    {
        navMeshAgent.speed = 0;
        yield return new WaitForSeconds(0.5f);
        SetEnemyState(AIState.Escape);
        CancelInvoke("AutoReceive");
    }
    IEnumerator StartPatrol()
    {
        yield return new WaitForSeconds(0.5f);
        SetEnemyState(AIState.Patrol);
    }


    void AutoLifeBack()//自动恢复
    {
        if (currentEnemyInfo.hp < currentEnemyInfo.maxHp)
        {
            Messenger.Broadcast("ShowEnemyInfo", currentEnemyInfo, false);
            InvokeRepeating("AutoReceive", 6, 3);
        }
    }

    void AutoReceive()
    {       
        UpdateEnemyHp(-currentEnemyInfo.hpReceiveRate);
        PlayerCtrl.Instance.HUDRoot.NewText("+ " + (int)currentEnemyInfo.hpReceiveRate, this.transform, Color.red, 4, 20f, -0.5f, 0f, bl_Guidance.Recover);
        if (currentEnemyInfo.hp >= currentEnemyInfo.maxHp)
        {
            CancelInvoke("AutoReceive");
            currentEnemyInfo.hp = currentEnemyInfo.maxHp;
        }
    }
}

