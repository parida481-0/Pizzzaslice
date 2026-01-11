using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pizzzaslice.Ordering
{
    public partial class PizzaOptionsForm : Form
    {
        // ตัวแปรสำหรับเก็บข้อมูลที่ส่งมาจากหน้าหลัก
        private string _productName;
        private decimal _basePrice;

        // ตัวแปรสาธารณะสำหรับให้หน้าหลักดึงข้อมูลกลับไป
        public string SelectedSize { get; private set; }
        public string SelectedCrust { get; private set; }
        public decimal FinalPrice { get; private set; }

        // Constructor (เมธอดที่จะทำงานทันทีที่ฟอร์มนี้ถูกสร้าง)
        public PizzaOptionsForm(string productName, decimal basePrice)
        {
            InitializeComponent();

            _productName = productName;
            _basePrice = basePrice;

            // ตั้งค่าเริ่มต้น
            lblName.Text = _productName;

            // ✨ [DESIGN] เปลี่ยนค่าเริ่มต้นเป็น "ถาดกลาง" และ "หนานุ่ม" (ซึ่ง rbThin คือ หนานุ่ม)
            rbMedium.Checked = true;
            rbThin.Checked = true;

            // เชื่อมโยงทุก RadioButton ให้ไปทำงานที่เมธอด UpdatePrice
            rbSmall.CheckedChanged += new EventHandler(UpdatePrice);
            rbMedium.CheckedChanged += new EventHandler(UpdatePrice);
            rbLarge.CheckedChanged += new EventHandler(UpdatePrice);
            rbThin.CheckedChanged += new EventHandler(UpdatePrice);
            rbThick.CheckedChanged += new EventHandler(UpdatePrice);

            // เชื่อมปุ่ม
            btnConfirm.Click += new EventHandler(BtnConfirm_Click);
            btnCancel.Click += new EventHandler(BtnCancel_Click);

            // อัปเดตราคาครั้งแรก
            UpdatePrice(null, null);
        }

        // เมธอดสำหรับคำนวณราคาทุกครั้งที่มีการเปลี่ยนแปลงตัวเลือก
        private void UpdatePrice(object sender, EventArgs e)
        {
            decimal sizePrice = 0;

            // ⭐️ [FIX] ปรับเป็น if...else if เพื่อความแน่นอน
            if (rbSmall.Checked)
            {
                SelectedSize = "ถาดเล็ก";
                sizePrice = 0; // สมมติถาดเล็กคือราคาพื้นฐาน
            }
            else if (rbMedium.Checked)
            {
                SelectedSize = "ถาดกลาง";
                sizePrice = 50; // สมมติ +50 บาท
            }
            else if (rbLarge.Checked)
            {
                SelectedSize = "ถาดใหญ่";
                sizePrice = 100; // สมมติ +100 บาท
            }

            // ⭐️ [FIX] แก้ไข Logic ที่สลับกันตรงนี้
            if (rbThin.Checked) // rbThin คือ "หนานุ่ม"
            {
                SelectedCrust = "หนานุ่ม";
            }
            else if (rbThick.Checked) // rbThick คือ "บางกรอบ"
            {
                SelectedCrust = "บางกรอบ";
            }

            // สรุปราคา
            FinalPrice = _basePrice + sizePrice;
            lblTotalPrice.Text = "ราคารวม: " + FinalPrice.ToString("F2") + " บาท";
        }

        // เมื่อกดยืนยัน
        private void BtnConfirm_Click(object sender, EventArgs e)
        {
            // ตั้งค่าว่า "ตกลง"
            this.DialogResult = DialogResult.OK;
            this.Close(); // ปิดหน้าต่าง
        }

        // เมื่อกดยกเลิก
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            // ตั้งค่าว่า "ยกเลิก"
            this.DialogResult = DialogResult.Cancel;
            this.Close(); // ปิดหน้าต่าง
        }
    }
}