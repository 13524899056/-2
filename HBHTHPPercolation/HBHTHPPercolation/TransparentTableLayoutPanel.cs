using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HBHTHPPercolation
{
    public class TransparentTableLayoutPanel : TableLayoutPanel
    {
        public TransparentTableLayoutPanel()
        {
            // 1. 设置背景色为透明
            this.BackColor = Color.Transparent;

            // 2. 开启双缓冲（防止透明导致的闪烁）
            // 因为 DoubleBuffered 是 protected 属性，需要用反射修改
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(this, true, null);
        }

        // 3. 重写背景绘制方法，让它“什么都不画”
        // 这样底层的图片或控件就能直接透过来
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // 留空，不调用 base.OnPaintBackground(e);
            // 如果你想保留单元格边框，可以在这里手动绘制，否则就是完全空白
        }
    }
}
