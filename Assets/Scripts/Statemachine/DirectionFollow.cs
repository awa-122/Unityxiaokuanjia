using UnityEngine;

/// <summary>
/// 让角色朝向跟随镜头：每帧把角色转到镜头的 Y 轴角度。
/// 同时负责“鼠标锁定/解锁”——打开背包、菜单时必须解锁，否则 UI 点不到。
/// </summary>
public class DirectionFollow : MonoBehaviour
{
    Camera mainCamera;

    [Tooltip("转向速度，越大转得越快")]
    public float turnSpeed = 10f;

    // 能不能转向 / 能不能锁鼠标：解锁鼠标时同时停止转向
    private bool canRotate = true;

    void Start()
    {
        mainCamera = Camera.main;

        // 开局默认锁鼠标（第一人称/第三人称游戏的常规做法）
        LockCursor();
    }

    void Update()
    {
        // 【关键】解锁状态下不再转向。
        // 否则打开背包时鼠标一动，角色就跟着转，看起来像“角色在抽搐”。
        if (!canRotate) return;

        float playerCamera = mainCamera.transform.rotation.eulerAngles.y;

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.Euler(0, playerCamera, 0),
            turnSpeed * Time.deltaTime);
    }

    /// <summary>锁定鼠标：隐藏光标、锁到屏幕中间，角色恢复跟随镜头</summary>
    public void LockCursor()
    {
        canRotate = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    /// <summary>解锁鼠标：显示光标、可以自由移动，角色停止跟随镜头（给 UI 用）</summary>
    public void UnlockCursor()
    {
        canRotate = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
