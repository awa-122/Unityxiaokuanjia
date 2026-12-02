using UnityEngine;

[CreateAssetMenu(menuName = "Inventory/Item")]


public class Item_SO : ScriptableObject
{
   [Header("基础配置")]
   public int itemId;
   public string itemName;
   [TextArea] public string description;
   public Sprite icon;
   
   [Header("堆叠")]
   public bool isStackable;
   [Min(1)] public int maxStack = 99;
   
   public int RealMaxStack { get { return isStackable ? Mathf.Max(1, maxStack) : 1; } }
   
   [Header("RPG扩展：道具类型")]
   public ItemType itemType;
   public int value; // 消耗品回血/魔力、钥匙对应门ID等

   
   /// <summary>这件道具进哪一页（加新页只改这里）</summary>
   public BagPage Page
   {
      get
      {
         switch (itemType)
         {
            case ItemType.Weapon: return BagPage.Weapon;
            default:              return BagPage.Consumable;
         }
      }
   }
   
   
   
   
   // 以后还能加：价格、稀有度、装备部位、buffID等
}

public enum ItemType
{
   Consumable, // 消耗品（药水）
   Key,        // 钥匙
   Weapon,     // 武器
   Quest,      // 任务物品
   Misc        // 杂物
}

public enum BagPage
{
   Consumable,
   Weapon
}