using UnityEngine;

public class Player_RunState :Player_GroundState
{
    public Player_RunState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        // 3. 按着 Shift 且有方向 → 一直跑
        player.Move(player.runSpeed);
        // 1. 没有移动输入 → 待机（最先判，避免原地奔跑）
        if (input.MoveDirection == Vector3.zero)
        {
            stateMachine.ChangeState(player.idleState);
            return;     // 必须 return，别切完状态还往下跑 move
        }

        // 2. 松开 Shift → 降级回走路（GetKey 松手后这一帧就是 false）
        if (!input.DashPressed)
        {
            stateMachine.ChangeState(player.moveState);
            return;
        }
        
        if (TryEnterCrouch()) return;
       
    }

    public override void Exit()
    {
        base.Exit();
    }
}
