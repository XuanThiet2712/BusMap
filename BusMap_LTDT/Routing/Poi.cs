using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;

namespace BusMap_LTDT.Routing
{
    public enum PoiKind { Hospital, School, University, Market, Park, Landmark }

    // Địa điểm đáng chú ý (bệnh viện, trường học...) để vẽ biểu tượng trên bản đồ
    public class Poi
    {
        public PoiKind Kind;
        public double Lat, Lng;
        public string Name = "";

        public static string KindName(PoiKind k)
        {
            switch (k)
            {
                case PoiKind.Hospital: return "Bệnh viện";
                case PoiKind.School: return "Trường học";
                case PoiKind.University: return "Đại học";
                case PoiKind.Market: return "Chợ / TTTM";
                case PoiKind.Park: return "Công viên";
                default: return "Danh lam";
            }
        }
    }

    // Đọc / tải địa điểm. File csv: loại,vĩ độ,kinh độ,tên
    //   Data/pois_seed.csv       : danh sách mẫu đi kèm chương trình (tọa độ gần đúng)
    //   Data/<khu vực>/pois.csv  : tải từ OpenStreetMap bằng nút "Tải địa điểm" (chính xác hơn, ưu tiên dùng)
    public static class PoiStore
    {
        public static List<Poi> LoadFor(string dataRoot, string areaDir, double s, double w, double n, double e)
        {
            string own = Path.Combine(areaDir, "pois.csv");
            List<Poi> all = Read(File.Exists(own) ? own : Path.Combine(dataRoot, "pois_seed.csv"));
            var res = new List<Poi>();
            foreach (Poi p in all)
                if (p.Lat >= s && p.Lat <= n && p.Lng >= w && p.Lng <= e) res.Add(p);
    }
    }
}
