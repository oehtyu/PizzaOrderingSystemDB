using System.Drawing;
using System.Windows.Forms;

namespace PizzaOrderingSystemDB
{
    partial class SalesForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelHeader;
        private Label lblHeader;
        private Label lblUserInfo;
        private Button btnLogout;
        
        private GroupBox grpOrderType;
        private RadioButton rbDineIn;
        private RadioButton rbTakeOut;
        
        private GroupBox grpSize;
        private RadioButton rbSmall;
        private RadioButton rbMedium;
        private RadioButton rbLarge;
        
        private GroupBox grpIngredients;
        private Label lblCheese;
        private Label lblDough;
        private Label lblToppings;
        private Label lblSauces;
        private Label lblBeverages;
        private ListBox lstCheese;
        private ListBox lstDough;
        private ListBox lstToppings;
        private ListBox lstSauces;
        private ListBox lstBeverages;
        
        private GroupBox grpSelected;
        private ListBox lstSelectedIngredients;
        private Button btnRemoveIngredient;
        private Label lblCurrentPizzaPrice;
        
        private Button btnAddToCart;
        private Button btnCustomize;
        
        private GroupBox grpCart;
        private ListBox lstOrderItems;
        private Label lblOrderType;
        private Label lblTotalAmount;
        private Button btnCheckout;
        private Button btnClearCart;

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
            
            this.grpOrderType = new GroupBox();
            this.rbDineIn = new RadioButton();
            this.rbTakeOut = new RadioButton();
            
            this.grpSize = new GroupBox();
            this.rbSmall = new RadioButton();
            this.rbMedium = new RadioButton();
            this.rbLarge = new RadioButton();
            
            this.grpIngredients = new GroupBox();
            this.lblCheese = new Label();
            this.lblDough = new Label();
            this.lblToppings = new Label();
            this.lblSauces = new Label();
            this.lblBeverages = new Label();
            this.lstCheese = new ListBox();
            this.lstDough = new ListBox();
            this.lstToppings = new ListBox();
            this.lstSauces = new ListBox();
            this.lstBeverages = new ListBox();
            
            this.grpSelected = new GroupBox();
            this.lstSelectedIngredients = new ListBox();
            this.btnRemoveIngredient = new Button();
            this.lblCurrentPizzaPrice = new Label();
            
            this.btnAddToCart = new Button();
            this.btnCustomize = new Button();
            
            this.grpCart = new GroupBox();
            this.lstOrderItems = new ListBox();
            this.lblOrderType = new Label();
            this.lblTotalAmount = new Label();
            this.btnCheckout = new Button();
            this.btnClearCart = new Button();
            
            this.panelHeader.SuspendLayout();
            this.grpOrderType.SuspendLayout();
            this.grpSize.SuspendLayout();
            this.grpIngredients.SuspendLayout();
            this.grpSelected.SuspendLayout();
            this.grpCart.SuspendLayout();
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
            this.lblHeader.Size = new Size(400, 40);
            this.lblHeader.Text = "GREENWICH PIZZA";
            
            // lblUserInfo
            this.lblUserInfo.Font = new Font("Arial", 10F);
            this.lblUserInfo.ForeColor = Color.White;
            this.lblUserInfo.Location = new Point(1050, 25);
            this.lblUserInfo.Size = new Size(200, 30);
            this.lblUserInfo.Text = $"User: {DataStore.CurrentUser?.Username}";
            this.lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            
            // btnLogout
            this.btnLogout.BackColor = Color.FromArgb(200, 50, 50);
            this.btnLogout.FlatStyle = FlatStyle.Flat;
            this.btnLogout.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnLogout.ForeColor = Color.White;
            this.btnLogout.Location = new Point(1260, 20);
            this.btnLogout.Size = new Size(120, 40);
            this.btnLogout.Text = "LOGOUT";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += btnLogout_Click;
            
            // grpOrderType
            this.grpOrderType.BackColor = Color.White;
            this.grpOrderType.Controls.Add(this.rbDineIn);
            this.grpOrderType.Controls.Add(this.rbTakeOut);
            this.grpOrderType.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.grpOrderType.Location = new Point(20, 100);
            this.grpOrderType.Size = new Size(250, 80);
            this.grpOrderType.Text = "Order Type";
            
