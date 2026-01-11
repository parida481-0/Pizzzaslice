using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.ComponentModel;

namespace Pizzzaslice.Controls
{
    public class CircularLabel : Label
    {
        [Category("Appearance")]
        [Description("The background color of the circle shape.")]
        public Color CircleColor { get; set; } = Color.Red;

        public CircularLabel()
        {
            this.DoubleBuffered = true;
            this.AutoSize = false;
            this.TextAlign = ContentAlignment.MiddleCenter;
            this.BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (SolidBrush brush = new SolidBrush(this.CircleColor))
            {
                e.Graphics.FillEllipse(brush, this.ClientRectangle);
            }

            TextRenderer.DrawText(e.Graphics, this.Text, this.Font, this.ClientRectangle, this.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordEllipsis);
        }
    }
}