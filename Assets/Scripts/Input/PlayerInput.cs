using UnityEngine;

public class PlayerInput :MonoBehaviour
{
    public Vector3 MoveDirection{get;private set;}
    public bool JumpPressed { get; private set; }
    public bool AttackPressed { get; private set; }
    public bool DashPressed { get; private set; }

    public bool CrouchHeld { get; private set; } 


    public void UpdateInput()
    {
        float h=Input.GetAxisRaw("Horizontal");
        float v=Input.GetAxisRaw("Vertical");
        
        MoveDirection = new Vector3(h, 0, v).normalized;
        
        // 2. 采集动作按键
        JumpPressed = Input.GetKeyDown(KeyCode.Space);
        AttackPressed = Input.GetMouseButtonDown(0);
        DashPressed = Input.GetKey(KeyCode.LeftShift);
        CrouchHeld = Input.GetKey(KeyCode.LeftControl);  
    }
    // 必须在 Update 的末尾调用，重置一次性按键，防止状态机重复触发！
    public void ResetInputs()
    {
        JumpPressed = false;
        AttackPressed = false;
        //DashPressed = false;
    }
}
