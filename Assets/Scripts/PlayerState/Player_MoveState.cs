using UnityEngine;

public class Player_MoveState :Player_GroundState
{
    public Player_MoveState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        player.Move(player.moveSpeed);
        // 1. 没有输入，回到待机
        if (input.MoveDirection == Vector3.zero)
        {
            stateMachine.ChangeState(player.idleState);
            return;
        }
        
        if (input.DashPressed)                       // 按一下 Shift
        {
            stateMachine.ChangeState(player.runState);
            return;
        }
        
        if (TryEnterCrouch()) return;
    }
}
