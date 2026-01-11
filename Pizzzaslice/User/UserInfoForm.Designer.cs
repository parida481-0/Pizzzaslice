// 🎯 [REPLACE] วางทับไฟล์ UserInfoForm.Designer.cs
namespace Pizzzaslice.User
{
    partial class UserInfoForm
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblEmailHeader = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();
            // ✨ [FIXED] เปลี่ยน Type
            this.pictureBoxUserIcon = new Pizzzaslice.User.CircularPictureBox();
            this.panelPersonalInfo = new System.Windows.Forms.Panel();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.labelAddress = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.labelEmail = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.labelLastName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.labelFirstName = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.labelPersonalInfoTitle = new System.Windows.Forms.Label();
            this.panelSecurity = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.labelPassword = new System.Windows.Forms.Label();
            this.labelSecurityTitle = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabInfo = new System.Windows.Forms.TabPage();
            this.panelProfilePic = new System.Windows.Forms.Panel();
            this.btnChangePic = new System.Windows.Forms.Button();
            // ✨ [FIXED] เปลี่ยน Type
            this.picPreview = new Pizzzaslice.User.CircularPictureBox();
            this.labelProfilePicTitle = new System.Windows.Forms.Label();
            this.tabHistory = new System.Windows.Forms.TabPage();
            this.flowLayoutPanelHistory = new System.Windows.Forms.FlowLayoutPanel();
            this.panelHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxUserIcon)).BeginInit();
            this.panelPersonalInfo.SuspendLayout();
            this.panelSecurity.SuspendLayout();
            this.panel1.SuspendLayout();
            this.tabControlMain.SuspendLayout();
            this.tabInfo.SuspendLayout();
            this.panelProfilePic.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.tabHistory.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panelHeader.Controls.Add(this.lblEmailHeader);
            this.panelHeader.Controls.Add(this.lblFullName);
            this.panelHeader.Controls.Add(this.pictureBoxUserIcon);
            this.panelHeader.Location = new System.Drawing.Point(34, 28);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(892, 115);
            this.panelHeader.TabIndex = 0;
            // 
            // lblEmailHeader
            // 
            this.lblEmailHeader.AutoSize = true;
            this.lblEmailHeader.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lblEmailHeader.Location = new System.Drawing.Point(120, 65);
            this.lblEmailHeader.Name = "lblEmailHeader";
            this.lblEmailHeader.Size = new System.Drawing.Size(190, 25);
            this.lblEmailHeader.TabIndex = 2;
            this.lblEmailHeader.Text = "somchai@pizzaslice.com";
            // 
            // lblFullName
            // 
            this.lblFullName.AutoSize = true;
            this.lblFullName.Font = new System.Drawing.Font("Kanit", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(42)))), ((int)(((byte)(42)))));
            this.lblFullName.Location = new System.Drawing.Point(116, 22);
            this.lblFullName.Name = "lblFullName";
            this.lblFullName.Size = new System.Drawing.Size(147, 43);
            this.lblFullName.TabIndex = 1;
            this.lblFullName.Text = "สมชาย ใจดี";
            // 
            // pictureBoxUserIcon
            // 
            // ✨ [FIXED] นี่คือบรรทัดที่เปลี่ยน
            // this.pictureBoxUserIcon = new Pizzzaslice.User.CircularPictureBox();
            this.pictureBoxUserIcon.Cursor = System.Windows.Forms.Cursors.Default;
            this.pictureBoxUserIcon.Image = global::Pizzzaslice.Properties.Resources.user;
            this.pictureBoxUserIcon.Location = new System.Drawing.Point(28, 22);
            this.pictureBoxUserIcon.Name = "pictureBoxUserIcon";
            this.pictureBoxUserIcon.Size = new System.Drawing.Size(70, 70);
            this.pictureBoxUserIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxUserIcon.TabIndex = 0;
            this.pictureBoxUserIcon.TabStop = false;
            this.pictureBoxUserIcon.Click += new System.EventHandler(this.pictureBoxUserIcon_Click);
            // 
            // panelPersonalInfo
            // 
            this.panelPersonalInfo.BackColor = System.Drawing.Color.White;
            this.panelPersonalInfo.Controls.Add(this.txtAddress);
            this.panelPersonalInfo.Controls.Add(this.labelAddress);
            this.panelPersonalInfo.Controls.Add(this.txtEmail);
            this.panelPersonalInfo.Controls.Add(this.labelEmail);
            this.panelPersonalInfo.Controls.Add(this.txtLastName);
            this.panelPersonalInfo.Controls.Add(this.labelLastName);
            this.panelPersonalInfo.Controls.Add(this.txtFirstName);
            this.panelPersonalInfo.Controls.Add(this.labelFirstName);
            this.panelPersonalInfo.Controls.Add(this.btnEdit);
            this.panelPersonalInfo.Controls.Add(this.labelPersonalInfoTitle);
            this.panelPersonalInfo.Location = new System.Drawing.Point(15, 17);
            this.panelPersonalInfo.Name = "panelPersonalInfo";
            this.panelPersonalInfo.Size = new System.Drawing.Size(430, 415);
            this.panelPersonalInfo.TabIndex = 1;
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(54, 308);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ReadOnly = true;
            this.txtAddress.Size = new System.Drawing.Size(325, 74);
            this.txtAddress.TabIndex = 10;
            this.txtAddress.Text = "123 ถนนสุขุมวิท แขวงคลองเตย เขตคลองเตย กรุงเทพมหานคร 10110";
            // 
            // labelAddress
            // 
            this.labelAddress.AutoSize = true;
            this.labelAddress.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelAddress.ForeColor = System.Drawing.Color.Gray;
            this.labelAddress.Location = new System.Drawing.Point(49, 280);
            this.labelAddress.Name = "labelAddress";
            this.labelAddress.Size = new System.Drawing.Size(41, 25);
            this.labelAddress.TabIndex = 9;
            this.labelAddress.Text = "ที่อยู่";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.White;
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(54, 237);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.ReadOnly = true;
            this.txtEmail.Size = new System.Drawing.Size(325, 24);
            this.txtEmail.TabIndex = 8;
            this.txtEmail.Text = "somchai@pizzaslice.com";
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmail.ForeColor = System.Drawing.Color.Gray;
            this.labelEmail.Location = new System.Drawing.Point(49, 209);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(46, 25);
            this.labelEmail.TabIndex = 7;
            this.labelEmail.Text = "อีเมล";
            // 
            // txtLastName
            // 
            this.txtLastName.BackColor = System.Drawing.Color.White;
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtLastName.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastName.Location = new System.Drawing.Point(54, 166);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.ReadOnly = true;
            this.txtLastName.Size = new System.Drawing.Size(325, 24);
            this.txtLastName.TabIndex = 6;
            this.txtLastName.Text = "ใจดี";
            // 
            // labelLastName
            // 
            this.labelLastName.AutoSize = true;
            this.labelLastName.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLastName.ForeColor = System.Drawing.Color.Gray;
            this.labelLastName.Location = new System.Drawing.Point(49, 138);
            this.labelLastName.Name = "labelLastName";
            this.labelLastName.Size = new System.Drawing.Size(69, 25);
            this.labelLastName.TabIndex = 5;
            this.labelLastName.Text = "นามสกุล";
            // 
            // txtFirstName
            // 
            this.txtFirstName.BackColor = System.Drawing.Color.White;
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFirstName.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFirstName.Location = new System.Drawing.Point(54, 100);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.ReadOnly = true;
            this.txtFirstName.Size = new System.Drawing.Size(325, 24);
            this.txtFirstName.TabIndex = 4;
            this.txtFirstName.Text = "สมชาย";
            // 
            // labelFirstName
            // 
            this.labelFirstName.AutoSize = true;
            this.labelFirstName.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFirstName.ForeColor = System.Drawing.Color.Gray;
            this.labelFirstName.Location = new System.Drawing.Point(49, 72);
            this.labelFirstName.Name = "labelFirstName";
            this.labelFirstName.Size = new System.Drawing.Size(30, 25);
            this.labelFirstName.TabIndex = 3;
            this.labelFirstName.Text = "ชื่อ";
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnEdit.FlatAppearance.BorderSize = 0;
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Kanit Medium", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(327, 22);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(83, 30);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "แก้ไข";
            this.btnEdit.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btnEdit.UseVisualStyleBackColor = false;
            // 
            // labelPersonalInfoTitle
            // 
            this.labelPersonalInfoTitle.AutoSize = true;
            this.labelPersonalInfoTitle.Font = new System.Drawing.Font("Kanit Medium", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPersonalInfoTitle.Location = new System.Drawing.Point(23, 22);
            this.labelPersonalInfoTitle.Name = "labelPersonalInfoTitle";
            this.labelPersonalInfoTitle.Size = new System.Drawing.Size(122, 30);
            this.labelPersonalInfoTitle.TabIndex = 0;
            this.labelPersonalInfoTitle.Text = "ข้อมูลส่วนตัว";
            // 
            // panelSecurity
            // 
            this.panelSecurity.BackColor = System.Drawing.Color.White;
            this.panelSecurity.Controls.Add(this.panel1);
            this.panelSecurity.Controls.Add(this.labelSecurityTitle);
            this.panelSecurity.Location = new System.Drawing.Point(461, 262);
            this.panelSecurity.Name = "panelSecurity";
            this.panelSecurity.Size = new System.Drawing.Size(410, 170);
            this.panelSecurity.TabIndex = 2;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnChangePassword);
            this.panel1.Controls.Add(this.txtPassword);
            this.panel1.Controls.Add(this.labelPassword);
            this.panel1.Location = new System.Drawing.Point(28, 76);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(358, 71);
            this.panel1.TabIndex = 2;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.BackColor = System.Drawing.Color.Gainsboro;
            this.btnChangePassword.FlatAppearance.BorderSize = 0;
            this.btnChangePassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePassword.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePassword.ForeColor = System.Drawing.Color.Black;
            this.btnChangePassword.Location = new System.Drawing.Point(256, 18);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(86, 35);
            this.btnChangePassword.TabIndex = 11;
            this.btnChangePassword.Text = "เปลี่ยน";
            this.btnChangePassword.UseVisualStyleBackColor = false;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.White;
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Kanit", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassword.Location = new System.Drawing.Point(19, 29);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '*';
            this.txtPassword.ReadOnly = true;
            this.txtPassword.Size = new System.Drawing.Size(231, 23);
            this.txtPassword.TabIndex = 12;
            this.txtPassword.Text = "12345678";
            // 
            // labelPassword
            // 
            this.labelPassword.AutoSize = true;
            this.labelPassword.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPassword.ForeColor = System.Drawing.Color.Gray;
            this.labelPassword.Location = new System.Drawing.Point(14, 1);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new System.Drawing.Size(67, 25);
            this.labelPassword.TabIndex = 11;
            this.labelPassword.Text = "รหัสผ่าน";
            // 
            // labelSecurityTitle
            // 
            this.labelSecurityTitle.AutoSize = true;
            this.labelSecurityTitle.Font = new System.Drawing.Font("Kanit", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelSecurityTitle.Location = new System.Drawing.Point(23, 22);
            this.labelSecurityTitle.Name = "labelSecurityTitle";
            this.labelSecurityTitle.Size = new System.Drawing.Size(129, 30);
            this.labelSecurityTitle.TabIndex = 1;
            this.labelSecurityTitle.Text = "ความปลอดภัย";
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(776, 645);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(150, 40);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "ออกจากระบบ";
            this.btnLogout.UseVisualStyleBackColor = false;
            // 
            // tabControlMain
            // 
            this.tabControlMain.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlMain.Controls.Add(this.tabInfo);
            this.tabControlMain.Controls.Add(this.tabHistory);
            this.tabControlMain.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControlMain.Location = new System.Drawing.Point(34, 163);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(892, 476);
            this.tabControlMain.TabIndex = 4;
            // 
            // tabInfo
            // 
            this.tabInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.tabInfo.Controls.Add(this.panelProfilePic);
            this.tabInfo.Controls.Add(this.panelPersonalInfo);
            this.tabInfo.Controls.Add(this.panelSecurity);
            this.tabInfo.Location = new System.Drawing.Point(4, 34);
            this.tabInfo.Name = "tabInfo";
            this.tabInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tabInfo.Size = new System.Drawing.Size(884, 438);
            this.tabInfo.TabIndex = 0;
            this.tabInfo.Text = "ข้อมูลส่วนตัวและความปลอดภัย";
            // 
            // panelProfilePic
            // 
            this.panelProfilePic.BackColor = System.Drawing.Color.White;
            this.panelProfilePic.Controls.Add(this.btnChangePic);
            this.panelProfilePic.Controls.Add(this.picPreview);
            this.panelProfilePic.Controls.Add(this.labelProfilePicTitle);
            this.panelProfilePic.Location = new System.Drawing.Point(461, 17);
            this.panelProfilePic.Name = "panelProfilePic";
            this.panelProfilePic.Size = new System.Drawing.Size(410, 230);
            this.panelProfilePic.TabIndex = 3;
            // 
            // btnChangePic
            // 
            this.btnChangePic.BackColor = System.Drawing.Color.Gainsboro;
            this.btnChangePic.FlatAppearance.BorderSize = 0;
            this.btnChangePic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnChangePic.Font = new System.Drawing.Font("Kanit", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChangePic.ForeColor = System.Drawing.Color.Black;
            this.btnChangePic.Location = new System.Drawing.Point(140, 180);
            this.btnChangePic.Name = "btnChangePic";
            this.btnChangePic.Size = new System.Drawing.Size(130, 35);
            this.btnChangePic.TabIndex = 13;
            this.btnChangePic.Text = "เปลี่ยนรูป";
            this.btnChangePic.UseVisualStyleBackColor = false;
            this.btnChangePic.Click += new System.EventHandler(this.btnChangePic_Click);
            // 
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPreview.Image = global::Pizzzaslice.Properties.Resources.user;
            this.picPreview.Location = new System.Drawing.Point(155, 70);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(100, 100);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 2;
            this.picPreview.TabStop = false;
            // 
            // labelProfilePicTitle
            // 
            this.labelProfilePicTitle.AutoSize = true;
            this.labelProfilePicTitle.Font = new System.Drawing.Font("Kanit", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProfilePicTitle.Location = new System.Drawing.Point(23, 22);
            this.labelProfilePicTitle.Name = "labelProfilePicTitle";
            this.labelProfilePicTitle.Size = new System.Drawing.Size(109, 30);
            this.labelProfilePicTitle.TabIndex = 1;
            this.labelProfilePicTitle.Text = "รูปโปรไฟล์";
            // 
            // tabHistory
            // 
            this.tabHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.tabHistory.Controls.Add(this.flowLayoutPanelHistory);
            this.tabHistory.Location = new System.Drawing.Point(4, 34);
            this.tabHistory.Name = "tabHistory";
            this.tabHistory.Padding = new System.Windows.Forms.Padding(3);
            this.tabHistory.Size = new System.Drawing.Size(884, 438);
            this.tabHistory.TabIndex = 1;
            this.tabHistory.Text = "ประวัติการสั่งซื้อ";
            // 
            // flowLayoutPanelHistory
            // 
            this.flowLayoutPanelHistory.AutoScroll = true;
            this.flowLayoutPanelHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelHistory.Location = new System.Drawing.Point(3, 3);
            this.flowLayoutPanelHistory.Name = "flowLayoutPanelHistory";
            this.flowLayoutPanelHistory.Padding = new System.Windows.Forms.Padding(10);
            this.flowLayoutPanelHistory.Size = new System.Drawing.Size(878, 432);
            this.flowLayoutPanelHistory.TabIndex = 0;
            // 
            // UserInfoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(960, 697);
            this.Controls.Add(this.tabControlMain);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Kanit", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(976, 736);
            this.Name = "UserInfoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ข้อมูลผู้ใช้งาน";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxUserIcon)).EndInit();
            this.panelPersonalInfo.ResumeLayout(false);
            this.panelPersonalInfo.PerformLayout();
            this.panelSecurity.ResumeLayout(false);
            this.panelSecurity.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControlMain.ResumeLayout(false);
            this.tabInfo.ResumeLayout(false);
            this.panelProfilePic.ResumeLayout(false);
            this.panelProfilePic.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.tabHistory.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblFullName;
        // ✨ [FIXED] เปลี่ยน Type
        private CircularPictureBox pictureBoxUserIcon;
        private System.Windows.Forms.Label lblEmailHeader;
        private System.Windows.Forms.Panel panelPersonalInfo;
        private System.Windows.Forms.Label labelPersonalInfoTitle;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Label labelFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label labelLastName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label labelAddress;
        private System.Windows.Forms.Panel panelSecurity;
        private System.Windows.Forms.Label labelSecurityTitle;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabInfo;
        private System.Windows.Forms.TabPage tabHistory;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelHistory;

        private System.Windows.Forms.Panel panelProfilePic;
        private System.Windows.Forms.Label labelProfilePicTitle;
        // ✨ [FIXED] เปลี่ยน Type
        private CircularPictureBox picPreview;
        private System.Windows.Forms.Button btnChangePic;
    }
}