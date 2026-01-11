// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ UserInfoForm.cs
using MySql.Data.MySqlClient;
using Pizzzaslice.Ordering;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Drawing.Imaging;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzzaslice.User
{
    public partial class UserInfoForm : Form
    {
        private bool isEditMode = false;
        private byte[] currentUserProfilePic = null;
        private byte[] newProfilePicBytes = null;

        public UserInfoForm(string firstName, string lastName, string email, string address, string password, byte[] profileImage)
        {
            InitializeComponent();

            lblFullName.Text = $"{firstName} {lastName}";
            lblEmailHeader.Text = email;
            txtFirstName.Text = firstName;
            txtLastName.Text = lastName;
            txtEmail.Text = email;
            txtAddress.Text = address;
            txtPassword.Text = password;

            this.currentUserProfilePic = profileImage;
            LoadProfilePicture(this.currentUserProfilePic);

            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);

            // this.btnChangePic.Click ถูกผูกไว้ใน Designer.cs แล้ว
            // this.pictureBoxUserIcon.Click ถูกผูกไว้ใน Designer.cs แล้ว

            ToggleEditMode(false);
            LoadOrderHistory();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult confirmResult = MessageBox.Show("คุณต้องการออกจากระบบใช่หรือไม่?", "ยืนยัน", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                MainForm mainForm = Application.OpenForms.OfType<MainForm>().FirstOrDefault();
                if (mainForm != null)
                {
                    mainForm.PerformLogout();
                }
                this.Close();
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using (ChangePasswordForm changePassForm = new ChangePasswordForm())
            {
                DialogResult result = changePassForm.ShowDialog(this);
                if (result == DialogResult.OK)
                {
                    txtPassword.Text = CurrentUser.Password;
                }
            }
        }

        private void ToggleEditMode(bool enable)
        {
            isEditMode = enable;
            txtFirstName.ReadOnly = !enable;
            txtLastName.ReadOnly = !enable;
            txtAddress.ReadOnly = !enable;
            txtEmail.ReadOnly = true;

            Color foreColor = enable ? Color.Black : Color.FromArgb(64, 64, 64);
            txtFirstName.ForeColor = foreColor;
            txtLastName.ForeColor = foreColor;
            txtAddress.ForeColor = foreColor;

            Color backColor = enable ? Color.White : Color.FromArgb(240, 240, 240);
            txtFirstName.BackColor = backColor;
            txtLastName.BackColor = backColor;
            txtAddress.BackColor = backColor;
            txtEmail.BackColor = Color.FromArgb(240, 240, 240);

            pictureBoxUserIcon.Cursor = enable ? Cursors.Hand : Cursors.Default;

            // ✨ [CHANGED] ควบคุมการแสดงผลของปุ่มเปลี่ยนรูปใหม่
            btnChangePic.Visible = enable;

            if (enable)
            {
                btnEdit.Text = "บันทึก";
                btnEdit.BackColor = Color.FromArgb(40, 167, 69); // สีเขียว
            }
            else
            {
                btnEdit.Text = "แก้ไข";
                btnEdit.BackColor = Color.FromArgb(255, 128, 0); // สีส้ม

                newProfilePicBytes = null;
                LoadProfilePicture(this.currentUserProfilePic);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (isEditMode)
            {
                if (SaveChangesToDatabase())
                {
                    CurrentUser.FirstName = txtFirstName.Text;
                    CurrentUser.LastName = txtLastName.Text;
                    CurrentUser.Address = txtAddress.Text;
                    CurrentUser.FullName = $"{txtFirstName.Text} {txtLastName.Text}";

                    if (newProfilePicBytes != null)
                    {
                        this.currentUserProfilePic = newProfilePicBytes;
                        CurrentUser.ProfileImage = newProfilePicBytes;
                    }

                    lblFullName.Text = CurrentUser.FullName;

                    MessageBox.Show("บันทึกข้อมูลเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ToggleEditMode(false);
                    this.DialogResult = DialogResult.OK;
                }
            }
            else
            {
                ToggleEditMode(true);
            }
        }

        private bool SaveChangesToDatabase()
        {
            string connStr = ConfigurationManager.AppSettings["DbConnectionString"];
            if (string.IsNullOrEmpty(connStr))
            {
                MessageBox.Show("ไม่พบการตั้งค่าการเชื่อมต่อฐานข้อมูล...", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // ... (ส่วน Validation ข้อมูล เหมือนเดิม) ...
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("กรุณากรอกชื่อและนามสกุล", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (Regex.IsMatch(txtFirstName.Text, @"[\d]"))
            {
                MessageBox.Show("ชื่อต้องเป็นตัวอักษรเท่านั้น", "ข้อมูลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (Regex.IsMatch(txtLastName.Text, @"[\d]"))
            {
                MessageBox.Show("นามสกุลต้องเป็นตัวอักษรเท่านั้น", "ข้อมูลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string sql = "UPDATE users SET FirstName = @FirstName, LastName = @LastName, Address = @Address";

            if (newProfilePicBytes != null && newProfilePicBytes.Length > 0)
            {
                sql += ", ProfileImage = @ProfileImage";
            }
            sql += " WHERE UserID = @UserID";


            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@UserID", CurrentUser.UserId);

                        if (newProfilePicBytes != null && newProfilePicBytes.Length > 0)
                        {
                            cmd.Parameters.AddWithValue("@ProfileImage", newProfilePicBytes);
                        }

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการบันทึกข้อมูล:\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        // ... (โค้ดส่วนประวัติการสั่งซื้อ - LoadOrderHistory, CreateOrderCard, ...
        // ... BtnViewDetails_Click, GetOrderDetailsByIdAsync ทั้งหมดเหมือนเดิม) ...
        #region โค้ดส่วนประวัติการสั่งซื้อ (เหมือนเดิม)
        public void LoadOrderHistory()
        {
            flowLayoutPanelHistory.Controls.Clear();
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];

            using (var connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    const string query = "SELECT order_id, customer_name, total_amount, order_date FROM orders WHERE customer_name = @CustomerName ORDER BY order_date DESC";
                    using (var cmd = new MySqlCommand(query, connection))
                    {
                        cmd.Parameters.AddWithValue("@CustomerName", CurrentUser.FullName);
                        using (var adapter = new MySqlDataAdapter(cmd))
                        {
                            var dataTable = new DataTable();
                            adapter.Fill(dataTable);
                            foreach (DataRow row in dataTable.Rows)
                            {
                                CreateOrderCard(row);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"เกิดข้อผิดพลาดในการโหลดข้อมูลออเดอร์: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void CreateOrderCard(DataRow orderData)
        {
            int orderId = Convert.ToInt32(orderData["order_id"]);
            string customerName = orderData["customer_name"].ToString();
            decimal totalAmount = Convert.ToDecimal(orderData["total_amount"]);
            DateTime orderDate = Convert.ToDateTime(orderData["order_date"]);

            var card = new Panel { BackColor = Color.White, Width = 848, Height = 80, Margin = new Padding(10, 5, 10, 5) };
            var lblOrderId = new Label { Text = $"Order #{orderId}", Font = new Font("Kanit", 12F, FontStyle.Bold), AutoSize = true, Location = new Point(20, 14) };
            var lblCustomer = new Label { Text = customerName, Font = new Font("Kanit", 9.75F, FontStyle.Regular), ForeColor = Color.Gray, AutoSize = true, Location = new Point(22, 42) };
            var lblDate = new Label { Text = orderDate.ToString("dd/MM/yyyy HH:mm"), Font = new Font("Kanit", 11.25F, FontStyle.Regular), Location = new Point(320, 28), Size = new Size(180, 24) };
            var lblAmount = new Label { Text = $"{totalAmount:N2} บาท", Font = new Font("Kanit", 11.25F, FontStyle.Bold), ForeColor = Color.ForestGreen, Location = new Point(550, 28), Size = new Size(120, 24), TextAlign = ContentAlignment.MiddleLeft };
            var btnViewDetails = new Button
            {
                Text = "📄 ดูรายละเอียด",
                Font = new Font("Kanit", 9.75F, FontStyle.Bold),
                BackColor = Color.LightSkyBlue,
                ForeColor = Color.White,
                Size = new Size(130, 30),
                Location = new Point(700, 25),
                FlatStyle = FlatStyle.Flat,
                Tag = orderId
            };
            btnViewDetails.FlatAppearance.BorderSize = 0;
            btnViewDetails.Click += BtnViewDetails_Click;
            card.Controls.Add(lblOrderId);
            card.Controls.Add(lblCustomer);
            card.Controls.Add(lblDate);
            card.Controls.Add(lblAmount);
            card.Controls.Add(btnViewDetails);
            flowLayoutPanelHistory.Controls.Add(card);
        }

        private async void BtnViewDetails_Click(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;
            int orderId = (int)button.Tag;

            try
            {
                var orderData = await GetOrderDetailsByIdAsync(orderId);
                if (orderData != null)
                {
                    string customerName = orderData.Item1;
                    List<OrderItem> items = orderData.Item2;
                    DateTime orderDate = orderData.Item3;

                    decimal subTotalAfterDiscount = items.Sum(i => i.TotalPrice);
                    const decimal _vatRate = 0.07m;
                    decimal vatAmount = subTotalAfterDiscount * _vatRate;
                    decimal grandTotal = subTotalAfterDiscount + vatAmount;

                    ReceiptGenerator.Generate(
                        customerName,
                        items,
                        subTotalAfterDiscount,
                        vatAmount,
                        grandTotal,
                        orderDate
                    );
                }
                else
                {
                    MessageBox.Show("ไม่พบข้อมูลสำหรับออเดอร์นี้", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"เกิดข้อผิดพลาด: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task<Tuple<string, List<OrderItem>, DateTime>> GetOrderDetailsByIdAsync(int orderId)
        {
            string customerName = string.Empty;
            DateTime orderDate = DateTime.MinValue;
            var items = new List<OrderItem>();
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];

            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                string orderQuery = "SELECT customer_name, order_date FROM orders WHERE order_id = @orderId";
                using (var cmd = new MySqlCommand(orderQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            customerName = reader["customer_name"].ToString();
                            orderDate = Convert.ToDateTime(reader["order_date"]);
                        }
                    }
                }

                if (string.IsNullOrEmpty(customerName)) return null;

                string detailsQuery = "SELECT product_name, quantity, unit_price, discount FROM order_details WHERE order_id = @orderId";
                using (var cmd = new MySqlCommand(detailsQuery, connection))
                {
                    cmd.Parameters.AddWithValue("@orderId", orderId);
                    using (var reader = await cmd.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            items.Add(new OrderItem
                            {
                                Name = reader["product_name"].ToString(),
                                Quantity = Convert.ToInt32(reader["quantity"]),
                                UnitPrice = Convert.ToDecimal(reader["unit_price"]),
                                Discount = Convert.ToDecimal(reader["discount"])
                            });
                        }
                    }
                }
            }
            return new Tuple<string, List<OrderItem>, DateTime>(customerName, items, orderDate);
        }
        #endregion


        #region โค้ดส่วนรูปภาพ (อัปเดต)

        // ✨ [CHANGED] อัปเดตให้ Load รูปใส่ picPreview (กล่องใหม่) ด้วย
        private void LoadProfilePicture(byte[] picBytes)
        {
            Image userIcon = global::Pizzzaslice.Properties.Resources.user;
            if (picBytes != null && picBytes.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(picBytes))
                    {
                        userIcon = Image.FromStream(ms);
                    }
                }
                catch (Exception)
                {
                    userIcon = global::Pizzzaslice.Properties.Resources.user;
                }
            }

            pictureBoxUserIcon.Image = userIcon;
            picPreview.Image = userIcon;
        }

        // ✨ [ADD] สร้างเมธอดกลางสำหรับจัดการการเปลี่ยนรูป
        private void HandlePictureChange()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files (*.jpg; *.jpeg; *.png; *.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "เลือกรูปโปรไฟล์ใหม่";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Image newImage = new Bitmap(ofd.FileName);

                        // อัปเดตทั้งสองที่
                        pictureBoxUserIcon.Image = newImage;
                        picPreview.Image = newImage;

                        using (MemoryStream ms = new MemoryStream())
                        {
                            newImage.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            newProfilePicBytes = ms.ToArray();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("ไม่สามารถโหลดรูปภาพได้: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        newProfilePicBytes = null;
                        LoadProfilePicture(this.currentUserProfilePic);
                    }
                }
            }
        }

        // ✨ [CHANGED] แก้ไขของเดิมให้เรียกใช้เมธอดกลาง
        private void pictureBoxUserIcon_Click(object sender, EventArgs e)
        {
            if (!isEditMode) return;
            HandlePictureChange();
        }

        // ✨ [ADD] เพิ่มเมธอดสำหรับปุ่มใหม่ ให้เรียกใช้เมธอดกลาง
        private void btnChangePic_Click(object sender, EventArgs e)
        {
            // ปุ่มนี้จะถูกซ่อนถ้าไม่อยู่ใน isEditMode อยู่แล้ว
            HandlePictureChange();
        }

        #endregion
    }
}