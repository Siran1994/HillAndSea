using System.Collections;
using Tangzx.ABSystem;
using UnityEngine;

public class BossAI : BaseAi
{
    public GameObject effectPosObj = null;//特效位置节点
    public Transform AtkPos;
    public GameObject shotPoint;
    public Transform hurtPoint;
    public float atkCount;//连续攻击次数
    public int skillCount = 0;
    public bool isSkillTime = false;//
    private AIState lastState;
    private bool isFirst = true;   
    public SkillIndicator skillIndicator;
    [HideInInspector]
    public float fightTime;//开始战斗时间
    private float lastSkillTime;//上次释放技能时间
    private float lastAtkTime;
    private float randomMoveTime;
    private float recordTime;
    private float startDizzyTime = -20;//开始眩晕时间
    private int normalAtkCount;
    private int bossStep = 1;
    private GameObject throwProp;    
    private int theNum = -1;   
    private bool isWalk = false;
    public Transform[] body;
    [HideInInspector]
    public float ang = 0;
    private float startAng = 0;
    private float skillMoveSpeed;
    public Transform headEffect;
    public Transform smokePoint;
    private bool isBellow;    
    Vector3 scale;
    new void Awake()
    {
        base.Awake();
        colliderPos = AICollider.center;
        if (OutDoor)
            OutDoor.SetActive(false);       
    }
    private void InitData()
    {
        currentEnemyInfo = DataManager.Instance.enemyTable.GetEnemyInfo(enemyType);
        hpPanel.InitData(currentEnemyInfo.lv, currentEnemyInfo.aiName);
        isDying = false;
        atkTime = 0;       
        effectPosObj = transform.GetChild(2).gameObject;
        SetBossState(AIState.Idle);
        StartCoroutine("Timer");                
        scale = transform.localScale;
    }

    private void OnEnable()
    {
        InitData();
        if (!skillIndicator)
        {
            AssetBundleManager.Instance.CreatePrefab("Effects.SkillArea", (GameObject go) =>
            {
                skillIndicator = go.GetComponent<SkillIndicator>();
            });
        }
    }
    private void OnDisable()
    {
        if (skillIndicator)
            Destroy(skillIndicator.gameObject);
    }
    private void LateUpdate()
    {      
        UpdateStateInfo(); 
        if (isFocusPlayer)FocusPlayer();
        if (Time.frameCount % 20 == 0)
            ShowHpBar(player.transform.position);
    }
    private void CheckDizzyState()
    {
        if (atkCount == 0) lastAtkTime = fightTime;
        if (fightTime - lastAtkTime < 15) atkCount++; else atkCount = 0;
        if (atkCount > 3 && !isSkillTime && navMeshAgent.baseOffset == 0 && fightTime - startDizzyTime > 20) SetBossState(AIState.Dizzy);
    }

