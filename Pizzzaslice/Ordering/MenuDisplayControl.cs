// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ MenuDisplayControl.cs
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Threading.Tasks;
using Pizzzaslice.Models;

namespace Pizzzaslice.Ordering
{
    public partial class MenuDisplayControl : UserControl
    {
        public event EventHandler<ItemAddedToCartEventArgs> ItemAddedToCart;

        private Font fontBold = new Font("Kanit", 14, FontStyle.Bold);
        private Font fontRegular = new Font("Kanit", 12, FontStyle.Regular);
        private Font fontButton = new Font("Kanit", 12, FontStyle.Bold);

        public MenuDisplayControl()
        {
            InitializeComponent();
        }

        public async Task LoadProductsByCategoryAsync(string categoryName)
        {
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            if (string.IsNullOrEmpty(connectionString))
            {
                MessageBox.Show("ไม่พบข้อมูลการเชื่อมต่อฐานข้อมูลใน App.config");
                return;
            }

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    await connection.OpenAsync();
                    string sqlQuery = (categoryName == "ทั้งหมด")
                        ? "SELECT name, price, image, category, stock FROM products"
                        : "SELECT name, price, image, stock FROM products WHERE category = @category";

                    using (MySqlCommand cmd = new MySqlCommand(sqlQuery, connection))
                    {
                        if (categoryName != "ทั้งหมด")
                        {
                            cmd.Parameters.AddWithValue("@category", categoryName);
                        }

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            itemFlowPanel.Controls.Clear();
                            while (await reader.ReadAsync())
                            {
                                string name = reader["name"].ToString();
                                decimal price = Convert.ToDecimal(reader["price"]);
                                byte[] imageBytes = (byte[])reader["image"];
                                int stock = Convert.ToInt32(reader["stock"]);
                                string itemCategory = (categoryName == "ทั้งหมด") ? reader["category"].ToString() : categoryName;

                                CreateMenuItemCard(name, price, imageBytes, itemCategory, stock);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("เกิดข้อผิดพลาดในการโหลดข้อมูลเมนู: " + ex.Message, ex);
                }
            }
        }

        // [CHANGED] แก้ไขเมธอดนี้ทั้งหมด
        private void CreateMenuItemCard(string name, decimal price, byte[] imageBytes, string itemCategory, int stock)
        {
            // ✅ [FIX-3] เพิ่มความสูงการ์ดเป็น 320 (เดิม 280)
            Panel cardPanel = new Panel { Width = 200, Height = 320, BackColor = Color.White, Margin = new Padding(15) };
            PictureBox pic = new PictureBox { Image = Image.FromStream(new MemoryStream(imageBytes)), SizeMode = PictureBoxSizeMode.Zoom, Dock = DockStyle.Top, Height = 170 };

            // ✅ [FIX-3] เพิ่มความสูงป้ายชื่อเป็น 60 (เดิม 40) เพื่อให้แสดงผล 2 บรรทัดได้
            Label nameLabel = new Label { Text = name, Font = fontBold, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Height = 60 };
            Label priceLabel = new Label { Text = "฿" + price.ToString("F2"), Font = fontRegular, ForeColor = Color.DarkOrange, Dock = DockStyle.Top, TextAlign = ContentAlignment.MiddleCenter, Height = 30 };

            // ✅ [FIX-1] เพิ่ม Label สำหรับแสดงสต็อก
            Label stockLabel = new Label
            {
                Text = $"เหลือ: {stock} ชิ้น",
                Font = fontRegular,
                ForeColor = stock <= 10 ? Color.Red : Color.Gray, // ถ้าสต็อกน้อยกว่าหรือเท่ากับ 10 ให้เป็นสีแดง
                Dock = DockStyle.Top,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 30
            };

            Button addButton = new Button
            {
                Text = "เพิ่ม",
                Font = fontButton,
                BackColor = Color.Orange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Dock = DockStyle.Bottom,
                Height = 30
            };
            addButton.FlatAppearance.BorderSize = 0;

            if (stock > 0)
            {
                addButton.Enabled = true; // เปิดใช้งานปุ่ม
            }
            else
            {
                addButton.Text = "สินค้าหมด";
                addButton.BackColor = Color.LightGray;
                addButton.ForeColor = Color.DarkGray;
                addButton.Enabled = false; // ปิดใช้งานปุ่ม
            }

            addButton.Click += (sender, e) =>
            {
                if (itemCategory == "พิซซ่า")
                {
                    using (PizzaOptionsForm optionsForm = new PizzaOptionsForm(name, price))
                    {
                        if (optionsForm.ShowDialog() == DialogResult.OK)
                        {
                            CartItem newItem = new CartItem
                            {
                                Name = name,
                                Price = optionsForm.FinalPrice,
                                Size = optionsForm.SelectedSize,
                                Crust = optionsForm.SelectedCrust,
                                ImageBytes = imageBytes,
                                Stock = stock
                            };
                            ItemAddedToCart?.Invoke(this, new ItemAddedToCartEventArgs(newItem));
                        }
                    }
                }
                else
                {
                    CartItem newItem = new CartItem
                    {
                        Name = name,
                        Price = price,
                        ImageBytes = imageBytes,
                        Stock = stock
                    };
                    ItemAddedToCart?.Invoke(this, new ItemAddedToCartEventArgs(newItem));
                }
            };

            cardPanel.Controls.Add(stockLabel);  // จะอยู่ล่างสุดของกลุ่ม Top
            cardPanel.Controls.Add(priceLabel);
            cardPanel.Controls.Add(nameLabel);
            cardPanel.Controls.Add(pic);         // จะอยู่บนสุด
            cardPanel.Controls.Add(addButton);   // จะอยู่ล่างสุดของการ์ด

            itemFlowPanel.Controls.Add(cardPanel);
        }
    }
}