            // rbDineIn
            this.rbDineIn.Font = new Font("Arial", 10F);
            this.rbDineIn.Location = new Point(20, 30);
            this.rbDineIn.Size = new Size(100, 30);
            this.rbDineIn.Text = "Dine-In";
            this.rbDineIn.Checked = true;
            this.rbDineIn.CheckedChanged += rbDineIn_CheckedChanged;
            
            // rbTakeOut
            this.rbTakeOut.Font = new Font("Arial", 10F);
            this.rbTakeOut.Location = new Point(130, 30);
            this.rbTakeOut.Size = new Size(100, 30);
            this.rbTakeOut.Text = "Take-Out";
            this.rbTakeOut.CheckedChanged += rbTakeOut_CheckedChanged;
            
            // grpSize
            this.grpSize.BackColor = Color.White;
            this.grpSize.Controls.Add(this.rbSmall);
            this.grpSize.Controls.Add(this.rbMedium);
            this.grpSize.Controls.Add(this.rbLarge);
            this.grpSize.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.grpSize.Location = new Point(290, 100);
            this.grpSize.Size = new Size(350, 80);
            this.grpSize.Text = "Pizza Size";
            
            // rbSmall
            this.rbSmall.Font = new Font("Arial", 10F);
            this.rbSmall.Location = new Point(20, 30);
            this.rbSmall.Size = new Size(100, 30);
            this.rbSmall.Text = "Small";
            this.rbSmall.CheckedChanged += rbSmall_CheckedChanged;
            
            // rbMedium
            this.rbMedium.Font = new Font("Arial", 10F);
            this.rbMedium.Location = new Point(130, 30);
            this.rbMedium.Size = new Size(100, 30);
            this.rbMedium.Text = "Medium";
            this.rbMedium.Checked = true;
            this.rbMedium.CheckedChanged += rbMedium_CheckedChanged;
            
            // rbLarge
            this.rbLarge.Font = new Font("Arial", 10F);
            this.rbLarge.Location = new Point(240, 30);
            this.rbLarge.Size = new Size(100, 30);
            this.rbLarge.Text = "Large";
            this.rbLarge.CheckedChanged += rbLarge_CheckedChanged;
            
            // grpIngredients
            this.grpIngredients.BackColor = Color.White;
            this.grpIngredients.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.grpIngredients.Location = new Point(20, 200);
            this.grpIngredients.Size = new Size(850, 350);
            this.grpIngredients.Text = "Available Ingredients (Double-click to add)";
            
            int xPos = 20;
            
            // Cheese column
            this.lblCheese.Font = new Font("Arial", 9F, FontStyle.Bold);
            this.lblCheese.Location = new Point(xPos, 25);
            this.lblCheese.Size = new Size(150, 20);
            this.lblCheese.Text = "Cheese";
            this.lstCheese.Font = new Font("Arial", 8F);
            this.lstCheese.Location = new Point(xPos, 45);
            this.lstCheese.Size = new Size(150, 280);
            this.lstCheese.DoubleClick += lstCheese_DoubleClick;
            this.grpIngredients.Controls.Add(this.lblCheese);
            this.grpIngredients.Controls.Add(this.lstCheese);
            xPos += 170;
            
            // Dough column
            this.lblDough.Font = new Font("Arial", 9F, FontStyle.Bold);
            this.lblDough.Location = new Point(xPos, 25);
            this.lblDough.Size = new Size(150, 20);
            this.lblDough.Text = "Dough";
            this.lstDough.Font = new Font("Arial", 8F);
            this.lstDough.Location = new Point(xPos, 45);
            this.lstDough.Size = new Size(150, 280);
            this.lstDough.DoubleClick += lstDough_DoubleClick;
            this.grpIngredients.Controls.Add(this.lblDough);
            this.grpIngredients.Controls.Add(this.lstDough);
            xPos += 170;
            
            // Toppings column
            this.lblToppings.Font = new Font("Arial", 9F, FontStyle.Bold);
            this.lblToppings.Location = new Point(xPos, 25);
            this.lblToppings.Size = new Size(150, 20);
            this.lblToppings.Text = "Toppings";
            this.lstToppings.Font = new Font("Arial", 8F);
            this.lstToppings.Location = new Point(xPos, 45);
            this.lstToppings.Size = new Size(150, 280);
            this.lstToppings.DoubleClick += lstToppings_DoubleClick;
            this.grpIngredients.Controls.Add(this.lblToppings);
            this.grpIngredients.Controls.Add(this.lstToppings);
            xPos += 170;
            
