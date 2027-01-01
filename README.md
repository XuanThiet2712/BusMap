# 🚌 Bus Map – Gợi ý tuyến xe buýt bằng thuật toán tìm đường ngắn nhất

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![C#](https://img.shields.io/badge/C%23-WinForms-239120)
![Thuật toán](https://img.shields.io/badge/Thu%E1%BA%ADt%20to%C3%A1n-Dijkstra%20%7C%20A*-2563eb)
![Bản đồ](https://img.shields.io/badge/B%E1%BA%A3n%20%C4%91%E1%BB%93-GMap.NET%20%2B%20OpenStreetMap-16a34a)

Đồ án môn **Lý thuyết đồ thị**. Ứng dụng desktop (C# WinForms, .NET Framework 4.8) mô hình hóa mạng đường và mạng xe buýt thành **đồ thị có trọng số**, dùng **Dijkstra** và **A\*** để tìm đường ngắn nhất, từ đó gợi ý cách đi bằng xe buýt gồm đi bộ, chờ xe, đi xe và đổi tuyến, hiển thị trực tiếp trên bản đồ.

## Mục lục

1. [Tính năng](#tính-năng)
2. [Thuật toán](#thuật-toán)
3. [Cài đặt và chạy](#cài-đặt-và-chạy)
4. [Hướng dẫn sử dụng](#hướng-dẫn-sử-dụng)
5. [Đăng nhập quản trị](#đăng-nhập-quản-trị)
6. [Dữ liệu](#dữ-liệu)
7. [Cấu trúc thư mục](#cấu-trúc-thư-mục)
8. [Xử lý sự cố](#xử-lý-sự-cố)
9. [Nhóm thực hiện](#nhóm-thực-hiện)
10. [Quy trình Git](#quy-trình-git)

## Tính năng

| Nhóm | Chức năng |
|---|---|
| Tìm đường | Dijkstra và A\* (heuristic đường chim bay) giữa hai điểm A, B; so sánh số đỉnh phải duyệt và độ dài đường |
| Gợi ý xe buýt | Nhiều phương án, sắp xếp theo nhanh nhất / ít đổi tuyến / rẻ nhất / ít đi bộ; hiển thị giá vé, thời gian chờ, số lần đổi tuyến |
| Chi tiết cách đi | Cửa sổ riêng liệt kê từng bước (đi bộ, lên xe, xuống xe, đổi tuyến), có nút sao chép |
| Bảng từng bước | Bảng Dijkstra / A\* như trong giáo trình: chạy tự động hoặc bấm từng bước, có lời giải thích, sao chép hoặc lưu HTML |
| So sánh | So sánh hai thuật toán và so sánh hai phương án xe buýt (chỉ vẽ lộ trình, dễ nhìn) |
| Mô phỏng | Xe buýt chạy trên tuyến, chặn đường để xem tuyến thay thế, chụp ảnh bản đồ |
| Quản lý dữ liệu | Thêm, sửa, xóa trạm và tuyến xe (cần đăng nhập quản trị) |
| Dữ liệu thật | Nút **⬇ Bản đồ thật** tải đường, trạm, tuyến xe buýt của TP.HCM từ OpenStreetMap theo yêu cầu |

## Thuật toán

- **Đồ thị đường**: đỉnh là giao lộ, cạnh là đoạn đường, trọng số là độ dài (mét).
- **Dijkstra**: dùng hàng đợi ưu tiên, luôn chốt đỉnh có khoảng cách nhỏ nhất chưa chốt rồi cập nhật các đỉnh kề.
- **A\***: giống Dijkstra nhưng chọn đỉnh theo `f(n) = g(n) + h(n)`, trong đó `h` là khoảng cách đường chim bay tới đích. `h` không bao giờ lớn hơn đường thật nên A\* vẫn cho đường tối ưu mà duyệt ít đỉnh hơn.
- **Gợi ý xe buýt**: dựng mạng gồm các trạm, chặng đi xe và chặng đi bộ. Trọng số là thời gian (đi xe + chờ xe + đi bộ + dừng trạm). Chạy tìm đường ngắn nhất trên mạng này rồi đổi kết quả thành danh sách bước cho người dùng.

```mermaid
flowchart LR
    A[Chọn điểm A, B] --> B[Đồ thị đường]
    B --> C{Thuật toán}
    C -->|Dijkstra| D[Đường ngắn nhất]
    C -->|A*| D
    D --> E[Mạng trạm + tuyến + đi bộ]
    E --> F[Các phương án xe buýt]
    F --> G[Hiển thị trên bản đồ]
```

## Cài đặt và chạy

**Yêu cầu:** Windows, Visual Studio 2022 (workload *.NET desktop development*), .NET Framework 4.8. Thư viện `GMap.NET.WinForms` được NuGet tự khôi phục.

```bash
git clone https://github.com/XuanThiet2712/BusMap.git
```

1. Mở `BusMap_LTDT/BusMap_LTDT.slnx` (hoặc `BusMap_LTDT.csproj`) bằng Visual Studio.
2. Chuột phải solution, chọn **Restore NuGet Packages**.
3. Nhấn **F5** để chạy.

Mặc định ứng dụng mở mô hình **DEMO** (đồ thị nhỏ, chạy offline). Muốn dùng bản đồ thật, bấm nút **⬇ Bản đồ thật** ở thanh công cụ (cần Internet).

## Hướng dẫn sử dụng

1. Chọn điểm đi (A) và điểm đến (B): bấm lên bản đồ hoặc chọn trong danh sách trạm.
2. Chọn thuật toán, số chuyến tối đa (mặc định **tối đa 2 chuyến**) rồi bấm **Tìm đường**.
3. Xem các phương án trong danh sách gợi ý; bấm **Xem chi tiết cách đi** để mở cửa sổ từng bước.
4. Dùng thanh menu phía trên:
   - **TỔNG QUAN**, **TÌM ĐƯỜNG NGẮN NHẤT**, **DANH SÁCH TUYẾN**: đổi chế độ xem bên phải.
   - **SO SÁNH THUẬT TOÁN**, **MÔ PHỎNG XE**: các công cụ phân tích.
   - **🔒 QUẢN LÝ TUYẾN / TRẠM**: cần đăng nhập quản trị.
5. Nút **▦ Bảng Dijkstra** mở bảng từng bước. Phím tắt trong bảng: `←` `→` lùi / tới một bước, `Space` chạy / dừng, `Home` `End` về đầu / cuối.

## Đăng nhập quản trị

Vào **🔒 QUẢN LÝ TUYẾN / TRẠM** sẽ hiện hộp đăng nhập.

| Tài khoản | Mật khẩu mặc định |
|---|---|
| `admin` | `admin123` |

- Mật khẩu có thể đổi trong màn hình quản lý; mật khẩu được lưu dạng băm, không lưu chữ thuần.
- Sai quá 5 lần thì hộp đăng nhập đóng lại.
- Đóng màn hình quản lý là đăng xuất; lần sau vào phải đăng nhập lại.
- Các chức năng tài khoản hành khách / tài xế đã có sẵn trong mã nguồn nhưng được ẩn ở bản demo.

## Dữ liệu

| Thư mục | Nội dung |
|---|---|
| `Data/demo_nho` | Mô hình DEMO: lưới giao lộ nhỏ, 16 trạm, 4 tuyến, một số địa điểm. Tự tạo, chạy offline |
| `Data/hcm_q1_3_5_10` | Khu vực thực tế Q.1, 3, 5, 10 (TP.HCM) từ OpenStreetMap, tải về khi bấm **⬇ Bản đồ thật** |
| `Data/pois_seed.csv` | Địa điểm mẫu: bệnh viện, trường học, chợ, công viên |

Mỗi khu vực gồm `nodes.csv` (giao lộ), `edges.csv` (đoạn đường), `stops.csv` (trạm), `routes.csv` (tuyến xe buýt). Chi tiết xem `Data/README.txt`.

## Cấu trúc thư mục

```
BusMap_LTDT/
├─ Program.cs               Điểm vào chương trình
├─ frmMain*.cs              Form chính: giao diện, sự kiện, bảng Dijkstra, mô phỏng
├─ Routing/                 Đồ thị đường, Dijkstra / A*, tuyến xe buýt, gợi ý chuyến đi, nhập dữ liệu OSM
├─ Mapping/                 Vẽ bản đồ và đồ thị (GMap.NET)
├─ Services/                Định vị, tài khoản, quyền quản trị
├─ Forms/                   Form phụ: quản trị, đăng nhập, bảng từng bước, mô phỏng, so sánh, địa điểm
└─ Data/                    Dữ liệu demo và dữ liệu khu vực thực tế (CSV)
```

## Xử lý sự cố

| Vấn đề | Cách xử lý |
|---|---|
| Không build được, thiếu GMap | Chuột phải solution, **Restore NuGet Packages** rồi Build lại |
| Bản đồ nền trống | Cần Internet để tải ảnh nền; mô hình DEMO vẫn tìm đường bình thường |
| Bấm **⬇ Bản đồ thật** báo lỗi | Kiểm tra mạng rồi bấm lại; dữ liệu đã tải được giữ lại, không phải tải lại |
| Quên mật khẩu quản trị | Xóa file `admin.cfg` trong thư mục `Data` (cạnh file chạy, thường là `bin\Debug\Data`) để về `admin` / `admin123` |
| Giao diện bị cắt chữ | Đặt Windows Scaling 100% hoặc 125% rồi mở lại ứng dụng |

## Nhóm thực hiện

| STT | Thành viên | Phần phụ trách |
|---|---|---|
| 1 | Nguyễn Xuân Thiết | Khởi tạo dự án, cấu hình, tích hợp, release |
| 2 | Trần Hoàng Anh Khoa |Đồ thị, Dijkstra, A*, dữ liệu demo |
| 3 | Lê Trần Anh Khoa | Vẽ bản đồ, dữ liệu TP.HCM, định vị, địa điểm |
| 4 | Nguyễn Thái Kha | Tuyến xe, gợi ý tuyến, quản trị |
| 5 | Lê Minh Tài | Bảng chạy từng bước, mô phỏng, so sánh |

## Quy trình Git

Nhánh `main` là bản nộp, `develop` để tích hợp, `feature/*` cho từng chức năng. Mỗi chức năng làm trên nhánh riêng, tạo Pull Request vào `develop` (Create a merge commit), cuối cùng gộp `develop` vào `main` và gắn tag `v1.0`. Commit theo dạng `feat:`, `fix:`, `refactor:`, `docs:`.

## Dữ liệu và bản quyền

Dữ liệu đường, trạm, tuyến xe buýt lấy từ © OpenStreetMap contributors (giấy phép ODbL). Dữ liệu DEMO do nhóm tự tạo phục vụ học tập.
