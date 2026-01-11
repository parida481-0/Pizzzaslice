using System.Windows.Forms;

namespace Pizzzaslice.Controls // <-- สำคัญมาก ต้องตรงกับ namespace ของคุณ
{
    public class DoubleBufferedFlowLayoutPanel : FlowLayoutPanel
    {
        public DoubleBufferedFlowLayoutPanel()
        {
            this.DoubleBuffered = true;
        }
    }
}