using cakeslice;
using DG.Tweening;
using System.Collections;
using UnityEngine;
public class EnemyAi : BaseAi
{
    [HideInInspector]
    [Header("怪物技能")]
    public GameObject skillPre;     
    private Vector3 point;
    private Vector3 startPoint;//起始点   
    private Vector3 flyVec; 
    private bool isWalking = false;  
    private bool isEscapeBack = false;  
    private bool isCanTrun = false;
    private bool isChaseOver = false;
    private bool isHurtting = false;
    private float dieTime;
    private float boundSizeY;
    private float scale;
    Vector3 tmpScale = Vector3.zero;
    SkinnedMeshRenderer[] meshRenderers;
    new void Awake()
    {
        base.Awake();
        colliderPos = AICollider.center;
        AITrigger.enabled = false;      
    }

    private void Start()
    {
        isDes = false;
        meshRenderers = transform.GetComponentsInChildren<SkinnedMeshRenderer>();
        Messenger.AddListener("BossComing", delegate
        {
            TimeManager.Instance.DelayCallBack(0.5f, delegate
            {
                SetEnemyState(AIState.Escape);
                walkSpeed += 6;
                runSpeed += 6;
                if (anim)
                    anim.speed *= 2;
                TimeManager.Instance.DelayCallBack(20, delegate
                {
                    walkSpeed = currentWSpeed;
                    runSpeed = currentRSpeed;
                    if (anim)
                        anim.speed = 1;
                });
            });
        });
       
        Skill();
        Messenger.AddListener("PoisonFogComing", (bool isComing) =>
        {
            if (currentEnemyInfo.enemyType == EnemyType.食人花)
            {
                if (isComing)
                {
                    AICollider.enabled = true;
                    navMeshAgent.enabled = true;
                    currentEnemyInfo.safeDistance = 60;
                    currentEnemyInfo.territorialLimits = 60;
                    anim.Play("Idle_1");
                    SetEnemyState(AIState.Patrol);
                }
                else
                {
                    AICollider.enabled = false;
                    navMeshAgent.enabled = false;
                    currentEnemyInfo.safeDistance = 0;                   
                    anim.Play("Sleep");
                    SetEnemyState(AIState.Idle);
                }
            }            
        });      
    }
    float[] scales = { 1f, 1.1f, 1.2f };
    public void InitData(Vector3 pos, LordEnemyInfo enemyInfo = null)
    {
        var info = LevelMgr.Instance.GetSceneInfo();
        currentEnemyInfo = info.GetEnemyInfo(enemyType);
        scale = scales[Random.Range(0, scales.Length)];
        if (enemyType == EnemyType.巨鲲 || enemyType == EnemyType.九尾 || enemyType == EnemyType.刑天 || enemyType == EnemyType.人参果树精)
            scale = 1;
        switch (scale)
        {
            case 1f:                
                break;
            case 1.1f:
                currentEnemyInfo.lv += 1;
                currentEnemyInfo.hp *= 1.1f;
                currentEnemyInfo.maxHp = currentEnemyInfo.hp;
                currentEnemyInfo.atkValue *= 1.1f;
                var exp1 = currentEnemyInfo.exp * 1.1f;
                currentEnemyInfo.exp = (int)exp1;
                break;
            case 1.2f:
                currentEnemyInfo.lv += 2;
                currentEnemyInfo.hp *= 1.2f;
                currentEnemyInfo.maxHp = currentEnemyInfo.hp;
                currentEnemyInfo.atkValue *= 1.2f;
                var exp = currentEnemyInfo.exp * 1.2f;
                currentEnemyInfo.exp = (int)exp;
                break;
        }
        #region 吃鸡模式
        if (GameManager.Instance.isGodWarMode == true)
        {
            scale = DataManager.Instance.EnemyVolumeCount;
            currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
            currentEnemyInfo.lv = 0;
            currentEnemyInfo.hp = DataManager.Instance.m_Hp;
            currentEnemyInfo.maxHp = DataManager.Instance.m_MaxHp;
            currentEnemyInfo.atkValue = DataManager.Instance.m_Atk;            
            walkSpeed = DataManager.Instance.walkSpeed;
            runSpeed = DataManager.Instance.MonsterRunSpeed;
            currentEnemyInfo.territorialLimits = DataManager.Instance.EnemyLordCircle;
            currentEnemyInfo.safeDistance = DataManager.Instance.EnemyLordCircle;
            currentEnemyInfo.atkDis = DataManager.Instance.EnemyAtkDis;
            if (enemyType == EnemyType.刑天)
            {
                currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
                currentEnemyInfo.lv = 60;
                currentEnemyInfo.hp = 130000;
                currentEnemyInfo.maxHp = 130000;
                currentEnemyInfo.atkValue = 1300;                
                walkSpeed = 40;
                runSpeed = 60;
                currentEnemyInfo.territorialLimits = 400;
                currentEnemyInfo.safeDistance = 300;
                currentEnemyInfo.atkDis = 500;
            }
        }
        #endregion
        if (isLord)//精英怪物
        {          
            currentEnemyInfo.lv = enemyInfo.lv;
            currentEnemyInfo.hp = enemyInfo.hp;
            currentEnemyInfo.maxHp = currentEnemyInfo.hp;
            currentEnemyInfo.atkValue = enemyInfo.atk;
            var exp = currentEnemyInfo.exp * 1.5f;
            currentEnemyInfo.exp = (int)exp;
            scale = 1.5f;
            eggIndex = enemyInfo.EggIndex;
        }       

        hpPanel.InitData(currentEnemyInfo.lv, currentEnemyInfo.enemyType.ToString());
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
        //延迟激活
        if (IsFourBeast(currentEnemyInfo.enemyType))
        {
            TimeManager.Instance.DelayCallBack(3, delegate
             {
                 navMeshAgent.enabled = true;
                 boundSizeY = transform.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh.bounds.size.y * scale;
                 SetEnemyState(AIState.Idle);
                 currentWSpeed = walkSpeed;
                 currentRSpeed = runSpeed;
                 TmpatkType = currentEnemyInfo.enemyAtkType;
             });
        }
        else
        {
            navMeshAgent.enabled = true;
            boundSizeY = transform.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh.bounds.size.y * scale;
            SetEnemyState(AIState.Idle);
            currentWSpeed = walkSpeed;
            currentRSpeed = runSpeed;
            TmpatkType = currentEnemyInfo.enemyAtkType;
        }        
    }
    bool IsFourBeast(EnemyType enemyType)
    {
        switch (enemyType)
        {
            case EnemyType.白虎:
            case EnemyType.玄武:
            case EnemyType.朱雀:
            case EnemyType.青龙:
                return true;
            default:
                return false;
        }
    }
    private void OnEnable()
    {
        SetEnemyState(AIState.Idle);        
    }
    public void ShowAi(bool isShow)
    {
        for (int i = 0; i < meshRenderers.Length; i++)
            meshRenderers[i].enabled = isShow;
      //  hpPanel.gameObject.SetActive(isShow);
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
        if (isDying == false)
        {
            if (currentEnemyInfo.enemyType == EnemyType.巨鲲 ||
                currentEnemyInfo.enemyType == EnemyType.九尾 ||
                currentEnemyInfo.enemyType == EnemyType.人参果树精 ||
                GameManager.Instance.isGodWarMode)
                return;
            if (Time.frameCount % 20 == 0)
            {
                disDis = 50f;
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
                if (currentEnemyInfo.enemyType != EnemyType.食人花)
                {
                    if (!canFly) anim.Play("Idle_1");
                    else anim.Play("Fly_01");
                    if (navMeshAgent.isOnNavMesh)
                        SetEnemyState(AIState.Patrol);
                }                              
                break;
            case AIState.Patrol:
                if (!isChaseOver)
                {
                    var vec = Random.Range(10f, 20f);
                    point = GetRandomPos(currentEnemyInfo.territorialLimits);
                }
                else
                    point = startPoint;
                isChaseOver = false;
                if (!navMeshAgent.isOnNavMesh)
                    SetEnemyState(AIState.Idle);
                if (navMeshAgent.isOnNavMesh)
                    navMeshAgent.destination = point;
                navMeshAgent.speed = walkSpeed;
                navMeshAgent.stoppingDistance = 0;
                break;
            case AIState.ReadyToChase:
                if (currentEnemyInfo.enemyType != EnemyType.食人花)
                {
                    if (!canFly) anim.Play("Idle_1");
                }                    
                else
                    anim.Play("Wake");
                StartCoroutine(ReadyToChase());
                isFocusPlayer = true;
                SetFreeSkill(2);
                break;
            case AIState.Chase:
                isCanTrun = false;
                navMeshAgent.speed = runSpeed;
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
                    navMeshAgent.speed = runSpeed;
                    float randomNum = Random.Range(10f, 20f);
                    point = new Vector3(randomNum + transform.position.x, transform.position.y, transform.position.z + randomNum);                  
                    if (navMeshAgent.isOnNavMesh)
                        navMeshAgent.destination = point;
                    if (MyTools.CheckClipName(anim, "Run_1"))
                        anim.Play("Run_1");
                    else
                    {
                        anim.Play("Walk_1");
                        anim.speed = runSpeed / 1.5f;
                    }
                }                
                break;
            case AIState.EscapeOver:
                StartCoroutine(EscapeOver());
                break;
            case AIState.Hurt:              
                break;
            case AIState.Die:
                Die();
                break;
            case AIState.Trudge:
                navMeshAgent.speed = runSpeed;
                float randomNum1 = Random.Range(20f, 30f);
                point = new Vector3(randomNum1 + transform.position.x, transform.position.y, transform.position.z + randomNum1);
                navMeshAgent.destination = point;
                if (MyTools.CheckClipName(anim, "Run_1"))
                    anim.Play("Run_1");
                else
                {
                    anim.Play("Walk_1");
                    anim.speed = runSpeed / 1.5f;
                }
                break;
        }
    }

