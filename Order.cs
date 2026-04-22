using System;
using System.Collections.Generic;

namespace PizzaOrderingSystemDB
{
    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public string PizzaSize { get; set; }
        public List<string> Ingredients { get; set; }
        public decimal Price { get; set; }

        public OrderItem()
        {
            Ingredients = new List<string>();
        }

        public OrderItem(string size, List<string> ingredients, decimal price)
        {
            PizzaSize = size;
            Ingredients = new List<string>(ingredients);
            Price = price;
        }

        public string GetIngredientsString()
        {
            return string.Join("|", Ingredients);
        }

        public void SetIngredientsFromString(string ingredientsStr)
        {
            Ingredients = new List<string>(ingredientsStr.Split('|'));
        }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public int OrderNumber { get; set; }
        public string OrderType { get; set; }
        public List<OrderItem> Items { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public int UserID { get; set; }

        public Order()
        {
            Items = new List<OrderItem>();
            OrderDate = DateTime.Now;
        }

        public Order(int orderNumber, string orderType, int userId)
        {
            OrderNumber = orderNumber;
            OrderType = orderType;
            Items = new List<OrderItem>();
            OrderDate = DateTime.Now;
            TotalAmount = 0;
            UserID = userId;
        }

        public void CalculateTotal()
        {
            TotalAmount = 0;
            foreach (var item in Items)
            {
                TotalAmount += item.Price;
            }
        }
    }
}
