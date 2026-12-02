using UnityEngine;

public class Player_IdleState : Player_GroundState
{
    public Player_IdleState(Player player, StateMachine stateMachine, string animBoolName) : base(player, stateMachine, animBoolName)
    {
        
    }
    
    public override void Enter()
    {
        base.Enter();
    }

    public override void Update()
    {
        base.Update();
        
        // 如果有移动输入，切换到走路状态
        if (input.MoveDirection != Vector3.zero)
        {
            stateMachine.ChangeState(player.moveState);
        }
        if (TryEnterCrouch()) return;
    }
}
