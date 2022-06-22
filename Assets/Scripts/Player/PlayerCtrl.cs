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
    [Header("模型挂点")]
    public Transform ModelNode;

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

    void Awake()
    {
        Instance = this;       
    }
    void Start()
    {
        _mainCamera = GameObject.FindGameObjectWithTag("MainCamera");     
        TryGetComponent(out _controller);
        TryGetComponent(out _input);
        TryGetComponent(out _animator);
        InitInfo(PlayerType.小红);
    }
    void InitInfo(PlayerType playerType)
    {        
        currentPlayerData = PlayerData.Instance.GetPlayerInfo(playerType);
        MoveSpeed = PlayerData.Instance.GetPlayerInfo(playerType).walkSpeed;
        RunSpeed = PlayerData.Instance.GetPlayerInfo(playerType).runSpeed;
        var go = Instantiate(PlayerData.Instance.GetPlayerPrefab(playerType), ModelNode);
        _animator.runtimeAnimatorController = go.GetComponent<Animator>().runtimeAnimatorController;
        _animator.avatar = go.GetComponent<Animator>().avatar;
        Destroy(go.GetComponent<Animator>());
       meshRenderer = go.GetComponentInChildren<SkinnedMeshRenderer>();
    }   

    private void Update()
    {      
        if (canMove)
            Move();     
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

        _animator.SetFloat("Speed", _animationBlend);
        _animator.SetFloat("MotionSpeed", inputMagnitude);
    }    

    public void PlayRunSound()
    {
        //SoundManager.instance.PlaySound(SoundName.run, 0.3f);
    }

    public SkinnedMeshRenderer meshRenderer;

    public void Attack()
    {
        _animator.Play("Attack");
       // AddAnimationEvent("0", 1f, "Attack");
    }

    #region 帧事件
    private void AddAnimationEvent(string index, float time, string name)
    {
        //获取动画组件中所有动画
        AnimationClip[] clips = _animator.runtimeAnimatorController.animationClips;
        for (int i = 0; i < clips.Length; i++)
        {
            Debug.Log(1111111);
            //根据动画名字  找到你要添加的动画
            if (string.Equals(clips[i].name, name))
            {
                //添加动画事件
                AnimationEvent events = new AnimationEvent();
                Debug.Log(222222);
                //添加第二个事件  不带参数
                events.functionName = "AtkTakeEvent";
                events.time = time;
              //  events.stringParameter = index;
                clips[i].AddEvent(events);
                break;
            }
        }
       // _animator.Rebind();
    }
   
    #endregion
    private void AtkTakeEvent()
    {
        Debug.Log("玩家攻击");
        //  SoundManager.instance.PlaySound(SoundName.atk_fist, 1);
        Collider[] colliders = Physics.OverlapSphere(new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z), 2, 1 << LayerMask.NameToLayer("Enemy"));
        if (colliders.Length > 0)
        {
            if (!colliders[0].gameObject.activeInHierarchy)
                return;           
            var CurrentEnemy = colliders[0].transform.GetComponent<EnemyAi>();
            var damage = (int)((PlayerData.Instance.GetPlayerInfo(PlayerType.小红).atkValue - CurrentEnemy.def) * 1 * Random.Range(0.85f, 1.15f));
            CurrentEnemy.SetHp(damage);
        }
    }

    public void SetHp(int value, bool hitAnim = true)
    {
        if (currentState == PlayerState.Die && value < 0) return;
        if (value < 0)
            Messenger.Broadcast("ShowHitImgAni");//展示受击动画

        PlayerData.Instance.GetPlayerInfo(PlayerType.小红).hp += value;
        if (PlayerData.Instance.GetPlayerInfo(PlayerType.小红).hp<= 0 && currentState != PlayerState.Die)
        {
            PlayerData.Instance.GetPlayerInfo(PlayerType.小红).hp = 0;
            Die();
        }
        else if (value < 0)
        {
            //SoundManager.instance.PlaySound(SoundName.playerHit_1);
            if (hitAnim)
                SwitchState(PlayerState.Hit);
        }
        Messenger.Broadcast("UpdatePlayerInfo", PlayerType.小红); //更新玩家信息
    }

    

    public void Die()
    {
        SwitchState(PlayerState.Die);
        //SoundManager.instance.PlaySound(SoundName.playerDie);
        Invoke("DelayShowResurgencePanel", 5f);
      //  canMove = false;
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
           
            currentState = playerState;
          
            SwitchAnim();
        }
        else
        {
            //Debug.Log("动画过渡冷却中~~~");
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