using UnityEngine;

public class Player_JumpState : EntityState
{
    public Player_JumpState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();     
       
    }
    public override void Update()
    {
        base.Update();
        // 空中仍然可以左右移动
        player.Move(player.moveSpeed);
       
    }
    
    private EntityState ResolveLanding()
    {
        if (input.CrouchHeld)                    return player.crouchState;
        if (input.MoveDirection == Vector3.zero) return player.idleState;
        if (input. DashPressed)                       return player.runState;
        return player.moveState;
    }
}
