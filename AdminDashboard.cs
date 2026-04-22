using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PizzaOrderingSystemDB
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
            LoadInventoryData();
            this.BackColor = Color.FromArgb(0, 51, 102); // Greenwich navy blue
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedIndex == 1) // Inventory tab
            {
                LoadInventoryData();
            }
        }

        private void btnOpenSales_Click(object sender, EventArgs e)
        {
            SalesForm salesForm = new SalesForm();
            salesForm.ShowDialog();
            // Refresh inventory after sales
            if (tabControl.SelectedIndex == 1)
            {
                LoadInventoryData();
            }
        }

        private void LoadInventoryData()
        {
            dgvInventory.Rows.Clear();
            
            var inventory = DataManager.GetAllInventory();
            
            foreach (var item in inventory)
            {
                int rowIndex = dgvInventory.Rows.Add();
                DataGridViewRow row = dgvInventory.Rows[rowIndex];
                
                row.Cells["colName"].Value = item.Name;
                row.Cells["colCategory"].Value = item.Category;
                row.Cells["colQuantity"].Value = item.QuantityInStock;
                row.Cells["colPrice"].Value = $"${item.UnitPrice:F2}";
                row.Cells["colReorderLevel"].Value = item.ReorderLevel;
                row.Cells["colSupplier"].Value = item.Supplier;
                
                // Highlight low stock items
                if (item.IsLowStock())
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(150, 0, 0);
                }
            }
            
            UpdateLowStockAlert();
        }

        private void UpdateLowStockAlert()
        {
            var lowStockItems = DataManager.GetLowStockItems();
            
            if (lowStockItems.Count > 0)
            {
                lblLowStockAlert.Visible = true;
                lblLowStockAlert.Text = $"⚠ {lowStockItems.Count} items are low on stock!";
                lstLowStock.Items.Clear();
                
                foreach (var item in lowStockItems)
                {
                    lstLowStock.Items.Add($"{item.Name} - Only {item.QuantityInStock} left (Reorder at {item.ReorderLevel})");
                }
            }
            else
            {
                lblLowStockAlert.Visible = false;
                lstLowStock.Items.Clear();
                lstLowStock.Items.Add("All items are sufficiently stocked.");
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            string name = txtItemName.Text.Trim();
            string category = cmbCategory.SelectedItem?.ToString();
            
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(category))
            {
                MessageBox.Show("Please enter item name and select a category.", "Input Required", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity.", "Invalid Input", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.", "Invalid Input", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (!int.TryParse(txtReorderLevel.Text, out int reorderLevel) || reorderLevel < 0)
            {
                MessageBox.Show("Please enter a valid reorder level.", "Invalid Input", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            string supplier = txtSupplier.Text.Trim();
            string description = txtDescription.Text.Trim();
            
            InventoryItem newItem = new InventoryItem(0, name, category, quantity, price, reorderLevel, supplier, description);
            DataManager.AddInventoryItem(newItem);
            
            LoadInventoryData();
            ClearInputFields();
            
            MessageBox.Show("Item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to update.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            string itemName = dgvInventory.SelectedRows[0].Cells["colName"].Value.ToString();
            var item = DataManager.GetInventoryItemByName(itemName);
            
            if (item != null)
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    $"Current stock for {itemName}: {item.QuantityInStock}\n\nEnter new quantity:",
                    "Update Stock",
                    item.QuantityInStock.ToString());
                
                if (int.TryParse(input, out int newQuantity) && newQuantity >= 0)
                {
                    DataManager.UpdateInventoryStock(itemName, newQuantity);
                    LoadInventoryData();
                    MessageBox.Show("Stock updated successfully!", "Success", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (!string.IsNullOrEmpty(input))
                {
                    MessageBox.Show("Please enter a valid number.", "Invalid Input", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDeleteItem_Click(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an item to delete.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            string itemName = dgvInventory.SelectedRows[0].Cells["colName"].Value.ToString();
            
            DialogResult result = MessageBox.Show($"Are you sure you want to delete '{itemName}'?", 
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                DataManager.DeleteInventoryItem(itemName);
                LoadInventoryData();
                MessageBox.Show("Item deleted successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            var inventory = DataManager.GetAllInventory();
            var orders = DataManager.GetAllOrders();
            
            string report = "=== INVENTORY REPORT ===\n\n";
            report += $"Total Items: {inventory.Count}\n";
            report += $"Low Stock Items: {DataManager.GetLowStockItems().Count}\n\n";
            
            report += "By Category:\n";
            var categories = inventory.GroupBy(i => i.Category);
            foreach (var category in categories)
            {
                report += $"- {category.Key}: {category.Count()} items\n";
            }
            
            report += "\n=== SALES REPORT ===\n\n";
            report += $"Total Orders: {orders.Count}\n";
            
            decimal totalSales = orders.Sum(o => o.TotalAmount);
            report += $"Total Revenue: ${totalSales:F2}\n\n";
            
            int dineInCount = orders.Count(o => o.OrderType == "Dine-In");
            int takeOutCount = orders.Count(o => o.OrderType == "Take-Out");
            report += $"Dine-In Orders: {dineInCount}\n";
            report += $"Take-Out Orders: {takeOutCount}\n";
            
            MessageBox.Show(report, "System Reports", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?", "Logout", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            
            if (result == DialogResult.Yes)
            {
                DataManager.CurrentUser = null;
                LoginForm loginForm = new LoginForm();
                this.Hide();
                loginForm.ShowDialog();
                this.Close();
            }
        }

        private void ClearInputFields()
        {
            txtItemName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtQuantity.Clear();
            txtPrice.Clear();
            txtReorderLevel.Clear();
            txtSupplier.Clear();
            txtDescription.Clear();
        }
    }
}
