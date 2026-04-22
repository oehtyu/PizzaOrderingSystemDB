# Greenwich Pizza Ordering Management System

## 📋 Project Overview
A complete role-based desktop application for managing pizza sales and inventory operations with **SQLite database integration**. Built with Windows Forms and C#, featuring the Greenwich Pizza color scheme (Navy Blue and White).

## ✨ Key Features

### 🗄️ Database Integration
- **SQLite Database**: Persistent data storage
- **Automatic Database Creation**: Creates database file on first run
- **Pre-loaded Sample Data**: Ready to use with default inventory and users
- **Data Persistence**: All changes saved permanently to database
- **Transaction Support**: Ensures data integrity

### 🔐 Role-Based Access Control
- **Admin Account**: Full access to Sales + Inventory Management
- **Staff Account**: Access to Sales/Ordering only
- Single unified login window for all users

### 🛒 Sales Module (Admin + Staff)
- **Order Type Selection**: Dine-In or Take-Out
- **Pizza Customization**:
  - Size selection (Small, Medium, Large)
  - Multiple ingredient categories (Cheese, Dough, Toppings, Sauces, Beverages)
  - Real-time price calculation
  - Add/Remove ingredients dynamically
- **Shopping Cart**:
  - View all items in current order
  - Customize existing pizzas
  - Clear cart functionality
- **Live Stock Display**: Shows available quantity from database
- **Checkout Process**: Saves orders to database with timestamp

### 📦 Inventory Management Module (Admin Only)
- **Stock Monitoring**:
  - View all inventory items from database
  - Real-time low-stock alerts
  - Category-based organization
- **Inventory Operations**:
  - Add new ingredients (saved to DB)
  - Update stock quantities (persisted)
  - Delete obsolete items (removed from DB)
  - Edit item details (price, supplier, reorder level)
- **Reporting**:
  - Inventory summary by category
  - Sales reports from database (total revenue, order types)
  - Low stock alerts with reorder recommendations

