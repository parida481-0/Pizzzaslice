using System;
using System.Configuration;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Pizzzaslice.User
{
    public partial class ChangePasswordForm : Form
    {
        public ChangePasswordForm()
        {
            InitializeComponent();

            // กำหนด Event Handlers สำหรับปุ่ม
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // ✨ [ADD] เพิ่มการดักจับการพิมพ์ภาษาไทยให้กับ TextBox ทั้ง 3 ช่อง
            this.txtCurrentPassword.KeyPress += new KeyPressEventHandler(this.NoThai_KeyPress);
            this.txtNewPassword.KeyPress += new KeyPressEventHandler(this.NoThai_KeyPress);
            this.txtConfirmPassword.KeyPress += new KeyPressEventHandler(this.NoThai_KeyPress);
        }

        // ✨ [ADD] เพิ่มเมธอดสำหรับ "ห้ามพิมพ์ภาษาไทย" (คัดลอกมาจาก Register.cs)
        private void NoThai_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ตรวจสอบตัวอักษรจากช่วง Unicode ของภาษาไทย (ครอบคลุมทั้งหมด)
            if (e.KeyChar >= '\u0E00' && e.KeyChar <= '\u0E7F')
            {
                e.Handled = true; // บล็อกการพิมพ์
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // 1. ตรวจสอบข้อมูลเบื้องต้น
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword) || string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("กรุณากรอกข้อมูลให้ครบทุกช่อง", "ข้อมูลไม่ครบถ้วน", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. ตรวจสอบว่ารหัสผ่านปัจจุบันถูกต้องหรือไม่
            if (currentPassword != CurrentUser.Password)
            {
                MessageBox.Show("รหัสผ่านปัจจุบันไม่ถูกต้อง", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 3. ตรวจสอบว่ารหัสผ่านใหม่และยืนยันรหัสผ่านตรงกันหรือไม่
            if (newPassword != confirmPassword)
            {
                MessageBox.Show("รหัสผ่านใหม่และการยืนยันรหัสผ่านไม่ตรงกัน", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 4. ตรวจสอบว่ารหัสผ่านใหม่ต้องไม่ซ้ำกับรหัสผ่านเดิม
            if (newPassword == CurrentUser.Password)
            {
                MessageBox.Show("รหัสผ่านใหม่ต้องไม่ซ้ำกับรหัสผ่านเดิม", "ข้อผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 5. บันทึกรหัสผ่านใหม่ลงฐานข้อมูล
            if (UpdatePasswordInDatabase(newPassword))
            {
                // อัปเดตข้อมูลใน CurrentUser
                CurrentUser.Password = newPassword;
                MessageBox.Show("เปลี่ยนรหัสผ่านเรียบร้อยแล้ว", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK; // ส่งผลลัพธ์ว่าสำเร็จ
                this.Close();
            }
        }

        private bool UpdatePasswordInDatabase(string newPassword)
        {
            string connStr = ConfigurationManager.AppSettings["DbConnectionString"];
            string sql = "UPDATE users SET Password = @Password WHERE UserID = @UserID";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Password", newPassword);
                        cmd.Parameters.AddWithValue("@UserID", CurrentUser.UserId);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการอัปเดตรหัสผ่าน:\n\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}