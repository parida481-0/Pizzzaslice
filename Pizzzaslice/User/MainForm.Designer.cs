// 🎯 [REPLACE] วางทับไฟล์ MainForm.Designer.cs
using System;
using Pizzzaslice.Controls;
namespace Pizzzaslice.User
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.headerPanel = new System.Windows.Forms.Panel();
            this.ContactPictureBox = new System.Windows.Forms.PictureBox();
            this.cartCountLabel = new Pizzzaslice.Controls.CircularLabel();
            this.btnBack = new Pizzzaslice.Controls.RoundedButton();
            this.UserPictureBox = new Pizzzaslice.User.CircularPictureBox();
            this.cartPictureBox = new System.Windows.Forms.PictureBox();
            this.logoPictureBox = new System.Windows.Forms.PictureBox();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.menuContainerPanel = new System.Windows.Forms.Panel();
            this.btnDrinks = new System.Windows.Forms.Button();
            this.btnSalad = new System.Windows.Forms.Button();
            this.btnAppetizer = new System.Windows.Forms.Button();
            this.btnPizza = new System.Windows.Forms.Button();
            this.AllMenu = new System.Windows.Forms.Label();
            this.picBanner = new System.Windows.Forms.PictureBox();
            this.headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ContactPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UserPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cartPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).BeginInit();
            this.contentPanel.SuspendLayout();
            this.menuContainerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.headerPanel.Controls.Add(this.ContactPictureBox);
            this.headerPanel.Controls.Add(this.cartCountLabel);
            this.headerPanel.Controls.Add(this.btnBack);
            this.headerPanel.Controls.Add(this.UserPictureBox);
            this.headerPanel.Controls.Add(this.cartPictureBox);
            this.headerPanel.Controls.Add(this.logoPictureBox);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1264, 80);
            this.headerPanel.TabIndex = 1;
            // 
            // ContactPictureBox
            // 
            this.ContactPictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ContactPictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.ContactPictureBox.Image = global::Pizzzaslice.Properties.Resources.info2;
            this.ContactPictureBox.Location = new System.Drawing.Point(1206, 24);
            this.ContactPictureBox.Name = "ContactPictureBox";
            this.ContactPictureBox.Size = new System.Drawing.Size(32, 32);
            this.ContactPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.ContactPictureBox.TabIndex = 17;
            this.ContactPictureBox.TabStop = false;
            this.ContactPictureBox.Click += new System.EventHandler(this.InfopictureBox_Click);
            // 
            // cartCountLabel
            // 
            this.cartCountLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cartCountLabel.BackColor = System.Drawing.Color.Transparent;
            this.cartCountLabel.CircleColor = System.Drawing.Color.Red;
            this.cartCountLabel.Font = new System.Drawing.Font("Kanit Medium", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cartCountLabel.ForeColor = System.Drawing.Color.White;
            this.cartCountLabel.Location = new System.Drawing.Point(1173, 5);
            this.cartCountLabel.Name = "cartCountLabel";
            this.cartCountLabel.Size = new System.Drawing.Size(25, 25);
            this.cartCountLabel.TabIndex = 16;
            this.cartCountLabel.Text = "0";
            this.cartCountLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cartCountLabel.Visible = false;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.SystemColors.Control;
            this.btnBack.BackgroundColor = System.Drawing.SystemColors.Control;
            this.btnBack.BorderColor = System.Drawing.Color.PaleVioletRed;
            this.btnBack.BorderRadius = 15;
            this.btnBack.BorderSize = 0;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Kanit Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBack.Location = new System.Drawing.Point(189, 24);
            this.btnBack.MouseOverBackColor = System.Drawing.Color.LightGray;
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(110, 31);
            this.btnBack.TabIndex = 6;
            this.btnBack.Text = "⬅️ ย้อนกลับ";
            this.btnBack.TextColor = System.Drawing.SystemColors.ControlText;
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Visible = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // UserPictureBox
            // 
            this.UserPictureBox.BackColor = System.Drawing.Color.Transparent;
            this.UserPictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.UserPictureBox.Image = global::Pizzzaslice.Properties.Resources.user;
            this.UserPictureBox.Location = new System.Drawing.Point(115, 15);
            this.UserPictureBox.Name = "UserPictureBox";
            this.UserPictureBox.Size = new System.Drawing.Size(55, 55);
            this.UserPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.UserPictureBox.TabIndex = 15;
            this.UserPictureBox.TabStop = false;
            this.UserPictureBox.Click += new System.EventHandler(this.UserPictureBox_Click);
            // 
            // cartPictureBox
            // 
            this.cartPictureBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cartPictureBox.Image = global::Pizzzaslice.Properties.Resources.carthead;
            this.cartPictureBox.Location = new System.Drawing.Point(1135, 17);
            this.cartPictureBox.Name = "cartPictureBox";
            this.cartPictureBox.Size = new System.Drawing.Size(49, 48);
            this.cartPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.cartPictureBox.TabIndex = 14;
            this.cartPictureBox.TabStop = false;
            // 
            // logoPictureBox
            // 
            this.logoPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("logoPictureBox.Image")));
            this.logoPictureBox.Location = new System.Drawing.Point(22, 1);
            this.logoPictureBox.Name = "logoPictureBox";
            this.logoPictureBox.Size = new System.Drawing.Size(87, 75);
            this.logoPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoPictureBox.TabIndex = 13;
            this.logoPictureBox.TabStop = false;
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.Transparent;
            this.contentPanel.Controls.Add(this.menuContainerPanel);
            this.contentPanel.Controls.Add(this.picBanner);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 80);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1264, 601);
            this.contentPanel.TabIndex = 2;
            // 
            // menuContainerPanel
            // 
            this.menuContainerPanel.BackColor = System.Drawing.Color.Transparent;
            this.menuContainerPanel.Controls.Add(this.btnDrinks);
            this.menuContainerPanel.Controls.Add(this.btnSalad);
            this.menuContainerPanel.Controls.Add(this.btnAppetizer);
            this.menuContainerPanel.Controls.Add(this.btnPizza);
            this.menuContainerPanel.Controls.Add(this.AllMenu);
            this.menuContainerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menuContainerPanel.Font = new System.Drawing.Font("Kanit", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuContainerPanel.Location = new System.Drawing.Point(0, 240);
            this.menuContainerPanel.Name = "menuContainerPanel";
            this.menuContainerPanel.Size = new System.Drawing.Size(1264, 361);
            this.menuContainerPanel.TabIndex = 6;
            // 
            // btnDrinks
            // 
            this.btnDrinks.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDrinks.BackColor = System.Drawing.SystemColors.Window;
            this.btnDrinks.Font = new System.Drawing.Font("Kanit", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDrinks.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDrinks.Image = global::Pizzzaslice.Properties.Resources.drink;
            this.btnDrinks.Location = new System.Drawing.Point(902, 90);
            this.btnDrinks.Name = "btnDrinks";
            this.btnDrinks.Size = new System.Drawing.Size(165, 182);
            this.btnDrinks.TabIndex = 5;
            this.btnDrinks.Text = "เครื่องดื่ม";
            this.btnDrinks.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnDrinks.UseVisualStyleBackColor = false;
            this.btnDrinks.Click += new System.EventHandler(this.btnDrinks_Click);
            // 
            // btnSalad
            // 
            this.btnSalad.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSalad.BackColor = System.Drawing.SystemColors.Window;
            this.btnSalad.Font = new System.Drawing.Font("Kanit", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSalad.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnSalad.Image = global::Pizzzaslice.Properties.Resources.salad;
            this.btnSalad.Location = new System.Drawing.Point(665, 90);
            this.btnSalad.Name = "btnSalad";
            this.btnSalad.Size = new System.Drawing.Size(165, 182);
            this.btnSalad.TabIndex = 4;
            this.btnSalad.Text = "สลัด";
            this.btnSalad.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnSalad.UseVisualStyleBackColor = false;
            this.btnSalad.Click += new System.EventHandler(this.btnSalad_Click);
            // 
            // btnAppetizer
            // 
            this.btnAppetizer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAppetizer.BackColor = System.Drawing.SystemColors.Window;
            this.btnAppetizer.Font = new System.Drawing.Font("Kanit", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAppetizer.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAppetizer.Image = global::Pizzzaslice.Properties.Resources.appeti;
            this.btnAppetizer.Location = new System.Drawing.Point(425, 90);
            this.btnAppetizer.Name = "btnAppetizer";
            this.btnAppetizer.Size = new System.Drawing.Size(165, 182);
            this.btnAppetizer.TabIndex = 3;
            this.btnAppetizer.Text = "อาหารทานเล่น";
            this.btnAppetizer.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnAppetizer.UseVisualStyleBackColor = false;
            this.btnAppetizer.Click += new System.EventHandler(this.btnAppetizer_Click);
            // 
            // btnPizza
            // 
            this.btnPizza.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPizza.BackColor = System.Drawing.SystemColors.Window;
            this.btnPizza.Font = new System.Drawing.Font("Kanit", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPizza.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnPizza.Image = global::Pizzzaslice.Properties.Resources.pizza;
            this.btnPizza.Location = new System.Drawing.Point(190, 90);
            this.btnPizza.Name = "btnPizza";
            this.btnPizza.Size = new System.Drawing.Size(165, 182);
            this.btnPizza.TabIndex = 2;
            this.btnPizza.Text = "พิซซ่า";
            this.btnPizza.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnPizza.UseVisualStyleBackColor = false;
            this.btnPizza.Click += new System.EventHandler(this.btnPizza_Click);
            // 
            // AllMenu
            // 
            this.AllMenu.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.AllMenu.AutoSize = true;
            this.AllMenu.BackColor = System.Drawing.Color.Transparent;
            this.AllMenu.Font = new System.Drawing.Font("Kanit Medium", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AllMenu.Location = new System.Drawing.Point(107, 32);
            this.AllMenu.Name = "AllMenu";
            this.AllMenu.Size = new System.Drawing.Size(197, 43);
            this.AllMenu.TabIndex = 1;
            this.AllMenu.Text = "หมวดหมู่อาหาร";
            // 
            // picBanner
            // 
            this.picBanner.BackColor = System.Drawing.Color.Transparent;
            this.picBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.picBanner.Location = new System.Drawing.Point(0, 0);
            this.picBanner.Name = "picBanner";
            this.picBanner.Size = new System.Drawing.Size(1264, 240);
            this.picBanner.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picBanner.TabIndex = 0;
            this.picBanner.TabStop = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.headerPanel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PIZZA SLICE";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ContactPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UserPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cartPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.logoPictureBox)).EndInit();
            this.contentPanel.ResumeLayout(false);
            this.menuContainerPanel.ResumeLayout(false);
            this.menuContainerPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBanner)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.PictureBox logoPictureBox;
        private System.Windows.Forms.PictureBox cartPictureBox;
        private System.Windows.Forms.PictureBox picBanner;
        private System.Windows.Forms.Label AllMenu;
        private System.Windows.Forms.Button btnAppetizer;
        private System.Windows.Forms.Button btnPizza;
        private System.Windows.Forms.Button btnDrinks;
        private System.Windows.Forms.Button btnSalad;
        // ✨ [FIXED] เปลี่ยน Type ของ UserPictureBox
        private CircularPictureBox UserPictureBox;
        private System.Windows.Forms.Panel menuContainerPanel;
        private RoundedButton btnBack;
        private System.Windows.Forms.PictureBox ContactPictureBox;
        private CircularLabel cartCountLabel;
    }
}