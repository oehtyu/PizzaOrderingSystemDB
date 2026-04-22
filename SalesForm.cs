using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PizzaOrderingSystemDB
{
    public partial class SalesForm : Form
    {
        private Order currentOrder;
        private List<string> selectedIngredients;
        private string selectedSize;
        private decimal currentPizzaPrice;
        private List<InventoryItem> allInventory;

        public SalesForm()
        {
            InitializeComponent();
            InitializeOrder();
            LoadIngredients();
            this.BackColor = Color.FromArgb(0, 51, 102); // Greenwich navy blue
        }

        private void InitializeOrder()
        {
            int orderNumber = DataManager.GetNextOrderNumber();
            currentOrder = new Order(orderNumber, "Dine-In", DataManager.CurrentUser.UserID);
            selectedIngredients = new List<string>();
            selectedSize = "Medium";
            UpdateOrderSummary();
        }

        private void LoadIngredients()
        {
            // Clear existing items
            lstCheese.Items.Clear();
            lstDough.Items.Clear();
            lstToppings.Items.Clear();
            lstSauces.Items.Clear();
            lstBeverages.Items.Clear();

            // Load from database
            allInventory = DataManager.GetAllInventory();
            
            foreach (var item in allInventory)
            {
                if (item.QuantityInStock > 0)
                {
                    string displayText = $"{item.Name} (${item.UnitPrice:F2}) - Stock: {item.QuantityInStock}";
                    
                    switch (item.Category)
                    {
                        case "Cheese":
                            lstCheese.Items.Add(displayText);
                            break;
                        case "Dough":
                            lstDough.Items.Add(displayText);
                            break;
                        case "Toppings":
                            lstToppings.Items.Add(displayText);
                            break;
                        case "Sauces":
                            lstSauces.Items.Add(displayText);
                            break;
                        case "Beverages":
                            lstBeverages.Items.Add(displayText);
                            break;
                    }
                }
            }
        }

        private void rbDineIn_CheckedChanged(object sender, EventArgs e)
        {
            if (rbDineIn.Checked)
                currentOrder.OrderType = "Dine-In";
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTakeOut.Checked)
                currentOrder.OrderType = "Take-Out";
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSmall.Checked) selectedSize = "Small";
            UpdateSelectedIngredientsDisplay();
        }

        private void rbMedium_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMedium.Checked) selectedSize = "Medium";
            UpdateSelectedIngredientsDisplay();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            if (rbLarge.Checked) selectedSize = "Large";
            UpdateSelectedIngredientsDisplay();
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (selectedIngredients.Count == 0)
            {
                MessageBox.Show("Please select at least one ingredient for your pizza.", "No Ingredients", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal pizzaPrice = CalculatePizzaPrice();
            OrderItem item = new OrderItem(selectedSize, selectedIngredients, pizzaPrice);
            currentOrder.Items.Add(item);
            currentOrder.CalculateTotal();

            // Update inventory in database
            foreach (string ingredient in selectedIngredients)
            {
                DataManager.DecreaseInventoryStock(ingredient, 1);
            }

            // Clear selection
            ClearSelection();
            UpdateOrderSummary();
            LoadIngredients(); // Refresh to show updated stock
            
            MessageBox.Show("Pizza added to cart!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCustomize_Click(object sender, EventArgs e)
        {
            if (lstOrderItems.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a pizza from the cart to customize.", "No Selection", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = lstOrderItems.SelectedIndex;
            OrderItem selectedItem = currentOrder.Items[index];

            // Restore ingredients for customization
            selectedIngredients.Clear();
            selectedIngredients.AddRange(selectedItem.Ingredients);
            selectedSize = selectedItem.PizzaSize;

            // Update UI
            UpdateSelectedIngredientsDisplay();
            
            // Set size radio button
            if (selectedSize == "Small") rbSmall.Checked = true;
            else if (selectedSize == "Medium") rbMedium.Checked = true;
            else if (selectedSize == "Large") rbLarge.Checked = true;

            // Remove from cart temporarily
            currentOrder.Items.RemoveAt(index);
            currentOrder.CalculateTotal();
            UpdateOrderSummary();

            MessageBox.Show("Pizza loaded for customization. Add ingredients and click 'Add to Cart' when done.", 
                "Customization Mode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCheckout_Click(object sender, EventArgs e)
        {
            if (currentOrder.Items.Count == 0)
            {
                MessageBox.Show("Cart is empty. Please add items before checkout.", "Empty Cart", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string summary = $"Order #{currentOrder.OrderNumber}\n";
            summary += $"Type: {currentOrder.OrderType}\n";
            summary += $"Date: {currentOrder.OrderDate:yyyy-MM-dd HH:mm}\n\n";
            summary += "Items:\n";
            
            foreach (var item in currentOrder.Items)
            {
                summary += $"- {item.PizzaSize} Pizza: {string.Join(", ", item.Ingredients)} - ${item.Price:F2}\n";
            }
            
            summary += $"\nTOTAL: ${currentOrder.TotalAmount:F2}";

            DialogResult result = MessageBox.Show(summary + "\n\nConfirm checkout?", "Checkout Confirmation", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Save to database
                DataManager.SaveOrder(currentOrder);
                
                MessageBox.Show($"Order #{currentOrder.OrderNumber} completed successfully!\nTotal: ${currentOrder.TotalAmount:F2}", 
                    "Order Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                InitializeOrder();
                LoadIngredients();
            }
        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (currentOrder.Items.Count > 0)
            {
                DialogResult result = MessageBox.Show("Clear all items from cart?", "Confirm Clear", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    currentOrder.Items.Clear();
                    currentOrder.CalculateTotal();
                    UpdateOrderSummary();
                }
            }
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

        private void lstCheese_DoubleClick(object sender, EventArgs e)
        {
            AddSelectedIngredient(lstCheese);
        }

        private void lstDough_DoubleClick(object sender, EventArgs e)
        {
            AddSelectedIngredient(lstDough);
        }

        private void lstToppings_DoubleClick(object sender, EventArgs e)
        {
            AddSelectedIngredient(lstToppings);
        }

        private void lstSauces_DoubleClick(object sender, EventArgs e)
        {
            AddSelectedIngredient(lstSauces);
        }

        private void lstBeverages_DoubleClick(object sender, EventArgs e)
        {
            AddSelectedIngredient(lstBeverages);
        }

        private void AddSelectedIngredient(ListBox listBox)
        {
            if (listBox.SelectedItem != null)
            {
                string selected = listBox.SelectedItem.ToString();
                string ingredientName = selected.Split('(')[0].Trim();
                
                if (!selectedIngredients.Contains(ingredientName))
                {
                    selectedIngredients.Add(ingredientName);
                    UpdateSelectedIngredientsDisplay();
                }
            }
        }

        private void btnRemoveIngredient_Click(object sender, EventArgs e)
        {
            if (lstSelectedIngredients.SelectedItem != null)
            {
                string selected = lstSelectedIngredients.SelectedItem.ToString();
                string ingredientName = selected.Split('-')[0].Trim();
                selectedIngredients.Remove(ingredientName);
                UpdateSelectedIngredientsDisplay();
            }
        }

        private void UpdateSelectedIngredientsDisplay()
        {
            lstSelectedIngredients.Items.Clear();
            decimal totalPrice = 0;

            foreach (string ingredient in selectedIngredients)
            {
                var item = allInventory.FirstOrDefault(i => i.Name == ingredient);
                if (item != null)
                {
                    lstSelectedIngredients.Items.Add($"{ingredient} - ${item.UnitPrice:F2}");
                    totalPrice += item.UnitPrice;
                }
            }

            currentPizzaPrice = CalculatePizzaPrice();
            lblCurrentPizzaPrice.Text = $"Current Pizza: ${currentPizzaPrice:F2}";
        }

        private decimal CalculatePizzaPrice()
        {
            decimal basePrice = 0;
            
            foreach (string ingredient in selectedIngredients)
            {
                var item = allInventory.FirstOrDefault(i => i.Name == ingredient);
                if (item != null)
                    basePrice += item.UnitPrice;
            }

            // Size multiplier
            decimal multiplier = 1.0m;
            if (selectedSize == "Small") multiplier = 0.8m;
            else if (selectedSize == "Large") multiplier = 1.3m;

            return basePrice * multiplier;
        }

        private void ClearSelection()
        {
            selectedIngredients.Clear();
            lstSelectedIngredients.Items.Clear();
            rbMedium.Checked = true;
            lblCurrentPizzaPrice.Text = "Current Pizza: $0.00";
        }

        private void UpdateOrderSummary()
        {
            lstOrderItems.Items.Clear();
            
            foreach (var item in currentOrder.Items)
            {
                lstOrderItems.Items.Add($"{item.PizzaSize} - {string.Join(", ", item.Ingredients)} - ${item.Price:F2}");
            }

            lblTotalAmount.Text = $"TOTAL: ${currentOrder.TotalAmount:F2}";
            lblOrderType.Text = $"Order Type: {currentOrder.OrderType}";
        }
    }
}
