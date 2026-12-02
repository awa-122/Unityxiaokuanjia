using UnityEngine;
/// <summary>
/// 切换状态
/// </summary>
public class StateMachine 
{
   public EntityState currentState{ get; private set; }

   public void Initialize(EntityState startstate)
   {
      currentState = startstate;
      currentState.Enter();
   }

   public void ChangeState(EntityState newstate)
   {
      currentState.Exit();
      currentState = newstate;
      currentState.Enter();
   }


   public void Update()
   {
      currentState.Update();
   }
   
}
