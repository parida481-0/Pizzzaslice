// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ Register.cs
using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Pizzzaslice.User
{
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
            this.AcceptButton = btnSubmit;
        }

        private void Register_Load(object sender, EventArgs e)
        {
            // ตั้งค่าความยาวสูงสุดของแต่ละช่อง
            txtName.MaxLength = 15;
            txtLastN.MaxLength = 20;
            txtPassword.MaxLength = 15;
            txtPhone.MaxLength = 10;

            // --- การเชื่อมต่อ KeyPress ที่ถูกต้อง (ทำผ่านโค้ด ปลอดภัยกว่า) ---
            this.txtName.KeyPress += new KeyPressEventHandler(LettersOnly_KeyPress);
            this.txtLastN.KeyPress += new KeyPressEventHandler(LettersOnly_KeyPress);
            this.txtPhone.KeyPress += new KeyPressEventHandler(NumbersOnly_KeyPress);
            this.txtEmail.KeyPress += new KeyPressEventHandler(NoThai_KeyPress);
            this.txtPassword.KeyPress += new KeyPressEventHandler(NoThai_KeyPress);
            this.txtConfirmPassword.KeyPress += new KeyPressEventHandler(NoThai_KeyPress);
        }

        // --- 1. เมธอดสำหรับ "ตัวอักษรเท่านั้น" (ใช้กับ Name, Lastname) ---
        private void LettersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            // เราจะบล็อกเฉพาะ "ตัวเลข" เท่านั้น
            // แต่จะอนุญาตให้ใช้ปุ่มควบคุมได้เสมอ (เช่น Backspace, Delete)
            if (char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // ถ้าสิ่งที่พิมพ์เป็นตัวเลข และไม่ใช่ปุ่มควบคุม -> ให้บล็อกทิ้ง
                e.Handled = true;
            }
        }

        // --- 2. เมธอดสำหรับ "ตัวเลขเท่านั้น" (ใช้กับ Phone) ---
        private void NumbersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            // อนุญาตเฉพาะตัวเลขและปุ่มควบคุม
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // บล็อกการพิมพ์
            }
        }

        // --- 3. เมธอดสำหรับ "ห้ามพิมพ์ภาษาไทย" (ใช้กับ Email, Password) ---
        private void NoThai_KeyPress(object sender, KeyPressEventArgs e)
        {
            // ตรวจสอบตัวอักษรจากช่วง Unicode ของภาษาไทย (ครอบคลุมทั้งหมด)
            if (e.KeyChar >= '\u0E00' && e.KeyChar <= '\u0E7F')
            {
                e.Handled = true; // บล็อกการพิมพ์
            }
        }

        // --- โค้ดสำหรับปุ่ม Submit ที่มีการตรวจสอบข้อมูลทั้งหมด (เหมือนเดิม) ---
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // (โค้ดในส่วนของปุ่ม Submit ไม่ต้องแก้ไข ใช้ของเดิมได้เลย)
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtLastN.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("กรุณากรอกข้อมูลที่จำเป็นให้ครบถ้วน", "ข้อมูลไม่ครบ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (Regex.IsMatch(txtName.Text, @"[\d]"))
            {
                MessageBox.Show("ชื่อต้องเป็นตัวอักษรเท่านั้น", "ข้อมูลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (Regex.IsMatch(txtLastN.Text, @"[\d]"))
            {
                MessageBox.Show("นามสกุลต้องเป็นตัวอักษรเท่านั้น", "ข้อมูลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string email = txtEmail.Text;
            if (!(email.EndsWith("@gmail.com") || email.EndsWith("@hotmail.com") || email.EndsWith("@kkumail.com")))
            {
                MessageBox.Show("รูปแบบอีเมลไม่ถูกต้อง ต้องเป็น @gmail.com, @hotmail.com หรือ @kkumail.com เท่านั้น", "อีเมลผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("รหัสผ่านไม่ตรงกัน", "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(txtPhone.Text, @"^\d{10}$"))
            {
                MessageBox.Show("เบอร์โทรศัพท์ต้องเป็นตัวเลข 10 หลักเท่านั้น", "เบอร์โทรศัพท์ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string connectionString = "Server=localhost;Database=pizzashop_db;Uid=root;Pwd=;";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // ✨ [FIXED] เปลี่ยนชื่อคอลัมน์ name -> FirstName และ lastname -> LastName
                    string sql = "INSERT INTO users (FirstName, LastName, email, password, phone) VALUES (@FirstName, @LastName, @email, @password, @phone)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, connection))
                    {
                        // ✨ [FIXED] เปลี่ยนชื่อพารามิเตอร์ @name -> @FirstName และ @lastname -> @LastName
                        cmd.Parameters.AddWithValue("@FirstName", txtName.Text);
                        cmd.Parameters.AddWithValue("@LastName", txtLastN.Text);
                        cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("ลงทะเบียนสำเร็จ!", "สำเร็จ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("การลงทะเบียนล้มเหลว", "ผิดพลาด", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (MySqlException ex)
                {
                    if (ex.Number == 1062)
                    {
                        MessageBox.Show("อีเมลนี้ถูกใช้งานแล้ว กรุณาใช้อีเมลอื่น", "อีเมลซ้ำ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        MessageBox.Show("เกิดข้อผิดพลาดในการเชื่อมต่อฐานข้อมูล: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("เกิดข้อผิดพลาดที่ไม่คาดคิด: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}