using System.Drawing;
using System.Windows.Forms;

namespace PizzaOrderingSystemDB
{
    partial class AdminDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblHeader;
        private Label lblUserInfo;
        private Button btnLogout;
        
        private TabControl tabControl;
        private TabPage tabSales;
        private TabPage tabInventory;
        
        // Sales Tab
        private Button btnOpenSales;
        private Label lblSalesInfo;
        
        // Inventory Tab
        private DataGridView dgvInventory;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colReorderLevel;
        private DataGridViewTextBoxColumn colSupplier;
        
        private GroupBox grpAddItem;
        private Label lblItemName;
        private Label lblCategory;
        private Label lblQuantity;
        private Label lblPrice;
        private Label lblReorderLevel;
        private Label lblSupplier;
        private Label lblDescription;
        private TextBox txtItemName;
        private ComboBox cmbCategory;
        private TextBox txtQuantity;
        private TextBox txtPrice;
        private TextBox txtReorderLevel;
        private TextBox txtSupplier;
        private TextBox txtDescription;
        private Button btnAddItem;
        
        private Button btnUpdateStock;
        private Button btnDeleteItem;
        private Button btnViewReports;
        
        private GroupBox grpLowStock;
        private Label lblLowStockAlert;
        private ListBox lstLowStock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new Panel();
            this.lblHeader = new Label();
            this.lblUserInfo = new Label();
            this.btnLogout = new Button();
            
            this.tabControl = new TabControl();
            this.tabSales = new TabPage();
            this.tabInventory = new TabPage();
            
            this.btnOpenSales = new Button();
            this.lblSalesInfo = new Label();
            
            this.dgvInventory = new DataGridView();
            this.colName = new DataGridViewTextBoxColumn();
            this.colCategory = new DataGridViewTextBoxColumn();
            this.colQuantity = new DataGridViewTextBoxColumn();
            this.colPrice = new DataGridViewTextBoxColumn();
            this.colReorderLevel = new DataGridViewTextBoxColumn();
            this.colSupplier = new DataGridViewTextBoxColumn();
            
            this.grpAddItem = new GroupBox();
            this.lblItemName = new Label();
            this.lblCategory = new Label();
            this.lblQuantity = new Label();
            this.lblPrice = new Label();
            this.lblReorderLevel = new Label();
            this.lblSupplier = new Label();
            this.lblDescription = new Label();
            this.txtItemName = new TextBox();
            this.cmbCategory = new ComboBox();
            this.txtQuantity = new TextBox();
            this.txtPrice = new TextBox();
            this.txtReorderLevel = new TextBox();
            this.txtSupplier = new TextBox();
            this.txtDescription = new TextBox();
            this.btnAddItem = new Button();
            
            this.btnUpdateStock = new Button();
            this.btnDeleteItem = new Button();
            this.btnViewReports = new Button();
            
            this.grpLowStock = new GroupBox();
            this.lblLowStockAlert = new Label();
            this.lstLowStock = new ListBox();
            
