using System;
using System.Windows.Forms;
using BusMap_LTDT.Routing;

namespace BusMap_LTDT.Forms
{
    /// <summary>So sánh trực quan kết quả Dijkstra và A* trên cùng điểm A-B. Giao diện nằm trong AlgorithmCompareForm.Designer.cs.</summary>
    public partial class AlgorithmCompareForm : Form
    {
        public AlgorithmCompareForm(SearchResult dijkstra, SearchResult astar, string from, string to)
        {
            InitializeComponent();
            lblSubtitle.Text = "A: " + from + "     →     B: " + to;
            lblDistance.Text = "Dijkstra: " + Fmt(dijkstra.Distance) + "     |     A*: " + Fmt(astar.Distance);
            lblConclusion.Text = Math.Abs(dijkstra.Distance - astar.Distance) < 0.01
                ? "Hai thuật toán đều tìm được đường đi ngắn nhất có cùng độ dài. A* không chọn đường ngắn hơn Dijkstra; A* thường giảm số giao lộ cần xét nhờ ước lượng khoảng cách tới B."
                : "Hai kết quả có độ dài khác nhau. Cần kiểm tra lại trọng số và tính hợp lệ của heuristic trước khi kết luận thuật toán nào tối ưu.";

            chartDistance.ValueA = dijkstra.Distance; chartDistance.ValueB = astar.Distance;
            chartVisited.ValueA = dijkstra.Visited.Count; chartVisited.ValueB = astar.Visited.Count;
            chartTime.ValueA = dijkstra.ElapsedMs; chartTime.ValueB = astar.ElapsedMs;
        }

        private static string Fmt(double meters)
        {
            return meters >= 1000 ? (meters / 1000.0).ToString("0.00") + " km" : meters.ToString("0") + " m";
        }
    }
}
