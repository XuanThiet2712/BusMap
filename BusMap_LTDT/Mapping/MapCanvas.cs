using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.WindowsForms;
using BusMap_LTDT.Routing;

namespace BusMap_LTDT.Mapping
{
    // Bản đồ tối giản: nền trơn + đường nhạt + trạm xe buýt + tuyến đi, tự vẽ bằng GDI+ từ chính dữ liệu đường,
    // nên tuyến đi và trạm luôn khớp với đường vẽ trên bản đồ.
    //   1. đường (nhạt, đường lớn dày hơn)
    //   2. (tùy chọn) các đoạn đường thuật toán đã xét
    //   3. tuyến đi: nét xanh có viền trắng và mũi tên chỉ chiều
    //   4. trạm xe buýt, trạm trên tuyến (đánh số), điểm A / B, xe buýt chạy thử
    public class MapCanvas : GMapControl
    {
        // ----- Dữ liệu để vẽ (Form gán vào) -----
        public RoadGraph RoadNet;
        public SearchResult LastResult;
        public RoutePath Route;                        // tuyến đi dạng dãy điểm liên tục
        public double RouteProgress = 1.0;             // 0..1: vẽ tuyến tới đâu (để tuyến "chạy ra" khi vừa tìm xong)
        public int VisitedShown;                       // số giao lộ đã xét được vẽ (hoạt ảnh thuật toán)
        public bool ShowSearch;                        // vẽ các đoạn đường thuật toán đã xét
        public bool ShowPath;                          // true thì vẽ tuyến đi
        public bool ShowStops = true;                  // bật/tắt trạm xe buýt
        public int StartNode = -1, EndNode = -1;       // giao lộ điểm đi / đến
        public int StartStop = -1, EndStop = -1;       // trạm điểm đi / đến (-1 nếu chọn theo giao lộ)
        public List<int> RouteStops = new List<int>();         // các trạm nằm trên tuyến, theo thứ tự
        public List<double> RouteStopDist = new List<double>(); // quãng đường (m) từ điểm đi tới từng trạm trên tuyến
        public double BusMeters = -1;                  // vị trí xe buýt chạy thử dọc tuyến (m); < 0 là ẩn
        public int HighlightStop = -1;                 // trạm đang được chọn trong danh sách
        public string Attribution = "Dữ liệu © OpenStreetMap contributors";

        // ----- Tuyến xe buýt -----
        public List<BusLine> NetLines = new List<BusLine>();    // các tuyến vẽ nền (mảnh, đúng màu tuyến)
        public BusLine SelectedLine;                            // tuyến đang chọn: vẽ đậm, hiện các trạm của tuyến
        public List<MapLeg> ItinLegs = new List<MapLeg>();      // hành trình được gợi ý: các đoạn đi bộ / đi xe
        public bool ShowItinerary;
        public List<BusLine> BusLines = new List<BusLine>();    // các tuyến có xe chạy (mô phỏng)
        public bool ShowLiveBuses;
        public double BusClock;                                 // đồng hồ mô phỏng (giây)
        public const double SimSpeed = 14.0;                    // xe mô phỏng chạy m/s (nhanh hơn thật để dễ nhìn)

        // ----- Địa điểm, vị trí của tôi, xe của tài xế -----
        public List<Poi> Pois = new List<Poi>();
        public bool ShowPois;
        public bool HasMyLocation;                     // chấm xanh "vị trí của tôi"
        public double MyLat, MyLng;
        public bool MyLocationApprox;                  // true: vòng sai số to (định vị theo IP)
        public bool HasDriver;                         // xe của tài xế đang chạy ca
        public double DriverLat, DriverLng;
        public string DriverText = "";