            this.panelHeader.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabSales.SuspendLayout();
            this.tabInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).BeginInit();
            this.grpAddItem.SuspendLayout();
            this.grpLowStock.SuspendLayout();
            this.SuspendLayout();
            
            // panelHeader
            this.panelHeader.BackColor = Color.FromArgb(0, 51, 102); // Greenwich navy blue
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Controls.Add(this.lblUserInfo);
            this.panelHeader.Controls.Add(this.btnLogout);
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Size = new Size(1400, 80);
            
            // lblHeader
            this.lblHeader.Font = new Font("Arial Black", 20F, FontStyle.Bold);
            this.lblHeader.ForeColor = Color.White;
            this.lblHeader.Location = new Point(20, 20);
            this.lblHeader.Size = new Size(500, 40);
            this.lblHeader.Text = "ADMIN DASHBOARD";
            
            // lblUserInfo
            this.lblUserInfo.Font = new Font("Arial", 10F);
            this.lblUserInfo.ForeColor = Color.White;
            this.lblUserInfo.Location = new Point(1050, 25);
            this.lblUserInfo.Size = new Size(200, 30);
            this.lblUserInfo.Text = $"Admin: {DataStore.CurrentUser?.Username}";
            this.lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            
            // btnLogout
            this.btnLogout.BackColor = Color.FromArgb(200, 50, 50);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Location = new Point(1260, 20);
            this.btnLogout.Size = new Size(120, 40);
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.Click += btnLogout_Click;
            
            // tabControl
            this.tabControl.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.tabControl.Location = new Point(20, 100);
            this.tabControl.Size = new Size(1360, 660);
            this.tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            
            // tabSales
            this.tabSales.BackColor = Color.White;
            this.tabSales.Controls.Add(this.btnOpenSales);
            this.tabSales.Controls.Add(this.lblSalesInfo);
            this.tabSales.Text = "Sales";
            
            // lblSalesInfo
            this.lblSalesInfo.Font = new Font("Arial", 12F);
            this.lblSalesInfo.Location = new Point(50, 50);
            this.lblSalesInfo.Size = new Size(600, 100);
            this.lblSalesInfo.Text = "Click the button below to access the Sales/Ordering system.\n\nYou can create orders, manage cart, and process checkouts.";
            
            // btnOpenSales
            this.btnOpenSales.BackColor = Color.FromArgb(0, 102, 204); // Greenwich blue
            this.btnOpenSales.FlatStyle = FlatStyle.Flat;
            this.btnOpenSales.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.btnOpenSales.ForeColor = Color.White;
            this.btnOpenSales.Location = new Point(50, 180);
            this.btnOpenSales.Size = new Size(300, 80);
            this.btnOpenSales.Text = "OPEN SALES SYSTEM";
            this.btnOpenSales.Cursor = Cursors.Hand;
            this.btnOpenSales.Click += btnOpenSales_Click;
            
            // tabInventory
            this.tabInventory.BackColor = Color.White;
            this.tabInventory.Text = "Inventory Management";
            
            // dgvInventory
            this.dgvInventory.AllowUserToAddRows = false;
            this.dgvInventory.BackgroundColor = Color.White;
            this.dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvInventory.Columns.AddRange(new DataGridViewColumn[] {
                this.colName, this.colCategory, this.colQuantity, this.colPrice, 
                this.colReorderLevel, this.colSupplier});
            this.dgvInventory.Location = new Point(20, 20);
            this.dgvInventory.Size = new Size(900, 350);
            this.dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvInventory.Font = new Font("Arial", 9F);
            
            // Columns
            this.colName.HeaderText = "Item Name";
            this.colName.Name = "colName";
            this.colName.Width = 180;
            
            this.colCategory.HeaderText = "Category";
            this.colCategory.Name = "colCategory";
            this.colCategory.Width = 120;
            
            this.colQuantity.HeaderText = "Quantity";
            this.colQuantity.Name = "colQuantity";
            this.colQuantity.Width = 80;
            
            this.colPrice.HeaderText = "Price";
            this.colPrice.Name = "colPrice";
            this.colPrice.Width = 100;
            
            this.colReorderLevel.HeaderText = "Reorder Level";
            this.colReorderLevel.Name = "colReorderLevel";
            this.colReorderLevel.Width = 100;
            
            this.colSupplier.HeaderText = "Supplier";
            this.colSupplier.Name = "colSupplier";
            this.colSupplier.Width = 150;
            
            // grpAddItem
            this.grpAddItem.BackColor = Color.FromArgb(240, 240, 240);
            this.grpAddItem.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.grpAddItem.Location = new Point(20, 390);
            this.grpAddItem.Size = new Size(900, 220);
            this.grpAddItem.Text = "Add New Item";
            
            // Form controls in grpAddItem
            int yPos = 30;
            
            this.lblItemName.Location = new Point(20, yPos);
            this.lblItemName.Size = new Size(100, 25);
            this.lblItemName.Text = "Item Name:";
            this.txtItemName.Location = new Point(130, yPos);
            this.txtItemName.Size = new Size(200, 25);
            this.grpAddItem.Controls.Add(this.lblItemName);
            this.grpAddItem.Controls.Add(this.txtItemName);
            
            this.lblCategory.Location = new Point(350, yPos);
            this.lblCategory.Size = new Size(80, 25);
            this.lblCategory.Text = "Category:";
            this.cmbCategory.Location = new Point(440, yPos);
            this.cmbCategory.Size = new Size(150, 25);
            this.cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbCategory.Items.AddRange(new object[] { "Cheese", "Dough", "Toppings", "Sauces", "Beverages" });
            this.grpAddItem.Controls.Add(this.lblCategory);
            this.grpAddItem.Controls.Add(this.cmbCategory);
            
            this.lblQuantity.Location = new Point(610, yPos);
            this.lblQuantity.Size = new Size(70, 25);
            this.lblQuantity.Text = "Quantity:";
            this.txtQuantity.Location = new Point(690, yPos);
            this.txtQuantity.Size = new Size(80, 25);
            this.grpAddItem.Controls.Add(this.lblQuantity);
            this.grpAddItem.Controls.Add(this.txtQuantity);
            
            this.lblPrice.Location = new Point(780, yPos);
            this.lblPrice.Size = new Size(50, 25);
            this.lblPrice.Text = "Price:";
            this.txtPrice.Location = new Point(830, yPos);
            this.txtPrice.Size = new Size(60, 25);
            this.grpAddItem.Controls.Add(this.lblPrice);
            this.grpAddItem.Controls.Add(this.txtPrice);
            
            yPos += 35;
            
            this.lblReorderLevel.Location = new Point(20, yPos);
            this.lblReorderLevel.Size = new Size(100, 25);
            this.lblReorderLevel.Text = "Reorder Lvl:";
            this.txtReorderLevel.Location = new Point(130, yPos);
            this.txtReorderLevel.Size = new Size(80, 25);
            this.grpAddItem.Controls.Add(this.lblReorderLevel);
            this.grpAddItem.Controls.Add(this.txtReorderLevel);
            
            this.lblSupplier.Location = new Point(230, yPos);
            this.lblSupplier.Size = new Size(70, 25);
            this.lblSupplier.Text = "Supplier:";
            this.txtSupplier.Location = new Point(310, yPos);
            this.txtSupplier.Size = new Size(200, 25);
            this.grpAddItem.Controls.Add(this.lblSupplier);
            this.grpAddItem.Controls.Add(this.txtSupplier);
            
            yPos += 35;
            
            this.lblDescription.Location = new Point(20, yPos);
            this.lblDescription.Size = new Size(100, 25);
            this.lblDescription.Text = "Description:";
            this.txtDescription.Location = new Point(130, yPos);
            this.txtDescription.Size = new Size(380, 25);
            this.grpAddItem.Controls.Add(this.lblDescription);
            this.grpAddItem.Controls.Add(this.txtDescription);
            
            this.btnAddItem.BackColor = Color.FromArgb(0, 102, 204); // Greenwich blue
            this.btnAddItem.FlatStyle = FlatStyle.Flat;
            this.btnAddItem.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.btnAddItem.ForeColor = Color.White;
            this.btnAddItem.Location = new Point(20, 150);
            this.btnAddItem.Size = new Size(200, 50);
            this.btnAddItem.Text = "ADD ITEM";
            this.btnAddItem.Cursor = Cursors.Hand;
            this.btnAddItem.Click += btnAddItem_Click;
            this.grpAddItem.Controls.Add(this.btnAddItem);
            
            // Inventory action buttons
            this.btnUpdateStock.BackColor = Color.FromArgb(100, 150, 200);
            this.btnUpdateStock.FlatStyle = FlatStyle.Flat;
            this.btnUpdateStock.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnUpdateStock.ForeColor = Color.White;
            this.btnUpdateStock.Location = new Point(940, 20);
            this.btnUpdateStock.Size = new Size(180, 50);
            this.btnUpdateStock.Text = "UPDATE STOCK";
            this.btnUpdateStock.Cursor = Cursors.Hand;
            this.btnUpdateStock.Click += btnUpdateStock_Click;
            
            this.btnDeleteItem.BackColor = Color.FromArgb(200, 50, 50);
            this.btnDeleteItem.FlatStyle = FlatStyle.Flat;
            this.btnDeleteItem.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnDeleteItem.ForeColor = Color.White;
            this.btnDeleteItem.Location = new Point(1140, 20);
            this.btnDeleteItem.Size = new Size(180, 50);
            this.btnDeleteItem.Text = "DELETE ITEM";
            this.btnDeleteItem.Cursor = Cursors.Hand;
            this.btnDeleteItem.Click += btnDeleteItem_Click;
            
            this.btnViewReports.BackColor = Color.FromArgb(50, 150, 50);
            this.btnViewReports.FlatStyle = FlatStyle.Flat;
            this.btnViewReports.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnViewReports.ForeColor = Color.White;
            this.btnViewReports.Location = new Point(940, 90);
            this.btnViewReports.Size = new Size(380, 50);
            this.btnViewReports.Text = "VIEW REPORTS";
            this.btnViewReports.Cursor = Cursors.Hand;
            this.btnViewReports.Click += btnViewReports_Click;
            
            // grpLowStock
            this.grpLowStock.BackColor = Color.FromArgb(255, 240, 240);
            this.grpLowStock.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.grpLowStock.Location = new Point(940, 160);
            this.grpLowStock.Size = new Size(380, 450);
            this.grpLowStock.Text = "Low Stock Alerts";
            
            this.lblLowStockAlert.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.lblLowStockAlert.ForeColor = Color.FromArgb(200, 0, 0);
            this.lblLowStockAlert.Location = new Point(15, 25);
            this.lblLowStockAlert.Size = new Size(350, 30);
            this.lblLowStockAlert.Text = "⚠ Low Stock Alert!";
            this.lblLowStockAlert.TextAlign = ContentAlignment.MiddleCenter;
            
            this.lstLowStock.Font = new Font("Arial", 9F);
            this.lstLowStock.Location = new Point(15, 60);
            this.lstLowStock.Size = new Size(350, 370);
            
            this.grpLowStock.Controls.Add(this.lblLowStockAlert);
            this.grpLowStock.Controls.Add(this.lstLowStock);
            
            // Add controls to tabs
            this.tabControl.Controls.Add(this.tabSales);
            this.tabControl.Controls.Add(this.tabInventory);
            
            this.tabInventory.Controls.Add(this.dgvInventory);
            this.tabInventory.Controls.Add(this.grpAddItem);
            this.tabInventory.Controls.Add(this.btnUpdateStock);
            this.tabInventory.Controls.Add(this.btnDeleteItem);
            this.tabInventory.Controls.Add(this.btnViewReports);
            this.tabInventory.Controls.Add(this.grpLowStock);
            
            // AdminDashboard
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(0, 51, 102); // Greenwich navy blue
            this.ClientSize = new Size(1400, 780);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.tabControl);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdminDashboard";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Greenwich Pizza - Admin Dashboard";
            
            this.panelHeader.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabSales.ResumeLayout(false);
            this.tabInventory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvInventory)).EndInit();
            this.grpAddItem.ResumeLayout(false);
            this.grpAddItem.PerformLayout();
            this.grpLowStock.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
