/// <summary>
/// 背包数据（Model）：30 格 + 拾取/扣除/清空 + 广播“数据变了”。
///
/// 设计原则：
///   1. 格子数量是常量，运行中不能改；
///   2. 格子列表对外只读（SlotCount / GetSlot），外部拿不到 List，改不了数据；
///   3. 加/扣的“规则”不在这里写第二遍，全部交给 ItemModel.Add / Remove。
/// </summary>
using UnityEngine;
using System.Collections.Generic;

public class InventoryModel : BaseManager<InventoryModel>
{
    /// <summary>页定义表：页 + 这一页几格（容量只写在这里）</summary>
    private static readonly (BagPage page, int size)[] PageDefs =
    {
        (BagPage.Consumable, 30),
        (BagPage.Weapon,      6),
        // (BagPage.Material, 12),   ← 以后加材料页：开这一行
    };

    private readonly Dictionary<BagPage, List<ItemModel>> _pages =
        new Dictionary<BagPage, List<ItemModel>>();

    public InventoryModel()
    {
        for (int p = 0; p < PageDefs.Length; p++)
        {
            List<ItemModel> slots = new List<ItemModel>(PageDefs[p].size);
            for (int i = 0; i < PageDefs[p].size; i++) slots.Add(null);
            _pages[PageDefs[p].page] = slots;
        }
    }

    public static int PageCount { get { return PageDefs.Length; } }

    public static BagPage PageAt(int index)
    {
        return PageDefs[Mathf.Clamp(index, 0, PageDefs.Length - 1)].page;
    }

    public int GetPageSize(BagPage page)
    {
        List<ItemModel> slots;
        return _pages.TryGetValue(page, out slots) ? slots.Count : 0;
    }

    public ItemModel GetSlot(BagPage page, int index)
    {
        List<ItemModel> slots;
        if (!_pages.TryGetValue(page, out slots)) return null;
        return (index >= 0 && index < slots.Count) ? slots[index] : null;
    }

    /// <summary>某件道具一共有几个（跨所有页）</summary>
    public int CountOf(Item_SO so)
    {
        if (so == null) return 0;

        int total = 0;
        foreach (var pair in _pages)
        {
            List<ItemModel> slots = pair.Value;
            for (int i = 0; i < slots.Count; i++)
                if (slots[i] != null && slots[i].itemSO == so) total += slots[i].count;
        }
        return total;
    }

    /// <summary>拾取：按 so.Page 自动进对应页；返回没装下的数量</summary>
    public int AddItem(Item_SO so, int amount = 1)
    {
        if (so == null || amount <= 0) return amount;

        List<ItemModel> slots;
        if (!_pages.TryGetValue(so.Page, out slots)) return amount;

        int left = amount;

        for (int i = 0; i < slots.Count && left > 0; i++)
        {
            if (slots[i] == null || slots[i].itemSO != so) continue;
            left -= slots[i].Add(left);
        }

        for (int i = 0; i < slots.Count && left > 0; i++)
        {
            if (slots[i] != null) continue;

            ItemModel slot = new ItemModel();
            slot.itemSO = so;
            slot.count = Mathf.Min(left, so.RealMaxStack);
            slots[i] = slot;

            left -= slot.count;
        }

        if (left != amount) Notify();
        return left;
    }

    public bool RemoveItem(BagPage page, int index, int amount = 1)
    {
        ItemModel slot = GetSlot(page, index);
        if (slot == null || slot.IsEmpty || amount <= 0) return false;

        if (slot.Remove(amount) <= 0) return false;
        if (slot.IsEmpty) _pages[page][index] = null;

        Notify();
        return true;
    }

    /// <summary>拖拽换位：同页、同种合并，否则交换</summary>
    public bool SwapItems(BagPage fromPage, int from, BagPage toPage, int to)
    {
        if (fromPage != toPage) return false;          // 跨页拖拽先不支持
        if (from == to) return false;

        List<ItemModel> slots;
        if (!_pages.TryGetValue(fromPage, out slots)) return false;
        if (from < 0 || to < 0 || from >= slots.Count || to >= slots.Count) return false;
        if (slots[from] == null && slots[to] == null) return false;

        if (slots[from] != null && slots[to] != null
            && slots[from].itemSO == slots[to].itemSO
            && slots[to].count < slots[to].itemSO.RealMaxStack)
        {
            int moved = slots[to].Add(slots[from].count);
            slots[from].Remove(moved);
            if (slots[from].IsEmpty) slots[from] = null;
        }
        else
        {
            ItemModel temp = slots[from];
            slots[from] = slots[to];
            slots[to] = temp;
        }

        Notify();
        return true;
    }

    public void Clear()
    {
        foreach (var pair in _pages)
        {
            List<ItemModel> slots = pair.Value;
            for (int i = 0; i < slots.Count; i++) slots[i] = null;
        }

        Notify();
    }

    private void Notify()
    {
        EventCenter.GetInstance().EventTrigger(BagEvents.DataChanged);
    }
}