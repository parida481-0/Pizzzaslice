using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using Pizzzaslice.Models;
using Pizzzaslice.Controls;

namespace Pizzzaslice.Ordering
{
    public partial class CartDisplayControl : UserControl
    {
        public event EventHandler<CartItemUpdateEventArgs> CartItemUpdated;
        public event EventHandler CheckoutClicked;

        private List<CartItem> _currentCart;
        private Font fontHeader = new Font("Kanit", 14, FontStyle.Bold);
        private Font fontDetail = new Font("Kanit", 12, FontStyle.Regular);
        private Font fontButton = new Font("Kanit", 16, FontStyle.Regular);

        // ✨ 1. กำหนดอัตรา VAT (7%)
        private const decimal _vatRate = 0.07m;

        public CartDisplayControl()
        {
            InitializeComponent();
            this.cartFlowPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.cartFlowPanel.WrapContents = false;

            this.btnCheckout.Click += (s, e) => { CheckoutClicked?.Invoke(this, EventArgs.Empty); };

            this.cartFlowPanel.ClientSizeChanged += CartFlowPanel_ClientSizeChanged;

            // ✨ 2. (สำคัญ) [REMOVED] ลบบรรทัดนี้ทิ้ง เพราะ lblTotal ไม่มีแล้ว
            // this.lblTotal.TextAlign = ContentAlignment.TopLeft; 
        }

        private void CartFlowPanel_ClientSizeChanged(object sender, EventArgs e)
        {
            UpdateAllCardWidths();
        }

        public void LoadCart(List<CartItem> cart)
        {
            _currentCart = cart;
            cartFlowPanel.SuspendLayout();
            while (cartFlowPanel.Controls.Count > 0)
            {
                cartFlowPanel.Controls[0].Dispose();
            }

            // ✨ 3. เปลี่ยนชื่อตัวแปรเป็น subTotal (ยอดก่อน VAT)
            decimal subTotal = 0;
            if (cart != null && cart.Count > 0)
            {
                // สมมติว่า Price คือราคาสุทธิ (หลังหักส่วนลด ถ้ามี)
                subTotal = cart.Sum(item => item.Price * item.Quantity);
                foreach (CartItem item in cart)
                {
                    CreateCartItemCard(item);
                }
            }
            else
            {
                Label emptyLabel = new Label
                {
                    Text = "ตะกร้าของคุณว่างเปล่า",
                    Font = fontHeader,
                    ForeColor = Color.Gray,
                    AutoSize = false,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                cartFlowPanel.Controls.Add(emptyLabel);
            }

            // ✨ 4. คำนวณ VAT และยอดรวมสุทธิ
            decimal vatAmount = subTotal * _vatRate;
            decimal grandTotal = subTotal + vatAmount;

            // ✨ 5. [CHANGED] อัปเดต Label 3 บรรทัด (ที่แยกกัน)
            lblSubTotal.Text = $"ยอดก่อน VAT: {subTotal:N2} บาท";
            lblVat.Text = $"VAT (7%): {vatAmount:N2} บาท";
            lblGrandTotal.Text = $"ยอดรวมสุทธิ: {grandTotal:N2} บาท";


            cartFlowPanel.ResumeLayout(true);
        }

        private void UpdateAllCardWidths()
        {
            int w = this.cartFlowPanel.ClientSize.Width - this.cartFlowPanel.Padding.Horizontal;
            if (w < 0) w = 0;

            cartFlowPanel.SuspendLayout();
            foreach (Control card in this.cartFlowPanel.Controls)
            {
                if (card is TableLayoutPanel tlp)
                {
                    tlp.Width = w;
                }
            }
            cartFlowPanel.ResumeLayout(true);
        }

        private void CreateCartItemCard(CartItem item)
        {
            // --- 1. คำนวณความกว้าง ---
            int w = this.cartFlowPanel.DisplayRectangle.Width;
            if (w < 0) w = 0;

            // --- 2. สร้างโครงหลักแบบ 3 คอลัมน์ด้วย TableLayoutPanel ---
            TableLayoutPanel cardLayout = new TableLayoutPanel
            {
                ColumnCount = 3,
                RowCount = 1,
                Width = w,
                Height = 100,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10)
            };
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            // (ปรับปรุง) ลดความกว้างคอลัมน์ปุ่มให้กระชับขึ้น
            cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));

