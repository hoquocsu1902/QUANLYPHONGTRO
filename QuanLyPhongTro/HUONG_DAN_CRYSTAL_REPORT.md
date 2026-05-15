# Hướng dẫn tạo Crystal Report (file .rpt)

File .rpt là file nhị phân, phải tạo bằng tay trong Visual Studio.
Làm theo các bước dưới đây — mỗi bước có ảnh hướng dẫn trong Crystal Report Designer.

---

## BaoCaoHoaDonThang.rpt

### Bước 1: Tạo file .rpt

1. Chuột phải thư mục `Reports` trong Solution Explorer
2. Add → New Item → Crystal Reports
3. Đặt tên: `BaoCaoHoaDonThang.rpt`
4. Chọn **"Using the Report Wizard"** → **Standard**

---

### Bước 2: Thêm DataSource

1. Trong wizard, chọn **"ADO.NET (XML)"**
2. Click **"Make New Connection"** → chọn DataTable từ code:
   - Dùng `DichVuXuatFile.TaoBangDuLieuHoaDon()` để tạo schema
   - Hoặc tạo file XML schema từ DataTable và import vào

---

### Bước 3: Chọn fields hiển thị (Details section)

Kéo các field sau vào vùng **Details**:

| Field DB         | Tên cột trên report |
|------------------|---------------------|
| TenPhong         | Phòng               |
| HoTenKhach       | Khách thuê          |
| TienPhong        | Tiền phòng          |
| SoDienDung       | Số điện (kWh)       |
| TienDien         | Tiền điện           |
| SoNuocDung       | Số nước (m³)        |
| TienNuoc         | Tiền nước           |
| TienDichVuKhac   | DV khác             |
| TongTien         | Tổng cộng           |
| TrangThaiText    | Trạng thái          |

---

### Bước 4: Thêm Header

Trong vùng **Report Header**, thêm:
- TextObject: "BẢNG KÊ HÓA ĐƠN TIỀN THUÊ PHÒNG"
- FieldObject: Parameter `{?TenNhaTro}` — tên nhà trọ
- FormulaField: `"Tháng " & {?Thang} & "/" & {?Nam}`

Trong vùng **Page Header**: tên các cột (in đậm, nền xanh)

---

### Bước 5: Thêm Footer tổng cộng

Trong vùng **Report Footer**:
- TextObject: "TỔNG DOANH THU:"
- SummaryField: `Sum({HoaDon.TongTien})` → format `#,##0`

Trong vùng **Page Footer**:
- TextObject: `"Trang " & PageNumber & "/" & TotalPageCount`
- TextObject: `"In ngày: " & CurrentDate`

---

### Bước 6: Thêm Formula Fields (Chương 5 - 5.3.4)

Trong **Field Explorer → Formula Fields**, tạo:

```
// @TienDienText
"Điện: " & {HoaDon.SoDienDung} & " kWh × 3,800đ = " & ToText({HoaDon.TienDien}, 0, ",")& "đ"

// @TienNuocText
"Nước: " & {HoaDon.SoNuocDung} & " m³ × 15,000đ = " & ToText({HoaDon.TienNuoc}, 0, ",") & "đ"

// @TrangThaiMau — dùng trong Highlighting Expert
If {HoaDon.TrangThaiText} = "Quá hạn" Then crRed
Else If {HoaDon.TrangThaiText} = "Đã thanh toán" Then crGreen
Else crBlack
```

---

### Bước 7: Section Expert — alternating color

1. Right-click vùng Details → **Section Expert**
2. Tab **Color**: tick **"Color"** → formula:
   ```
   If RecordNumber Mod 2 = 0 Then crWhite Else RGB(240, 248, 255)
   ```

---

### Bước 8: Thêm Parameters

Trong **Field Explorer → Parameter Fields**:
- `{?TenNhaTro}` — String
- `{?Thang}`     — Number
- `{?Nam}`       — Number

---

## BaoCaoHopDong.rpt

### Tương tự BaoCaoHoaDonThang.rpt nhưng:

**DataTable cần tạo trong DichVuXuatFile:**
```csharp
bang.Columns.Add("MaHopDong",   typeof(int));
bang.Columns.Add("TenPhong",    typeof(string));
bang.Columns.Add("HoTenKhach",  typeof(string));
bang.Columns.Add("NgayBatDau",  typeof(DateTime));
bang.Columns.Add("NgayKetThuc", typeof(DateTime));
bang.Columns.Add("GiaThue",     typeof(decimal));
bang.Columns.Add("TienCoc",     typeof(decimal));
bang.Columns.Add("TrangThai",   typeof(string));
```

**Grouping (Chương 5 - 5.2.4):**
1. Insert → Group → chọn field `TenPhong` → A to Z
2. Kéo TextObject tên phòng vào **Group Header**
3. Tạo SummaryField `Sum(GiaThue)` vào **Group Footer**
4. Tick **"New Page Before"** ở Group Header nếu cần mỗi phòng 1 trang

**Parameter lọc trạng thái:**
```
// Thêm vào Select Expert → Record
{HoaDon.TrangThai} = {?TrangThai} Or {?TrangThai} = "Tất cả"
```

---

## Bind Crystal Report vào WPF (đã có trong DichVuXuatFile.cs)

Đoạn code quan trọng khi nhúng CrystalReportViewer vào Window:

```csharp
// Trong GiaoDienBaoCao.xaml.cs (code-behind duy nhất được phép có logic)
private void HienThiBaoCao(string duongDanRpt, DataTable bangDuLieu)
{
    var reportDoc = new ReportDocument();
    reportDoc.Load(duongDanRpt);
    reportDoc.SetDataSource(bangDuLieu);

    // CrystalReportViewer là WinForms control — cần WindowsFormsHost
    crystalReportViewer.ReportSource = reportDoc;
}
```

```xml
<!-- Trong XAML — cần WindowsFormsHost để dùng CrystalReportViewer -->
<WindowsFormsHost>
    <crystal:CrystalReportViewer x:Name="crystalReportViewer"
                                  AutoSize="True"
                                  ActiveViewIndex="-1"/>
</WindowsFormsHost>
```
