using System;
using Pizzzaslice.Controls;
namespace Pizzzaslice.Ordering
{
    partial class CartDisplayControl
    {

        private System.ComponentModel.IContainer components = null;


        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cartFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.btnCheckout = new Pizzzaslice.Controls.RoundedButton();
            // --- [REMOVED] lblTotal ---
            // ⭐️ [ADDED] เพิ่ม 3 Labels ใหม่
            this.lblSubTotal = new System.Windows.Forms.Label();
            this.lblVat = new System.Windows.Forms.Label();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            this.footerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // cartFlowPanel
            // 
            this.cartFlowPanel.AutoScroll = true;
            this.cartFlowPanel.BackColor = System.Drawing.SystemColors.Control;
            this.cartFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cartFlowPanel.Location = new System.Drawing.Point(0, 0);
            this.cartFlowPanel.Name = "cartFlowPanel";
            this.cartFlowPanel.Padding = new System.Windows.Forms.Padding(80, 20, 80, 0);
            // ⭐️ [CHANGED] ปรับ Size.Height เพื่อเว้นที่ให้ footerPanel ที่สูงขึ้น
            this.cartFlowPanel.Size = new System.Drawing.Size(1025, 477);
            this.cartFlowPanel.TabIndex = 0;
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.footerPanel.Controls.Add(this.btnCheckout);
            // --- [REMOVED] ลบ lblTotal ออกจาก Controls ---
            // ⭐️ [ADDED] เพิ่ม 3 Labels ใหม่เข้าไปใน Panel
            this.footerPanel.Controls.Add(this.lblGrandTotal);
            this.footerPanel.Controls.Add(this.lblVat);
            this.footerPanel.Controls.Add(this.lblSubTotal);
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            // ⭐️ [CHANGED] ปรับ Location.Y และ Size.Height (สูงขึ้นเป็น 100)
            this.footerPanel.Location = new System.Drawing.Point(0, 477);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1025, 100);
            this.footerPanel.TabIndex = 1;
            // 
            // btnCheckout
            // 
            this.btnCheckout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCheckout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnCheckout.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.btnCheckout.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnCheckout.BorderRadius = 15;
            this.btnCheckout.BorderSize = 0;
            this.btnCheckout.FlatAppearance.BorderSize = 0;
            this.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheckout.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Bold);
            this.btnCheckout.ForeColor = System.Drawing.Color.White;
            // ⭐️ [CHANGED] ปรับ Location.Y ให้อยู่กึ่งกลางแนวตั้ง ( (100 - 37) / 2 = 31.5 )
            this.btnCheckout.Location = new System.Drawing.Point(821, 31);
            this.btnCheckout.Margin = new System.Windows.Forms.Padding(10);
            this.btnCheckout.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnCheckout.Name = "btnCheckout";
            this.btnCheckout.Size = new System.Drawing.Size(128, 37);
            this.btnCheckout.TabIndex = 1;
            this.btnCheckout.Text = "ชำระเงิน";
            this.btnCheckout.TextColor = System.Drawing.Color.White;
            this.btnCheckout.UseVisualStyleBackColor = false;
            // 
            // --- [REMOVED] lblTotal (ถูกลบไปแล้ว) ---
            // 
            // 
            // ⭐️ [ADDED] ตั้งค่า lblSubTotal (ฟอนต์เล็ก)
            // 
            this.lblSubTotal.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblSubTotal.Location = new System.Drawing.Point(80, 10);
            this.lblSubTotal.Name = "lblSubTotal";
            this.lblSubTotal.Size = new System.Drawing.Size(450, 25);
            this.lblSubTotal.TabIndex = 2;
            this.lblSubTotal.Text = "ยอดก่อน VAT: 0.00 บาท";
            this.lblSubTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ⭐️ [ADDED] ตั้งค่า lblVat (ฟอนต์เล็ก)
            // 
            this.lblVat.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblVat.Location = new System.Drawing.Point(80, 35);
            this.lblVat.Name = "lblVat";
            this.lblVat.Size = new System.Drawing.Size(450, 25);
            this.lblVat.TabIndex = 3;
            this.lblVat.Text = "VAT (7%): 0.00 บาท";
            this.lblVat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ⭐️ [ADDED] ตั้งค่า lblGrandTotal (ฟอนต์ใหญ่ + ตัวหนา)
            // 
            this.lblGrandTotal.Font = new System.Drawing.Font("Kanit", 16F, System.Drawing.FontStyle.Bold);
            this.lblGrandTotal.ForeColor = System.Drawing.Color.Black;
            this.lblGrandTotal.Location = new System.Drawing.Point(80, 60);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(450, 30);
            this.lblGrandTotal.TabIndex = 4;
            this.lblGrandTotal.Text = "ยอดรวมสุทธิ: 0.00 บาท";
            this.lblGrandTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // CartDisplayControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.cartFlowPanel);
            this.Controls.Add(this.footerPanel);
            this.Name = "CartDisplayControl";
            this.Size = new System.Drawing.Size(1025, 577);
            this.footerPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel cartFlowPanel;
        private System.Windows.Forms.Panel footerPanel;
        // ⭐️ [REMOVED] ลบตัวแปร lblTotal
        // private System.Windows.Forms.Label lblTotal;
        private RoundedButton btnCheckout; // (เปลี่ยนเป็น RoundedButton)
        // ⭐️ [ADDED] เพิ่มตัวแปรของ 3 Labels ใหม่
        private System.Windows.Forms.Label lblSubTotal;
        private System.Windows.Forms.Label lblVat;
        private System.Windows.Forms.Label lblGrandTotal;
    }
}