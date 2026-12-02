using UnityEngine;

public class EntityState
{

    protected Player player;
    protected StateMachine stateMachine;
    protected string animBoolName;
    
    protected Animator anim;
    protected CharacterController controller;
    protected PlayerInput  input;
    
    protected float staterTimer;//计时器
    protected bool triggered;


    public EntityState(Player player, StateMachine stateMachine, string animBoolName)
    {
        this.player = player;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
        
        anim=this.player.animator;
        controller=this.player.controller;
        input=this.player.input;
        
    }

    public virtual void Enter()
    {
        triggered = false;
        staterTimer = 0;
        anim.SetBool(animBoolName, true);
    }

    public virtual void Update()
    {
        
        Vector3 moveInput = input.MoveDirection;
        anim.SetFloat("moveX", moveInput.x, 0.1f, Time.deltaTime);
        anim.SetFloat("moveZ", moveInput.z, 0.1f, Time.deltaTime);
    }


    public virtual void Exit()
    {
        anim.SetBool(animBoolName, false);
    }

    public void CallAnimationTrigger()
    {
        triggered = true;
    }
    
    protected bool TryEnterCrouch()
    {
        if (input.CrouchHeld && stateMachine.currentState != player.crouchState)
        {
            stateMachine.ChangeState(player.crouchState);
            return true;
        }
        return false;
    }
   
}

