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
    }
    }
}
