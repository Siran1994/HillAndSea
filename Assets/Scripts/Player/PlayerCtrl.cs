using StarterAssets;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public enum PlayerState
{
    Idle,
    Walk,
    Run,
    Atk,     
    Hit,
    Die,
}
public class PlayerCtrl : MonoBehaviour
{
    public static PlayerCtrl Instance;

    public PlayerType playerType;
    public PlayerState currentState = PlayerState.Idle; // 玩家当前状态
    public PlayerInfo currentPlayerData;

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
    [Header("跳跃高度")]
    public float JumpHeight = 1.2f;
    [Header("重力")]
    public float Gravity = -15.0f;
    [Header("跳跃间隔")]
    public float JumpTimeout = 0.50f;
    [Header("进入下落时间")]
    public float FallTimeout = 0.15f;   
    [Header("地面检测")]
    public bool Grounded = true;
    [Header("离地距离")]
    public float GroundedOffset = -0.14f;
    [Header("离地半径")]
    public float GroundedRadius = 0.28f;
    [Header("地面层级")]
    public LayerMask GroundLayers;

    // player
    public float _speed;
    private float _animationBlend;
    private float _targetRotation = 0.0f;
    private float _rotationVelocity;
    private float _verticalVelocity;
    private float _terminalVelocity = 53.0f;

    // timeout deltatime
    private float _jumpTimeoutDelta;
    private float _fallTimeoutDelta;

    // animation IDs
    private int _animIDSpeed;
    private int _animIDGrounded;
    private int _animIDJump;
    private int _animIDFreeFall;
    private int _animIDMotionSpeed;
    private int _animIDAttack;



    private Animator _animator;
    private CharacterController _controller;
    private StarterAssetsInputs _input;
    private GameObject _mainCamera;
   
    public bool canMove = true;

    void Awake()
    {
        Instance = this;       
    }
    void Start()
    {
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");
        TryGetComponent(out _animator);
        TryGetComponent(out _controller);
        TryGetComponent(out _input);       

        AssignAnimationIDs();

        _jumpTimeoutDelta = JumpTimeout;
        _fallTimeoutDelta = FallTimeout;

        InitInfo();
    }
    void InitInfo()
    {
        switch (playerType)
        {
            case PlayerType.Z_Velociraptor:
                currentPlayerData = PlayerData.Instance.playerInfos[0];
                break;
            default:
                break;
        }
    }
    private void Update()
    {
        GroundedCheck();
        if (canMove)
            Move();
        if (canMove)
            JumpAndGravity();
    }



    private void AssignAnimationIDs()
    {
        _animIDSpeed = Animator.StringToHash("Speed");
        _animIDGrounded = Animator.StringToHash("Grounded");
        _animIDJump = Animator.StringToHash("Jump");
        _animIDFreeFall = Animator.StringToHash("FreeFall");
        _animIDMotionSpeed = Animator.StringToHash("MotionSpeed");
        _animIDAttack = Animator.StringToHash("Attack");
    }

