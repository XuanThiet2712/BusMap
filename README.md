# Bus Map – Ứng dụng thuật toán tìm đường ngắn nhất để gợi ý tuyến xe buýt

Đề tài môn **Lý thuyết đồ thị**. Ứng dụng desktop (C# WinForms, .NET Framework 4.8) mô hình hóa mạng đường và mạng xe buýt thành đồ thị có trọng số, dùng **Dijkstra** và **A\*** để tìm đường ngắn nhất, từ đó gợi ý cách đi bằng xe buýt (đi bộ – chờ xe – đi xe – đổi tuyến) trên bản đồ.

## Tính năng chính

- **Tìm đường ngắn nhất** giữa hai điểm trên bản đồ bằng Dijkstra hoặc A\* (heuristic khoảng cách đường chim bay); so sánh số đỉnh phải duyệt của hai thuật toán.
- **Gợi ý tuyến xe buýt**: nhiều phương án, sắp xếp theo nhanh nhất / ít đổi tuyến / rẻ nhất / ít đi bộ; có giá vé, thời gian chờ, số lần đổi tuyến.
- **Chi tiết cách đi** trong cửa sổ riêng (nút *Xem chi tiết cách đi*), có nút sao chép.
- **Hai bộ dữ liệu**: mô hình DEMO học thuật (đồ thị nhỏ, chạy offline) và khu vực thực tế TP.HCM (Q.1, 3, 5, 10) từ OpenStreetMap.
- **Nút ⬇ Bản đồ thật**: tải đường, trạm và tuyến xe buýt thật từ OpenStreetMap theo yêu cầu (cần Internet, dữ liệu được lưu lại).
- **Bảng Dijkstra từng bước**, hoạt ảnh thuật toán, chặn đường để xem tuyến thay thế, so sánh hai phương án.
- **Quản lý tuyến / trạm** (thêm, sửa, xóa), địa điểm lân cận (bệnh viện, trường học, chợ, công viên), chụp ảnh bản đồ.

## Cấu trúc thư mục

```
BusMap_LTDT/
├─ Program.cs               Điểm vào chương trình
├─ frmMain*.cs              Form chính (giao diện, sự kiện, bảng Dijkstra, mô phỏng)
├─ Routing/                 Đồ thị đường, Dijkstra / A*, tuyến xe buýt, gợi ý chuyến đi, nhập OSM
├─ Mapping/                 Vẽ bản đồ và đồ thị (GMap.NET)
├─ Services/                Định vị, tài khoản, quyền quản trị
├─ Forms/                   Các form phụ: quản trị, bảng bước, mô phỏng, so sánh, địa điểm...
└─ Data/                    Dữ liệu demo và dữ liệu khu vực thực tế (CSV)
```

## Thuật toán

- **Đồ thị đường**: đỉnh = giao lộ, cạnh = đoạn đường, trọng số = độ dài (mét).
- **Dijkstra**: dùng hàng đợi ưu tiên, duyệt theo khoảng cách tăng dần.
- **A\***: như Dijkstra nhưng ưu tiên theo `g(n) + h(n)` với `h` là khoảng cách đường chim bay, nên duyệt ít đỉnh hơn mà vẫn cho đường tối ưu.
- **Gợi ý xe buýt**: dựng mạng gồm các trạm, các chặng xe và chặng đi bộ; trọng số là thời gian (đi xe + chờ + đi bộ + dừng trạm) rồi chạy tìm đường ngắn nhất trên mạng đó.

## Yêu cầu và cách chạy

- Windows, Visual Studio 2022 (workload *.NET desktop development*), .NET Framework 4.8.
- Thư viện: `GMap.NET.WinForms` (NuGet tự khôi phục), tham chiếu `System.Device`.

1. Clone repo: `git clone https://github.com/XuanThiet2712/BusMap.git`
2. Mở `BusMap_LTDT/BusMap_LTDT.slnx` hoặc `BusMap_LTDT.csproj` bằng Visual Studio.
3. Chuột phải solution → **Restore NuGet Packages**, rồi nhấn **F5**.
4. Mặc định chạy mô hình DEMO (offline). Muốn dùng bản đồ thật thì bấm nút **⬇ Bản đồ thật** (cần Internet).

## Hướng dẫn sử dụng nhanh

1. Chọn điểm đi (A) và điểm đến (B) bằng cách bấm lên bản đồ hoặc chọn trong danh sách trạm.
2. Chọn thuật toán (Dijkstra / A\*) rồi bấm **Tìm đường**.
3. Mở tab **Gợi ý xe** để xem các phương án; bấm **Xem chi tiết cách đi** để xem từng bước.
4. Dùng các nút ở thanh trên để xem bảng Dijkstra, mô phỏng, so sánh hoặc quản lý tuyến / trạm.

## Nhóm thực hiện

| STT | Thành viên | Phần phụ trách |
|---|---|---|
| 1 | Nguyễn Xuân Thiết | Khởi tạo dự án, cấu hình, tích hợp, release |
| 2 | Trần Hoàng Anh Khoa |Đồ thị, Dijkstra, A*, dữ liệu demo |
| 3 | Lê Trần Anh Khoa | Vẽ bản đồ, dữ liệu TP.HCM, định vị, địa điểm |
| 4 | Nguyễn Thái Kha | Tuyến xe, gợi ý tuyến, quản trị |
| 5 | Lê Minh Tài | Bảng chạy từng bước, mô phỏng, so sánh |

## Quy trình Git

Nhánh `main` (bản nộp), `develop` (tích hợp), `feature/*` (từng chức năng). Mỗi chức năng làm trên nhánh riêng, tạo Pull Request vào `develop` (Create a merge commit), cuối cùng gộp `develop` vào `main` và gắn tag `v1.0`.

## Dữ liệu và bản quyền

Dữ liệu đường, trạm, tuyến xe buýt lấy từ © OpenStreetMap contributors (ODbL). Dữ liệu DEMO do nhóm tự tạo phục vụ học tập.