            // Sauces column
            this.lblSauces.Font = new Font("Arial", 9F, FontStyle.Bold);
            this.lblSauces.Location = new Point(xPos, 25);
            this.lblSauces.Size = new Size(140, 20);
            this.lblSauces.Text = "Sauces";
            this.lstSauces.Font = new Font("Arial", 8F);
            this.lstSauces.Location = new Point(xPos, 45);
            this.lstSauces.Size = new Size(140, 280);
            this.lstSauces.DoubleClick += lstSauces_DoubleClick;
            this.grpIngredients.Controls.Add(this.lblSauces);
            this.grpIngredients.Controls.Add(this.lstSauces);
            xPos += 160;
            
            // Beverages column
            this.lblBeverages.Font = new Font("Arial", 9F, FontStyle.Bold);
            this.lblBeverages.Location = new Point(xPos, 25);
            this.lblBeverages.Size = new Size(140, 20);
            this.lblBeverages.Text = "Beverages";
            this.lstBeverages.Font = new Font("Arial", 8F);
            this.lstBeverages.Location = new Point(xPos, 45);
            this.lstBeverages.Size = new Size(140, 280);
            this.lstBeverages.DoubleClick += lstBeverages_DoubleClick;
            this.grpIngredients.Controls.Add(this.lblBeverages);
            this.grpIngredients.Controls.Add(this.lstBeverages);
            
            // grpSelected
            this.grpSelected.BackColor = Color.White;
            this.grpSelected.Controls.Add(this.lstSelectedIngredients);
            this.grpSelected.Controls.Add(this.btnRemoveIngredient);
            this.grpSelected.Controls.Add(this.lblCurrentPizzaPrice);
            this.grpSelected.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.grpSelected.Location = new Point(20, 570);
            this.grpSelected.Size = new Size(620, 180);
            this.grpSelected.Text = "Selected Ingredients";
            
            // lstSelectedIngredients
            this.lstSelectedIngredients.Font = new Font("Arial", 9F);
            this.lstSelectedIngredients.Location = new Point(20, 30);
            this.lstSelectedIngredients.Size = new Size(580, 100);
            
            // btnRemoveIngredient
            this.btnRemoveIngredient.BackColor = Color.FromArgb(200, 50, 50);
            this.btnRemoveIngredient.FlatStyle = FlatStyle.Flat;
            this.btnRemoveIngredient.Font = new Font("Arial", 9F, FontStyle.Bold);
            this.btnRemoveIngredient.ForeColor = Color.White;
            this.btnRemoveIngredient.Location = new Point(20, 140);
            this.btnRemoveIngredient.Size = new Size(150, 30);
            this.btnRemoveIngredient.Text = "Remove Selected";
            this.btnRemoveIngredient.Click += btnRemoveIngredient_Click;
            
            // lblCurrentPizzaPrice
            this.lblCurrentPizzaPrice.Font = new Font("Arial", 11F, FontStyle.Bold);
            this.lblCurrentPizzaPrice.ForeColor = Color.FromArgb(51, 51, 51);
            this.lblCurrentPizzaPrice.Location = new Point(350, 140);
            this.lblCurrentPizzaPrice.Size = new Size(250, 30);
            this.lblCurrentPizzaPrice.Text = "Current Pizza: $0.00";
            this.lblCurrentPizzaPrice.TextAlign = ContentAlignment.MiddleRight;
            
            // btnAddToCart
            this.btnAddToCart.BackColor = Color.FromArgb(0, 102, 204); // Greenwich blue
            this.btnAddToCart.FlatStyle = FlatStyle.Flat;
            this.btnAddToCart.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnAddToCart.ForeColor = Color.White;
            this.btnAddToCart.Location = new Point(660, 590);
            this.btnAddToCart.Size = new Size(200, 70);
            this.btnAddToCart.Text = "ADD TO CART";
            this.btnAddToCart.UseVisualStyleBackColor = false;
            this.btnAddToCart.Cursor = Cursors.Hand;
            this.btnAddToCart.Click += btnAddToCart_Click;
            
