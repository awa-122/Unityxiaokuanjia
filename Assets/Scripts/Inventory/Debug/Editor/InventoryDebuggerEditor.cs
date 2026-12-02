#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(InventoryDebugger))]
public class InventoryDebuggerEditor : Editor
{
    private double lastRepaint;

    private void OnEnable() { EditorApplication.update += Tick; }
    private void OnDisable() { EditorApplication.update -= Tick; }

    private void Tick()
    {
        if (!Application.isPlaying) return;
        if (EditorApplication.timeSinceStartup - lastRepaint < 0.2) return;

        lastRepaint = EditorApplication.timeSinceStartup;
        Repaint();
    }

    public override void OnInspectorGUI()
    {
        InventoryDebugger debugger = (InventoryDebugger)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("背包内容", EditorStyles.boldLabel);

        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("进入 Play 模式后按页显示背包内容。", MessageType.Info);
            return;
        }

        var lines = debugger.Lines;

        if (lines == null || lines.Count == 0) EditorGUILayout.LabelField("（空）");
        else for (int i = 0; i < lines.Count; i++) EditorGUILayout.LabelField(lines[i]);

        EditorGUILayout.Space();
        if (GUILayout.Button("手动刷新")) { debugger.Rebuild(); Repaint(); }
    }
}
#endif