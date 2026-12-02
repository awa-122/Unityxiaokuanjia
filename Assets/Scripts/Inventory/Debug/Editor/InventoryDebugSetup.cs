#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

/// <summary>
/// 一键把 InventoryDebugger 挂到背包面板上（不用手动 Add Component）。
/// 菜单：Tools / 背包 / 挂上调试面板
/// </summary>
public static class InventoryDebugSetup
{
    [MenuItem("Tools/背包/挂上调试面板")]
    public static void Attach()
    {
        // 优先找场景里的 InventoryView（背包面板在哪个物体上，就挂到哪个物体）
        InventoryView view = Object.FindFirstObjectByType<InventoryView>(FindObjectsInactive.Include);

        if (view == null)
        {
            Debug.LogError("[背包] 场景里找不到 InventoryView，请先给 Canvas/Inventory 挂上它");
            return;
        }

        GameObject go = view.gameObject;

        if (go.GetComponent<InventoryDebugger>() == null)
        {
            go.AddComponent<InventoryDebugger>();
            Debug.Log("[背包] 已把 InventoryDebugger 挂到「" + go.name + "」上");
        }
        else
        {
            Debug.Log("[背包]「" + go.name + "」上已经有 InventoryDebugger 了");
        }

        // 把场景标记为已修改，提醒保存
        EditorUtility.SetDirty(go);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(go.scene);

        Selection.activeGameObject = go;
    }
}
#endif
