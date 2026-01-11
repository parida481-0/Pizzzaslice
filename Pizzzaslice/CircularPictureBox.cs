// 🎯 [REPLACE] วางทับไฟล์ CircularPictureBox.cs (อีกครั้ง)
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Pizzzaslice.User
{
    [ToolboxItem(true)]
    public class CircularPictureBox : PictureBox
    {
        public CircularPictureBox()
        {
            this.BackColor = Color.Transparent;

        }

        [Category("Appearance")]
        [Description("The image displayed in the PictureBox.")]
        public new Image Image
        {
            get
            {
                return base.Image;
            }
            set
            {
                base.Image = value;
                this.Invalidate(); // สั่งให้วาดใหม่ทันทีที่รูปเปลี่ยน
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            Graphics g = pe.Graphics;

            // 1. ทำให้ขอบ "วงกลม" เนียน (อันเดิม)
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // 2. 🎯 [ADD] ทำให้ "รูปภาพ" ที่ถูกย่อ/ขยาย เนียน (อันใหม่)
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            // --- ส่วนที่เหลือเหมือนเดิม ---
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, this.Width - 1, this.Height - 1);

            g.SetClip(path);

            if (this.Parent != null)
            {
                using (var bgBrush = new SolidBrush(this.Parent.BackColor))
                {
                    g.FillRectangle(bgBrush, this.ClientRectangle);
                }
            }

            if (base.Image != null)
            {
                RectangleF drawRect = CalculateZoomRectangle(base.Image, this.ClientRectangle);
                g.DrawImage(base.Image, drawRect);
            }
        }

        private RectangleF CalculateZoomRectangle(Image img, Rectangle clientRect)
        {
            if (img == null) return clientRect; 

            float imgAspect = (float)img.Width / img.Height;
            float controlAspect = (float)clientRect.Width / clientRect.Height;

            float drawWidth = clientRect.Width;
            float drawHeight = clientRect.Height;
            float x = 0;
            float y = 0;

            if (imgAspect > controlAspect) // รูปกว้างกว่ากรอบ
            {
                drawHeight = clientRect.Height;
                drawWidth = drawHeight * imgAspect; 
                x = (clientRect.Width - drawWidth) / 2; 
                y = 0;
            }
            else 
            {

                drawWidth = clientRect.Width;
                drawHeight = drawWidth / imgAspect; 
                x = 0;
                y = (clientRect.Height - drawHeight) / 2; 
            }

            return new RectangleF(x, y, drawWidth, drawHeight);
        }


        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.Invalidate();
        }
    }
}