    public void EnterDizzyState()
    {
        if (isSkillTime || navMeshAgent.baseOffset > 0) return;
        if (!anim.GetBool("isDizzy"))
        {
            SetBossState(AIState.Dizzy);

            AssetBundleManager.Instance.CreatePrefab("Effects.Tornado", (GameObject go) =>
            {
                go.transform.parent = transform;
                go.transform.localPosition = Vector3.zero;               
            });           
        }      
    }
    public void SetBossState(AIState state)
    {       
       // if (bossState == AIState.Die) return;
        lastState = AIState;
        AIState = state;
        switch (state)
        {
            case AIState.Idle:
                anim.SetBool("isWalk", false);
                StopNaviGation();
                if (!isFirst && !isSkillTime && lastState != AIState.Chase)
                    SetBossState(AIState.Chase);
                if (isSkillTime && canFly)
                    SetBossState(AIState.TakeOff);
                break;
            case AIState.FlyIdle:
                isWalk = false;
                SetBossState(AIState.Skill);
                break;
            case AIState.Move:
                anim.SetBool("isWalk", true);
                isSkillTime = true;
                randomMoveTime = Random.Range(3f, 5f);
                navMeshAgent.speed = runSpeed;
                recordTime = fightTime;
                navMeshAgent.destination = GetRandomMovePoint(player.transform.position, 5);
                ResuemNaviGation();
                break;
            case AIState.TakeOff:
                isSkillTime = true;
                StopNaviGation();
                navMeshAgent.speed = runSpeed;
                anim.SetBool("takeOff", true);
                if (enemyType == EnemyType.火龙)
                {
                    AICollider.enabled = false;
                    AITrigger.enabled = false;
                }
                break;
            case AIState.Skill:
                ResuemNaviGation();               
                if (skillCount == 3)
                {
                    if (canFly) SetBossState(AIState.Land);
                    skillCount = 0;
                    return;
                }
                else
                {
                    isWalk = false;
                    ResuemNaviGation();
                    if (canFly) navMeshAgent.destination = GetFlyPoint();
                    else
                    {
                        anim.SetBool("isWalk", true);
                        normalAtkCount = 0;
                        navMeshAgent.destination = GetRandomMovePoint(player.transform.position, 10);
                    }
                }
                isFocusPlayer = false;
                break;
            case AIState.Attack:
                Attack();
                break;
            case AIState.Land:
                navMeshAgent.speed = walkSpeed;
                navMeshAgent.destination = player.transform.position;                
                ResuemNaviGation();
                if (enemyType == EnemyType.火龙)
                {
                    AICollider.enabled = true;
                    AITrigger.enabled = true;
                }
                break;
            case AIState.Chase:
                if (isSkillTime) { anim.Play("Walk_1"); isSkillTime = false; }
                ResuemNaviGation();
                break;
            case AIState.Dizzy:
                atkCount = 0;
                startDizzyTime = fightTime;
                StopNaviGation();
                anim.SetBool("isDizzy", true);
                anim.SetBool("isWalk", false);
                AssetBundleManager.Instance.CreatePrefab("Effects.Dizzy", (GameObject go) =>
                {                    
                    go.transform.localEulerAngles = new Vector3(0, 0, -90); 
                });
                anim.Play("Dizzy");
                break;
            case AIState.Hurt:
                anim.SetBool("isHurt", true);
                break;
            case AIState.Die:
                Die();
                break;
        }
    }
    public void UpdateStateInfo()
    {        
        switch (AIState)
        {
            case AIState.Idle:
                if (GetDistanceWithTarget(DisUnit.M, player, true) < 20 && isFirst)
                {
                    PlaySound(bellow);
                    isFirst = false;
                    if (canFly)
                        SetBossState(AIState.TakeOff);
                    else if (enemyType == EnemyType.巨蝎)
                        SetBossState(AIState.Move);
                    else if (enemyType == EnemyType.血猿)
                    {
                        isBellow = true;
                        anim.Play("Bellow");
                    }
                     StartCoroutine("Timer");                  
                }
                if (!isBellow && lastState == AIState.Chase && (GetDistanceWithTarget(DisUnit.CM, player, true) > currentEnemyInfo.atkDis || fightTime - atkTime > 3))
                {
                    SetBossState(AIState.Chase);
                }
                break;
            case AIState.TakeOff:
                if (!anim.GetBool("isDizzy") && !isAttack)
                {
                    navMeshAgent.baseOffset += 0.1f;
                    if (navMeshAgent.radius > 0.5f) navMeshAgent.radius -= 0.1f;
                }
                isFocusPlayer = true;
                if (navMeshAgent.baseOffset > 9) SetBossState(AIState.FlyIdle);
                break;
            case AIState.Move:
                if (navMeshAgent.remainingDistance < 0f)
                {
                    Vector3 pos = GetRandomMovePoint(player.transform.position, 5);
                    if (pos != Vector3.zero)
                        navMeshAgent.destination = pos;
                    else
                    {
                        SetBossState(AIState.Chase);
                        isSkillTime = false;
                        ang = 0;
                    }
                }
                if (fightTime - recordTime > randomMoveTime)
                    SetBossState(AIState.Skill);
                break;
            case AIState.Land:
                if (navMeshAgent.baseOffset <= 3f)
                {
                    anim.SetBool("land", true);
                    isSkillTime = false;
                }
                else navMeshAgent.baseOffset -= 0.05f;
                if (navMeshAgent.radius < 2) navMeshAgent.radius += 0.1f;
                if (GetDistanceWithTarget(DisUnit.CM, player, true) < currentEnemyInfo.atkDis * 1.5f)
                {
                    StopNaviGation();
                    isFocusPlayer = true;
                }
                break;
            case AIState.Skill:
                if (!navMeshAgent.hasPath && !navMeshAgent.pathPending && !isWalk)
                {
                    isFocusPlayer = true;
                    SetBossState(AIState.Attack);
                }
                break;
            case AIState.Attack:
                //if (isSkillTime&&fireBall.transform.localScale.x<2)
                //{
                //    fireBall.transform.localScale = new Vector3(fireBall.transform.localScale.x+.2f,fireBall.transform.localScale.y+.2f,fireBall.transform.localScale.z+.2f);
                //}
                break;
            case AIState.Chase:               
                skillIndicator.nearObj = player;
                float dis = 0;
                Vector3 dir = new Vector3(-player.transform.position.x + transform.position.x, 0, -player.transform.position.z + transform.position.z);
                float dot = Vector3.Dot(player.transform.forward, dir.normalized);
                if (dot > 0.98 || dot < -0.98f) dis = PlayerCtrl.Instance.meshRenderer.sharedMesh.bounds.size.y * 100 / 2;
                else dis = PlayerCtrl.Instance.meshRenderer.sharedMesh.bounds.size.x * 100 / 2;
                if (GetDistanceWithTarget(DisUnit.CM, player.gameObject, true) < currentEnemyInfo.atkDis + dis && CheckTargetIsForword(player.transform.position, false))
                {
                    if (fightTime - atkTime > 2)
                    {
                        SetBossState(AIState.Attack);
                    }
                    else
                        SetBossState(AIState.Idle);
                }
                else
                    anim.SetBool("isWalk", true);
                if (navMeshAgent.isOnNavMesh)
                    navMeshAgent.destination = player.transform.position;
                break;
            case AIState.Die:
                if (navMeshAgent.baseOffset > 0) navMeshAgent.baseOffset -= 0.1f;
                break;
        }
    }
    private void Attack()
    {      
        StopNaviGation();
        if (lastState == AIState.Skill)//火球
        {
            anim.Play("Skill");
            if (enemyType == EnemyType.火龙)
            {
                skillCount++;
                skillIndicator.ShowSkillArea(skillIndicator.GetSkillPos(), 10, 20, this);
            }
            else if (enemyType == EnemyType.巨蝎)
                skillIndicator.ShowSkillArea(skillIndicator.GetSkillPos(), 5, 20, this);
            else if (enemyType == EnemyType.血猿)
                skillIndicator.ShowSkillArea(skillIndicator.GetSkillPos(), 5, 20, this);
        }
        else
        {
            isFocusPlayer = false;
            isAttack = true;           
            if (!isSkillTime)
            {
                var atkString = "Atk_" + Random.Range(1, 3);
                if (!CheckClipName("Atk_2"))
                    anim.Play("Atk_1");
                else
                    anim.Play(atkString);
            };
            atkTime = fightTime;
        }
    }
    private void ShotBall()
    {      
        PlaySound(skill);
        if (enemyType == EnemyType.火龙)
        {
            AssetBundleManager.Instance.CreatePrefab("Effects.FireHR", (GameObject go) =>
            {
                go.transform.SetParent(shotPoint.transform);
                go.transform.localPosition = Vector3.zero;
                throwProp = go;                
            });
        }
        else if (enemyType == EnemyType.巨蝎)
        {
            AssetBundleManager.Instance.CreatePrefab("Effects.Poisonous", (GameObject go) =>
            {
                throwProp = go;
                go.transform.SetParent(shotPoint.transform);
                go.transform.localPosition = Vector3.zero;
                go.GetComponent<ThrowProp>().ShotBall(skillIndicator);               
            });
        }
        else if (enemyType == EnemyType.血猿)
        {
            AssetBundleManager.Instance.CreatePrefab("Effects.RockCubicA", (GameObject go) =>
            {               
                go.transform.SetParent(shotPoint.transform);
                go.transform.localPosition = Vector3.zero;
                throwProp = go;
            });
        }
    }
    private void ThrowProp()
    {       
        throwProp.GetComponent<ThrowProp>().ShotBall(skillIndicator);
    }    
    public void UpdateEnemyHp(float damage)
    {
        currentEnemyInfo.hp -= damage;
        hpPanel.ShowEnemyInfo(damage / currentEnemyInfo.maxHp);

        if (isDying)
        {
            isDying = false;
            if (AICollider) AICollider.enabled = false;
            anim.SetBool("isDying", false);
            return;
        }
        if (currentEnemyInfo.hp <= 0 && !isDying)
        {           
            anim.SetBool("isDying", true);
            isDying = true;
            SetBossState(AIState.Die);
            return;
        }
        if (damage > 0)
        {
            dissolve.HurtFade();            
        }
        if (currentEnemyInfo.hp < currentEnemyInfo.maxHp / (2 * bossStep) && bossStep < 3)
        {
            bossStep++;
            if (!canFly)
                SetBossState(AIState.Move);            
            return;
        }
        CheckDizzyState();
    }

