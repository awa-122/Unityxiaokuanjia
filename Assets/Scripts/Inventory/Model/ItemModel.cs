using UnityEngine;

/// <summary>
/// 背包里的一格：哪件道具 + 几个。
/// 一格的规则都在这里：能不能叠、加多少、扣多少。
/// </summary>
[System.Serializable]
public class ItemModel
{
    public Item_SO itemSO;   // 指向配置模板（null = 空格）
    public int count;        // 这一格的数量

    public bool IsEmpty { get { return itemSO == null || count <= 0; } }

    /// <summary>这一格还能塞几个</summary>
    public int Space { get { return IsEmpty ? 0 : itemSO.RealMaxStack - count; } }

    /// <summary>加，返回实际加了多少（到上限停）</summary>
    public int Add(int amount)
    {
        if (itemSO == null || amount <= 0) return 0;

        int canAdd = Mathf.Min(amount, Space);
        if (canAdd <= 0) return 0;

        count += canAdd;
        return canAdd;
    }

    /// <summary>扣，返回实际扣了多少（到 0 自动变空格）</summary>
    public int Remove(int amount)
    {
        if (IsEmpty || amount <= 0) return 0;

        int removed = Mathf.Min(amount, count);
        count -= removed;
        if (count <= 0) Clear();

        return removed;
    }

    /// <summary>清空这一格</summary>
    public void Clear()
    {
        itemSO = null;
        count = 0;
    }
}
