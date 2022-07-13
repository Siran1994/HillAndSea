using cakeslice;
using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;


public class PlayerCtrl : MonoBehaviour
{
    public static PlayerCtrl Instance;  

    [Header("Player")]
    [Header("移动速度")]
    public float MoveSpeed = 4.0f;
    [Header("奔跑")]
    public float RunSpeed = 6f;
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

    private Animator _animator;
    private CharacterController _controller;
    private StarterAssetsInputs _input;
    private GameObject _mainCamera;

    public bool canMove = true;
    public bool isDie = false;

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
    }  

    public void InitInfo(bool IsPlayScaleAni=false)
    {      
        MoveSpeed = PlayerTable.Instance.walkSpeed;
        RunSpeed = PlayerTable.Instance.runSpeed;
        PlayerModel = Instantiate(PlayerTable.Instance.prefab, ModelNode);      
        PlayerModel.transform.localPosition = new Vector3(0, -0.1f, -0.5f);
        meshRenderer = PlayerModel.GetComponentInChildren<SkinnedMeshRenderer>();

        if (IsPlayScaleAni)
        {
            Shader shader = Shader.Find("Custom/InnerGloss");
            var PlayerMaterial = meshRenderer.sharedMaterial;
            var oldShader = PlayerMaterial.shader;
            PlayerMaterial.shader = shader;
            float v = 5;
            DOTween.To(() => v, x => v = x, 0, 5f)               
                .OnUpdate(delegate
                {
                    PlayerMaterial.SetFloat("_FresnelBright", v);
                })
                .OnComplete(delegate
                {
                    PlayerMaterial.shader= oldShader;
                });
            PlayerModel.transform.localScale = Vector3.zero * 0.3f;
            PlayerModel.transform.DOScale(Vector3.one * PlayerTable.Instance.scaleRate, 0.1f).OnComplete(delegate { canMove = true; });
        }
        else
            PlayerModel.transform.localScale = Vector3.one * PlayerTable.Instance.scaleRate;
        _animator = PlayerModel.GetComponent<Animator>();        
    }

    public bool isAutoRecive = false;
    float interval = 0;
    private void Update()
    {
        GroundedCheck();
        if (canMove)
            JumpAndGravity();
        if (canMove)
            Move();
        if (isAutoRecive && PlayerTable.Instance.hp < PlayerTable.Instance.maxHp)
        {
            HealthLoopEffect.SetActive(true);

            interval += Time.deltaTime;
            if (interval>=3)
            {
                interval = 0;
                PlayerTable.Instance.hp += PlayerTable.Instance.hpReceiveRate;
                if (PlayerTable.Instance.hp >= PlayerTable.Instance.maxHp)
                {
                    isAutoRecive = false;
                    PlayerTable.Instance.hp = PlayerTable.Instance.maxHp;
                }
                HUDRoot.NewText("+ " + (int)PlayerTable.Instance.hpReceiveRate, this.transform, Color.green, 4, 20f, 0.5f, 0f, bl_Guidance.Recover);
                Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
            }                       
        }
        else
        {
            HealthLoopEffect.SetActive(false);
        }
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
            // reset the fall timeout timer
            _fallTimeoutDelta = FallTimeout;            

            // stop our velocity dropping infinitely when grounded
            if (_verticalVelocity < 0.0f)
            {
                _verticalVelocity = -2f;
            }           
        }
        else
        {
            // reset the jump timeout timer
            _jumpTimeoutDelta = JumpTimeout;

            // fall timeout
            if (_fallTimeoutDelta >= 0.0f)
            {
                _fallTimeoutDelta -= Time.deltaTime;
            }          
            
        }
        // apply gravity over time if under terminal (multiply by delta time twice to linearly speed up over time)
        if (_verticalVelocity < _terminalVelocity)
        {
            _verticalVelocity += Gravity * Time.deltaTime;
        }
    }

    //移动
    private void Move()
    {
        float targetSpeed;
        targetSpeed = UICanvasControllerInput.isRun ? RunSpeed : MoveSpeed;
       // targetSpeed = _input.sprint ? RunSpeed : MoveSpeed;        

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
        {
            _speed = targetSpeed;
        }
        _animationBlend = Mathf.Lerp(_animationBlend, targetSpeed, Time.deltaTime * SpeedChangeRate);

        Vector3 inputDirection = new Vector3(_input.move.x, 0.0f, _input.move.y).normalized;
        if (_input.move != Vector2.zero)
        {
            _targetRotation = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg + _mainCamera.transform.eulerAngles.y;
            float rotation = Mathf.SmoothDampAngle(transform.eulerAngles.y, _targetRotation, ref _rotationVelocity, RotationSmoothTime);
            transform.rotation = Quaternion.Euler(0.0f, rotation, 0.0f);             
        }
        Vector3 targetDirection = Quaternion.Euler(0.0f, _targetRotation, 0.0f) * Vector3.forward;
       
        _controller.Move(targetDirection.normalized * (_speed * Time.deltaTime) + new Vector3(0.0f, _verticalVelocity, 0.0f) * Time.deltaTime);

        _animator.SetFloat("Speed", _animationBlend);
        _animator.SetFloat("MotionSpeed", inputMagnitude);

        //if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Atk_1")&& _animationBlend>2f)
        //{
        //    _animator.speed = 100;
        //    if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime>0.9f)
        //    {
        //        _animator.speed = 1;
        //    }
           
        //}
        //if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Atk_2") && _animationBlend > 2f)
        //{
        //    _animator.speed = 100;
        //    if (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9f)
        //    {
        //        _animator.speed = 1;
        //    }
        //}
        //if (_animator.GetCurrentAnimatorStateInfo(0).IsName("Hurt"))
        //{
        //    Debug.Log(_animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
        //}
    }

    


    //攻击
    bool isAtkCD = true;
    public void Attack()
    {
        if (isAtkCD)
        {
            isAtkCD = false;
            var atkString = "Atk_" + UnityEngine.Random.Range(1, 3);
            if (CheckClipName(atkString))
            {
                _animator.Play(atkString);
            }
            else
            {
                _animator.Play("Atk_1");
            }
           
            Invoke("Delay_ResetAtkCD", 1.5f);           
        }
        isAutoRecive = false;
    }
    //吞噬
    public void Eat()
    {
        if (isAtkCD)
        {
            isAtkCD = false;
            if (CheckClipName("Atk_2"))
            {
                _animator.Play("Atk_2");
            }
            else
            {
                _animator.Play("Atk_1");
            }           
           
            Invoke("Delay_ResetAtkCD", 1.5f);           
        }
        isAutoRecive = false;
    }

    //死亡
    public void Die()
    {
        MusicManager.Instance.PlaySound(18);
        _animator.Play("Die");      
        canMove = false;
        isDie = true;
        isAutoRecive = false;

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
        _animator.Play("Hurt");
        CancelInvoke("PlayerAutoReceive");
        Messenger.Broadcast("ShowHitImgAni");//展示受击动画  
        PlayerTable.Instance.hp -= damage;
        HUDRoot.NewText("- " + (int)damage, transform, Color.green, 4, 20f, -1f, 4f, bl_Guidance.Damage);
        if (PlayerTable.Instance.hp <= 0)
        {
            PlayerTable.Instance.hp = 0;
            Die();
        }
        Messenger.Broadcast("UpdatePlayerHp"); //更新玩家信息
        isAutoRecive = false;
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

    #region 提示模块
    [Header("[吐司提示]")]
    public Text tipsText;

    public void ShowMissonTips(string tipsMessage)
    {
        tipsText.transform.parent.gameObject.SetActive(true);
        tipsText.text = tipsMessage;
        tipsText.transform.parent.SetAsLastSibling();
        CancelInvoke("HideMissonTips");
        Invoke("HideMissonTips", 3);
    }

    private void HideMissonTips()
    {
        tipsText.transform.parent.gameObject.SetActive(false);
    }
    #endregion

}