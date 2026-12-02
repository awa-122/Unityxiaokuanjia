using UnityEngine;

public class InventoryController : MonoBehaviour
{
    private InventoryModel _model;

    public InventoryModel Model { get { return _model; } }

    private void Awake()
    {
        _model = InventoryModel.GetInstance();
    }

    /// <summary>拾取，返回没装下的数量（0 = 全装下）</summary>
    public int PickUp(Item_SO so, int amount = 1)
    {
        if (so == null || amount <= 0) return amount;

        int left = _model.AddItem(so, amount);
        if (left > 0) Debug.Log("[背包] " + so.itemName + " 满了，还剩 " + left + " 个");

        return left;
    }

    /// <summary>使用某一页某一格（只有消耗品能真正用掉）</summary>
    public bool UseItem(BagPage page, int index)
    {
        ItemModel slot = _model.GetSlot(page, index);

        if (slot == null || slot.IsEmpty) return false;

        if (slot.itemSO.itemType != ItemType.Consumable)
        {
            Debug.Log("[背包] " + slot.itemSO.itemName + " 不是消耗品，" + page + " 页暂不支持使用");
            return false;
        }

        Debug.Log("[背包] 使用 " + slot.itemSO.itemName + "，value = " + slot.itemSO.value);

        _model.RemoveItem(page, index, 1);
        return true;
    }

    /// <summary>拖拽换位（目前只支持同页）</summary>
    public bool RequestSwap(BagPage fromPage, int from, BagPage toPage, int to)
    {
        return _model.SwapItems(fromPage, from, toPage, to);
    }

    public int CountOf(Item_SO so)
    {
        return _model.CountOf(so);
    }
}