    public void SetEffect(Vector3 vector3)
    {
        hurtPoint.transform.position = vector3; 
        AssetBundleManager.Instance.CreatePrefab("Effects.Blood", (GameObject go) =>
        {           
            go.transform.parent = hurtPoint.transform;
        });
    }

    public void Die()
    {
        navMeshAgent.enabled = false;
        PlaySound(die);
        anim.Play("Die");
        StopNaviGation();
        isFocusPlayer = false;
        TimeManager.Instance.DelayCallBack(3, delegate
        {
            OutDoor.SetActive(true);
        });

        EnemyDieEvent();

        TimeManager.Instance.DelayCallBack(resetTime, delegate
        {
            if (gameObject.activeInHierarchy)
            {                
                OutDoor.SetActive(false);
                gameObject.SetActive(true);
                gameObject.layer = LayerMask.NameToLayer("Enemy");
                isDying = false;
                atkTime = 0;
                AICollider.enabled = true;
                AITrigger.enabled = true;
                currentEnemyInfo.hp = currentEnemyInfo.maxHp;
                hpPanel.ShowEnemyInfo(-1f);
                transform.localScale = scale;
                isFocusPlayer = true;
                isFirst = true;
                navMeshAgent.enabled = true;
                if (navMeshAgent.isOnNavMesh)
                    navMeshAgent.isStopped = false;
                if (dissolve)
                    dissolve.FadeIn();
                ResuemNaviGation();             
                SetBossState(AIState.Idle);
            }
        });

    }
    private void StopNaviGation()
    {
        if (navMeshAgent.isOnNavMesh)
            navMeshAgent.isStopped = true;
        navMeshAgent.velocity = Vector3.zero;       
    }
    private void ResuemNaviGation()
    {
        if (navMeshAgent.isOnNavMesh)
            navMeshAgent.isStopped = false;
    }   
    private string GetAtkClip()
    {       
        if (!CheckClipName("Atk_2")) return "Atk_1";
        float num = Random.Range(0f, 1f);
        if (num < 0.5f) return "Atk_1";
        else return "Atk_2";
    }
    private AIState GetRandomBossState()
    {
        AIState randomState;
        float num = Random.Range(0f, 1f);
        num *= normalAtkCount;
        if (num > 2f) randomState = AIState.Skill;
        else randomState = AIState.Chase;
        ResuemNaviGation();
        if (randomState == AIState.Skill) isSkillTime = true;
        return randomState;
    }
    private Vector3 GetRandomMovePoint(Vector3 center, float radius)
    {
        if (ang == 0)
        {
             ang = Random.Range(180 - PlayerCtrl.Instance.ModelNode.transform.parent.localEulerAngles.y, 90 - PlayerCtrl.Instance.ModelNode.transform.parent.localEulerAngles.y);           
            startAng = ang;
        }
        else ang += 15;
        if (ang > startAng + 360)
        {
            ang = 0;
            startAng = 0;
            return Vector3.zero;
        }
        Vector3 pos = Vector3.zero;
        pos.x = center.x + radius * Mathf.Cos(ang * Mathf.Deg2Rad);
        pos.y = center.y;
        pos.z = center.z + radius * Mathf.Sin(ang * Mathf.Deg2Rad);
        return pos;
    }

