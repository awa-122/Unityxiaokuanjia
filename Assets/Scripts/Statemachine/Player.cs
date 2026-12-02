using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))] // 自动添加
public class Player : MonoBehaviour
{
    // 组件
    public Animator animator { get; private set; }
    public CharacterController controller { get; private set; }
    public PlayerInput input { get; private set; }
    public StateMachine stateMachine { get; private set; }
    
    
    [Header("移动速度")]
    public float moveSpeed = 5f;
    public float runSpeed = 8f;
    
    
    [Header("蹲伏胶囊体参数")]
    public float standHeight = 1.8f; // 你当前CharacterController高度
    public float crouchHeight = 0.9f;
    public Vector3 standCenter;
    public Vector3 crouchCenter = new Vector3(0, 0.45f, 0);
    public float crouchSpeed = 2f;
    
    
    
    public Player_IdleState idleState { get; private set; }
    public Player_MoveState moveState { get; private set; }
    public Player_RunState runState { get; private set; }
    public Player_JumpState jumpState { get; private set; }
    public Player_CrouchState crouchState { get; private set; }

    private void Awake()
    {
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
        stateMachine = new StateMachine();
        input = GetComponent<PlayerInput>(); // 【修改点1】必须用 GetComponent！
        
        
        
        idleState= new Player_IdleState(this, stateMachine,"Idle");
        moveState=new Player_MoveState(this, stateMachine,"Walk");
        runState=new Player_RunState(this, stateMachine,"Run");
        jumpState = new Player_JumpState(this, stateMachine,"Jump");
        crouchState=new Player_CrouchState(this, stateMachine,"Crouch");
    }
    void Start()
    {
        stateMachine.Initialize(idleState);
    }

    // Update is called once per frame
    void Update()
    {
        input.UpdateInput();
        stateMachine.Update();
        
        input.ResetInputs();
    }

    public void Move(float speed)
    {
        // 如果没有任何输入，直接返回
        if (input.MoveDirection == Vector3.zero) return;

        // 使用 TransformDirection 把玩家的输入 (W, A, S, D) 
        // 转换成相对于角色自身（也是相对于相机，因为有 DirectionFollow）的前后左右移动
        Vector3 worldDir = transform.TransformDirection(input.MoveDirection);
        
        // 执行移动
        controller.Move(worldDir * speed * Time.deltaTime);
        //controller.Move(input.MoveDirection * speed * Time.deltaTime);
    }
    

    public void SetCrouch(bool isCrouch)
    {
        controller.height = isCrouch ? crouchHeight : standHeight;
        // 胶囊底永远钉在 Transform 原点（脚底），中心 = 高度的一半
        controller.center = new Vector3(0f, controller.height * 0.5f, 0f);
        
    }
}
