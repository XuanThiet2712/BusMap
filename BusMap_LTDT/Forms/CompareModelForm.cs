using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BusMap_LTDT.Forms
{
    // So sánh trực quan hai cách đi: phương án ít thời gian hơn và phương án thay thế.
    public sealed class CompareModelForm : Form
    {
        public CompareModelForm(List<ModelData> models)
        {
            Text = "So sánh hai phương án xe buýt";
            StartPosition = FormStartPosition.CenterParent;
            Width = 1240; Height = 820; MinimumSize = new Size(900, 660);
            BackColor = Color.FromArgb(241, 245, 249);
            Shown += (sender, args) => UiTheme.Apply(this);
            var ordered = (models ?? new List<ModelData>()).OrderBy(m => m.TotalSeconds).Take(2).ToList();
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(14) };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Controls.Add(root);
            string compareText = ordered.Count >= 2
                ? (ordered[1].TotalSeconds - ordered[0].TotalSeconds < 30
                    ? "\r\nHai phương án có thời gian gần như bằng nhau."
                    : "\r\nPhương án A nhanh hơn B khoảng " + Math.Round((ordered[1].TotalSeconds - ordered[0].TotalSeconds) / 60.0, 1) + " phút.")
                : "\r\nChưa có đủ hai phương án để tính mức chênh lệch.";
            var intro = new Label { Dock = DockStyle.Fill, Text = "SO SÁNH LỘ TRÌNH XE BUÝT\r\nCột trái là phương án có tổng thời gian thấp hơn; cột phải là phương án thay thế." + compareText,
                Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), BackColor = Color.White, Padding = new Padding(16), TextAlign = ContentAlignment.MiddleLeft };
            root.Controls.Add(intro, 0, 0);
            var cols = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = new Padding(0, 12, 0, 0) };
            cols.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); cols.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            root.Controls.Add(cols, 0, 1);
            AddColumn(cols, 0, ordered.Count > 0 ? ordered[0] : null, "PHƯƠNG ÁN A · THỜI GIAN THẤP", Color.FromArgb(22, 163, 74));
            AddColumn(cols, 1, ordered.Count > 1 ? ordered[1] : null, "PHƯƠNG ÁN B · TUYẾN THAY THẾ", Color.FromArgb(37, 99, 235));
        }

        private static void AddColumn(TableLayoutPanel parent, int column, ModelData data, string heading, Color accent)
        {
            var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(6), Padding = new Padding(10) };
            parent.Controls.Add(panel, column, 0);
            var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = Color.White };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
            panel.Controls.Add(layout);
            var title = new Label { Dock = DockStyle.Fill, Text = heading, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = accent, TextAlign = ContentAlignment.MiddleLeft };
            layout.Controls.Add(title, 0, 0);
            if (data == null)
            {
                layout.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "Chưa có phương án thứ hai.\r\nHãy chọn điểm A và B khác nhau hoặc nới điều kiện tìm kiếm để có thêm cách đi.", Font = new Font("Segoe UI", 11), ForeColor = Color.DimGray, TextAlign = ContentAlignment.MiddleCenter }, 0, 1);
                layout.Controls.Add(new Label { Dock = DockStyle.Fill, Text = "Chỉ có một cách đi hợp lệ với điều kiện hiện tại.", Font = new Font("Segoe UI", 9), ForeColor = Color.DimGray, TextAlign = ContentAlignment.MiddleCenter }, 0, 2);
                return;
            }
            var canvas = new ModelCanvas { Dock = DockStyle.Fill, Data = data, Step = data.Legs.Count, ShowWeights = true, Compact = true, Margin = new Padding(0) };
            layout.Controls.Add(canvas, 0, 1);
            int rides = 0, walks = 0; double walkSeconds = 0, waitSeconds = 0, rideSeconds = 0;
            foreach (ModelLeg leg in data.Legs)
            {
                if (leg.Kind == "ride") { rides++; rideSeconds += leg.Seconds; }
                else if (leg.Kind == "walk") { walks++; walkSeconds += leg.Seconds; }
                else if (leg.Kind == "wait") waitSeconds += leg.Seconds;
            }
            var summary = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f), ForeColor = Color.FromArgb(51, 65, 85), Padding = new Padding(8), BackColor = Color.FromArgb(248, 250, 252) };
            summary.Text = "TỔNG THỜI GIAN: " + Math.Round(data.TotalSeconds / 60.0, 1) + " phút\r\n" +
                "Số chặng xe: " + rides + "  |  Chặng đi bộ: " + walks + "\r\n" +
                "Chờ xe: " + Math.Round(waitSeconds / 60.0, 1) + " phút  |  Đi xe: " + Math.Round(rideSeconds / 60.0, 1) + " phút  |  Đi bộ: " + Math.Round(walkSeconds / 60.0, 1) + " phút";
            layout.Controls.Add(summary, 0, 2);
        }
    }
}
