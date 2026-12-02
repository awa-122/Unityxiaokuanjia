using System.Collections.Generic;
using UnityEngine;

public class InventoryDebugger : MonoBehaviour
{
    [Header("运行时自动填充")]
    [SerializeField] private List<string> lines = new List<string>();

    public List<string> Lines { get { return lines; } }

    private void OnEnable()
    {
        EventCenter.GetInstance().AddEventListener(BagEvents.DataChanged, Rebuild);
        Rebuild();
    }

    private void OnDisable()
    {
        EventCenter.GetInstance().RemoveEventListener(BagEvents.DataChanged, Rebuild);
    }

    public void Rebuild()
    {
        lines.Clear();
        InventoryModel model = InventoryModel.GetInstance();

        for (int p = 0; p < InventoryModel.PageCount; p++)
        {
            BagPage page = InventoryModel.PageAt(p);
            int size = model.GetPageSize(page);

            for (int i = 0; i < size; i++)
            {
                ItemModel slot = model.GetSlot(page, i);
                if (slot == null || slot.IsEmpty) continue;
                lines.Add(page + "[" + i + "] " + slot.itemSO.itemName + " ×" + slot.count);
            }
        }
    }
}