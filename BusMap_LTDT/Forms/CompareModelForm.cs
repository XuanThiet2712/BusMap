using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BusMap_LTDT.Forms
{
    // So sánh trực quan hai cách đi: phương án ít thời gian hơn và phương án thay thế.
    // Giao diện nằm trong CompareModelForm.Designer.cs (mở bằng Visual Studio để chỉnh).
    public partial class CompareModelForm : Form
    {
        public CompareModelForm(List<ModelData> models)
        {
            InitializeComponent();
            Shown += (sender, args) => UiTheme.Apply(this);
            var ordered = (models ?? new List<ModelData>()).OrderBy(m => m.TotalSeconds).Take(2).ToList();

            string compareText = ordered.Count >= 2
                ? (ordered[1].TotalSeconds - ordered[0].TotalSeconds < 30
                    ? "\r\nHai phương án có thời gian gần như bằng nhau."
                    : "\r\nPhương án A nhanh hơn B khoảng " + Math.Round((ordered[1].TotalSeconds - ordered[0].TotalSeconds) / 60.0, 1) + " phút.")
                : "\r\nChưa có đủ hai phương án để tính mức chênh lệch.";
            lblIntro.Text = "SO SÁNH LỘ TRÌNH XE BUÝT\r\nCột trái là phương án có tổng thời gian thấp hơn; cột phải là phương án thay thế." + compareText;

            FillColumn(ordered.Count > 0 ? ordered[0] : null, canvasA, lblEmptyA, lblSummaryA);
            FillColumn(ordered.Count > 1 ? ordered[1] : null, canvasB, lblEmptyB, lblSummaryB);
        }

        private static void FillColumn(ModelData data, ModelCanvas canvas, Label empty, Label summary)
        {
            if (data == null)
            {
                canvas.Visible = false;
                empty.Visible = true;
                summary.Text = "Chỉ có một cách đi hợp lệ với điều kiện hiện tại.";
                summary.TextAlign = ContentAlignment.MiddleCenter;
                return;
            }
            canvas.Data = data;
            canvas.Step = data.Legs.Count;
            canvas.ShowWeights = true;
            canvas.Compact = true;
            canvas.Invalidate();

            int rides = 0, walks = 0; double walkSeconds = 0, waitSeconds = 0, rideSeconds = 0;
            foreach (ModelLeg leg in data.Legs)
            {
                if (leg.Kind == "ride") { rides++; rideSeconds += leg.Seconds; }
                else if (leg.Kind == "walk") { walks++; walkSeconds += leg.Seconds; }
                else if (leg.Kind == "wait") waitSeconds += leg.Seconds;
            }
            summary.Text = "TỔNG THỜI GIAN: " + Math.Round(data.TotalSeconds / 60.0, 1) + " phút\r\n" +
                "Số chặng xe: " + rides + "  |  Chặng đi bộ: " + walks + "\r\n" +
                "Chờ xe: " + Math.Round(waitSeconds / 60.0, 1) + " phút  |  Đi xe: " + Math.Round(rideSeconds / 60.0, 1) + " phút  |  Đi bộ: " + Math.Round(walkSeconds / 60.0, 1) + " phút";
        }
    }
}
