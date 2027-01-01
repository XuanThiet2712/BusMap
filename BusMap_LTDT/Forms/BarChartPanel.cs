using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace BusMap_LTDT.Forms
{
    // Biểu đồ cột ngang so sánh hai giá trị (Dijkstra và A*) trong một thẻ bo góc.
    // Đặt trong Designer như một điều khiển bình thường rồi chỉnh Title / ValueA / ValueB / Unit ở cửa sổ Properties.
    public class BarChartPanel : Control
    {
        private string title = "Tiêu đề biểu đồ";
        private double valueA = 1200, valueB = 800;
        private string unit = "m";

        public string Title { get { return title; } set { title = value; Invalidate(); } }
        public double ValueA { get { return valueA; } set { valueA = value; Invalidate(); } }
        public double ValueB { get { return valueB; } set { valueB = value; Invalidate(); } }
        public string Unit { get { return unit; } set { unit = value; Invalidate(); } }
        public string LabelA { get; set; }
        public string LabelB { get; set; }

        public BarChartPanel()
        {
            LabelA = "Dijkstra";
            LabelB = "A*";
            DoubleBuffered = true;
            ResizeRedraw = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            Size = new Size(600, 136);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var card = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Rounded(card, 12))
            using (var fill = new SolidBrush(Color.White))
            using (var border = new Pen(Color.FromArgb(226, 232, 240)))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            using (var head = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (var body = new Font("Segoe UI", 9.5f))
            using (var ink = new SolidBrush(Color.FromArgb(15, 23, 42)))
            using (var muted = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (var blue = new SolidBrush(Color.FromArgb(37, 99, 235)))
            using (var green = new SolidBrush(Color.FromArgb(22, 163, 74)))
            using (var axis = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                g.DrawString(title, head, ink, 18, 12);
                int x0 = 110, maxW = Math.Max(120, Width - x0 - 130);
                double max = Math.Max(1, Math.Max(valueA, valueB) * 1.18);
                int barH = 22, y1 = 48, y2 = 84;
                g.DrawLine(axis, x0, y1 - 6, x0, y2 + barH + 6);
                float wa = (float)(maxW * Math.Max(0, valueA) / max);
                float wb = (float)(maxW * Math.Max(0, valueB) / max);
                g.FillRectangle(blue, x0, y1, Math.Max(2, wa), barH);
                g.FillRectangle(green, x0, y2, Math.Max(2, wb), barH);
                g.DrawString(LabelA, body, muted, 18, y1 + 2);
                g.DrawString(LabelB, body, muted, 18, y2 + 2);
                g.DrawString(valueA.ToString("0.###", CultureInfo.InvariantCulture) + " " + unit, body, ink, x0 + wa + 8, y1 + 2);
                g.DrawString(valueB.ToString("0.###", CultureInfo.InvariantCulture) + " " + unit, body, ink, x0 + wb + 8, y2 + 2);
            }
        }

        private static GraphicsPath Rounded(Rectangle r, int radius)
        {
            var p = new GraphicsPath(); int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure();
            return p;
        }
    }
}