## 🎨 Design - Greenwich Color Scheme
- **Primary**: Navy Blue (#003366)
- **Accent**: Light Blue (#0066CC)
- **Background**: White
- **Text**: Dark gray and white

## 👥 Default User Accounts

| Username | Password | Role | Access |
|----------|----------|------|--------|
| admin | admin123 | Admin | Sales + Inventory |
| staff | staff123 | Staff | Sales Only |
| cashier | cash123 | Staff | Sales Only |

## 🗄️ Database Structure

### Tables

**Users**
- UserID (Primary Key, Auto-increment)
- Username (Unique)
- Password
- Role (Admin/Staff)

**Inventory**
- ItemID (Primary Key, Auto-increment)
- Name
- Category
- QuantityInStock
- UnitPrice
- ReorderLevel
- Supplier
- Description

**Orders**
- OrderID (Primary Key, Auto-increment)
- OrderNumber
- OrderType (Dine-In/Take-Out)
- TotalAmount
- OrderDate
- UserID (Foreign Key)

**OrderItems**
- OrderItemID (Primary Key, Auto-increment)
- OrderID (Foreign Key)
- PizzaSize
- Ingredients (pipe-separated string)
- Price

### Database File Location
`PizzaDB.db` is created in the application directory on first run.

## 🚀 How to Run

### Prerequisites
- Visual Studio 2019 or later
- .NET 8.0 SDK or later
- Windows Forms workload installed

### Installation Steps
1. Extract the project files
2. Open `PizzaOrderingSystemDB.sln` in Visual Studio
3. **Restore NuGet Packages** (Right-click Solution → Restore NuGet Packages)
4. Build the solution (`Ctrl + Shift + B`)
5. Run the application (`F5`)

### First-Time Setup
1. On first launch, the system automatically creates `PizzaDB.db`
2. Database is populated with:
   - 3 user accounts (admin, staff, cashier)
   - 26 pre-loaded inventory items
3. Login with any default account
4. Start taking orders!

## 📖 User Guide

### For Staff (Sales Personnel)

#### Creating an Order
1. **Login** with staff credentials
2. **Select Order Type**: Choose Dine-In or Take-Out
3. **Select Pizza Size**: Small, Medium, or Large
4. **Add Ingredients**:
   - Double-click items from categories
   - Stock quantities shown from database
   - View selected ingredients and current price
5. **Add to Cart**: Click "ADD TO CART"
   - Inventory automatically updated in database
6. **Repeat** for additional pizzas
7. **Checkout**: Order saved to database with timestamp

#### Customizing a Pizza
1. Select a pizza from the cart
2. Click "CUSTOMIZE SELECTED"
3. Modify ingredients
4. Click "ADD TO CART" to update

### For Admin

#### Accessing Sales
1. Login with admin credentials
2. Navigate to **Sales** tab
3. Click "OPEN SALES SYSTEM"
4. Same interface as staff

#### Managing Inventory (Database Operations)
1. Go to **Inventory Management** tab
2. **View Stock**: DataGrid shows all items from database
   - Items highlighted in red are low stock
3. **Add New Item**:
   - Fill in all fields
   - Click "ADD ITEM"
   - Saved permanently to database
4. **Update Stock**:
   - Select item in grid
   - Click "UPDATE STOCK"
   - Enter new quantity
   - Database updated immediately
5. **Delete Item**:
   - Select item
   - Click "DELETE ITEM"
   - Removed from database permanently
6. **View Reports**:
   - Click "VIEW REPORTS"
   - Statistics pulled from database

## 📊 Pre-loaded Database Data

### Users (3)
- admin (Admin role)
- staff (Staff role)
- cashier (Staff role)

### Inventory Items (26)

**Cheese (3 types)**
- Mozzarella, Cheddar, Parmesan

**Dough (3 types)**
- Thin Crust, Thick Crust, Stuffed Crust

**Toppings (13 types)**
- Meat: Pepperoni, Italian Sausage, Ham, Bacon, Chicken
- Vegetables: Onions, Bell Peppers, Mushrooms, Olives, Tomatoes, Pineapple, Jalapeños

**Sauces (4 types)**
- Tomato, White, BBQ, Pesto

**Beverages (4 types)**
- Coca-Cola, Sprite, Iced Tea, Bottled Water

## 💾 Data Persistence

### How Database Works
1. **First Run**: Creates PizzaDB.db with tables and sample data
2. **Every Transaction**: 
   - Orders saved to database
   - Inventory updated in real-time
   - User actions logged
3. **Application Restart**: All data persists
4. **Backup**: Copy PizzaDB.db file to backup data

### Database Benefits
✅ **Permanent Storage**: Data survives application restarts
✅ **Multi-Session**: Previous orders and inventory changes preserved
✅ **Reporting**: Historical data available for analysis
✅ **Reliability**: ACID transactions ensure data integrity
✅ **Scalability**: Can handle thousands of orders

## 🔧 Technical Architecture

### Project Structure
```
PizzaOrderingSystemDB/
├── User.cs                          // User model
├── InventoryItem.cs                 // Inventory model
├── Order.cs                         // Order models
├── DatabaseHelper.cs                // Database initialization
├── DataManager.cs                   // Database operations
├── LoginForm.cs/.Designer.cs        // Login interface
├── SalesForm.cs/.Designer.cs        // Sales interface
├── AdminDashboard.cs/.Designer.cs   // Admin interface
├── Program.cs                       // Entry point
├── PizzaOrderingSystemDB.csproj     // Project file
├── PizzaOrderingSystemDB.sln        // Solution file
└── PizzaDB.db                       // SQLite database (created at runtime)
```

### Key Components

**DatabaseHelper**
- Creates database schema
- Initializes tables
- Loads sample data

**DataManager**
- User validation
- Inventory CRUD operations
- Order persistence
- Report generation
- Low stock queries

**Models**
- User, InventoryItem, Order, OrderItem
- Map to database tables

## 🎯 Database vs In-Memory Comparison

| Feature | With Database (This Version) | In-Memory (Previous) |
|---------|------------------------------|----------------------|
| Data Persistence | ✅ Permanent | ❌ Lost on close |
| Order History | ✅ Saved forever | ❌ Session only |
| Inventory Updates | ✅ Persisted | ❌ Temporary |
| Reporting | ✅ Historical data | ❌ Current session |
| Multi-Session | ✅ Continuous | ❌ Resets |
| Production Ready | ✅ Yes | ❌ Demo only |

## 🛠️ Database Management

### Viewing Database
Use any SQLite viewer (e.g., DB Browser for SQLite):
1. Download DB Browser for SQLite
2. Open `PizzaDB.db`
3. Browse tables, run queries

### Resetting Database
To start fresh:
1. Close the application
2. Delete `PizzaDB.db`
3. Restart application (recreates with defaults)

### Backup Database
Simply copy `PizzaDB.db` to a safe location

## 📝 Assignment Compliance

✅ **Database Integration**: SQLite with full CRUD operations
✅ **Role-Based Access**: Admin (Sales + Inventory), Staff (Sales only)
✅ **Single Login Window**: One form for all users
✅ **Conditional Access**: Dashboard changes based on role
✅ **Take-Out/Dine-In**: Order type selection
✅ **Ingredient Selection**: Multiple categories with prices
✅ **Total Calculation**: Real-time price updates
✅ **Customization**: Edit existing orders
✅ **Stock Monitoring**: Live inventory from database
✅ **Product Count**: Shows available quantity per item
✅ **Greenwich Theme**: Navy blue and white color scheme
✅ **Persistent Storage**: All data saved to database
✅ **Data Transfer**: Shared through database

## 🐛 Troubleshooting

**Build Error: "Could not load file or assembly 'System.Data.SQLite'"**
- Solution: Right-click Solution → Restore NuGet Packages

**Database Error: "Database file is locked"**
- Solution: Close all instances of the application

**Missing Data After Restart**
- Check if `PizzaDB.db` exists in the application directory
- Verify no antivirus is blocking file creation

**Build Error: "The debug executable does not exist"**
- Solution: Build → Rebuild Solution, then press F5

## 🔄 Future Enhancements
Potential features to add:
- User management (add/edit users via UI)
- Password encryption (bcrypt/argon2)
- Advanced reporting with charts
- Export to Excel/PDF
- Multi-branch support
- Online ordering integration
- Receipt printing
- Barcode scanning

## 👨‍💻 Development Info
- **Framework**: .NET 8.0
- **UI**: Windows Forms
- **Language**: C# 12.0
- **Database**: SQLite 3
- **ORM**: ADO.NET with SQLiteCommand
- **IDE**: Visual Studio 2022 compatible
- **Storage**: File-based database (PizzaDB.db)

## 📦 NuGet Packages
- **System.Data.SQLite.Core** (v1.0.118): SQLite database engine

## 📄 License
Educational project for academic purposes.

---

**Project**: Takehome Task 3 (Solo Lab)  
**System**: Pizza Ordering Management System  
**Type**: Role-Based Desktop Application with Database  
**Theme**: Greenwich Pizza  
**Database**: SQLite
