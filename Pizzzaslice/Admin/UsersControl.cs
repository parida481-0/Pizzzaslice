// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ UsersControl.cs
using MySql.Data.MySqlClient;
using Pizzzaslice.User;
using System;
using System.Configuration;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizzzaslice.Admin
{
    public partial class UsersControl : UserControl
    {
        private DataTable userDataTable;

        public UsersControl()
        {
            InitializeComponent();
        }

        private async void UsersControl_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadUsersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("เกิดข้อผิดพลาดในการโหลดข้อมูลผู้ใช้งาน: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadUsersAsync()
        {
            string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
            using (var connection = new MySqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // ✨ [FIXED] เปลี่ยนชื่อคอลัมน์ใน SQL
                string query = "SELECT UserID, FirstName, LastName, Email, Phone, Address, ProfileImage FROM users";

                using (var adapter = new MySqlDataAdapter(query, connection))
                {
                    userDataTable = new DataTable();
                    await Task.Run(() => adapter.Fill(userDataTable));

                    if (!userDataTable.Columns.Contains("FullName"))
                    {
                        userDataTable.Columns.Add("FullName", typeof(string), "FirstName + ' ' + LastName");
                    }

                    dgvUsers.DataSource = userDataTable;

                    dgvUsers.Columns["UserID"].HeaderText = "รหัส";
                    dgvUsers.Columns["Email"].HeaderText = "อีเมล";
                    dgvUsers.Columns["Phone"].HeaderText = "เบอร์โทรศัพท์";
                    dgvUsers.Columns["FullName"].HeaderText = "ชื่อ-นามสกุล";
                    dgvUsers.Columns["Address"].HeaderText = "ที่อยู่";

                    dgvUsers.Columns["UserID"].DisplayIndex = 0;
                    dgvUsers.Columns["Email"].DisplayIndex = 1;
                    dgvUsers.Columns["Phone"].DisplayIndex = 2;
                    dgvUsers.Columns["FullName"].DisplayIndex = 3;
                    dgvUsers.Columns["Address"].DisplayIndex = 4;


                    dgvUsers.Columns["FirstName"].Visible = false;
                    dgvUsers.Columns["LastName"].Visible = false;

                    // ✨ [FIXED] เปลี่ยนชื่อคอลัมน์ที่จะซ่อน
                    dgvUsers.Columns["ProfileImage"].Visible = false;

                    dgvUsers.Columns["UserID"].FillWeight = 30;
                    dgvUsers.Columns["Email"].FillWeight = 120;
                    dgvUsers.Columns["Phone"].FillWeight = 80;
                    dgvUsers.Columns["FullName"].FillWeight = 120;
                    dgvUsers.Columns["Address"].FillWeight = 200;
                }
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            using (var addForm = new EditUserForm(0, "", "", "", "", "", null))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    await LoadUsersAsync();
                }
            }
        }

        private async void btnEditUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกผู้ใช้งานที่ต้องการแก้ไข", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow selectedRow = dgvUsers.SelectedRows[0];

            int userId = Convert.ToInt32(selectedRow.Cells["UserID"].Value);
            string firstName = selectedRow.Cells["FirstName"].Value.ToString();
            string lastName = selectedRow.Cells["LastName"].Value.ToString();
            string email = selectedRow.Cells["Email"].Value.ToString();
            string phone = selectedRow.Cells["Phone"].Value.ToString();
            string address = selectedRow.Cells["Address"].Value.ToString();

            // ✨ [FIXED] เปลี่ยนชื่อคอลัมน์ที่ใช้ดึงข้อมูล
            byte[] profilePic = selectedRow.Cells["ProfileImage"].Value is DBNull
                ? null
                : (byte[])selectedRow.Cells["ProfileImage"].Value;

            using (var editForm = new EditUserForm(userId, firstName, lastName, email, phone, address, profilePic))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    await LoadUsersAsync();
                }
            }
        }

        // ... (โค้ดส่วน btnDeleteUser_Click และ txtSearch_TextChanged เหมือนเดิม) ...
        #region โค้ดส่วนที่เหลือ (เหมือนเดิม)
        private async void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("กรุณาเลือกผู้ใช้งานที่ต้องการลบ", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmResult = MessageBox.Show("คุณต้องการลบผู้ใช้งานคนนี้ใช่หรือไม่?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                int userId = Convert.ToInt32(dgvUsers.SelectedRows[0].Cells["UserID"].Value);
                string connectionString = ConfigurationManager.AppSettings["DbConnectionString"];
                using (var connection = new MySqlConnection(connectionString))
                {
                    try
                    {
                        await connection.OpenAsync();
                        string query = "DELETE FROM users WHERE UserID = @UserID";
                        using (var cmd = new MySqlCommand(query, connection))
                        {
                            cmd.Parameters.AddWithValue("@UserID", userId);
                            await cmd.ExecuteNonQueryAsync();
                            MessageBox.Show("ลบข้อมูลสำเร็จ", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadUsersAsync();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("เกิดข้อผิดพลาดในการลบข้อมูล: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (userDataTable != null)
            {
                string filter = $"FullName LIKE '%{txtSearch.Text}%' OR Email LIKE '%{txtSearch.Text}%' OR Phone LIKE '%{txtSearch.Text}%' OR Address LIKE '%{txtSearch.Text}%'";
                userDataTable.DefaultView.RowFilter = filter;
            }
        }
        #endregion
    }
}