            // --- 3. ส่วนรูปภาพ (คอลัมน์ที่ 1) ---
            PictureBox pic = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                Dock = DockStyle.Fill,
                Margin = new Padding(10),
                // [FIX] ใช้ MemoryStream ตรงๆ โดยไม่ต้องมี System.IO ถ้ามีการเพิ่ม using System.IO; ข้างบน
                Image = (item.ImageBytes != null) ? Image.FromStream(new MemoryStream(item.ImageBytes)) : null
            };

            // --- 4. ส่วนข้อมูลสินค้า (คอลัมน์ที่ 2) ---
            Panel infoPanel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(5) };
            Label priceLabel = new Label { Text = $"฿{(item.Price * item.Quantity):F2}", Font = fontHeader, ForeColor = Color.Black, Dock = DockStyle.Bottom, Height = 30, TextAlign = ContentAlignment.MiddleLeft };
            Label nameLabel = new Label { Text = $"{item.Quantity} x {item.Name}", Font = fontHeader, Dock = DockStyle.Top, Height = 35, TextAlign = ContentAlignment.BottomLeft };
            string details = !string.IsNullOrEmpty(item.Size) ? $"{item.Size}, {item.Crust}" : "";
            Label detailLabel = new Label { Text = details, Font = fontDetail, ForeColor = Color.DarkGray, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };

            infoPanel.Controls.Add(detailLabel);
            infoPanel.Controls.Add(priceLabel);
            infoPanel.Controls.Add(nameLabel);

            // --- 5. ส่วนปุ่ม (คอลัมน์ที่ 3) ---
            TableLayoutPanel buttonContainer = new TableLayoutPanel { ColumnCount = 2, RowCount = 1, Dock = DockStyle.Fill };
            buttonContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            buttonContainer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            // (ปรับปรุง) ปุ่ม เพิ่ม (สีเขียว)
            RoundedButton btnIncrease = new RoundedButton
            {
                Text = "+",
                Font = fontButton,
                FlatStyle = FlatStyle.Flat,
                BackgroundColor = Color.MediumSeaGreen,
                TextColor = Color.White,
                BorderRadius = 22,  // ทำให้เกือบกลม
                BorderSize = 0,
                Size = new System.Drawing.Size(45, 45), // กำหนดขนาดคงที่
                Anchor = AnchorStyles.None // จัดให้อยู่กลางเซลล์
            };
            // (ปรับปรุง) ปุ่ม ลบ (สีแดง)
            RoundedButton btnDecrease = new RoundedButton
            {
                Text = "-",
                Font = fontButton,
                FlatStyle = FlatStyle.Flat,
                BackgroundColor = Color.Crimson,
                TextColor = Color.White,
                BorderRadius = 22, // ทำให้เกือบกลม
                BorderSize = 0,
                Size = new System.Drawing.Size(45, 45), // กำหนดขนาดคงที่
                Anchor = AnchorStyles.None // จัดให้อยู่กลางเซลล์
            };

            btnIncrease.Click += (s, e) => CartItemUpdated?.Invoke(this, new CartItemUpdateEventArgs(item, CartUpdateAction.Increase));
            btnDecrease.Click += (s, e) => CartItemUpdated?.Invoke(this, new CartItemUpdateEventArgs(item, CartUpdateAction.Decrease));

            buttonContainer.Controls.Add(btnDecrease, 0, 0);
            buttonContainer.Controls.Add(btnIncrease, 1, 0);

            // --- 6. ประกอบร่างทุกส่วนเข้าด้วยกัน ---
            cardLayout.Controls.Add(pic, 0, 0);
            cardLayout.Controls.Add(infoPanel, 1, 0);
            cardLayout.Controls.Add(buttonContainer, 2, 0);

            // --- 7. นำการ์ดที่เสร็จแล้วไปวางในหน้าจอ ---
            cartFlowPanel.Controls.Add(cardLayout);
        }
    }
}