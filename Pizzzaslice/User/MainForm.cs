// 🎯 [REPLACE] วางทับไฟล์ MainForm.cs
using MySql.Data.MySqlClient;
using Pizzzaslice.Models;
using Pizzzaslice.Ordering;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Pizzzaslice.User
{
    public partial class MainForm : Form
    {
        // ... (โค้ดส่วนตัวแปรและ Constructor เหมือนเดิม) ...
        private List<Image> bannerImages = new List<Image>();
        private int currentImageIndex = 0;
        private List<CartItem> shoppingCart = new List<CartItem>();
        private enum ViewState { Home, Menu, Cart }

        private Login loginForm;
        private bool isLoggingOut = false;

        public MainForm(Login login)
        {
            InitializeComponent();
            this.loginForm = login;
            this.FormClosing += new FormClosingEventHandler(MainForm_FormClosing);
        }

        public void PerformLogout()
        {
            isLoggingOut = true;
            loginForm.Show();
            this.Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!isLoggingOut)
            {
                Application.Exit();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (!this.DesignMode)
            {
                try
                {
                    bannerImages.Add(Properties.Resources.banner1);
                    bannerImages.Add(Properties.Resources.banner2);
                    if (bannerImages.Count > 0) picBanner.Image = bannerImages[0];
                    timer1.Start();
                    CenterBanner();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("ไม่สามารถโหลดรูปภาพ Banner ได้: " + ex.Message);
                }

                LoadUserProfilePicture();

                ResetToHomeView();
                UpdateCartIconCount();

                cartPictureBox.Cursor = Cursors.Hand;
                cartPictureBox.Click += cartPictureBox_Click;
            }
        }

        private void LoadUserProfilePicture()
        {
            byte[] picBytes = CurrentUser.ProfileImage;
            if (picBytes != null && picBytes.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(picBytes))
                    {
                        UserPictureBox.Image = Image.FromStream(ms);
                    }
                }
                catch
                {
                    UserPictureBox.Image = global::Pizzzaslice.Properties.Resources.user;
                }
            }
            else
            {
                UserPictureBox.Image = global::Pizzzaslice.Properties.Resources.user;
            }
        }

        // ... (โค้ดส่วนที่เหลือส่วนใหญ่เหมือนเดิม) ...
        #region Code เดิม ไม่มีการเปลี่ยนแปลง
        private void ResetToHomeView()
        {
            ClearAllViews();
            SetView(ViewState.Home);
        }
        private void SetView(ViewState state)
        {
            btnBack.Visible = (state != ViewState.Home);
            UserPictureBox.Visible = (state == ViewState.Home);

            if (state == ViewState.Home)
            {
                picBanner.Visible = true;
                menuContainerPanel.Visible = true;
            }
            else
            {
                picBanner.Visible = false;
                menuContainerPanel.Visible = false;
            }
        }
        private async Task ShowCategoryAsync(string categoryName)
        {
            ClearAllViews();
            SetView(ViewState.Menu);
            MenuDisplayControl menuDisplay = new MenuDisplayControl { Dock = DockStyle.Fill };
            menuDisplay.ItemAddedToCart += MenuDisplay_ItemAddedToCart;
            contentPanel.Controls.Add(menuDisplay);
            menuDisplay.BringToFront();
            btnBack.BringToFront();
            try { await menuDisplay.LoadProductsByCategoryAsync(categoryName); }
            catch (Exception ex) { MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูล: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void ClearAllViews()
        {
            for (int i = contentPanel.Controls.Count - 1; i >= 0; i--)
            {
                Control c = contentPanel.Controls[i];
                if (c is MenuDisplayControl || c is CartDisplayControl)
                {
                    if (c is MenuDisplayControl menu) { menu.ItemAddedToCart -= MenuDisplay_ItemAddedToCart; }
                    else if (c is CartDisplayControl cart)
                    {
                        cart.CartItemUpdated -= CartView_CartItemUpdated;
                        cart.CheckoutClicked -= CartView_CheckoutClicked;
                    }
                    contentPanel.Controls.Remove(c);
                    c.Dispose();
                }
            }
        }
        private void cartPictureBox_Click(object sender, EventArgs e)
        {
            ClearAllViews();
            SetView(ViewState.Cart);
            CartDisplayControl cartView = new CartDisplayControl { Dock = DockStyle.Fill };
            cartView.CartItemUpdated += CartView_CartItemUpdated;
            cartView.CheckoutClicked += CartView_CheckoutClicked;
            contentPanel.Controls.Add(cartView);
            cartView.LoadCart(shoppingCart);
            cartView.BringToFront();
            btnBack.BringToFront();
        }
        private void btnBack_Click(object sender, EventArgs e) { ResetToHomeView(); }
        private async void btnPizza_Click(object sender, EventArgs e) { await ShowCategoryAsync("พิซซ่า"); }
        private async void btnSalad_Click(object sender, EventArgs e) { await ShowCategoryAsync("สลัด"); }
        private async void btnAppetizer_Click(object sender, EventArgs e) { await ShowCategoryAsync("อาหารทานเล่น"); }
        private async void btnDrinks_Click(object sender, EventArgs e) { await ShowCategoryAsync("เครื่องดื่ม"); }
        private void MenuDisplay_ItemAddedToCart(object sender, ItemAddedToCartEventArgs e)
        {
            CartItem newItemToAdd = e.Item;
            CartItem existingItem = shoppingCart.FirstOrDefault(item => item.IsSameAs(newItemToAdd));
            if (existingItem != null)
            {
                if (existingItem.Quantity < newItemToAdd.Stock) { existingItem.Quantity++; }
                else
                {
                    MessageBox.Show($"ขออภัย สินค้า '{newItemToAdd.Name}' มีในสต็อกไม่เพียงพอ", "สินค้าเกินสต็อก", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                if (newItemToAdd.Stock > 0) { shoppingCart.Add(newItemToAdd); }
                else
                {
                    MessageBox.Show($"ขออภัย สินค้า '{newItemToAdd.Name}' หมดสต็อกแล้ว", "สินค้าหมด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            UpdateCartIconCount();
        }
        private void UpdateCartIconCount()
        {
            int totalItems = shoppingCart.Sum(item => item.Quantity);
            if (totalItems > 0)
            {
                cartCountLabel.Text = totalItems.ToString();
                cartCountLabel.Visible = true;
            }
            else
            {
                cartCountLabel.Text = "0";
                cartCountLabel.Visible = false;
            }
        }
        private void CartView_CartItemUpdated(object sender, CartItemUpdateEventArgs e)
        {
            CartItem itemToUpdate = e.Item;
            if (e.Action == CartUpdateAction.Increase)
            {
                if (itemToUpdate.Quantity < itemToUpdate.Stock) { itemToUpdate.Quantity++; }
                else
                {
                    MessageBox.Show($"คุณไม่สามารถเพิ่มสินค้า '{itemToUpdate.Name}' เกิน {itemToUpdate.Stock} ชิ้นได้ (สินค้ามีในสต็อกเท่านี้)", "สต็อกไม่พอ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else if (e.Action == CartUpdateAction.Decrease)
            {
                itemToUpdate.Quantity--;
                if (itemToUpdate.Quantity <= 0) { shoppingCart.Remove(itemToUpdate); }
            }
            else if (e.Action == CartUpdateAction.Remove) { shoppingCart.Remove(itemToUpdate); }
            UpdateCartIconCount();
            RefreshCartView();
        }
        private void RefreshCartView()
        {
            if (contentPanel.Controls.OfType<CartDisplayControl>().FirstOrDefault() is CartDisplayControl cartView)
            {
                cartView.LoadCart(shoppingCart);
            }
        }
        private async void CartView_CheckoutClicked(object sender, EventArgs e)
        {
            if (shoppingCart == null || !shoppingCart.Any())
            {
                MessageBox.Show("ตะกร้าของคุณว่างเปล่า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<OrderItem> orderItems = shoppingCart.Select(cartItem => new OrderItem
            {
                Name = cartItem.Name,
                Quantity = cartItem.Quantity,
                UnitPrice = cartItem.Price,
                Discount = 0,
                Unit = "ชิ้น",
                Size = cartItem.Size,
                Crust = cartItem.Crust
            }).ToList();

            string customerName = !string.IsNullOrWhiteSpace(CurrentUser.FullName) ? CurrentUser.FullName.Trim() : "คุณลูกค้า";
            using (PaymentForm paymentForm = new PaymentForm(orderItems, customerName))
            {
                var result = paymentForm.ShowDialog(this);
                if (result == DialogResult.OK)
                {
                    try
                    {
                        await UpdateStockInDatabaseAsync(shoppingCart);
                        shoppingCart.Clear();
                        UpdateCartIconCount();
                        ResetToHomeView();
                        MessageBox.Show("ขอบคุณที่ใช้บริการค่ะ/ครับ", "ชำระเงินสำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("เกิดข้อผิดพลาดร้ายแรงในการอัปเดตสต็อกสินค้า: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ✨ [FIXED] แก้ไขจุดที่ผิดตรงนี้ครับ
        private async Task UpdateStockInDatabaseAsync(List<CartItem> itemsToUpdate)
        {
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (var transaction = await connection.BeginTransactionAsync())
                {
                    try
                    {
                        foreach (var item in itemsToUpdate)
                        {
                            const string query = "UPDATE products SET stock = stock - @quantity WHERE name = @name AND stock >= @quantity";
                            using (var cmd = new MySqlCommand(query, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@quantity", item.Quantity);

                                // ✨ [FIXED] ผมลบตัว 'L' ที่ผิดพลาดออกจากบรรทัดล่างนี้แล้ว
                                cmd.Parameters.AddWithValue("@name", item.Name);

                                int rowsAffected = await cmd.ExecuteNonQueryAsync();
                                if (rowsAffected == 0) { throw new Exception($"สินค้า '{item.Name}' มีในสต็อกไม่เพียงพอสำหรับการสั่งซื้อนี้"); }
                            }
                        }
                        await transaction.CommitAsync();
                    }
                    catch (Exception)
                    {
                        await transaction.RollbackAsync();
                        throw;
                    }
                }
            }
        }
        private void CenterBanner() { }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (bannerImages.Count > 1)
            {
                currentImageIndex = (currentImageIndex + 1) % bannerImages.Count;
                picBanner.Image = bannerImages[currentImageIndex];
            }
        }
        private void contentPanel_Resize(object sender, EventArgs e) { }
        private void InfopictureBox_Click(object sender, EventArgs e)
        {
            using (ContactForm contactForm = new ContactForm())
            {
                contactForm.ShowDialog(this);
            }
        }
        #endregion

        private void UserPictureBox_Click(object sender, EventArgs e)
        {
            UserInfoForm userInfoForm = new UserInfoForm(
                CurrentUser.FirstName,
                CurrentUser.LastName,
                CurrentUser.Email,
                CurrentUser.Address,
                CurrentUser.Password,
                CurrentUser.ProfileImage
            );

            if (userInfoForm.ShowDialog() == DialogResult.OK)
            {
                LoadUserProfilePicture();
            }
        }
    }
}