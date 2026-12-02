using UnityEngine;

public class Player_CrouchState :Player_GroundState
{
    public Player_CrouchState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
        player.SetCrouch(true); 
    }

    public override void Update()
    {
        base.Update();
        
        if (!input.CrouchHeld)                   // 松手 → 站直并回到对应状态
        {
            player.SetCrouch(false);

            if (input.MoveDirection == Vector3.zero)   stateMachine.ChangeState(player.idleState);
            else if (input.DashPressed)                stateMachine.ChangeState(player.runState);
            else                                       stateMachine.ChangeState(player.moveState);
            return;
        }

        player.Move(player.crouchSpeed);         // 蹲着能走、不能跑；无输入时 Move 内部 return
    }
    
    public override void Exit()
    {
        base.Exit();
        player.SetCrouch(false);                 // 兜底：任何原因离开蹲姿都站直
    }
    
}