    private Vector3 GetFlyPoint()
    {
        Vector3 point = Vector3.zero;
        float num = Random.Range(10f, 20f);
        theNum *= -1;
        point = new Vector3(theNum * player.transform.forward.x * num + player.transform.position.x, theNum * player.transform.forward.y * num + player.transform.position.y, theNum * player.transform.forward.z * num + player.transform.position.z);
        return point;
    }
    private GameObject attackTarget;

    public void OnDrawGizmos()
    {
        if (AtkPos)
            Gizmos.DrawWireSphere(AtkPos.position, AtkRadius);
    }
    public float AtkRadius = 3f;
    private  void AttackEvent()
    {
        if (PlayerCtrl.Instance.isGod)
            return;
        PlaySound(atk);
        Collider[] colliders = Physics.OverlapSphere(AtkPos.position, AtkRadius, 1 << LayerMask.NameToLayer("Player"));
        if (enemyType == EnemyType.血猿)
        {
            AssetBundleManager.Instance.CreatePrefab("Effects.Smoke", (GameObject go) =>
            {                
                go.transform.parent = smokePoint.transform;
            });
        }
        if (colliders.Length > 0)
        {
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].CompareTag("Player"))
                {                   
                    AssetBundleManager.Instance.CreatePrefab("Effects.Blood", (GameObject go) =>
                    {
                        go.transform.localPosition = new Vector3(transform.position.x, transform.position.y + 0.9f, transform.position.z);
                        go.transform.localRotation = Quaternion.identity;
                    });
                    int damage = 0;
                    if (currentEnemyInfo.atkValue < DataManager.Instance.playerTable.def)
                        damage = (int)(currentEnemyInfo.atkValue * Random.Range(0.85f, 1.15f));
                    else
                        damage = (int)((currentEnemyInfo.atkValue - DataManager.Instance.playerTable.def) * Random.Range(0.85f, 1.15f));
                    PlayerCtrl.Instance.UpdatePlayerHp(damage);
                    return;
                }
            }
        }
    }

    private void AttackOverEvent()
    {       
        normalAtkCount++;       
        isFocusPlayer = true;       
        if (!anim.GetBool("isDizzy") && !isSkillTime)
        {
            if (enemyType == EnemyType.血猿)
            {
                SetBossState(GetRandomBossState());
            }
            else
                SetBossState(AIState.Idle);
        }
    }

    public void PlayRunSound()
    {
       // PlaySound(run);
        //  Debug.Log("PlayRunSound");
    }
    public void HurtAnimEvent() { }

    public void HurtAnimOverEvent() { anim.SetBool("isDizzy", false); }
    public void Rise()
    {
        anim.SetBool("takeOff", false);
    }
    public void Land()
    {
        navMeshAgent.baseOffset = 0f;        
    }
    public void LandOver()
    {
        lastSkillTime = fightTime;
        SetBossState(AIState.Idle);
        anim.SetBool("land", false);
        CheckDizzyState();
    }
    public void Bellow()
    {
        StopNaviGation();
        isBellow = false;
        isSkillTime = true;
        SetBossState(GetRandomBossState());
    }
    IEnumerator Timer()
    {       
        while (true)
        {
            yield return new WaitForSeconds(1);
            fightTime++;
            //技能CD
         //   Debug.Log(fightTime - startDizzyTime);

            if (AIState == AIState.Dizzy && fightTime - startDizzyTime > 1.5f)
            {
                anim.SetBool("isDizzy", false);
                SetBossState(AIState.Idle);
            }
        }
    }
}


