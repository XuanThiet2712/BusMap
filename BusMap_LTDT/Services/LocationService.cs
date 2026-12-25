using System;
using System.Device.Location;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace BusMap_LTDT.Services
{
    public class MyLocation
    {
        public double Lat, Lng;
        public string Source;      // nguồn: dịch vụ định vị của Windows, hay đoán theo địa chỉ IP
        public bool Approximate;   // true: chỉ gần đúng (theo IP, sai số có thể vài km)
    }

    // Tự xác định vị trí người dùng.
    //   1. Dịch vụ định vị của Windows (GPS / Wi-Fi) - cần bật Settings > Privacy > Location.
    //   2. Không được thì đoán theo địa chỉ IP (cần Internet, chỉ gần đúng cấp thành phố / quận).
    // Chạy trong luồng nền, trả về null nếu cả hai cách đều thất bại.
    public static class LocationService
    {
        public static Task<MyLocation> GetAsync()
        {
    }
    }
}
