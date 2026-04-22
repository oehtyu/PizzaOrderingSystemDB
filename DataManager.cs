using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace PizzaOrderingSystemDB
{
    public static class DataManager
    {
        public static User CurrentUser { get; set; }

        // User operations
        public static User ValidateLogin(string username, string password)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Users WHERE Username = @username AND Password = @password";
                
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = Convert.ToInt32(reader["UserID"]),
                                Username = reader["Username"].ToString(),
                                Password = reader["Password"].ToString(),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        // Inventory operations
        public static List<InventoryItem> GetAllInventory()
        {
            List<InventoryItem> items = new List<InventoryItem>();
            
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Inventory ORDER BY Category, Name";
                
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new InventoryItem
                        {
                            ItemID = Convert.ToInt32(reader["ItemID"]),
                            Name = reader["Name"].ToString(),
                            Category = reader["Category"].ToString(),
                            QuantityInStock = Convert.ToInt32(reader["QuantityInStock"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                            ReorderLevel = Convert.ToInt32(reader["ReorderLevel"]),
                            Supplier = reader["Supplier"].ToString(),
                            Description = reader["Description"].ToString()
                        });
                    }
                }
            }
            
            return items;
        }

        public static InventoryItem GetInventoryItemByName(string name)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Inventory WHERE Name = @name";
                
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new InventoryItem
                            {
                                ItemID = Convert.ToInt32(reader["ItemID"]),
                                Name = reader["Name"].ToString(),
                                Category = reader["Category"].ToString(),
                                QuantityInStock = Convert.ToInt32(reader["QuantityInStock"]),
                                UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                                ReorderLevel = Convert.ToInt32(reader["ReorderLevel"]),
                                Supplier = reader["Supplier"].ToString(),
                                Description = reader["Description"].ToString()
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static void AddInventoryItem(InventoryItem item)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"INSERT INTO Inventory (Name, Category, QuantityInStock, UnitPrice, ReorderLevel, Supplier, Description) 
                                VALUES (@name, @category, @quantity, @price, @reorder, @supplier, @description)";
                
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", item.Name);
                    cmd.Parameters.AddWithValue("@category", item.Category);
                    cmd.Parameters.AddWithValue("@quantity", item.QuantityInStock);
                    cmd.Parameters.AddWithValue("@price", item.UnitPrice);
                    cmd.Parameters.AddWithValue("@reorder", item.ReorderLevel);
                    cmd.Parameters.AddWithValue("@supplier", item.Supplier ?? "");
                    cmd.Parameters.AddWithValue("@description", item.Description ?? "");
                    
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void UpdateInventoryStock(string itemName, int newQuantity)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Inventory SET QuantityInStock = @quantity WHERE Name = @name";
                
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@quantity", newQuantity);
                    cmd.Parameters.AddWithValue("@name", itemName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DecreaseInventoryStock(string itemName, int quantityUsed)
        {
            var item = GetInventoryItemByName(itemName);
            if (item != null)
            {
                int newQuantity = item.QuantityInStock - quantityUsed;
                if (newQuantity < 0) newQuantity = 0;
                UpdateInventoryStock(itemName, newQuantity);
            }
        }

        public static void DeleteInventoryItem(string itemName)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Inventory WHERE Name = @name";
                
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", itemName);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<InventoryItem> GetLowStockItems()
        {
            List<InventoryItem> items = new List<InventoryItem>();
            
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Inventory WHERE QuantityInStock <= ReorderLevel";
                
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new InventoryItem
                        {
                            ItemID = Convert.ToInt32(reader["ItemID"]),
                            Name = reader["Name"].ToString(),
                            Category = reader["Category"].ToString(),
                            QuantityInStock = Convert.ToInt32(reader["QuantityInStock"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                            ReorderLevel = Convert.ToInt32(reader["ReorderLevel"]),
                            Supplier = reader["Supplier"].ToString(),
                            Description = reader["Description"].ToString()
                        });
                    }
                }
            }
            
            return items;
        }

        // Order operations
        public static int GetNextOrderNumber()
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT COALESCE(MAX(OrderNumber), 1000) + 1 FROM Orders";
                
                using (var cmd = new SQLiteCommand(query, conn))
                {
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void SaveOrder(Order order)
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert order
                        string orderQuery = @"INSERT INTO Orders (OrderNumber, OrderType, TotalAmount, OrderDate, UserID) 
                                            VALUES (@orderNumber, @orderType, @totalAmount, @orderDate, @userId);
                                            SELECT last_insert_rowid();";
                        
                        int orderId;
                        using (var cmd = new SQLiteCommand(orderQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@orderNumber", order.OrderNumber);
                            cmd.Parameters.AddWithValue("@orderType", order.OrderType);
                            cmd.Parameters.AddWithValue("@totalAmount", order.TotalAmount);
                            cmd.Parameters.AddWithValue("@orderDate", order.OrderDate);
                            cmd.Parameters.AddWithValue("@userId", order.UserID);
                            
                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // Insert order items
                        string itemQuery = @"INSERT INTO OrderItems (OrderID, PizzaSize, Ingredients, Price) 
                                           VALUES (@orderId, @pizzaSize, @ingredients, @price)";
                        
                        foreach (var item in order.Items)
                        {
                            using (var cmd = new SQLiteCommand(itemQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@orderId", orderId);
                                cmd.Parameters.AddWithValue("@pizzaSize", item.PizzaSize);
                                cmd.Parameters.AddWithValue("@ingredients", item.GetIngredientsString());
                                cmd.Parameters.AddWithValue("@price", item.Price);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static List<Order> GetAllOrders()
        {
            List<Order> orders = new List<Order>();
            
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT o.*, oi.OrderItemID, oi.PizzaSize, oi.Ingredients, oi.Price 
                               FROM Orders o 
                               LEFT JOIN OrderItems oi ON o.OrderID = oi.OrderID 
                               ORDER BY o.OrderDate DESC";
                
                using (var cmd = new SQLiteCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    int currentOrderId = -1;
                    Order currentOrder = null;

                    while (reader.Read())
                    {
                        int orderId = Convert.ToInt32(reader["OrderID"]);
                        
                        if (orderId != currentOrderId)
                        {
                            if (currentOrder != null)
                                orders.Add(currentOrder);

                            currentOrder = new Order
                            {
                                OrderID = orderId,
                                OrderNumber = Convert.ToInt32(reader["OrderNumber"]),
                                OrderType = reader["OrderType"].ToString(),
                                TotalAmount = Convert.ToDecimal(reader["TotalAmount"]),
                                OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                                UserID = Convert.ToInt32(reader["UserID"])
                            };
                            currentOrderId = orderId;
                        }

                        if (!reader.IsDBNull(reader.GetOrdinal("OrderItemID")))
                        {
                            var item = new OrderItem
                            {
                                OrderItemID = Convert.ToInt32(reader["OrderItemID"]),
                                OrderID = orderId,
                                PizzaSize = reader["PizzaSize"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"])
                            };
                            item.SetIngredientsFromString(reader["Ingredients"].ToString());
                            currentOrder.Items.Add(item);
                        }
                    }

                    if (currentOrder != null)
                        orders.Add(currentOrder);
                }
            }
            
            return orders;
        }
    }
}