        // ----- Chặn đường và lớp vẽ mô phỏng -----
        public bool BlockMode;                                    // true: bấm vào đoạn đường để chặn / mở lại
        public event Action<int> EdgeClicked;                     // bấm vào một đoạn đường (chỉ số cạnh) khi BlockMode
        public HashSet<PoiKind> PoiFilter;                        // chỉ vẽ các loại địa điểm này (null = tất cả)
        public HashSet<int> SimOpenNodes;                         // mô phỏng tìm đường: giao lộ đang chờ trong hàng đợi
        public int SimCurrentNode = -1;                           // giao lộ vừa được chốt
        public HashSet<int> SimStops;                             // mô phỏng gợi ý xe buýt: các trạm đã xét
        public int SimCurrentStop = -1;                           // trạm đang xét
        public bool SimHasHLine;                                  // A*: vẽ đường chim bay h từ đỉnh đang xét tới đích
        public LatLng SimHFrom, SimHTo;
        public string SimHText = "";
        private int hoverEdge = -1;
        private Point hoverPoint;
        private Poi hoverPoi;

        // ----- Đồ thị: đỉnh và trọng số; tên địa điểm cụ thể -----
        public bool ShowNodes;                                    // vẽ ĐỈNH: số của từng giao lộ (và tên trạm nếu có)
        public bool ShowWeights;                                  // vẽ TRỌNG SỐ: chiều dài (mét) của từng đoạn đường
        public bool ShowAllNames = true;                          // hiện tên trạm / địa điểm sớm hơn (ở mức zoom thấp hơn)

        // Bấm chuột trái (không kéo) lên một địa điểm (khi không trúng trạm)
        public event Action<Poi> PoiClicked;

        // Bấm chuột trái (không kéo) lên một trạm
        public event Action<int> StopClicked;

        // Bấm chuột trái (không kéo) lên chỗ không phải trạm: (vĩ độ, kinh độ). Dùng cho chế độ chọn điểm của admin.
        public event Action<double, double> MapClicked;

        // ----- Bảng màu -----
        public static readonly Color BackgroundColor = Color.FromArgb(241, 244, 248);
        private static readonly Color RoadCasing = Color.FromArgb(224, 229, 236);
        private static readonly Color MainCasing = Color.FromArgb(208, 215, 225);
        private static readonly float[] RoadWidth = { 1.5f, 2.4f, 3.4f, 4.6f };

        public static readonly Color RouteColor = Color.FromArgb(37, 99, 235);
        public static readonly Color StopColor = Color.FromArgb(71, 85, 105);
        public static readonly Color StartColor = Color.FromArgb(22, 163, 74);
        public static readonly Color EndColor = Color.FromArgb(220, 38, 38);
        private static readonly Color InkColor = Color.FromArgb(15, 23, 42);
        private static readonly Color VisitedColor = Color.FromArgb(150, 147, 197, 253);

        private static readonly Font StopFont = new Font("Segoe UI", 8.25f);
        private static readonly Font RouteFont = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        private static readonly Font PinFont = new Font("Segoe UI", 9f, FontStyle.Bold);
        private static readonly Font NumFont = new Font("Segoe UI", 7.5f, FontStyle.Bold);
        private static readonly Font SmallFont = new Font("Segoe UI", 8f);
        private static readonly StringFormat Fmt = new StringFormat(StringFormat.GenericTypographic);
        private static readonly StringFormat CenterFmt = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center
        };

        private int hoverStop = -1;
        private Point downPoint;

        private static Pen RoundPen(Color c, float w)
        {
            var p = new Pen(c, w);
            p.StartCap = LineCap.Round;
            p.EndCap = LineCap.Round;
            p.LineJoin = LineJoin.Round;
            return p;
        }

