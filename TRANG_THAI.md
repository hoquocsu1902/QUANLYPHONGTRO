# TRẠNG THÁI DỰ ÁN — QuanLyPhongTro v3.0 (BẢN NGHIỆM THU)

## Tiến độ tổng thể: sẵn sàng demo cuối kỳ ✅

Bản v3.0 ưu tiên chạy ổn định trên Windows 11 ARM + Visual Studio 2022, dùng WPF .NET 8, MVVM, EF Core 8 và SQLite tự khởi tạo. Crystal Report không được dùng làm dependency bắt buộc; chức năng report được thay bằng xuất PDF/Excel để dễ chạy hơn trong môi trường ARM.

| Thành viên | Module            | File chính                           | Tình trạng |
|------------|-------------------|--------------------------------------|------------|
| TV1        | Phòng             | PhongViewModel, GiaoDienPhong         | ✅ Hoàn chỉnh |
| TV2        | Khách/Hợp đồng    | KhachThueVM, HopDongVM, Views         | ✅ Hoàn chỉnh |
| TV3        | Hóa đơn/Báo cáo  | HoaDonVM, BaoCaoVM, DichVuHoaDon      | ✅ Hoàn chỉnh |
| TV4        | Hạ tầng/Auth      | AppDbContext, DangNhapVM, MainVM       | ✅ Hoàn chỉnh |

## Luồng nghiệp vụ demo bắt buộc

1. Đăng nhập `admin / admin123`
2. Thêm phòng mới, sửa/xóa/tìm kiếm/lọc phòng
3. Thêm khách thuê, kiểm tra CCCD/SĐT/email và chống trùng CCCD
4. Tạo hợp đồng từ phòng trống + khách thuê; phòng chuyển sang Đang thuê
5. Tạo hóa đơn tháng hoặc tạo hàng loạt cho phòng đang thuê
6. Ghi nhận thu tiền; hóa đơn chuyển Đã thanh toán khi thu đủ
7. Xem báo cáo doanh thu năm, tình trạng phòng, nợ đọng
8. Xuất PDF/Excel báo cáo, xuất PDF hóa đơn
9. Đăng nhập `nhanvien / nv123456`; menu Cài đặt bị ẩn/chặn
10. Thanh lý hợp đồng; phòng chuyển lại Trống

## Mapping chương giáo trình → code

| Chương | Nội dung               | File minh họa                        |
|--------|------------------------|--------------------------------------|
| 1      | OOP, IDataErrorInfo    | Phong.cs, KhachThue.cs, HoaDon.cs   |
| 1.4.2  | Regex validation       | KhachThue.cs                         |
| 1.4.3  | Try/catch, xUnit test  | HoaDonViewModelTests.cs              |
| 1.4.4  | Interface, Generic     | IChuaKho.cs, ChuaKhoChung.cs         |
| 2      | WPF Controls           | GiaoDienPhong.xaml, MainWindow.xaml  |
| 2.3.3  | ToolBar, TabControl    | GiaoDienHoaDon.xaml, GiaoDienCaiDat  |
| 3      | MVVM                   | Tất cả *ViewModel.cs                 |
| 3.2.1  | IValueConverter        | ChuyenDoiTrangThai.cs                |
| 3.2.2  | ObservableCollection   | PhongViewModel.cs                    |
| 3.2.3  | INotifyPropertyChanged | BaseViewModel.cs                     |
| 3.3.2  | ICommand/RelayCommand  | LenhChuyenTiep.cs                   |
| 4.2.1  | DbContext/EF Core      | AppDbContext.cs                      |
| 4.2.3  | Data Annotation        | Tất cả Models                        |
| 4.3.1  | CRUD cơ bản            | ChuaKhoChung.cs                     |
| 4.3.4  | Include/navigation     | HopDongViewModel.cs                  |
| 4.4.1  | IDataErrorInfo         | Phong.cs, KhachThue.cs               |
| 4.5.1  | LINQ cơ bản            | DichVuHoaDon.cs                      |
| 4.5.2  | LINQ GroupBy/Aggregate | BaoCaoViewModel.cs                   |
| 4.5.3  | async/await LINQ       | IChuaKho.cs, ChuaKhoChung.cs         |

## Tính năng vượt mức yêu cầu

- ✅ Dashboard doanh thu với biểu đồ cột WPF-native (không cần thư viện ngoài)
- ✅ Xuất PDF hóa đơn đơn lẻ (iTextSharp)
- ✅ Xuất Excel báo cáo tháng/năm (EPPlus) với header, footer, bảng, công thức SUM
- ✅ Report nâng cao theo năm: gom nhóm tháng, tổng phải thu, đã thu, chưa thu, tình trạng phòng, nợ đọng
- ✅ Tạo hóa đơn hàng loạt cho tất cả phòng đang thuê
- ✅ Tự động cập nhật trạng thái quá hạn khi khởi động
- ✅ Đồng hồ real-time trên sidebar
- ✅ Color-coded DataGrid (xanh/vàng/đỏ theo trạng thái)
- ✅ ICollectionView filter client-side (tìm kiếm tức thì không reload DB)
- ✅ Context Menu chuột phải trên DataGrid
- ✅ Seed data đầy đủ (5 phòng, 4 khách, hóa đơn mẫu)
- ✅ Seed tài khoản, cài đặt, hợp đồng, hóa đơn, thanh toán, số đọc idempotent
- ✅ 39 unit tests với FluentAssertions
- ✅ Phân quyền: NhanVien không vào được màn hình Cài đặt
- ✅ Cài đặt giá điện/nước — dùng tự động khi tạo hóa đơn
 
## Lưu ý kỹ thuật

- Database mặc định: SQLite `QuanLyPhongTro.db`, tự tạo khi chạy lần đầu.
- App bật `EnableWindowsTargeting` để có thể build kiểm tra từ macOS; trên Windows/Visual Studio 2022 vẫn chạy như project WPF bình thường.
- Gói PDF `iTextSharp` có thể tạo cảnh báo NU1701 khi build ngoài Windows do package cũ, nhưng vẫn compile; chức năng Excel là phương án report ổn định nhất.

## Tài khoản mặc định
| Tài khoản | Mật khẩu  | Vai trò  |
|-----------|-----------|----------|
| admin     | admin123  | Quản lý  |
| nhanvien  | nv123456  | Nhân viên|

## Cách chạy
1. Mở `QuanLyPhongTro.sln` trong Visual Studio 2022+
2. Restore NuGet packages (tự động)
3. Set startup project: `QuanLyPhongTro`
4. F5 — DB SQLite tự tạo + seed lần đầu chạy
