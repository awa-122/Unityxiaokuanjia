using UnityEngine;

/// <summary>
/// 挂在 Player 上：CharacterController 撞到任何普通 Collider 时会回调这里，
/// 如果撞到的是带 PickUpItem 的东西，就捡起来。
/// 不需要 Trigger、不需要 Rigidbody。
/// </summary>
public class PlayerPickUp : MonoBehaviour
{
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        PickUpItem item = hit.collider.GetComponent<PickUpItem>();
        if (item == null) item = hit.collider.GetComponentInParent<PickUpItem>();

        if (item != null) item.TryPickUp();
    }
}