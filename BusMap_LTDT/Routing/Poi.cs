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
            return res;
        }

        public static List<Poi> Read(string path)
        {
            var res = new List<Poi>();
            if (!File.Exists(path)) return res;
            foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
            {
                string[] p = line.Split(new[] { ',' }, 4);
                double la, ln; PoiKind k;
                if (p.Length < 4 || !Enum.TryParse(p[0], true, out k) ||
                    !double.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out la) ||
                    !double.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out ln)) continue;
                res.Add(new Poi { Kind = k, Lat = la, Lng = ln, Name = p[3].Trim() });
            }
            return res;
        }

        // Tải từ OpenStreetMap (Overpass). Gọi trong luồng nền. Trả về số địa điểm.
        public static int Download(double s, double w, double n, double e, string areaDir, Action<string> progress)
        {
            var inv = CultureInfo.InvariantCulture;
            string box = s.ToString("F6", inv) + "," + w.ToString("F6", inv) + "," + n.ToString("F6", inv) + "," + e.ToString("F6", inv);
            string[] filters = {
                "[\"amenity\"=\"hospital\"]", "[\"amenity\"~\"^(school|kindergarten)$\"]", "[\"amenity\"~\"^(university|college)$\"]",
                "[\"amenity\"=\"marketplace\"]", "[\"shop\"~\"^(mall|supermarket|department_store)$\"]",
                "[\"leisure\"=\"park\"]", "[\"tourism\"~\"^(attraction|museum|zoo)$\"]", "[\"historic\"~\"^(monument|memorial|castle)$\"]"
            };
            var q = new StringBuilder("[out:xml][timeout:90];(");
            foreach (string f in filters)
                q.Append("node").Append(f).Append("(").Append(box).Append(");way").Append(f).Append("(").Append(box).Append(");");
            q.Append(");out center tags;");

            byte[] data = OsmImporter.Post(q.ToString(), 120000, progress);
            var doc = new XmlDocument();
            doc.LoadXml(Encoding.UTF8.GetString(data));

            var res = new List<Poi>();
            var seen = new HashSet<string>();
            foreach (XmlNode el in doc.DocumentElement.ChildNodes)
            {
                if (el.NodeType != XmlNodeType.Element || (el.Name != "node" && el.Name != "way")) continue;
    }
    }
    }
}
