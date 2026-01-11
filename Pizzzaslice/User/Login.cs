// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ Login.cs
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Configuration;
using Pizzzaslice.Admin;


namespace Pizzzaslice.User
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            txtPassLog.PasswordChar = '●';
            this.txtEmailLog.KeyPress += new KeyPressEventHandler(NoThai_KeyPress);
            this.txtPassLog.KeyPress += new KeyPressEventHandler(NoThai_KeyPress);
            this.AcceptButton = btnLogin;
        }

        private void NoThai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '\u0E00' && e.KeyChar <= '\u0E7F')
            {
                e.Handled = true;
            }
        }

        private void picEye_Click(object sender, EventArgs e)
        {
            if (txtPassLog.PasswordChar == '●')
            {
                txtPassLog.PasswordChar = '\0';
                picEye.Image = Properties.Resources.eye_open;
            }
            else
            {
                txtPassLog.PasswordChar = '●';
                picEye.Image = Properties.Resources.eye_closed;
            }
        }

        private void btnToRegis_Click(object sender, EventArgs e)
        {
            this.Hide();
            Register registerForm = new Register();
            registerForm.FormClosed += (s, args) => this.Show();
            registerForm.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmailLog.Text) || string.IsNullOrWhiteSpace(txtPassLog.Text))
            {
                MessageBox.Show("กรุณากรอกอีเมลและรหัสผ่าน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtEmailLog.Text == "admin" && txtPassLog.Text == "adminonly007")
            {
                MessageBox.Show("เข้าสู่ระบบแอดมินสำเร็จ!", "Welcome Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();

                // ✨ [CHANGED] ส่งฟอร์ม Login (this) ไปให้ Admin Form รู้จัก
                AdminForm adminForm = new AdminForm(this);
                adminForm.Show();
                return;
            }

            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // ✨ [FIXED #1] เพิ่ม ProfileImage เข้าไปในคำสั่ง SQL
                    string sql = "SELECT UserID, Email, FirstName, LastName, Password, Address, ProfileImage FROM users WHERE Email = @email AND Password = @password";

                    using (MySqlCommand cmd = new MySqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@email", txtEmailLog.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassLog.Text);
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CurrentUser.UserId = reader.GetInt32("UserID");
                                CurrentUser.Email = reader.GetString("Email");
                                CurrentUser.FirstName = reader.GetString("FirstName");
                                CurrentUser.LastName = reader.GetString("LastName");
                                CurrentUser.Password = reader.GetString("Password");
                                CurrentUser.Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? "" : reader.GetString("Address");
                                CurrentUser.Username = CurrentUser.Email;
                                CurrentUser.FullName = $"{CurrentUser.FirstName} {CurrentUser.LastName}".Trim();

                                // ✨ [FIXED #2] อ่านข้อมูลรูปภาพ (byte[]) จากฐานข้อมูลมาเก็บใน Session
                                if (reader["ProfileImage"] != DBNull.Value)
                                {
                                    CurrentUser.ProfileImage = (byte[])reader["ProfileImage"];
                                }
                                else
                                {
                                    CurrentUser.ProfileImage = null;
                                }

                                MessageBox.Show("เข้าสู่ระบบสำเร็จ!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                this.Hide();

                                // ✨ [CHANGED] ส่งฟอร์ม Login (this) ไปให้ Main Form รู้จัก
                                MainForm mainForm = new MainForm(this);
                                mainForm.Show();
                            }
                            else
                            {
                                MessageBox.Show("อีเมลหรือรหัสผ่านไม่ถูกต้อง", "เข้าสู่ระบบล้มเหลว", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดในการเชื่อมต่อ: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}