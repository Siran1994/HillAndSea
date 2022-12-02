using System.Collections;
using UnityEngine;
public class EnemyAi : BaseAi
{
    public EnemyType enemyType;
    private Vector3 point;
    private Vector3 startPoint;//ÆðÊ¼µã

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
    SkinnedMeshRenderer[] meshRenderers; 
    public GameObject OutDoor;
    Vector3 tmpScale = Vector3.zero;
    EnemyAtkType TmpatkType = EnemyAtkType.DoNo;

    public GameObject skillPre;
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
        if (enemyType == EnemyType.¾Þöï)
        {
            OutDoor = GameObject.Find("SeaScene/BigSceneDoor").gameObject;
        }
        if (enemyType == EnemyType.¾ÅÎ²)
        {
            if (GameManager.Instance.isGodWarMode)
                OutDoor = GameObject.Find("GAndDScene/BigSceneDoor").gameObject;
            else
                OutDoor = GameObject.Find("FoxScene/BigSceneDoor").gameObject;
        }
        if (OutDoor)
            OutDoor.SetActive(false);

        AITrigger.enabled = false;
    }

    private void Start()
    {        
        meshRenderers = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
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
        isHavedChaseAi = false;
        if (GameManager.Instance.isGodWarMode)
        {
            Skill();                    
        }       
    }   

    

    public bool isChaseAi = false;
    static bool isHavedChaseAi = false;
    public void SetFreeChaseAi()//ÊÍ·Å×·»÷Ai
    {
        if (isHavedChaseAi == false)
        {
            isChaseAi = true;
            isHavedChaseAi = true;
            currentEnemyInfo.aiName = "ÒìÊÞÁÔÊÖ¡¤" + currentEnemyInfo.aiName;
            var lv = PlayerTable.Instance.lv;
            currentEnemyInfo.lv = lv + 3;
            headHPPanel.InitData(currentEnemyInfo.lv, currentEnemyInfo.aiName);
            currentEnemyInfo.maxHp = PlayerTable.Instance.atkValue * 30f;
            currentEnemyInfo.hp = currentEnemyInfo.maxHp;
            currentEnemyInfo.atkValue = PlayerTable.Instance.hp / 10;
            currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
            currentEnemyInfo.territorialLimits = 600;
            currentEnemyInfo.resetTime = 99999;
            currentEnemyInfo.walkSpeed = 3f;
            currentEnemyInfo.runSpeed = 4.5f;
            SetEnemyState(AIState.Chase);
            ShowAi(true);
            PlayerPrefs.SetInt("HaveCHaseAi", 1);
        }
    }

    float[] scales = { 1f, 1.5f, 1.75f };
    public void InitData(Vector3 pos)
    {
        currentEnemyInfo = EnemyTable.Instance.GetEnemyInfo(enemyType);
        scale = scales[Random.Range(0, scales.Length)];
        if (enemyType == EnemyType.¾ÅÎ²)
            scale = 1;       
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
            case 1.75f:
                currentEnemyInfo.lv += 3;
                currentEnemyInfo.hp *= 1.3f;
                currentEnemyInfo.maxHp = currentEnemyInfo.hp;
                currentEnemyInfo.atkValue *= 1.3f;
                currentEnemyInfo.exp *= 1.3f;
                break;
        }
        #region ³Ô¼¦Ä£Ê½
        if (GameManager.Instance.isGodWarMode == true)
        {
            scale = GDModeData.Instance.EnemyVolumeCount;
            currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
            currentEnemyInfo.lv = 0;
            currentEnemyInfo.hp = GDModeData.Instance.m_Hp;
            currentEnemyInfo.maxHp = GDModeData.Instance.m_MaxHp;
            currentEnemyInfo.atkValue = GDModeData.Instance.m_Atk;            
            currentEnemyInfo.walkSpeed = GDModeData.Instance.walkSpeed;
            currentEnemyInfo.runSpeed = GDModeData.Instance.MonsterRunSpeed;
            currentEnemyInfo.territorialLimits = GDModeData.Instance.EnemyLordCircle;
            currentEnemyInfo.safeDistance = GDModeData.Instance.EnemyLordCircle;
            currentEnemyInfo.atkDis = GDModeData.Instance.EnemyAtkDis;
            if (enemyType == EnemyType.ÐÌÌì)
            {
                currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
                currentEnemyInfo.lv = 60;
                currentEnemyInfo.hp = 130000;
                currentEnemyInfo.maxHp = 130000;
                currentEnemyInfo.atkValue = 1300;                
                currentEnemyInfo.walkSpeed = 40;
                currentEnemyInfo.runSpeed = 60;
                currentEnemyInfo.territorialLimits = 400;
                currentEnemyInfo.safeDistance = 300;
                currentEnemyInfo.atkDis = 500;
            }
        }
        #endregion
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
        TmpatkType = currentEnemyInfo.enemyAtkType;
    }

    private void OnEnable()
    {
        SetEnemyState(AIState.Idle);        
    }
    public void ShowAi(bool isShow)
    {
        for (int i = 0; i < meshRenderers.Length; i++)
            meshRenderers[i].enabled = isShow;
        headHPPanel.gameObject.SetActive(isShow);
        anim.enabled = isShow;
        if (navMeshAgent.isOnNavMesh)
            navMeshAgent.isStopped = !isShow;
    }

    float currentWSpeed = 0;
    float currentRSpeed = 0;
    float disDis = 40f;
    void Update()
    {
        UpdateStateInfo();
        if (isChaseAi == false && isDying == false)
        {
            if (currentEnemyInfo.enemyType == EnemyType.¾Þöï || currentEnemyInfo.enemyType == EnemyType.¾ÅÎ²)
                return;
            if (Time.frameCount % 20 == 0)
            {
                disDis = GameManager.Instance.isGodWarMode ? 400f : 50f;
                if (Vector3.Distance(player.transform.position, transform.position) >= disDis)
                    ShowAi(false);
                else
                    ShowAi(true);
            }
        }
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
                if (navMeshAgent.isOnNavMesh)
                    SetEnemyState(AIState.Patrol);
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
                isFocusPlayer = true;
                SetFreeSkill(2);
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
                isFocusPlayer = true;
                SetFreeSkill(3);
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
                    if (currentEnemyInfo.enemyAtkType == EnemyAtkType.ActiveAtk && Vector3.Distance(attackTarget.transform.position, startPoint) <= currentEnemyInfo.territorialLimits * 1.2)//Ö÷¶¯¹¥»÷
                        SetEnemyState(AIState.ReadyToChase);
                    else if (currentEnemyInfo.enemyAtkType == EnemyAtkType.PassiveAtk)//ÌÓÅÜ
                        SetEnemyState(AIState.ReadyToEscape);                    
                }
                break;
            case AIState.ReadyToChase:
                if (isCanTrun)
                {                   
                    Vector3 vec = (player.transform.position - transform.position);
                    Quaternion rotate = Quaternion.LookRotation(vec);
                    transform.localRotation = Quaternion.Lerp(transform.localRotation, rotate, 0.1f);                   
                }
                break;
            case AIState.Chase:
                attackTarget = player;
                if (GetDistanceWithTarget(DisUnit.CM, attackTarget) <= currentEnemyInfo.atkDis /*&& CheckTargetIsForword(attackTarget.transform.position, true)*/)
                {                    
                    SetEnemyState(AIState.Attack);
                    return;
                }
                if (IsChaseOver()) //safeDistance * 1.2
                {
                    SetEnemyState(AIState.ChaseOver);
                    if (!canFly)
                    {                       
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
                if (GetDistanceWithTarget(DisUnit.M, attackTarget) >= currentEnemyInfo.safeDistance * 1.5 && !isHurtting)
                {
                    anim.speed = 1;                   
                    SetEnemyState(AIState.EscapeOver);
                    if (CheckClipName("Run_1"))
                        anim.Play("Run_1");
                    else
                        anim.Play("Walk_1");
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
        if (Vector3.Distance(player.transform.position, startPoint) >= currentEnemyInfo.territorialLimits * 1.2)
            return true;
        return false;
    }
    GameObject SkillGo;
    Skill EnemySkill;
    void Skill()
    {
        if (SkillGo == null && skillPre)
            SkillGo = Instantiate(skillPre, transform);
        if (EnemySkill == null && SkillGo != null)
            EnemySkill = SkillGo.GetComponent<Skill>();        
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
                if (navMeshAgent.isOnNavMesh)
                    navMeshAgent.isStopped = true;
            }
            if (enemyType == EnemyType.ÐÌÌì)
            {
                var atkString = "Atk_" + Random.Range(1, 6);
                anim.Play(atkString);
                if (GetDistanceWithTarget(DisUnit.M, attackTarget) > 30)
                {
                    SetEnemyState(AIState.Chase);
                }
                Debug.Log("¾àÀëÍæ¼Ò" + GetDistanceWithTarget(DisUnit.M, attackTarget));
            }
            else
            {
                if (CheckClipName("Atk_2"))
                {
                    var atkString = "Atk_" + Random.Range(1, 3);
                    anim.Play(atkString);
                }
                else
                    anim.Play("Atk_1");
            }
        }       
    }

    #region ¾ÅÎ²×¨Êô
    [HideInInspector]
    public GameObject ÉÁµç, ºü»ð, µØÑÜ»ð;

    public void SetFreeSkill(int index)
    {
        if (enemyType == EnemyType.¾ÅÎ²)
        {
            switch (index)
            {
                case 1:
                    if (Random.Range(0, 10) < 5)
                        return;
                    ÉÁµç.SetActive(true);
                    ÉÁµç.transform.parent = null;
                    ÉÁµç.transform.position = PlayerCtrl.Instance.transform.position;
                    break;
                case 2:                   
                    ºü»ð.SetActive(true);                                   
                    break;
                case 3:
                    µØÑÜ»ð.SetActive(true);                   
                    break;
            }
            isFocusPlayer = false;
        }       
    }
    private bool isFocusPlayer = false;
    private void LateUpdate()
    {
        if (isFocusPlayer && enemyType == EnemyType.¾ÅÎ²)
            FocusPlayer();
    }
    private void FocusPlayer()
    {
        Quaternion landRotation = Quaternion.LookRotation(PlayerCtrl.Instance.transform.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, landRotation, Time.deltaTime * 2f);
    }
    #endregion

    #region Ö¡ÊÂ¼þ   
    public void AttackEvent()
    {
        if (PlayerCtrl.Instance.isGod)
            return;
        if (Random.Range(0, 100) <= 30 && EnemySkill != null)
        {
            EnemySkill.SetFree();
            return;
        }           
        SetFreeSkill(1);
        PlaySound(atk);
        if (GetDistanceWithTarget(DisUnit.CM, attackTarget) - PlayerCtrl.Instance.meshRenderer.localBounds.size.y * 100 / 2 <= currentEnemyInfo.atkDis /*&& CheckTargetIsForword(attackTarget.transform.position, false)*/)
        {            
            GameObject effct = Instantiate(EffectTable.Instance.GetEffect(0),
                   PlayerCtrl.Instance.PlayerModel.GetComponent<PlayerModelCtrl>().AtkPos.position,
                   Quaternion.identity);
            float damage = 0;
            if (GameManager.Instance.isGodWarMode)
            {
                if (currentEnemyInfo.atkValue < GDModeData.Instance.Def)
                    damage = currentEnemyInfo.atkValue * Random.Range(0.85f, 1.15f);
                else
                    damage = (currentEnemyInfo.atkValue - GDModeData.Instance.Def) * Random.Range(0.85f, 1.15f);
            }
            else
            {
                if (currentEnemyInfo.atkValue < PlayerTable.Instance.def)
                    damage = currentEnemyInfo.atkValue * Random.Range(0.85f, 1.15f);
                else
                    damage = (currentEnemyInfo.atkValue - PlayerTable.Instance.def) * Random.Range(0.85f, 1.15f);
            }
            
            PlayerCtrl.Instance.UpdatePlayerHp(damage);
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
    bool inHurt = false;
    public void PlayRunSound()
    {       
    }

    public void HurtAnimEvent()
    {
        inHurt = true;        
    }

    public void HurtAnimOverEvent()
    {
        if (enemyType == EnemyType.ÐÌÌì)
            TimeManager.DelayCallBack(10, delegate { inHurt = false; });
        else
            TimeManager.DelayCallBack(3, delegate { inHurt = false; });
        if (currentEnemyInfo.hp <= currentEnemyInfo.maxHp / 3)
            anim.SetBool("isDizzy", true);
        else
            anim.SetBool("isDizzy", false);
    }
    #endregion

    private Vector3 GetRandomPos()//»ñÈ¡Ëæ»úµãÎ»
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
        if (CheckClipName("Hurt")&&inHurt==false)
            anim.Play("Hurt");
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
        if (currentEnemyInfo.hp <= currentEnemyInfo.maxHp / 2)
        {
            isFocusPlayer = true;
            SetFreeSkill(3);
        }

        if (enemyType == EnemyType.¾Þöï || enemyType == EnemyType.¾ÅÎ² || GameManager.Instance.isGodWarMode)
            return;

        if (isChaseAi == false)
        {
            if (currentEnemyInfo.enemyAtkType == EnemyAtkType.PassiveAtk)
            {
                currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
                SetEnemyState(AIState.Chase);
            }

            if (currentEnemyInfo.hp <= currentEnemyInfo.maxHp / 4)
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
        if (canShowHurt && inHurt == false)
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
        isFocusPlayer = false;
        PlaySound(die);
        anim.Play("Die");
        if (AITrigger) AITrigger.enabled = true;        
        AICollider.center = AITrigger.center;

        AICollider.enabled = false;          
        navMeshAgent.velocity = Vector3.zero;       
        if (!canFly&& navMeshAgent.isOnNavMesh)
            navMeshAgent.enabled = false;
        StopAllCoroutines();            
       
        CancelInvoke("AutoReceive");
        
        TimeManager.DelayCallBack(currentEnemyInfo.resetTime, delegate
        {
            if (this)
            {              
                gameObject.SetActive(true);
                gameObject.layer = LayerMask.NameToLayer("Enemy");
                isDying = false;
                isAttack = false;
                AICollider.enabled = true;
                AITrigger.enabled = true;
                currentEnemyInfo.hp = currentEnemyInfo.maxHp;
                headHPPanel.ShowEnemyInfo(-1f);
                transform.localScale = Vector3.one * scale;
                currentEnemyInfo.enemyAtkType = TmpatkType;
                navMeshAgent.enabled = true;
                if (dissolve)
                    dissolve.FadeIn();              
                if (navMeshAgent.isOnNavMesh)
                    navMeshAgent.isStopped = false;                
                boundSizeY = transform.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh.bounds.size.y * scale;
                SetEnemyState(AIState.Idle);
            }
        });
        if (OutDoor)
        {
            TimeManager.DelayCallBack(3, delegate
            {
                OutDoor.SetActive(true);
                if (enemyType != EnemyType.¾ÅÎ²)
                    OutDoor.transform.localPosition = new Vector3(transform.localPosition.x, 0.2f, transform.localPosition.z);
            });
        }
        if (isChaseAi)
            isHavedChaseAi = false;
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
    void AutoLifeBack()//×Ô¶¯»Ö¸´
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
        //PlayerCtrl.Instance.HUDRoot.NewText("+ " + (int)currentEnemyInfo.hpReceiveRate, this.transform, Color.red, 4, 20f, -0.5f, 0f, bl_Guidance.Recover);
        if (currentEnemyInfo.hp >= currentEnemyInfo.maxHp)
        {
            CancelInvoke("AutoReceive");
            currentEnemyInfo.hp = currentEnemyInfo.maxHp;
        }
    }   
}

