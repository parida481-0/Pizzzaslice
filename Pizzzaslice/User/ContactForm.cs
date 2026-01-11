// 🎯 [PASTE] คัดลอกโค้ดนี้ไปวางในไฟล์ ContactForm.cs ที่สร้างใหม่
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pizzzaslice.User
{
    public class ContactForm : Form
    {
        private PictureBox contactPictureBox;
        public ContactForm()
        {
            this.Text = "ช่องทางการติดต่อ (Contact Us)";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.ClientSize = new Size(960, 540);
            contactPictureBox = new PictureBox();
            contactPictureBox.Dock = DockStyle.Fill;
            contactPictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
            try
            {
                Image contactImage = Properties.Resources.contact_us;
                contactPictureBox.Image = contactImage;
            }
            catch (Exception)
            {
                contactPictureBox.BackColor = Color.White;
                Label messageLabel = new Label { Text = "ไม่พบรูปภาพ 'contact_us' ใน Resources", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Kanit", 14) };
                contactPictureBox.Controls.Add(messageLabel);
            }
            this.Controls.Add(contactPictureBox);
        }
    }
}