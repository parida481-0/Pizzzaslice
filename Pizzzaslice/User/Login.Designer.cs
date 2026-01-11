// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ Login.Designer.cs
namespace Pizzzaslice.User
{
    partial class Login
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // FIX: Add declaration for picLog
        private System.Windows.Forms.PictureBox picLog;

        // ✨ [ADD] ประกาศตัวแปรสำหรับ PictureBox รูปตา
        private System.Windows.Forms.PictureBox picEye;


        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtEmailLog = new System.Windows.Forms.TextBox();
            this.txtPassLog = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.btnToRegis = new System.Windows.Forms.Button();
            this.picicon = new System.Windows.Forms.PictureBox();
            this.pichead = new System.Windows.Forms.PictureBox();
            this.picLog = new System.Windows.Forms.PictureBox();
            this.picEye = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picicon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pichead)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLog)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEye)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Kanit", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(143, 117);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(477, 190);
            this.label1.TabIndex = 3;
            this.label1.Text = "ร้าน PIZZA SLICE\r\nยินดีต้อนรับ !\r\n";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Kanit Medium", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(153, 316);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 43);
            this.label2.TabIndex = 4;
            this.label2.Text = "Email";
            // 
            // txtEmailLog
            // 
            this.txtEmailLog.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.txtEmailLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmailLog.Font = new System.Drawing.Font("Kanit Medium", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailLog.Location = new System.Drawing.Point(160, 372);
            this.txtEmailLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEmailLog.Name = "txtEmailLog";
            this.txtEmailLog.Size = new System.Drawing.Size(587, 40);
            this.txtEmailLog.TabIndex = 5;
            // 
            // txtPassLog
            // 
            this.txtPassLog.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.txtPassLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassLog.Font = new System.Drawing.Font("Kanit Medium", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPassLog.Location = new System.Drawing.Point(160, 486);
            this.txtPassLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtPassLog.Name = "txtPassLog";
            this.txtPassLog.Size = new System.Drawing.Size(587, 40);
            this.txtPassLog.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Kanit Medium", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(153, 433);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(141, 43);
            this.label3.TabIndex = 6;
            this.label3.Text = "Password";
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnLogin.Font = new System.Drawing.Font("Kanit", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogin.Location = new System.Drawing.Point(160, 586);
            this.btnLogin.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(587, 63);
            this.btnLogin.TabIndex = 8;
            this.btnLogin.Text = "Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // btnToRegis
            // 
            this.btnToRegis.BackColor = System.Drawing.Color.DarkGray;
            this.btnToRegis.Font = new System.Drawing.Font("Kanit", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToRegis.Location = new System.Drawing.Point(160, 674);
            this.btnToRegis.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnToRegis.Name = "btnToRegis";
            this.btnToRegis.Size = new System.Drawing.Size(587, 63);
            this.btnToRegis.TabIndex = 9;
            this.btnToRegis.Text = "Register";
            this.btnToRegis.UseVisualStyleBackColor = false;
            this.btnToRegis.Click += new System.EventHandler(this.btnToRegis_Click);
            // 
            // picicon
            // 
            this.picicon.Image = ((System.Drawing.Image)(resources.GetObject("picicon.Image")));
            this.picicon.Location = new System.Drawing.Point(38, 13);
            this.picicon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picicon.Name = "picicon";
            this.picicon.Size = new System.Drawing.Size(85, 73);
            this.picicon.TabIndex = 2;
            this.picicon.TabStop = false;
            // 
            // pichead
            // 
            this.pichead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.pichead.Location = new System.Drawing.Point(-5, 1);
            this.pichead.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pichead.Name = "pichead";
            this.pichead.Size = new System.Drawing.Size(1689, 92);
            this.pichead.TabIndex = 1;
            this.pichead.TabStop = false;
            // 
            // picLog
            // 
            this.picLog.Image = global::Pizzzaslice.Properties.Resources.pizzaLog;
            this.picLog.Location = new System.Drawing.Point(1013, 117);
            this.picLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picLog.Name = "picLog";
            this.picLog.Size = new System.Drawing.Size(507, 702);
            this.picLog.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLog.TabIndex = 0;
            this.picLog.TabStop = false;
            // 
            // picEye
            // 
            this.picEye.BackColor = System.Drawing.Color.Silver;
            this.picEye.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picEye.Image = global::Pizzzaslice.Properties.Resources.eye_closed;
            this.picEye.Location = new System.Drawing.Point(704, 490);
            this.picEye.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.picEye.Name = "picEye";
            this.picEye.Size = new System.Drawing.Size(35, 32);
            this.picEye.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEye.TabIndex = 10;
            this.picEye.TabStop = false;
            this.picEye.Click += new System.EventHandler(this.picEye_Click);
            // 
            // Login
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.BackgroundImage = global::Pizzzaslice.Properties.Resources.background3;
            this.ClientSize = new System.Drawing.Size(1685, 838);
            this.Controls.Add(this.picEye);
            this.Controls.Add(this.btnToRegis);
            this.Controls.Add(this.btnLogin);
            this.Controls.Add(this.txtPassLog);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtEmailLog);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.picicon);
            this.Controls.Add(this.pichead);
            this.Controls.Add(this.picLog);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "Login";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            ((System.ComponentModel.ISupportInitialize)(this.picicon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pichead)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLog)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picEye)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pichead;
        private System.Windows.Forms.PictureBox picicon;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtEmailLog;
        private System.Windows.Forms.TextBox txtPassLog;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnToRegis;
    }
}