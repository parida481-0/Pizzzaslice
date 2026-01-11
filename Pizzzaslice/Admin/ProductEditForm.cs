// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ ProductEditForm.cs
using System;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Pizzzaslice.Admin
{
    public partial class ProductEditForm : Form
    {
        private int _productId;
        private byte[] _currentImageBytes; // เก็บข้อมูลรูปภาพปัจจุบัน

        // Constructor: รับ ID ของสินค้ามา (ถ้าเป็น 0 คือการสร้างใหม่)
        public ProductEditForm(int productId)
        {
            InitializeComponent();
            _productId = productId;
            LoadCategories();
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            if (_productId == 0)
            {
                this.Text = "เพิ่มสินค้าใหม่";
                // ไม่ต้องทำอะไรเพิ่ม
            }
            else
            {
                this.Text = "แก้ไขข้อมูลสินค้า";
                LoadProductData();
            }
        }

        // โหลดหมวดหมู่ใส่ใน ComboBox
        private void LoadCategories()
        {
            cmbCategory.Items.Add("พิซซ่า");
            cmbCategory.Items.Add("สลัด");
            cmbCategory.Items.Add("อาหารทานเล่น");
            cmbCategory.Items.Add("เครื่องดื่ม");
            cmbCategory.SelectedIndex = 0; // เลือกค่าเริ่มต้น
        }

        // โหลดข้อมูลสินค้าเดิมมาแสดงในฟอร์ม (กรณีแก้ไข)
        private void LoadProductData()
        {
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT name, price, category, stock, image FROM products WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@id", _productId);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtName.Text = reader["name"].ToString();
                                numPrice.Value = Convert.ToDecimal(reader["price"]);
                                cmbCategory.SelectedItem = reader["category"].ToString();
                                numStock.Value = Convert.ToInt32(reader["stock"]);
                                if (reader["image"] != DBNull.Value)
                                {
                                    _currentImageBytes = (byte[])reader["image"];
                                    picProductImage.Image = Image.FromStream(new MemoryStream(_currentImageBytes));
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูลสินค้า: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                }
            }
        }

        // ปุ่มเลือกรูปภาพ
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _currentImageBytes = File.ReadAllBytes(ofd.FileName);
                    picProductImage.Image = Image.FromStream(new MemoryStream(_currentImageBytes));
                }
            }
        }

        // ปุ่มบันทึก
        private void btnSave_Click(object sender, EventArgs e)
        {
            // --- ตรวจสอบข้อมูล ---
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อสินค้า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (_currentImageBytes == null)
            {
                MessageBox.Show("กรุณาเลือกรูปภาพสินค้า", "แจ้งเตือน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- บันทึกข้อมูล ---
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query;
                    if (_productId == 0) // เพิ่มใหม่
                    {
                        query = "INSERT INTO products (name, price, category, stock, image) VALUES (@name, @price, @category, @stock, @image)";
                    }
                    else // อัปเดต
                    {
                        query = "UPDATE products SET name = @name, price = @price, category = @category, stock = @stock, image = @image WHERE id = @id";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@price", numPrice.Value);
                        cmd.Parameters.AddWithValue("@category", cmbCategory.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@stock", Convert.ToInt32(numStock.Value));
                        cmd.Parameters.AddWithValue("@image", _currentImageBytes);
                        if (_productId != 0)
                        {
                            cmd.Parameters.AddWithValue("@id", _productId);
                        }

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("บันทึกข้อมูลสำเร็จ", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK; // ส่งสัญญาณบอกว่าสำเร็จ
                        this.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการบันทึกข้อมูล: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}