using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Drawing.Drawing2D;

namespace DVLD.Styles
{

    public static class clsStyles
    {

        [DllImport("dwmapi.dll")]
        private static extern int DwmEnableBlurBehindWindow(IntPtr hWnd, ref DWM_BLURBEHIND pBlurBehind);

        [StructLayout(LayoutKind.Sequential)]
        public struct DWM_BLURBEHIND
        {
            public int dwFlags;
            public bool fEnable;
            public IntPtr hRgnBlur;
            public bool fTransitionOnMaximized;
        }

        private const int DWM_BB_ENABLE = 0x1;

        public static void ApplyBlurRounded(Panel panel, int alpha = 100, int radius = 20)
        {
            // 🔹 شفاف + لون خفيف
            panel.BackColor = Color.FromArgb(alpha, Color.Black);

            // 🔹 بلور (Windows API)
            if (Environment.OSVersion.Version.Major >= 6)
            {
                DWM_BLURBEHIND bb = new DWM_BLURBEHIND();
                bb.dwFlags = DWM_BB_ENABLE;
                bb.fEnable = true;
                bb.hRgnBlur = IntPtr.Zero;
                DwmEnableBlurBehindWindow(panel.Handle, ref bb);
            }

            // 🔹 كورنر دائري
            using (GraphicsPath path = new GraphicsPath())
            {
                int w = panel.Width;
                int h = panel.Height;

                path.AddArc(0, 0, radius, radius, 180, 90);
                path.AddArc(w - radius, 0, radius, radius, 270, 90);
                path.AddArc(w - radius, h - radius, radius, radius, 0, 90);
                path.AddArc(0, h - radius, radius, radius, 90, 90);
                path.CloseAllFigures();

                panel.Region = new Region(path);
            }
        }

        // 🎨 زرار حديث
        public static void StyleButton(ref Button btn, Color? color = null)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = color ?? Color.FromArgb(79, 70, 229);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            btn.Height = 40;
            btn.Width = 120;
            btn.Cursor = Cursors.Hand;
        }

        // 🎨 TextBox بسيط
        public static void StyleTextBox(ref TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font("Segoe UI", 11f);
            txt.ForeColor = Color.Black;
            txt.BackColor = Color.White;
            txt.Margin = new Padding(5);
            txt.Height = 30;
        }

        // 🎨 DataGridView
        public static void StyleDataGrid(ref DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 244, 246);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 20;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 231, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.RowTemplate.Height = 20;
            dgv.GridColor = Color.FromArgb(234, 236, 240);
        }

        // Updated StyleTabControl method to avoid using 'ref' parameter inside the lambda expression.
        public static void StyleTabControl(ref TabControl tab)
        {
            tab.DrawMode = TabDrawMode.OwnerDrawFixed;
            tab.ItemSize = new Size(120, 40);
            tab.SizeMode = TabSizeMode.Fixed;

            // Create a local variable to hold the reference to the TabControl
            var localTab = tab;

            localTab.DrawItem += (s, e) =>
            {
                var g = e.Graphics;
                var tabPage = localTab.TabPages[e.Index];
                var tabRect = localTab.GetTabRect(e.Index);

                bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

                using (var brush = new SolidBrush(selected ? Color.FromArgb(79, 70, 229) : Color.FromArgb(243, 244, 246)))
                    g.FillRectangle(brush, tabRect);

                TextRenderer.DrawText(g, tabPage.Text, new Font("Segoe UI", 11f, FontStyle.Bold),
                    tabRect, selected ? Color.White : Color.Black,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                if (selected)
                {
                    g.FillRectangle(new SolidBrush(Color.White), tabRect.Left, tabRect.Bottom - 2, tabRect.Width, 2);
                }
            };
        }

        // 🎨 Label
        public static void StyleLabel(ref Label lbl, int size = 11, bool bold = false)
        {
            lbl.Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular);
            lbl.ForeColor = Color.FromArgb(17, 24, 39);
        }

        // 🎨 Form Theme
        public static void StyleForm(Form frm)
        {
            frm.BackColor = Color.FromArgb(245, 247, 250);
            frm.Font = new Font("Segoe UI", 11f, FontStyle.Regular);
            frm.Padding = new Padding(16);
            frm.StartPosition = FormStartPosition.CenterScreen;
        }

        public static void StyleMenuStrip(ref MenuStrip menu)
        {
            // 🔹 تغيير الخط
            menu.Font = new Font("Segoe UI", 11, FontStyle.Regular);

            // 🔹 تغيير لون الخلفية
            menu.BackColor = Color.FromArgb(240, 240, 240); // رمادي فاتح

            // 🔹 تغيير لون النصوص
            menu.ForeColor = Color.Black;

            // 🔹 إزالة الـ Border القديم
            menu.RenderMode = ToolStripRenderMode.System;
            menu.GripStyle = ToolStripGripStyle.Hidden;

            // 🔹 تعديل DropDownItems (القائمة الفرعية)
            foreach (ToolStripMenuItem item in menu.Items)
            {
                item.BackColor = Color.FromArgb(240, 240, 240);
                item.ForeColor = Color.Black;
                item.Font = new Font("Segoe UI", 10, FontStyle.Regular);

                foreach (ToolStripItem subItem in item.DropDownItems)
                {
                    subItem.BackColor = Color.White;
                    subItem.ForeColor = Color.Black;
                    subItem.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }
            }
        }

    }



    public static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(0xF5, 0xF7, 0xFA);
        public static readonly Color Text = Color.FromArgb(0x11, 0x18, 0x27);
        public static readonly Font BaseFont = new Font("Segoe UI", 12f);
        public static void Apply(Form f)
        {
            f.BackColor = Bg;
            f.Font = BaseFont;
            f.Padding = new Padding(16);
        }
    }
}
