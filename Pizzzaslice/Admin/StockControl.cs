// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ StockControl.cs
using System;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Pizzzaslice.Admin
{
    public partial class StockControl : UserControl
    {
        // ✨ [ADD] เพิ่มตัวแปร 3 ตัวนี้สำหรับจัดการ Placeholder
        private string placeholderText = "ค้นหาจากชื่อสินค้า...";
        private Color placeholderColor = Color.LightGray;
        private Color defaultColor = Color.Black;

        public StockControl()
        {
            InitializeComponent();
        }

        private void StockControl_Load(object sender, EventArgs e)
        {
            LoadCategories();
            InitializePlaceholder(); // ✨ [ADD] เรียกใช้เมธอดนี้
            LoadProducts();
        }

        // ✨ [ADD] เมธอดใหม่สำหรับตั้งค่า Placeholder เริ่มต้น
        private void InitializePlaceholder()
        {
            txtSearch.Text = placeholderText;
            txtSearch.ForeColor = placeholderColor;
        }

        // ✨ [ADD] เมธอดใหม่สำหรับโหลดหมวดหมู่
        private void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("หมวดหมู่ทั้งหมด"); // ค่าเริ่มต้น

            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    const string query = "SELECT DISTINCT category FROM products WHERE category IS NOT NULL AND category != '' ORDER BY category";
                    using (var cmd = new MySqlCommand(query, connection))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            cmbCategory.Items.Add(reader["category"].ToString());
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดพลาดในการโหลดหมวดหมู่: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            cmbCategory.SelectedIndex = 0; // เลือก "หมวดหมู่ทั้งหมด" เป็นค่าเริ่มต้น
        }


        public void LoadProducts()
        {
            flowLayoutPanelProducts.Controls.Clear();

            // ✨ [CHANGED] แก้ไขการดึงค่า searchTerm
            string searchTerm = "";
            if (txtSearch.Text != placeholderText) // เช็คว่าไม่ใช่ Placeholder
            {
                searchTerm = txtSearch.Text.Trim();
            }

            string categoryFilter = cmbCategory.SelectedItem?.ToString() ?? "";

            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT id, name, price, category, stock, image FROM products WHERE 1=1";

                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        query += " AND name LIKE @searchTerm";
                    }
                    if (!string.IsNullOrWhiteSpace(categoryFilter) && categoryFilter != "หมวดหมู่ทั้งหมด")
                    {
                        query += " AND category = @category";
                    }
                    query += " ORDER BY name";


                    using (var adapter = new MySqlDataAdapter(query, connection))
                    {
                        if (!string.IsNullOrWhiteSpace(searchTerm))
                        {
                            adapter.SelectCommand.Parameters.AddWithValue("@searchTerm", $"%{searchTerm}%");
                        }
                        if (!string.IsNullOrWhiteSpace(categoryFilter) && categoryFilter != "หมวดหมู่ทั้งหมด")
                        {
                            adapter.SelectCommand.Parameters.AddWithValue("@category", categoryFilter);
                        }

                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        foreach (DataRow row in dataTable.Rows)
                        {
                            CreateProductCard(row);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดพลาดในการโหลดข้อมูลสินค้า: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CreateProductCard(DataRow productData)
        {
            // ดึงข้อมูลจาก DataRow
            int productId = Convert.ToInt32(productData["id"]);
            string productName = productData["name"].ToString();
            decimal price = Convert.ToDecimal(productData["price"]);
            string category = productData["category"].ToString();
            int stock = Convert.ToInt32(productData["stock"]);

            // 1. สร้าง Panel หลัก (การ์ด)
            var card = new Panel
            {
                BackColor = Color.White,
                Width = 900,
                Height = 80,
                Margin = new Padding(10, 5, 10, 5),
                Tag = productId // เก็บ ID ไว้ใน Tag เพื่อใช้อ้างอิง
            };

            // 2. สร้าง PictureBox
            var picProduct = new PictureBox
            {
                Size = new Size(60, 60),
                Location = new Point(15, 10),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            if (productData["image"] != DBNull.Value)
            {
                byte[] imageBytes = (byte[])productData["image"];
                using (var ms = new MemoryStream(imageBytes))
                {
                    picProduct.Image = Image.FromStream(ms);
                }
            }
            card.Controls.Add(picProduct);

            // 3. สร้าง Label ชื่อสินค้าและหมวดหมู่
            var lblProductName = new Label
            {
                Text = productName,
                Font = new Font("Kanit", 12F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(90, 14)
            };
            var lblCategory = new Label
            {
                Text = category,
                Font = new Font("Kanit", 9.75F, FontStyle.Regular),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(92, 42)
            };
            card.Controls.Add(lblProductName);
            card.Controls.Add(lblCategory);

            // 4. สร้าง Label ราคาและสต็อก
            var lblPrice = new Label
            {
                Text = $"{price:N2} บาท",
                Font = new Font("Kanit", 11.25F, FontStyle.Bold),
                Location = new Point(380, 28),
                Size = new Size(120, 24)
            };
            var lblStock = new Label
            {
                Text = stock.ToString(),
                Font = new Font("Kanit", 11.25F, FontStyle.Regular),
                Location = new Point(550, 28),
                Size = new Size(80, 24)
            };
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblStock);

            // 5. สร้างปุ่ม แก้ไข และ ลบ
            var btnEdit = new Button
            {
                Text = "✏️ แก้ไข",
                Font = new Font("Kanit", 9.75F, FontStyle.Bold),
                BackColor = Color.CornflowerBlue,
                ForeColor = Color.White,
                Size = new Size(80, 30),
                Location = new Point(705, 25),
                FlatStyle = FlatStyle.Flat,
                Tag = productId
            };
            btnEdit.FlatAppearance.BorderSize = 0;

            var btnDelete = new Button
            {
                Text = "🗑️ ลบ",
                Font = new Font("Kanit", 9.75F, FontStyle.Bold),
                BackColor = Color.Tomato,
                ForeColor = Color.White,
                Size = new Size(80, 30),
                Location = new Point(795, 25),
                FlatStyle = FlatStyle.Flat,
                Tag = new Tuple<int, string>(productId, productName) // เก็บทั้ง ID และชื่อ
            };
            btnDelete.FlatAppearance.BorderSize = 0;

            // 6. ผูก Event Click ให้กับปุ่ม
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            card.Controls.Add(btnEdit);
            card.Controls.Add(btnDelete);

            // 7. เพิ่มการ์ดที่สร้างเสร็จแล้วลงใน FlowLayoutPanel
            flowLayoutPanelProducts.Controls.Add(card);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            int productId = (int)button.Tag;

            using (var editForm = new ProductEditForm(productId))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            var productInfo = (Tuple<int, string>)button.Tag;
            int productId = productInfo.Item1;
            string productName = productInfo.Item2;

            var confirmResult = MessageBox.Show($"คุณแน่ใจหรือไม่ว่าต้องการลบ '{productName}'?", "ยืนยันการลบ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                DeleteProduct(productId);
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            using (var editForm = new ProductEditForm(0))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProducts();
                }
            }
        }

        private void DeleteProduct(int productId)
        {
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    const string query = "DELETE FROM products WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", productId);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("ลบสินค้าสำเร็จ", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadProducts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดพลาดในการลบสินค้า: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // ✨ [CHANGED] ตรวจสอบว่าถ้า text ไม่ใช่ placeholder ค่อยโหลด
            if (txtSearch.Text != placeholderText)
            {
                LoadProducts();
            }
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // ✨ [ADD] เพิ่ม 2 เมธอดนี้สำหรับจัดการ Placeholder
        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == placeholderText)
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = defaultColor;
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = placeholderText;
                txtSearch.ForeColor = placeholderColor;
            }
        }
    }
}