            // btnCustomize
            this.btnCustomize.BackColor = Color.FromArgb(100, 150, 200);
            this.btnCustomize.FlatStyle = FlatStyle.Flat;
            this.btnCustomize.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnCustomize.ForeColor = Color.White;
            this.btnCustomize.Location = new Point(660, 680);
            this.btnCustomize.Size = new Size(200, 50);
            this.btnCustomize.Text = "CUSTOMIZE SELECTED";
            this.btnCustomize.UseVisualStyleBackColor = false;
            this.btnCustomize.Cursor = Cursors.Hand;
            this.btnCustomize.Click += btnCustomize_Click;
            
            // grpCart
            this.grpCart.BackColor = Color.White;
            this.grpCart.Controls.Add(this.lstOrderItems);
            this.grpCart.Controls.Add(this.lblOrderType);
            this.grpCart.Controls.Add(this.lblTotalAmount);
            this.grpCart.Controls.Add(this.btnCheckout);
            this.grpCart.Controls.Add(this.btnClearCart);
            this.grpCart.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.grpCart.Location = new Point(890, 200);
            this.grpCart.Size = new Size(490, 550);
            this.grpCart.Text = "Shopping Cart";
            
            // lstOrderItems
            this.lstOrderItems.Font = new Font("Arial", 9F);
            this.lstOrderItems.Location = new Point(20, 30);
            this.lstOrderItems.Size = new Size(450, 350);
            
            // lblOrderType
            this.lblOrderType.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.lblOrderType.Location = new Point(20, 390);
            this.lblOrderType.Size = new Size(450, 25);
            this.lblOrderType.Text = "Order Type: Dine-In";
            
            // lblTotalAmount
            this.lblTotalAmount.Font = new Font("Arial", 14F, FontStyle.Bold);
            this.lblTotalAmount.ForeColor = Color.FromArgb(200, 50, 50);
            this.lblTotalAmount.Location = new Point(20, 420);
            this.lblTotalAmount.Size = new Size(450, 35);
            this.lblTotalAmount.Text = "TOTAL: $0.00";
            this.lblTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            
            // btnCheckout
            this.btnCheckout.BackColor = Color.FromArgb(50, 150, 50);
            this.btnCheckout.FlatStyle = FlatStyle.Flat;
            this.btnCheckout.Font = new Font("Arial", 12F, FontStyle.Bold);
            this.btnCheckout.ForeColor = Color.White;
            this.btnCheckout.Location = new Point(20, 470);
            this.btnCheckout.Size = new Size(220, 60);
            this.btnCheckout.Text = "CHECKOUT";
            this.btnCheckout.UseVisualStyleBackColor = false;
            this.btnCheckout.Cursor = Cursors.Hand;
            this.btnCheckout.Click += btnCheckout_Click;
            
            // btnClearCart
            this.btnClearCart.BackColor = Color.FromArgb(200, 100, 100);
            this.btnClearCart.FlatStyle = FlatStyle.Flat;
            this.btnClearCart.Font = new Font("Arial", 10F, FontStyle.Bold);
            this.btnClearCart.ForeColor = Color.White;
            this.btnClearCart.Location = new Point(250, 470);
            this.btnClearCart.Size = new Size(220, 60);
            this.btnClearCart.Text = "CLEAR CART";
            this.btnClearCart.UseVisualStyleBackColor = false;
            this.btnClearCart.Cursor = Cursors.Hand;
            this.btnClearCart.Click += btnClearCart_Click;
            
            // SalesForm
            this.AutoScaleDimensions = new SizeF(8F, 16F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(0, 51, 102); // Greenwich navy blue
            this.ClientSize = new Size(1400, 780);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.grpOrderType);
            this.Controls.Add(this.grpSize);
            this.Controls.Add(this.grpIngredients);
            this.Controls.Add(this.grpSelected);
            this.Controls.Add(this.btnAddToCart);
            this.Controls.Add(this.btnCustomize);
            this.Controls.Add(this.grpCart);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "SalesForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Greenwich Pizza - Sales";
            
            this.panelHeader.ResumeLayout(false);
            this.grpOrderType.ResumeLayout(false);
            this.grpSize.ResumeLayout(false);
            this.grpIngredients.ResumeLayout(false);
            this.grpSelected.ResumeLayout(false);
            this.grpCart.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