        // =====================================================================
        //  VẼ
        // =====================================================================
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e); // GMap vẽ nền trơn trước

            if (RoadNet == null || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            Graphics g = e.Graphics;
            g.ResetTransform();
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            RectLatLng view = ViewArea;

            float scale = (float)Math.Max(0.6, Math.Min(2.4, 1 + (Zoom - 15) * 0.3));
            int minClass = Zoom < 13 ? 2 : (Zoom < 14 ? 1 : 0);   // zoom xa thì bỏ hẻm và đường nhỏ cho nhẹ

            // 1. Đường: viền trước, ruột sau, để các ngã tư nối liền
            for (int c = minClass; c < 4; c++)
                using (Pen pen = RoundPen(c >= 2 ? MainCasing : RoadCasing, RoadWidth[c] * scale + 1.8f))
                    DrawEdges(g, pen, RoadNet.EdgesByClass[c], view);
            for (int c = minClass; c < 4; c++)
                using (Pen pen = RoundPen(Color.White, RoadWidth[c] * scale))
                    DrawEdges(g, pen, RoadNet.EdgesByClass[c], view);

            // 2. Các đoạn đường thuật toán đã xét (chỉ khi người dùng bật)
            if (ShowSearch && LastResult != null)
            {
                using (Pen pen = RoundPen(VisitedColor, 2.4f * scale + 1f))
                {
                    int n = Math.Min(VisitedShown, LastResult.VisitedViaEdge.Count);
                    for (int i = 0; i < n; i++)
                    {
                        int ei = LastResult.VisitedViaEdge[i];
                        if (ei >= 0) DrawEdge(g, pen, ei, view);
                    }
                }
            }

            // 2b. Tuyến xe buýt và hành trình được gợi ý
            DrawTransit(g, scale, view);

            // 3. Tuyến đi
            double upto = RouteLength();
            DrawRoute(g, scale, upto);

            // 4. Trạm xe buýt
            var routeShown = new HashSet<int>();      // trạm trên tuyến đã được tuyến "chạy tới"
            var order = new Dictionary<int, int>();   // trạm -> số thứ tự trên tuyến
            if (ShowPath && Route != null)
                for (int i = 0; i < RouteStops.Count && i < RouteStopDist.Count; i++)
                    if (RouteStopDist[i] <= upto + 0.01 && routeShown.Add(RouteStops[i]))
                        order[RouteStops[i]] = i + 1;

            var used = new List<RectangleF>();        // các ô chữ đã chiếm chỗ, để nhãn không đè nhau
            var normalLabels = new List<KeyValuePair<string, PointF>>();
            var routeLabels = new List<KeyValuePair<string, PointF>>();

            float r = Zoom >= 17 ? 5f : (Zoom >= 15 ? 4f : 3f);
            DrawPois(g, view, used);
            if (ShowStops)
            {
                using (var fill = new SolidBrush(StopColor))
                using (var border = new Pen(Color.White, 1.6f))
                    for (int i = 0; i < RoadNet.Stops.Count; i++)
                    {
                        if (routeShown.Contains(i)) continue;
                        BusStop s = RoadNet.Stops[i];
                        if (!InView(s.Lat, s.Lng, view)) continue;
                        PointF p = ToScreen(s.Lat, s.Lng);
                        g.FillEllipse(fill, p.X - r, p.Y - r, 2 * r, 2 * r);
                        g.DrawEllipse(border, p.X - r, p.Y - r, 2 * r, 2 * r);
                        if (Zoom >= (ShowAllNames ? 15 : 17)) normalLabels.Add(new KeyValuePair<string, PointF>(s.ToString(), p));
                    }
            }

            // Trạm nằm trên tuyến: chấm trắng viền xanh, có số thứ tự khi đủ lớn
            float rr = Zoom >= 16 ? 9f : 6f;
            using (var fill = new SolidBrush(Color.White))
            using (var border = new Pen(RouteColor, 2.6f))
            using (var txt = new SolidBrush(RouteColor))
                foreach (int si in routeShown)
                {
                    if (si == StartStop || si == EndStop) continue;     // điểm A / B có ghim riêng
                    BusStop s = RoadNet.Stops[si];
                    PointF p = ToScreen(s.Lat, s.Lng);
                    g.FillEllipse(fill, p.X - rr, p.Y - rr, 2 * rr, 2 * rr);
                    g.DrawEllipse(border, p.X - rr, p.Y - rr, 2 * rr, 2 * rr);
                    if (Zoom >= 16)
                        g.DrawString(order[si].ToString(), NumFont, txt, new RectangleF(p.X - rr, p.Y - rr, 2 * rr, 2 * rr), CenterFmt);
                    routeLabels.Add(new KeyValuePair<string, PointF>(s.Name, p));
                }

    }
    }
}
