using UnityEngine;

public class PickUpItem : MonoBehaviour
{
    [SerializeField] private Item_SO itemSO;   // 拖药水资产
    [SerializeField] private int amount = 1;   // 捡几个

    private bool picked;

    /// <summary>由玩家脚本来调（玩家撞到它时）</summary>
    public bool TryPickUp()
    {
        if (picked || itemSO == null) return false;

        InventoryController controller = Object.FindFirstObjectByType<InventoryController>();
        int left = controller != null ? controller.PickUp(itemSO, amount) : amount;

        if (left > 0)
        {
            Debug.Log("[拾取] 背包满了，" + itemSO.itemName + " 还在地上");
            return false;
        }

        picked = true;
        Debug.Log("[拾取] " + itemSO.itemName + " 进背包了");
        Destroy(gameObject);
        return true;
    }
}