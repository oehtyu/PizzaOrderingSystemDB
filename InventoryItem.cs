using System;

namespace PizzaOrderingSystemDB
{
    public class InventoryItem
    {
        public int ItemID { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public int QuantityInStock { get; set; }
        public decimal UnitPrice { get; set; }
        public int ReorderLevel { get; set; }
        public string Supplier { get; set; }
        public string Description { get; set; }

        public InventoryItem() { }

        public InventoryItem(int itemId, string name, string category, int quantity, decimal price, 
            int reorderLevel, string supplier = "", string description = "")
        {
            ItemID = itemId;
            Name = name;
            Category = category;
            QuantityInStock = quantity;
            UnitPrice = price;
            ReorderLevel = reorderLevel;
            Supplier = supplier;
            Description = description;
        }

        public bool IsLowStock()
        {
            return QuantityInStock <= ReorderLevel;
        }
    }
}
