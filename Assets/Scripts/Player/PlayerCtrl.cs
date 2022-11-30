using cakeslice;
using StarterAssets;
using UnityEngine;
using DG.Tweening;

public class PlayerCtrl : MonoBehaviour
{
    public static PlayerCtrl Instance;

    [Header("Player")]
    [Header("奔跑")]
    public float RunSpeed;
    [Header("旋转速度")]
    [Range(0.0f, 0.3f)]
    public float RotationSmoothTime = 0.12f;
    [Header("加减速")]
    public float SpeedChangeRate = 10.0f;
    [Header("模型挂点")]
    public Transform ModelNode;
    public SkinnedMeshRenderer meshRenderer;
    public bl_HUDText HUDRoot;
    [HideInInspector]
    public GameObject PlayerModel;
    public GameObject HealthLoopEffect;
    public GameObject ExperienceEffect;
    //重力
    public float Gravity = -15.0f;
    public bool Grounded = true;
    public float GroundedOffset = -0.14f;
    public float GroundedRadius = 0.28f;
    public LayerMask GroundLayers;
    private float _jumpTimeoutDelta;
    private float _fallTimeoutDelta;
    public float JumpTimeout = 0.50f;
    public float FallTimeout = 0.15f;
    // player
    public float _speed;
    private float _animationBlend;
    private float _targetRotation = 0.0f;
    private float _rotationVelocity;
    private float _verticalVelocity;
    private float _terminalVelocity = 53.0f;

    public Animator _animator;
    private CharacterController _controller;
    private StarterAssetsInputs _input;
    private GameObject _mainCamera;

    public bool canMove = true;
    public bool isDie = false;
    public bool isGod = false;
    public OutlineEffect outlineEffect;
    void Awake()
    {
        Instance = this;       
    }
    void Start()
    {
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        TryGetComponent(out _controller);
        TryGetComponent(out _input);
       
        InitInfo();//根据玩家的选择    

        Messenger.AddListener("ChangeSkill", (GameObject skillInstance) =>
        {
            var Mc = PlayerModel.GetComponent<PlayerModelCtrl>();            
            Destroy(Mc.GetComponentInChildren<Skill>().gameObject);
            var go = Instantiate(skillInstance, Mc.transform);
            Mc.skill = go.GetComponent<Skill>();
            Messenger.Broadcast("EnableSkill", true, Mc.skill.SkillName, Mc.skill.SkillImg);
        });

        Messenger.AddListener("ChangeModel", delegate { InitInfo(); });
    }
    public void InitInfo(bool IsPlayScaleAni = false)
    {        
        RunSpeed = PlayerTable.Instance.runSpeed;
        PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
        PlayerModel = Instantiate(PlayerTable.Instance.prefab, ModelNode);       
        if (PlayerModel.name == "巨鲲(Clone)") //狮鹫(Clone)
            PlayerModel.transform.localPosition = new Vector3(0, 2f, 0);
        else if (PlayerModel.name == "鸡蛇兽(Clone)")
            PlayerModel.transform.localPosition = new Vector3(0, 0f, 0f);
        else if (PlayerModel.name == "烛龙(Clone)")
            PlayerModel.transform.localPosition = new Vector3(0, 0.1f, 0f);
        else
            PlayerModel.transform.localPosition = new Vector3(0, -0.1f, -0.5f);

        meshRenderer = PlayerModel.GetComponentInChildren<SkinnedMeshRenderer>();
        if (IsPlayScaleAni)
        {
            Shader shader = Shader.Find("Custom/InnerGloss");
            var PlayerMaterial = meshRenderer.sharedMaterial;
            var oldShader = PlayerMaterial.shader;
            PlayerMaterial.shader = shader;
            float v = 5;
            DOTween.To(() => v, x => v = x, 0, 2.5f)
                .OnUpdate(delegate
                {
                    PlayerMaterial.SetFloat("_FresnelBright", v);
                })
                .OnComplete(delegate
                {
                    PlayerMaterial.shader = oldShader;
                });
            PlayerModel.transform.localScale = Vector3.zero * 0.3f;
            PlayerModel.transform.DOScale(Vector3.one * PlayerTable.Instance.originalScale, 0.1f).OnComplete(delegate { canMove = true; });
            if (PlayerModel.transform.localScale.x < 0.32f || PlayerModel.transform.localScale.x > 4f)
                PlayerModel.transform.localScale = Vector3.one * 1.5f;
            transform.localScale = Vector3.one;
        }
        else
        {
            PlayerModel.transform.localScale = Vector3.one * PlayerTable.Instance.originalScale;
            if (PlayerModel.transform.localScale.x < 0.32f || PlayerModel.transform.localScale.x > 4f)
                PlayerModel.transform.localScale = Vector3.one * 1.5f;
            transform.localScale = Vector3.one;
        }
           
        _animator = PlayerModel.GetComponent<Animator>();     
        
        transform.position = SceneCtrl.Instance.GetBornPoint(PlayerTable.Instance.lv).position;    
        
        #region 吃鸡模式
        Messenger.AddListener("EnterGDMode", (bool isGDMode) =>
        {
            if (isGDMode)
            {                
                PlayerModel.transform.localScale = Vector3.one * PlayerTable.Instance.GetMonsterData(PlayerTable.Instance.stateType, PlayerTable.Instance.monsterId).originalScale;
                RunSpeed = GDModeData.Instance.runSpeed;
                transform.localScale = Vector3.one * PlayerTable.Instance.gdModeScale * 0.45f;
            }               
            else
            {
                PlayerModel.transform.localScale = Vector3.one * PlayerTable.Instance.originalScale;
                if (PlayerModel.transform.localScale.x < 0.32f || PlayerModel.transform.localScale.x > 4f)
                    PlayerModel.transform.localScale = Vector3.one * 1.5f;
                RunSpeed = PlayerTable.Instance.runSpeed;
                transform.localScale = Vector3.one;
            }                
        });
        #endregion
        CameraCtrl.Instance.CameraAdjust();           
    }

