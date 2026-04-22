using System;
using System.Data.SQLite;
using System.IO;

namespace PizzaOrderingSystemDB
{
    public static class DatabaseHelper
    {
        private static string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PizzaDB.db");
        private static string connectionString = $"Data Source={dbPath};Version=3;";

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbPath))
            {
                SQLiteConnection.CreateFile(dbPath);
                CreateTables();
                InsertSampleData();
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        private static void CreateTables()
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                // Users table
                string createUsers = @"
                    CREATE TABLE Users (
                        UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        Role TEXT NOT NULL
                    )";

                // Inventory table
                string createInventory = @"
                    CREATE TABLE Inventory (
                        ItemID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Category TEXT NOT NULL,
                        QuantityInStock INTEGER NOT NULL,
                        UnitPrice REAL NOT NULL,
                        ReorderLevel INTEGER NOT NULL,
                        Supplier TEXT,
                        Description TEXT
                    )";

                // Orders table
                string createOrders = @"
                    CREATE TABLE Orders (
                        OrderID INTEGER PRIMARY KEY AUTOINCREMENT,
                        OrderNumber INTEGER NOT NULL,
                        OrderType TEXT NOT NULL,
                        TotalAmount REAL NOT NULL,
                        OrderDate DATETIME NOT NULL,
                        UserID INTEGER,
                        FOREIGN KEY (UserID) REFERENCES Users(UserID)
                    )";

                // OrderItems table
                string createOrderItems = @"
                    CREATE TABLE OrderItems (
                        OrderItemID INTEGER PRIMARY KEY AUTOINCREMENT,
                        OrderID INTEGER NOT NULL,
                        PizzaSize TEXT NOT NULL,
                        Ingredients TEXT NOT NULL,
                        Price REAL NOT NULL,
                        FOREIGN KEY (OrderID) REFERENCES Orders(OrderID)
                    )";

                using (var cmd = new SQLiteCommand(createUsers, conn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createInventory, conn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createOrders, conn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(createOrderItems, conn))
                    cmd.ExecuteNonQuery();

                conn.Close();
            }
        }

        private static void InsertSampleData()
        {
            using (var conn = GetConnection())
            {
                conn.Open();

                // Insert default users
                string insertUsers = @"
                    INSERT INTO Users (Username, Password, Role) VALUES 
                    ('admin', 'admin123', 'Admin'),
                    ('staff', 'staff123', 'Staff'),
                    ('cashier', 'cash123', 'Staff')";

                // Insert sample inventory
                string insertInventory = @"
                    INSERT INTO Inventory (Name, Category, QuantityInStock, UnitPrice, ReorderLevel, Supplier, Description) VALUES 
                    ('Mozzarella Cheese', 'Cheese', 50, 2.50, 10, 'Dairy Co.', 'Premium mozzarella'),
                    ('Cheddar Cheese', 'Cheese', 30, 3.00, 8, 'Dairy Co.', 'Aged cheddar'),
                    ('Parmesan Cheese', 'Cheese', 25, 3.50, 5, 'Dairy Co.', 'Grated parmesan'),
                    ('Thin Crust Dough', 'Dough', 100, 1.50, 20, 'Bakery Inc.', 'Crispy thin crust'),
                    ('Thick Crust Dough', 'Dough', 100, 2.00, 20, 'Bakery Inc.', 'Fluffy thick crust'),
                    ('Stuffed Crust Dough', 'Dough', 80, 2.50, 15, 'Bakery Inc.', 'Cheese-stuffed'),
                    ('Pepperoni', 'Toppings', 60, 1.50, 15, 'Meat Supplier', 'Sliced pepperoni'),
                    ('Italian Sausage', 'Toppings', 40, 2.00, 10, 'Meat Supplier', 'Ground sausage'),
                    ('Ham', 'Toppings', 35, 1.80, 10, 'Meat Supplier', 'Diced ham'),
                    ('Bacon', 'Toppings', 45, 2.20, 12, 'Meat Supplier', 'Crispy bacon bits'),
                    ('Chicken', 'Toppings', 50, 2.50, 12, 'Meat Supplier', 'Grilled chicken'),
                    ('Onions', 'Toppings', 70, 0.50, 15, 'Veggie Farm', 'Fresh red onions'),
                    ('Bell Peppers', 'Toppings', 65, 0.80, 15, 'Veggie Farm', 'Mixed peppers'),
                    ('Mushrooms', 'Toppings', 55, 1.00, 12, 'Veggie Farm', 'Fresh mushrooms'),
                    ('Olives', 'Toppings', 40, 1.20, 10, 'Veggie Farm', 'Black olives'),
                    ('Tomatoes', 'Toppings', 60, 0.70, 15, 'Veggie Farm', 'Fresh tomatoes'),
                    ('Pineapple', 'Toppings', 45, 1.00, 10, 'Veggie Farm', 'Pineapple chunks'),
                    ('Jalapeños', 'Toppings', 30, 0.90, 8, 'Veggie Farm', 'Sliced jalapeños'),
                    ('Tomato Sauce', 'Sauces', 80, 1.00, 20, 'Sauce Co.', 'Classic tomato'),
                    ('White Sauce', 'Sauces', 60, 1.20, 15, 'Sauce Co.', 'Creamy alfredo'),
                    ('BBQ Sauce', 'Sauces', 50, 1.50, 12, 'Sauce Co.', 'Smoky BBQ'),
                    ('Pesto Sauce', 'Sauces', 40, 1.80, 10, 'Sauce Co.', 'Basil pesto'),
                    ('Coca-Cola', 'Beverages', 100, 1.50, 25, 'Beverage Dist.', '330ml can'),
                    ('Sprite', 'Beverages', 100, 1.50, 25, 'Beverage Dist.', '330ml can'),
                    ('Iced Tea', 'Beverages', 80, 1.80, 20, 'Beverage Dist.', 'Lemon flavor'),
                    ('Bottled Water', 'Beverages', 120, 1.00, 30, 'Beverage Dist.', '500ml bottle')";

                using (var cmd = new SQLiteCommand(insertUsers, conn))
                    cmd.ExecuteNonQuery();
                using (var cmd = new SQLiteCommand(insertInventory, conn))
                    cmd.ExecuteNonQuery();

                conn.Close();
            }
        }
    }
}
