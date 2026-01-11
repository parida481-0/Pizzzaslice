// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ EditUserForm.cs
using MySql.Data.MySqlClient;
using System;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Pizzzaslice.User
{
    public partial class EditUserForm : Form
    {
        public int UserId { get; set; }

        private byte[] currentUserProfilePic = null;
        private byte[] newProfilePicBytes = null;

        // ✨ [FIXED] แก้ไขพารามิเตอร์ตัวที่ 7 (profilePicture -> profileImage)
        public EditUserForm(int id, string firstName, string lastName, string email, string phone, string address, byte[] profileImage)
        {
            InitializeComponent();
            this.UserId = id;

            // ✨ [FIXED] ใช้ profileImage ที่รับเข้ามา
            this.currentUserProfilePic = profileImage;
            LoadProfilePicture(this.currentUserProfilePic);

            if (id == 0)
            {
                lblHeader.Text = "➕ เพิ่มผู้ใช้ใหม่";
                btnSave.Text = "บันทึก";
                lblPassword.Text = "รหัสผ่าน";
            }
            else
            {
                lblHeader.Text = "📝 แก้ไขข้อมูลผู้ใช้";
                btnSave.Text = "อัปเดต";
                txtName.Text = firstName;
                txtLastName.Text = lastName;
                txtEmail.Text = email;
                txtPhone.Text = phone;
                txtAddress.Text = address;
                lblPassword.Text = "รหัสผ่าน (หากต้องการเปลี่ยน)";
            }

            this.btnChangePic.Click += new System.EventHandler(this.btnChangePic_Click);
        }

        // ... (โค้ดส่วน LoadProfilePicture และ btnChangePic_Click เหมือนเดิม) ...
        #region โค้ดส่วนรูปภาพ (เหมือนเดิม)
        private void LoadProfilePicture(byte[] picBytes)
        {
            if (picBytes != null && picBytes.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(picBytes))
                    {
                        picUser.Image = Image.FromStream(ms);
                    }
                }
                catch (Exception)
                {
                    picUser.Image = global::Pizzzaslice.Properties.Resources.user;
                }
            }
            else
            {
                picUser.Image = global::Pizzzaslice.Properties.Resources.user;
            }
        }

        private void btnChangePic_Click(object sender, EventArgs e)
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
                        picUser.Image = newImage;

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
        #endregion

        private async void btnSave_Click(object sender, EventArgs e)
        {
            // ... (โค้ดส่วนดึงข้อมูลและ Validation เหมือนเดิม) ...
            string firstName = txtName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("กรุณากรอก ชื่อ, นามสกุล และ อีเมล ให้ครบถ้วน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (this.UserId == 0 && string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("กรุณากรอกรหัสผ่านสำหรับผู้ใช้ใหม่", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (var connection = new MySqlConnection(connectionString))
            {
                MySqlCommand cmd;
                try
                {
                    await connection.OpenAsync();

                    if (this.UserId == 0)
                    {
                        // --- โหมดเพิ่ม: INSERT ---
                        // ✨ [FIXED] เปลี่ยนชื่อคอลัมน์และพารามิเตอร์
                        string query = "INSERT INTO users (FirstName, LastName, Email, Password, Phone, Address, ProfileImage) " +
                                       "VALUES (@FirstName, @LastName, @Email, @Password, @Phone, @Address, @ProfileImage)";
                        cmd = new MySqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@Password", password);

                        if (newProfilePicBytes != null)
                        {
                            cmd.Parameters.AddWithValue("@ProfileImage", newProfilePicBytes);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@ProfileImage", DBNull.Value);
                        }
                    }
                    else
                    {
                        // --- โหมดแก้ไข: UPDATE ---
                        var queryBuilder = new StringBuilder("UPDATE users SET FirstName = @FirstName, LastName = @LastName, Email = @Email, Phone = @Phone, Address = @Address ");

                        if (!string.IsNullOrWhiteSpace(password))
                        {
                            queryBuilder.Append(", Password = @Password ");
                        }

                        if (newProfilePicBytes != null)
                        {
                            // ✨ [FIXED] เปลี่ยนชื่อคอลัมน์และพารามิเตอร์
                            queryBuilder.Append(", ProfileImage = @ProfileImage ");
                        }

                        queryBuilder.Append("WHERE UserID = @UserID");

                        cmd = new MySqlCommand(queryBuilder.ToString(), connection);
                        cmd.Parameters.AddWithValue("@UserID", this.UserId);

                        if (!string.IsNullOrWhiteSpace(password))
                        {
                            cmd.Parameters.AddWithValue("@Password", password);
                        }

                        if (newProfilePicBytes != null)
                        {
                            // ✨ [FIXED] เปลี่ยนชื่อพารามิเตอร์
                            cmd.Parameters.AddWithValue("@ProfileImage", newProfilePicBytes);
                        }
                    }

                    cmd.Parameters.AddWithValue("@FirstName", firstName);
                    cmd.Parameters.AddWithValue("@LastName", lastName);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Phone", phone);
                    cmd.Parameters.AddWithValue("@Address", address);

                    await cmd.ExecuteNonQueryAsync();

                    MessageBox.Show("บันทึกข้อมูลสำเร็จ!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการบันทึกข้อมูล: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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