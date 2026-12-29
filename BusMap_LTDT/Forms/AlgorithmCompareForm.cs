using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using BusMap_LTDT.Routing;

namespace BusMap_LTDT.Forms
{
    /// <summary>Biểu đồ so sánh trực quan kết quả Dijkstra và A* trên cùng điểm A-B.</summary>
    public sealed class AlgorithmCompareForm : Form
    {
        private readonly SearchResult dijkstra;
        private readonly SearchResult astar;
        private readonly string startName;
        private readonly string endName;

        public AlgorithmCompareForm(SearchResult d, SearchResult a, string from, string to)
        {
            dijkstra = d; astar = a; startName = from; endName = to;
            Text = "BUS MAP - So sánh thuật toán tìm đường";
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(980, 790);
            MinimumSize = new Size(820, 700);
            BackColor = Color.FromArgb(246, 248, 252);
            DoubleBuffered = true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var title = new Font("Segoe UI", 17, FontStyle.Bold))
            using (var sub = new Font("Segoe UI", 9.5f))
            using (var head = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var body = new Font("Segoe UI", 9.2f))
            using (var muted = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (var ink = new SolidBrush(Color.FromArgb(15, 23, 42)))
            using (var blue = new SolidBrush(Color.FromArgb(37, 99, 235)))
            using (var green = new SolidBrush(Color.FromArgb(22, 163, 74)))
            using (var white = new SolidBrush(Color.White))
            using (var grid = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                g.DrawString("SO SÁNH ĐƯỜNG ĐI TỪ A ĐẾN B", title, ink, 28, 22);
                g.DrawString("A: " + startName + "     →     B: " + endName, sub, muted, 30, 56);

                DrawCard(g, new Rectangle(24, 92, ClientSize.Width - 48, 105), white, grid);
                g.DrawString("KẾT LUẬN VỀ QUÃNG ĐƯỜNG", head, ink, 44, 108);
                string distanceText = "Dijkstra: " + Fmt(dijkstra.Distance) + "     |     A*: " + Fmt(astar.Distance);
                g.DrawString(distanceText, body, ink, 44, 137);
                string conclusion = Math.Abs(dijkstra.Distance - astar.Distance) < 0.01
                    ? "Hai thuật toán đều tìm được đường đi ngắn nhất có cùng độ dài. A* không chọn đường ngắn hơn Dijkstra; A* thường giảm số giao lộ cần xét nhờ ước lượng khoảng cách tới B."
                    : "Hai kết quả có độ dài khác nhau. Cần kiểm tra lại trọng số và tính hợp lệ của heuristic trước khi kết luận thuật toán nào tối ưu.";
                g.DrawString(conclusion, body, muted, new RectangleF(44, 158, ClientSize.Width - 88, 34));

                int chartTop = 218;
                DrawBarChart(g, "1. QUÃNG ĐƯỜNG TỐI ƯU (m)", dijkstra.Distance, astar.Distance,
                    chartTop, ClientSize.Width - 48, blue, green, "Dijkstra", "A*", "m");
                DrawBarChart(g, "2. SỐ GIAO LỘ ĐÃ XÉT (đỉnh)", dijkstra.Visited.Count, astar.Visited.Count,
                    chartTop + 150, ClientSize.Width - 48, blue, green, "Dijkstra", "A*", "đỉnh");
                DrawBarChart(g, "3. THỜI GIAN THỰC THI (ms)", dijkstra.ElapsedMs, astar.ElapsedMs,
                    chartTop + 300, ClientSize.Width - 48, blue, green, "Dijkstra", "A*", "ms");
                g.DrawString("Lưu ý: thời gian có thể dao động theo máy và lần chạy. Độ dài đường đi là tiêu chí kiểm tra tính tối ưu; số đỉnh đã xét phản ánh lượng tìm kiếm.",
                    body, muted, new RectangleF(44, chartTop + 440, ClientSize.Width - 88, 40));
            }
        }

        private static void DrawCard(Graphics g, Rectangle r, Brush fill, Pen border)
        {
            using (var path = Rounded(r, 12)) { g.FillPath(fill, path); g.DrawPath(border, path); }
        }

        private void DrawBarChart(Graphics g, string title, double d, double a, int top, int width, Brush blue, Brush green, string dl, string al, string unit)
        {
            using (var head = new Font("Segoe UI", 10.5f, FontStyle.Bold))
            using (var body = new Font("Segoe UI", 9f))
            using (var ink = new SolidBrush(Color.FromArgb(15, 23, 42)))
            using (var muted = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (var grid = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                g.DrawString(title, head, ink, 44, top);
                int x0 = 210, maxW = Math.Max(180, width - 300);
                double max = Math.Max(1, Math.Max(d, a) * 1.18);
                int barH = 22;
                int y1 = top + 36, y2 = top + 76;
                g.DrawLine(grid, x0, y2 + 28, x0 + maxW, y2 + 28);
                float dWidth = (float)(maxW * Math.Max(0, d) / max);
                float aWidth = (float)(maxW * Math.Max(0, a) / max);
                g.FillRectangle(blue, x0, y1, Math.Max(2, dWidth), barH);
                g.FillRectangle(green, x0, y2, Math.Max(2, aWidth), barH);
                g.DrawString(dl, body, muted, 44, y1 + 3);
                g.DrawString(al, body, muted, 44, y2 + 3);
                g.DrawString(d.ToString("0.###", CultureInfo.InvariantCulture) + " " + unit, body, ink, x0 + dWidth + 8, y1 + 3);
                g.DrawString(a.ToString("0.###", CultureInfo.InvariantCulture) + " " + unit, body, ink, x0 + aWidth + 8, y2 + 3);
            }
        }

        private static GraphicsPath Rounded(Rectangle r, int radius)
        {
            var p = new GraphicsPath(); int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure();
            return p;
        }

        private static string Fmt(double meters) { return meters >= 1000 ? (meters / 1000.0).ToString("0.00") + " km" : meters.ToString("0") + " m"; }
    }
}