    public bool isAutoRecive = false;
    float interval = 0;
    private void Update()
    {
        GroundedCheck();
        if (canMove)
            JumpAndGravity();
        if (canMove && isDie == false)
            Move();
        if (isAutoRecive && PlayerTable.Instance.hp < PlayerTable.Instance.maxHp)
        {
            HealthLoopEffect.SetActive(true);

            interval += Time.deltaTime;
            if (interval >= 3)
            {
                interval = 0;
                PlayerTable.Instance.hp += PlayerTable.Instance.hpReceiveRate * 0.3f;
                if (PlayerTable.Instance.hp >= PlayerTable.Instance.maxHp)
                {
                    isAutoRecive = false;
                    PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
                }
                HUDRoot.NewText("+ " + (int)(PlayerTable.Instance.hpReceiveRate * 0.3f), this.transform, Color.green, 40, 20f, 0.5f, 0f, bl_Guidance.Recover);
                Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
            }                       
        }
        else
            HealthLoopEffect.SetActive(false);
    }   

    private void GroundedCheck()
    {       
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);
        Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);        
    }
    private void JumpAndGravity()
    {
        if (Grounded && !isDie)
        {            
            _fallTimeoutDelta = FallTimeout;            
            if (_verticalVelocity < 0.0f)
                _verticalVelocity = -2f;
        }
        else
        {           
            _jumpTimeoutDelta = JumpTimeout;           
            if (_fallTimeoutDelta >= 0.0f)
                _fallTimeoutDelta -= Time.deltaTime;
        }
        if (_verticalVelocity < _terminalVelocity)
            _verticalVelocity += Gravity * Time.deltaTime;
    }
   
    //移动
    private void Move()
    {
        float targetSpeed;       
        targetSpeed = RunSpeed;        
        if (_input.move == Vector2.zero) targetSpeed = 0.0f;        
        float currentHorizontalSpeed = new Vector3(_controller.velocity.x, 0.0f, _controller.velocity.z).magnitude;
        float speedOffset = 0.1f;
        float inputMagnitude = _input.analogMovement ? _input.move.magnitude : 1f;       
        if (currentHorizontalSpeed < targetSpeed - speedOffset || currentHorizontalSpeed > targetSpeed + speedOffset)
        {           
            _speed = Mathf.Lerp(currentHorizontalSpeed, targetSpeed * inputMagnitude, Time.deltaTime * SpeedChangeRate);           
            _speed = Mathf.Round(_speed * 1000f) / 1000f;
        }
        else
            _speed = targetSpeed;
        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);

        Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;
        if (_input.move != Vector2.zero)
        {
            _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity, RotationSmoothTime);
            transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);           
        }
        else
        {
            _animationBlend -= Time.deltaTime;
            if (_animationBlend <= 0)
                _animationBlend = 0;
        }        
           
        Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;
       
        _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

        _animator.SetFloat("Speed", _animationBlend);
        _animator.SetFloat("MotionSpeed", inputMagnitude);            
    }

    public bool SetFreeSkill = false;
    public bool SkillComplete = true;
    //技能
    public void Skill()
    {
        SkillComplete = false;
        SetFreeSkill = true;

        if (CheckClipName("Skill_1"))
            _animator.Play("Skill_1");
        else
            _animator.Play("Atk_1");
        TimeManager.DelayCallBack(1.5f, delegate { SkillComplete = true; });
    }

    //攻击
    bool isAtkCD = true;
    public void Attack()
    {
        if (SkillComplete)
        {
            SetFreeSkill = false;
            ADManager._instance.onEvent("firstAttack");
            if (isAtkCD && isDie == false)
            {
                isAtkCD = false;
                if (PlayerTable.Instance.monsterId == MonsterId.玄武)
                    _animator.Play("Atk_2");
                else
                {
                    var atkString = "Atk_" + UnityEngine.Random.Range(1, 3);
                    if (CheckClipName(atkString))
                        _animator.Play(atkString);
                    else
                        _animator.Play("Atk_1");
                }
                Invoke("Delay_ResetAtkCD", OtherSetting.Instance.AtkSpeed);
            }
            isAutoRecive = false;
        }                  
    }
    //吞噬
    public void Eat()
    {
        SetFreeSkill = false;
        ADManager._instance.onEvent("firstEat");
        if (isAtkCD && isDie == false)
        {
            isAtkCD = false;
            if (CheckClipName("Atk_2"))
                _animator.Play("Atk_2");
            else
                _animator.Play("Atk_1");
            Invoke("Delay_ResetAtkCD", 1.5f);           
        }
        isAutoRecive = false;
    }
    //死亡
    public void Die()
    {
        isDie = true;             
        _animator.Play("Die");      
        canMove = false;        
        isAutoRecive = false;
        isGod = true;
        TimeManager.DelayCallBack(3f, delegate
        {
            MusicManager.Instance.PlaySound(2);
            GameManager.Instance.LosePanel.SetActive(true);
        });       
    }
 
    private void Delay_ResetAtkCD()
    {        
        isAtkCD = true;
    }

    public void UpdatePlayerHp(float damage)
    {
        if (isGod == false)
        {
            _animator.Play("Hurt");
            CancelInvoke("PlayerAutoReceive");
            Messenger.Broadcast("ShowHitImgAni");//展示受击动画  
            CameraPlay.EarthQuakeShake(0.2f, 15, 0.5f);
            if (GameManager.Instance.isGodWarMode)
                GDModeData.Instance.Hp -= damage;
            else
                PlayerTable.Instance.hp -= damage;

            HUDRoot.NewText("- " + (int)damage, transform, Color.green, 40, 20f, -1f, 4f, bl_Guidance.Damage);
            if (GameManager.Instance.isGodWarMode)
            {
                if (GDModeData.Instance.Hp <= 0)
                {
                    GDModeData.Instance.Hp = 0;
                    Die();
                }
            }
            else
            {
                if (PlayerTable.Instance.hp <= 0)
                {
                    PlayerTable.Instance.hp = 0;
                    Die();
                }
            }           
            Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
            isAutoRecive = false;
        }
    }
    public bool CheckClipName(string clipName)
    {
        AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;
        for (int i = 0; i < clips.Length; i++)
        {
            if (clipName == clips[i].name)
                return true;
        }
        return false;
    }
}