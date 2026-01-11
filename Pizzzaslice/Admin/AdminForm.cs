// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ Admin.cs
using Pizzzaslice.User;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pizzzaslice.Admin

{
    public partial class AdminForm : Form
    {
        private DashboardControl dashboardControl;
        private UsersControl usersControl;
        private StockControl stockControl;
        private OrdersControl ordersControl;

        private Button currentButton;
        private Color activeColor = Color.FromArgb(255, 128, 0);
        private Color defaultColor = Color.FromArgb(42, 42, 42);

        // ✨ [ADD] เพิ่ม 2 บรรทัดนี้
        private Login loginForm; // ตัวแปรสำหรับเก็บฟอร์ม Login
        private bool isLoggingOut = false; // Flag สำหรับเช็คว่ากำลัง Logout หรือไม่

        // ✨ [CHANGED] แก้ไข Constructor ให้รับฟอร์ม Login เข้ามา
        public AdminForm(Login login)
        {
            InitializeComponent();
            this.loginForm = login; // เก็บฟอร์ม Login ไว้
            this.FormClosing += new FormClosingEventHandler(Admin_FormClosing); // ผูก Event ตอนปิดฟอร์ม

            dashboardControl = new DashboardControl { Dock = DockStyle.Fill };
            usersControl = new UsersControl { Dock = DockStyle.Fill };
            stockControl = new StockControl { Dock = DockStyle.Fill };
            ordersControl = new OrdersControl { Dock = DockStyle.Fill };

            mainPanel.Controls.Add(dashboardControl);
            mainPanel.Controls.Add(usersControl);
            mainPanel.Controls.Add(stockControl);
            mainPanel.Controls.Add(ordersControl);
        }


        private void Admin_Load(object sender, EventArgs e)
        {
            ActivateButton(btnDashboard);
            ShowControl(dashboardControl);
        }

        // ... (โค้ดส่วนอื่น ๆ ของ Admin.cs เหมือนเดิม) ...
        private void ActivateButton(Button activeButton)
        {
            if (currentButton != null)
            {
                currentButton.BackColor = defaultColor;
                currentButton.ForeColor = Color.Gainsboro;
            }
            currentButton = activeButton;
            currentButton.BackColor = activeColor;
            currentButton.ForeColor = Color.White;
        }

        private void ShowControl(Control control) { control.BringToFront(); }
        private void btnDashboard_Click(object sender, EventArgs e) { ActivateButton((Button)sender); label2.Text = "แดชบอร์ด"; ShowControl(dashboardControl); }
        private void btnUsers_Click(object sender, EventArgs e) { ActivateButton((Button)sender); label2.Text = "จัดการลูกค้า"; ShowControl(usersControl); }
        private void btnStock_Click(object sender, EventArgs e) { ActivateButton((Button)sender); label2.Text = "สินค้าและสต็อก"; stockControl.LoadProducts(); ShowControl(stockControl); }
        private void btnOrders_Click(object sender, EventArgs e) { ActivateButton((Button)sender); label2.Text = "ออเดอร์ทั้งหมด"; ShowControl(ordersControl); }
        private void btn_MouseEnter(object sender, EventArgs e) { if (sender is Button btn) { if (btn == btnLogout) { btn.BackColor = Color.FromArgb(200, 50, 60); } else { btn.BackColor = activeColor; } } }
        private void btn_MouseLeave(object sender, EventArgs e) { if (sender is Button btn && btn != currentButton) { btn.BackColor = defaultColor; } }

        // ✨ [CHANGED] แก้ไขโค้ดปุ่ม Logout
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("คุณต้องการออกจากระบบใช่หรือไม่?", "ยืนยันการออกจากระบบ", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                isLoggingOut = true;    // 1. ตั้งค่าสถานะว่ากำลังจะ Logout
                loginForm.Show();       // 2. แสดงหน้า Login ขึ้นมา
                this.Close();           // 3. ปิดหน้า Admin
            }
        }

        // ✨ [ADD] เพิ่มเมธอดนี้เข้ามาใหม่ทั้งหมด
        private void Admin_FormClosing(object sender, FormClosingEventArgs e)
        {
            // เช็คว่าถ้าไม่ได้กำลัง Logout (เช่น กดปุ่มกากบาท)
            if (!isLoggingOut)
            {
                // ให้ปิดโปรแกรมทั้งหมด
                Application.Exit();
            }
        }
    }
}