    private void GroundedCheck()
    {
        Vector3 spherePosition = new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z);
        Grounded = Physics.CheckSphere(spherePosition, GroundedRadius, GroundLayers, QueryTriggerInteraction.Ignore);
        _animator.SetBool(_animIDGrounded, Grounded);
    }

    //移动
    private void Move()
    {
        float targetSpeed;
        targetSpeed = _input.sprint ? RunSpeed : MoveSpeed;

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

        _animator.SetFloat(_animIDSpeed, _animationBlend);
        _animator.SetFloat(_animIDMotionSpeed, inputMagnitude);
    }
    //跳跃
    private void JumpAndGravity()
    {
        if (Grounded)
        {          
            _fallTimeoutDelta = FallTimeout;
            _animator.SetBool(_animIDJump, false);
            _animator.SetBool(_animIDFreeFall, false);

            if (_verticalVelocity < 0.0f)
                _verticalVelocity = -2f;
            if (_input.jump && _jumpTimeoutDelta <= 0.0f)
            {              
                _verticalVelocity = Mathf.Sqrt(JumpHeight * -2f * Gravity);
                _animator.SetBool(_animIDJump, true);

            }
            if (_jumpTimeoutDelta >= 0.0f)
                _jumpTimeoutDelta -= Time.deltaTime;
        }
        else
        {
            _jumpTimeoutDelta = JumpTimeout;
            if (_fallTimeoutDelta >= 0.0f)
                _fallTimeoutDelta -= Time.deltaTime;
            else
                _animator.SetBool(_animIDFreeFall, true);
            _input.jump = false;
        }
        if (_verticalVelocity < _terminalVelocity)
            _verticalVelocity += Gravity * Time.deltaTime;
    }

    private void OnDrawGizmosSelected()
    {
        Color transparentGreen = Color.green;
        Color transparentRed = Color.red;
        if (Grounded) Gizmos.color = transparentGreen;
        else Gizmos.color = transparentRed;
        Gizmos.DrawSphere(new Vector3(transform.position.x, transform.position.y - GroundedOffset, transform.position.z), GroundedRadius);
    }

    public void PlayRunSound()
    {
        //SoundManager.instance.PlaySound(SoundName.run, 0.3f);
    }

    public SkinnedMeshRenderer meshRenderer;

    public void Attack()
    {
        if (Grounded)
        {
            _animator.Play(_animIDAttack);
        }
    }


    public void SetHp(int value, bool hitAnim = true)
    {
        if (currentState == PlayerState.Die && value < 0) return;
        if (value < 0)
        {
            // value -= (int)(value * ((float)20 / 100 / 2));
            Messenger.Broadcast("ShowHitImgAni");
        }
        UpdatePlayerHp(value);

        if (currentPlayerData.hp <= 0 && currentState != PlayerState.Die)
            Die();
        else if (value < 0)
        {
            //SoundManager.instance.PlaySound(SoundName.playerHit_1);
            if (hitAnim)
                SwitchState(PlayerState.Hit);
        }
    }

    public void UpdatePlayerHp(int value)
    {
        if (currentPlayerData.hp + value < 0)
        {
            currentPlayerData.hp = 0;
        }
        else if (currentPlayerData.hp + value > currentPlayerData.maxHp)
        {
            currentPlayerData.hp = currentPlayerData.maxHp;
        }
        else
        {
            currentPlayerData.hp += value;
        }
        Messenger.Broadcast("UpdatePlayerProperty");
    }

    public void Die()
    {
        SwitchState(PlayerState.Die);
        //SoundManager.instance.PlaySound(SoundName.playerDie);
        Invoke("DelayShowResurgencePanel", 5f);
        //joystick.isMove = false;
        ShowMissonTips("我还不想倒下...");
    }

    public void DelayShowResurgencePanel()
    {
        CancelInvoke("DelayShowResurgencePanel");
        // UIManager.instance.ShowUIPanel("ResurgencePanel");
    }

    public bool isWaitAnimFinish = false;//是否等待动画播放结束
    private bool isAtkCD = false; // 是否在攻击冷却中
    public void SwitchState(PlayerState playerState)
    {
        if ((!isWaitAnimFinish || playerState == PlayerState.Die) && currentState != PlayerState.Die)
        {
            StateExit();
            currentState = playerState;
            StateEnter();
            SwitchAnim();
        }
        else
        {
            //Debug.Log("动画过渡冷却中~~~");
        }
    }
    public void StateEnter()
    {
        switch (currentState)
        {
            case PlayerState.Idle:
                break;
            case PlayerState.Walk:
                break;
            case PlayerState.Run:
                break;
            case PlayerState.Atk:
                isAtkCD = true;

                //animator.SetBool("idle", false);

                break;

            case PlayerState.Hit:
                // joystick.isMove = false;
                break;
            case PlayerState.Die:
                break;
            default:
                break;
        }
    }
    public void StateExit()
    {
        switch (currentState)
        {
            case PlayerState.Idle:
                break;
            case PlayerState.Walk:
                break;
            case PlayerState.Run:
                break;
            case PlayerState.Atk:
                //joystick.isMove = true;
                //// Debug.Log(currentWeaponProp.atkDis / 100);
                //if (animator.GetBool("idle") == false && currentWeaponProp.atkDis / 100 <= 3 && joystick.dis == 0f && animator.GetLayerWeight(4) > 0)
                //{
                //    animator.SetBool("idle", true);
                //}
                break;
            case PlayerState.Hit:
                // joystick.isMove = true;
                break;
            case PlayerState.Die:
                break;
            default:
                break;
        }
    }
    private PlayerState[] waitAnimFinishArr = { PlayerState.Atk, PlayerState.Hit };
    public void SwitchAnim()
    {
        // Debug.Log("进入动画转换");
        for (int i = 0; i < waitAnimFinishArr.Length; i++)
        {
            if (currentState == waitAnimFinishArr[i])
            {
                isWaitAnimFinish = true;
            }
        }
        switch (currentState)
        {
            case PlayerState.Idle:
                //animator.CrossFade("ActionkitTree_" + currentWeaponProp.animMoveID, 0.1f, 0, 0, 0);                   
                break;
            case PlayerState.Walk:
                break;
            case PlayerState.Run:
                break;
            case PlayerState.Atk:



                Invoke("Delay_ResetAtkCD", 1f);//weaponProp.atkCD / 1000

                break;
            case PlayerState.Hit:

                //animator.CrossFade("Hit", 0.1f, 3, 0, 0);
                break;
            case PlayerState.Die:

                //animator.CrossFade("Die", 0.06f, 3, 0, 0);
                break;
            default:
                break;
        }
    }

    private void Delay_ResetAtkCD()
    {
        //  Debug.Log("复位攻击");
        isAtkCD = false;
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