    public virtual void UpdateStateInfo()
    {       
        switch (AIState)
        {
            case AIState.Idle:
                if (currentEnemyInfo.enemyType == EnemyType.食人花)
                {
                    currentEnemyInfo.safeDistance = 0;
                    AICollider.enabled = false;
                    navMeshAgent.enabled = false;
                    //float diss = GetDistanceWithTarget(DisUnit.M, player, true);
                    //if (diss <= currentEnemyInfo.safeDistance)
                    //{                      
                    //    if (currentEnemyInfo.enemyAtkType == EnemyAtkType.ActiveAtk && Vector3.Distance(player.transform.position, startPoint) <= currentEnemyInfo.territorialLimits * 1.2)//主动攻击
                    //        SetEnemyState(AIState.ReadyToChase);
                    //    else if (currentEnemyInfo.enemyAtkType == EnemyAtkType.PassiveAtk)//逃跑
                    //        SetEnemyState(AIState.ReadyToEscape);                        
                    //}
                }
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
               
                float dis = GetDistanceWithTarget(DisUnit.M, player, true);
                if (dis <= currentEnemyInfo.safeDistance)
                {
                    if (currentEnemyInfo.enemyAtkType == EnemyAtkType.ActiveAtk && Vector3.Distance(player.transform.position, startPoint) <= currentEnemyInfo.territorialLimits * 1.2)//主动攻击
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
                    transform.localRotation = Quaternion.Lerp(transform.localRotation, rotate, 0.1f);                   
                }
                break;
            case AIState.Chase:                
                if (GetDistanceWithTarget(DisUnit.CM, player) <= currentEnemyInfo.atkDis && CheckTargetIsForword(player.transform.position, true))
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
                    navMeshAgent.destination = player.transform.position;
                if (!canFly)
                {
                    if (MyTools.CheckClipName(anim, "Run_1"))
                        anim.Play("Run_1");
                    else
                        anim.Play("Walk_1");
                }
                else
                {
                    if (navMeshAgent.baseOffset > 1.3f && Mathf.Abs(transform.position.y - player.transform.position.y) > 0.5f) navMeshAgent.baseOffset -= 0.05f;
                    anim.Play("Fly_01");
                }
                break;
            case AIState.Escape:
                if (GetDistanceWithTarget(DisUnit.M, player) >= currentEnemyInfo.safeDistance * 1.5 && !isHurtting)
                {
                    anim.speed = 1;                   
                    SetEnemyState(AIState.EscapeOver);
                    if (MyTools.CheckClipName(anim, "Run_1"))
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
                    navMeshAgent.destination = GetRandomPos(currentEnemyInfo.territorialLimits);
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
                    navMeshAgent.destination = GetRandomPos(currentEnemyInfo.territorialLimits);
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
            isAttack = true;
            if (!canFly)
            {
                navMeshAgent.velocity = Vector3.zero;
                if (navMeshAgent.isOnNavMesh)
                    navMeshAgent.isStopped = true;
            }
            string atkString = "Atk_1";
            switch (enemyType)
            {               
                case EnemyType.刑天:
                    atkString = "Atk_" + Random.Range(1, 6);
                    anim.Play(atkString);
                    if (GetDistanceWithTarget(DisUnit.M, player) > 30)
                        SetEnemyState(AIState.Chase);
                    break;
                case EnemyType.九尾:                   
                case EnemyType.人参果树精:
                    atkString = "Atk_" + Random.Range(1, 4);
                    anim.Play(atkString);
                    break;                
                default:
                    if (MyTools.CheckClipName(anim, "Atk_2"))
                    {
                        atkString = "Atk_" + Random.Range(1, 3);
                        anim.Play(atkString);
                    }
                    else
                        anim.Play("Atk_1");
                    break;
            }           
        }       
    }

    #region 九尾和树精Boss专属
    [HideInInspector]
    public GameObject 闪电, 狐火, 地衍火;
    public void SetFreeSkill(int index)
    {
        if (enemyType == EnemyType.九尾)
        {
            switch (index)
            {
                case 1:
                    if (Random.Range(0, 10) < 5)
                        return;
                    闪电.SetActive(true);
                    闪电.transform.parent = null;
                    闪电.transform.position = PlayerCtrl.Instance.transform.position;
                    break;
                case 2:                   
                    狐火.SetActive(true);                                   
                    break;
                case 3:
                    地衍火.SetActive(true);                   
                    break;
            }
            isFocusPlayer = false;
        }        
    }
   
    private void LateUpdate()
    {
        if (isFocusPlayer && (enemyType == EnemyType.九尾|| enemyType == EnemyType.人参果树精))
            FocusPlayer();
    }

    #endregion

    #region 帧事件   
    public void SkillEvent(int index)
    {
        switch (enemyType)
        {   
            case EnemyType.人参果树精:
                switch (index)
                {
                    case 0://地刺攻击
                        if (Random.Range(0, 10) < 1)
                            return;
                        闪电.SetActive(true);
                        闪电.transform.parent = null;
                        闪电.transform.position = PlayerCtrl.Instance.transform.position;
                        break;
                    case 1://召唤小人参
                        狐火.SetActive(true);
                        TimeManager.Instance.DelayCallBack(3f,delegate { 狐火.SetActive(false); });
                        break;
                    case 2://死亡自爆
                        Messenger.Broadcast("BossDie");
                        gameObject.SetActive(false);                        
                        break;
                }
                isFocusPlayer = false;
                break;
            case EnemyType.小树精://自爆                  
                dissolve.DoFade(
                    delegate 
                    {
                        CallOfSmallTree.Count -= 1;
                        if (CallOfSmallTree.Count <= 0)
                            CallOfSmallTree.Count = 0;                       
                    },
                    delegate
                    {                       
                        闪电.SetActive(true);
                        Destroy(gameObject, 1f);
                    });                           
                break;           
        }             
    }
    public void AttackEvent()
    {
        if (PlayerCtrl.Instance.isGod)
            return;
        if (Random.Range(0, 100) <= 10 && EnemySkill != null)
        {
            EnemySkill.SetFree();            
            return;
        }           
        SetFreeSkill(1);
        PlaySound(atk);
        if (GetDistanceWithTarget(DisUnit.CM, player)<= currentEnemyInfo.atkDis /*&& CheckTargetIsForword(player.transform.position, false)*/)
        {            
            GameObject effct = Instantiate(DataManager.Instance.effectTable.GetEffect(0),
                   PlayerCtrl.Instance.PlayerModel.GetComponent<PlayerModelCtrl>().AtkPos.position,
                   Quaternion.identity);
          
            var damage = HUDText.Instance.DamageCounter
                (GameManager.Instance.isGodWarMode ? DataManager.Instance.Atk : (int)currentEnemyInfo.atkValue,
                GameManager.Instance.isGodWarMode ? DataManager.Instance.Def : LevelMgr.Instance.playerTable.def,
                ArmorType.普攻,
                ArmorType.普攻,
                false,
                1,
                0);
            PlayerCtrl.Instance.UpdatePlayerHp(damage);

            if (currentEnemyInfo.enemyType == EnemyType.食人花)
            {
                if (player.GetComponentInChildren<PlayerModelCtrl>().buffGo == null)
                    DataManager.Instance.buffTable.SetBuff(BuffType.中毒, player.GetComponentInChildren<PlayerModelCtrl>());
            }
        }
    }
    public void AttackOverEvent()
    {           
        if (!canFly)
        {
            if (MyTools.CheckClipName(anim, "Idle_02"))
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
    bool inHurt = false;
    public void HurtAnimEvent()
    {
        inHurt = true;        
    }
    public void HurtAnimOverEvent()//设置敌人受击类型
    {
        if (enemyType == EnemyType.刑天)
            TimeManager.Instance.DelayCallBack(10, delegate { inHurt = false; });
        else
            TimeManager.Instance.DelayCallBack(3, delegate { inHurt = false; });             
    }
    #endregion

    public void UpdateEnemyHp(float damage)
    {         
        if (hurt)
            PlaySound(hurt);
        if (inHurt == false)
            anim.Play("Hurt");

        currentEnemyInfo.hp -= damage;
        hpPanel.ShowEnemyInfo(damage / currentEnemyInfo.maxHp); 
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
                dissolve.HurtFade();
        }
        if (currentEnemyInfo.hp <= currentEnemyInfo.maxHp / 2)
        {
            isFocusPlayer = true;
            SetFreeSkill(3);
        }
        if (enemyType == EnemyType.巨鲲 || 
            enemyType == EnemyType.九尾 ||
            enemyType == EnemyType.青龙 ||
            enemyType == EnemyType.白虎 ||
            enemyType == EnemyType.朱雀 ||
            enemyType == EnemyType.玄武 ||
            enemyType == EnemyType.人参果树精 ||
            enemyType == EnemyType.小树精 ||
             GameManager.Instance.isGodWarMode||
            isLord)
            return;
        if (currentEnemyInfo.enemyAtkType == EnemyAtkType.PassiveAtk)
        {
            currentEnemyInfo.enemyAtkType = EnemyAtkType.ActiveAtk;
            SetEnemyState(AIState.Chase);
        }
        if (currentEnemyInfo.hp <= currentEnemyInfo.maxHp / 4)
        {
            if (currentEnemyInfo.isWillFlee)
            {
                currentEnemyInfo.enemyAtkType = EnemyAtkType.PassiveAtk;
                SetEnemyState(AIState.Escape);
            }
        }
    } 
    int eggIndex;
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

        EnemyDieEvent();//死亡事件检测     
        EnemyAiDie();//Ai死亡
        //精英怪掉落
        if (isLord)
        {
            DropManager.Instance.EggDropOut(transform.position, eggIndex);
            switch (currentEnemyInfo.enemyType)
            {              
                case EnemyType.白鵺:
                    ADManager._instance.onEvent("LordDie_BY");
                    break;               
                case EnemyType.当康:
                    ADManager._instance.onEvent("LordDie_DK");
                    break;                
                case EnemyType.厉诡:
                    ADManager._instance.onEvent("LordDie_LG");
                    break;                
                case EnemyType.蛊雕:
                    ADManager._instance.onEvent("LordDie_GD");
                    break;               
                case EnemyType.怒熊:
                    ADManager._instance.onEvent("LordDie_NX");
                    break;               
            }
        }
        TimeManager.Instance.DelayCallBack(resetTime, delegate//定时重生  
        {
            if (isDes)
                return;
             gameObject.SetActive(true);
             gameObject.layer = LayerMask.NameToLayer("Enemy");
             isDying = false;
             isAttack = false;
             AICollider.enabled = false;
             AITrigger.enabled = true;
             currentEnemyInfo.hp = currentEnemyInfo.maxHp;
             hpPanel.ShowEnemyInfo(-1f);
             transform.localScale = Vector3.one * scale;
             currentEnemyInfo.enemyAtkType = TmpatkType;
             navMeshAgent.enabled = true;
             if (dissolve)
                 dissolve.FadeIn();
             if (navMeshAgent.isOnNavMesh)
                 navMeshAgent.isStopped = false;
             boundSizeY = transform.GetComponentInChildren<SkinnedMeshRenderer>().sharedMesh.bounds.size.y * scale;
             SetEnemyState(AIState.Idle);

         });

        //StartCoroutine(Receive());//定时重生      
    }
    bool isDes = false;
    private void OnDestroy()
    {
        isDes = true;
    }
    IEnumerator Receive()//重生
    {
        yield return new WaitForSeconds(resetTime);
        gameObject.SetActive(true);
        gameObject.layer = LayerMask.NameToLayer("Enemy");
        isDying = false;
        isAttack = false;
        AICollider.enabled = false;
        AITrigger.enabled = true;
        currentEnemyInfo.hp = currentEnemyInfo.maxHp;
        hpPanel.ShowEnemyInfo(-1f);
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
    void EnemyAiDie()//Ai死亡
    {
        if (currentEnemyInfo.hp <= 0)
        {
            #region 吃鸡模式

            if (GameManager.Instance.isGodWarMode)
            {
                if (enemyType == EnemyType.刑天)
                    gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                else
                {
                    Messenger.Broadcast("UpdateCountUi", currentEnemyInfo);
                    if (dissolve)
                    {
                        dissolve.DoFade(
                       delegate { },
                       delegate { Destroy(gameObject); });
                    }
                    else
                    {
                        if (gameObject)
                            Destroy(gameObject, 1);
                    }
                    DropManager.Instance.DropItemOut(transform.position);//掉落系统                  
                }
            }
            else
            {
                if (IsFourBeast(currentEnemyInfo.enemyType))//击败天宫四神兽
                {
                    if (dissolve)
                    {
                        transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                        {
                            gameObject.SetActive(false);
                        });
                        dissolve.DoFade(delegate { PlayerCtrl.Instance.outlineEffect.enabled = false; },
                         delegate
                         {
                             Destroy(OutLineNode.GetComponent<Outline>());
                         });
                    }
                    else
                    {
                        transform.DOScale(Vector3.zero, 0.4f).OnComplete(delegate
                        {
                            gameObject.SetActive(false);
                        });
                        Destroy(OutLineNode.GetComponent<Outline>());
                    }
                    PlayerModelCtrl.ShowCoinEffect(transform.position, transform.position, currentEnemyInfo);
                }
                switch (enemyType)//击败天宫四神兽
                {
                    case EnemyType.白虎:
                        SkyScene.Instance.FourinagesDie(0);
                        break;
                    case EnemyType.玄武:
                        SkyScene.Instance.FourinagesDie(1);
                        break;
                    case EnemyType.朱雀:
                        SkyScene.Instance.FourinagesDie(2);
                        break;
                    case EnemyType.青龙:
                        SkyScene.Instance.FourinagesDie(3);
                        break;
                    case EnemyType.小树精:
                        AICollider.enabled = false;
                        AITrigger.enabled = false;
                        hpPanel.gameObject.SetActive(false);
                        break;
                    case EnemyType.人参果树精:
                        TimeManager.Instance.DelayCallBack(6f, delegate
                        {
                            ADManager._instance.onEvent("TreeBossDie");
                            PlayerPrefs.SetInt("TreeBossIsDead", 1);
                            GameManager.Instance.bossRewardPanel.ShowRewardPanel(currentEnemyInfo.enemyType);
                        });
                        break;
                    default:
                        gameObject.layer = LayerMask.NameToLayer("EnemyDie");
                        break;
                }
            }
            #endregion
        }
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
    void AutoReceive()//自动恢复
    {
        UpdateEnemyHp(-currentEnemyInfo.maxHp * DataManager.Instance.EnemyReceiveRate);       
        if (currentEnemyInfo.hp >= currentEnemyInfo.maxHp)
        {
            CancelInvoke("AutoReceive");
            currentEnemyInfo.hp = currentEnemyInfo.maxHp;
        }
    }   
}