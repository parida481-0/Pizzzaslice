// 🎯 [REPLACE] คัดลอกโค้ดทั้งหมดนี้ไปวางทับไฟล์ MenuDisplayControl.Designer.cs (ฉบับแก้ไขสมบูรณ์)
namespace Pizzzaslice.Ordering
{
    partial class MenuDisplayControl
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

        #region Component Designer generated code
        private void InitializeComponent()
        {
            this.itemFlowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // itemFlowPanel
            // 
            this.itemFlowPanel.AutoScroll = true;
            this.itemFlowPanel.BackColor = System.Drawing.SystemColors.Control;
            this.itemFlowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.itemFlowPanel.Location = new System.Drawing.Point(0, 0);
            this.itemFlowPanel.Name = "itemFlowPanel";
            // 
            //
            this.itemFlowPanel.Padding = new System.Windows.Forms.Padding(40, 20, 20, 120);
            this.itemFlowPanel.TabIndex = 0;
            // 
            // MenuDisplayControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.Controls.Add(this.itemFlowPanel);
            this.Name = "MenuDisplayControl";
            this.Size = new System.Drawing.Size(1280, 720); // บรรทัดนี้ไม่มีผลแล้วเพราะเราใช้ Dock=Fill
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.FlowLayoutPanel itemFlowPanel;
    }
}