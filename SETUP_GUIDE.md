# Quick Setup Guide - Greenwich Pizza System

## ⚠️ IMPORTANT: First-Time Setup Steps

### Step 1: Restore NuGet Packages (CRITICAL!)
Before building, you MUST restore the SQLite package:

**Method 1 (Recommended):**
1. Right-click on the **Solution** in Solution Explorer
2. Click **"Restore NuGet Packages"**
3. Wait for completion (you'll see "Restore completed" in output)

**Method 2 (Alternative):**
1. Go to **Tools** → **NuGet Package Manager** → **Package Manager Console**
2. Type: `dotnet restore`
3. Press Enter

### Step 2: Build the Project
1. Go to **Build** menu → **Rebuild Solution**
2. Wait for "Build succeeded" message
3. Check Output window for any errors

### Step 3: Run the Application
1. Press **F5** (or click the green Start button)
2. Application should launch with login screen

---

## 🔧 Fixing "The debug executable does not exist" Error

This error appears because the project hasn't been built yet. Follow these steps:

### Quick Fix:
1. Click **OK** on the error dialog
2. Go to **Build** → **Rebuild Solution**
3. Wait for build to complete
4. Press **F5** again

### If Still Not Working:

**Check 1: NuGet Package Restoration**
- The System.Data.SQLite package must be installed
- Solution Explorer → Right-click Solution → Restore NuGet Packages

**Check 2: Build Configuration**
- Ensure configuration is set to **Debug**
- Platform should be **Any CPU**

**Check 3: Clean and Rebuild**
```
1. Build → Clean Solution
2. Build → Rebuild Solution
3. Press F5
```

**Check 4: Verify .NET SDK**
- Open Command Prompt or PowerShell
- Type: `dotnet --version`
- Should show version 6.0 or higher
- If not installed: Download from https://dotnet.microsoft.com/download

---

## 📦 Manual NuGet Package Installation

If automatic restore doesn't work:

1. **Tools** → **NuGet Package Manager** → **Manage NuGet Packages for Solution**
2. Click **Browse** tab
3. Search for: `System.Data.SQLite.Core`
4. Select version **1.0.118**
5. Check the project checkbox
6. Click **Install**
7. Accept license agreements

---

## 🗄️ Database Setup

The database will be created automatically when you first run the application.

**Location:** `bin/Debug/net8.0-windows/PizzaDB.db`

**What happens on first run:**
1. Application checks if PizzaDB.db exists
2. If not found, creates new database
3. Creates 4 tables (Users, Inventory, Orders, OrderItems)
4. Inserts sample data (3 users, 26 inventory items)
5. Shows login screen

---

## ✅ Verification Checklist

Before running, verify:

- [ ] Solution opened in Visual Studio
- [ ] NuGet packages restored (check Package Manager Console)
- [ ] Build succeeded (check Output window)
- [ ] No errors in Error List window
- [ ] Configuration set to "Debug"
- [ ] Platform set to "Any CPU"

---

## 🐛 Common Issues & Solutions

### Issue 1: "Could not load file or assembly 'System.Data.SQLite'"
**Solution:** Restore NuGet packages (see Step 1 above)

### Issue 2: "The type or namespace name 'SQLite' could not be found"
**Solution:** 
- Close Visual Studio
- Delete `bin` and `obj` folders
- Reopen solution
- Restore NuGet packages
- Rebuild

### Issue 3: "Database is locked"
**Solution:**
- Close all instances of the application
- Delete PizzaDB.db file
- Run application again (recreates database)

### Issue 4: Build succeeds but application doesn't start
**Solution:**
- Check if antivirus is blocking the .exe
- Try running as Administrator
- Check Windows Defender logs

### Issue 5: Missing Microsoft.VisualBasic reference
**Solution:**
- The reference should be included automatically
- If not, install ".NET desktop development" workload in Visual Studio Installer

---

## 🎯 Expected First Run Experience

1. **Launch application** (F5)
2. **Database creation** (takes 1-2 seconds)
3. **Login screen appears**
   - Navy blue background
   - White panel with "GREENWICH" title
4. **Login with:**
   - Username: `admin`
   - Password: `admin123`
5. **Admin Dashboard opens**
   - See "Sales" and "Inventory Management" tabs
   - Pre-loaded with 26 ingredients

---

## 📊 Testing the System

### Test 1: Login
- [x] Admin login works (admin/admin123)
- [x] Staff login works (staff/staff123)
- [x] Wrong password shows error

### Test 2: Sales (Staff or Admin)
- [x] Can select Dine-In/Take-Out
- [x] Can select pizza size
- [x] Can double-click ingredients to add
- [x] Current price updates
- [x] Can add to cart
- [x] Can customize cart items
- [x] Can checkout (saves to database)

### Test 3: Inventory (Admin only)
- [x] Can view all inventory items
- [x] Low stock items highlighted in red
- [x] Can add new items
- [x] Can update stock quantities
- [x] Can delete items
- [x] Reports show correct data

### Test 4: Database Persistence
- [x] Close application
- [x] Reopen application
- [x] Login again
- [x] Previous orders still visible in reports
- [x] Inventory changes persisted

---

## 🔄 Resetting to Default Data

If you want to start fresh:

1. Close the application completely
2. Navigate to: `bin/Debug/net8.0-windows/`
3. Delete `PizzaDB.db`
4. Run application again
5. Database recreates with default data

---

## 📝 Default Data Reference

### Users (3)
| Username | Password | Role |
|----------|----------|------|
| admin | admin123 | Admin |
| staff | staff123 | Staff |
| cashier | cash123 | Staff |

### Inventory Categories
- **Cheese**: 3 items (50 Mozzarella, 30 Cheddar, 25 Parmesan)
- **Dough**: 3 items (100 Thin, 100 Thick, 80 Stuffed)
- **Toppings**: 13 items (various meats and vegetables)
- **Sauces**: 4 items (Tomato, White, BBQ, Pesto)
- **Beverages**: 4 items (Coke, Sprite, Tea, Water)

**Total**: 26 pre-loaded items

---

## 💡 Tips for Smooth Operation

1. **Always restore NuGet packages first** - This is the #1 cause of build errors
2. **Check the Output window** - It shows detailed build information
3. **Use Rebuild** not Build - Ensures clean compilation
4. **Keep database file** - Don't delete unless you want to reset
5. **Backup PizzaDB.db** - Copy file to save your data

---

## 🆘 Still Having Issues?

If you've tried everything above:

1. **Close Visual Studio completely**
2. **Delete these folders:**
   - `bin/`
   - `obj/`
   - `.vs/` (hidden folder)
3. **Reopen the solution**
4. **Restore NuGet packages**
5. **Rebuild solution**
6. **Run application**

If errors persist, check:
- Visual Studio version (2019 or later required)
- .NET SDK installed (.NET 6.0 or later)
- Windows Forms workload installed
- No conflicting SQLite installations

---

## ✅ Success Indicators

You know everything is working when:

✅ Build Output shows: "Build succeeded"
✅ No errors in Error List window
✅ Application launches to login screen
✅ Can login as admin or staff
✅ Greenwich branding (navy blue) visible
✅ Can place orders and save to database
✅ Inventory updates persist after restart

---

**Ready to go! Follow Step 1 → Step 2 → Step 3 and you'll be up and running! 🚀**
