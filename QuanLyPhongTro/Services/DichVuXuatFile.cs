using System.IO;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Services
{
    /// <summary>
    /// Xuất PDF (iTextSharp) và Excel (EPPlus) — TV3
    /// Chương 4 (4.5.3 async), Chương 5 (xuất báo cáo)
    /// </summary>
    public class DichVuXuatFile
    {
        private readonly string _thuMucXuat;

        public DichVuXuatFile()
        {
            _thuMucXuat = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "QuanLyPhongTro", "BaoCao");
            Directory.CreateDirectory(_thuMucXuat);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        private static BaseFont TaoBaseFont()
        {
            var thuMucFontWindows = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            var ungVien = new[]
            {
                Path.Combine(thuMucFontWindows, "arial.ttf"),
                Path.Combine(thuMucFontWindows, "segoeui.ttf"),
                "/System/Library/Fonts/Supplemental/Arial Unicode.ttf",
                "/System/Library/Fonts/Supplemental/Arial.ttf",
            };

            foreach (var duongDanFont in ungVien)
            {
                if (!File.Exists(duongDanFont)) continue;
                try
                {
                    return BaseFont.CreateFont(duongDanFont, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                }
                catch
                {
                    // Font fallback bên dưới vẫn cho phép export không crash.
                }
            }

            return BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, false);
        }

        private static string Tien(decimal giaTri) => $"{giaTri:#,##0} đ";

        private static decimal TinhDaThu(HoaDon hoaDon)
        {
            var daThu = hoaDon.ThanhToans?.Sum(t => t.SoTien) ?? 0m;
            if (daThu > 0) return Math.Min(daThu, hoaDon.TongTien);
            return hoaDon.TrangThaiThanhToan == TrangThaiThanhToan.DaThanhToan
                ? hoaDon.TongTien
                : 0m;
        }

        private static decimal TinhConLai(HoaDon hoaDon)
            => Math.Max(0, hoaDon.TongTien - TinhDaThu(hoaDon));

        // =================================================================
        // 1. Xuất hóa đơn đơn lẻ → PDF
        // =================================================================
        public async Task<string> XuatHoaDonPdfAsync(HoaDon hd)
        {
            string tenFile = $"HoaDon_{hd.MaHoaDon}_T{hd.Thang:00}-{hd.Nam}.pdf";
            string duongDan = Path.Combine(_thuMucXuat, tenFile);

            await Task.Run(() =>
            {
                using var doc = new Document(PageSize.A5, 30, 30, 40, 40);
                using var writer = PdfWriter.GetInstance(doc, new FileStream(duongDan, FileMode.Create));
                doc.Open();

                // Font hỗ trợ tiếng Việt
                var baseFont = TaoBaseFont();
                var fontTitle = new Font(baseFont, 14, Font.BOLD);
                var fontHead  = new Font(baseFont, 10, Font.BOLD);
                var fontNorm  = new Font(baseFont, 10);

                // Tiêu đề
                var tieude = new Paragraph("HÓA ĐƠN TIỀN PHÒNG", fontTitle)
                    { Alignment = Element.ALIGN_CENTER };
                doc.Add(tieude);
                doc.Add(new Paragraph($"Tháng {hd.Thang}/{hd.Nam}", fontHead) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph(" "));

                // Thông tin phòng
                doc.Add(new Paragraph($"Phòng: {hd.Phong?.TenPhong ?? hd.MaPhong.ToString()}", fontNorm));
                doc.Add(new Paragraph($"Ngày lập: {hd.NgayTao:dd/MM/yyyy}", fontNorm));
                doc.Add(new Paragraph(" "));

                // Bảng chi tiết
                var table = new PdfPTable(3) { WidthPercentage = 100 };
                table.SetWidths(new float[] { 4, 2, 2 });

                void AddCell(string text, Font font, int align = Element.ALIGN_LEFT)
                {
                    var cell = new PdfPCell(new Phrase(text, font))
                    { HorizontalAlignment = align, Padding = 6 };
                    table.AddCell(cell);
                }

                // Header
                AddCell("Khoản mục",   fontHead, Element.ALIGN_CENTER);
                AddCell("Số lượng",    fontHead, Element.ALIGN_CENTER);
                AddCell("Thành tiền",  fontHead, Element.ALIGN_CENTER);

                AddCell("Tiền phòng",  fontNorm); AddCell("1 tháng",      fontNorm); AddCell(Tien(hd.TienPhong), fontNorm, Element.ALIGN_RIGHT);
                AddCell("Tiền điện",   fontNorm); AddCell($"{hd.SoDienDung:#,##0} kWh", fontNorm); AddCell(Tien(hd.TienDien),  fontNorm, Element.ALIGN_RIGHT);
                AddCell("Tiền nước",   fontNorm); AddCell($"{hd.SoNuocDung:#,##0} m³",  fontNorm); AddCell(Tien(hd.TienNuoc),  fontNorm, Element.ALIGN_RIGHT);
                if (hd.TienDichVuKhac > 0)
                {
                    AddCell("Dịch vụ khác", fontNorm); AddCell("", fontNorm); AddCell(Tien(hd.TienDichVuKhac), fontNorm, Element.ALIGN_RIGHT);
                }

                // Tổng
                var cellTong = new PdfPCell(new Phrase("TỔNG CỘNG", fontHead)) { Colspan = 2, HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 6 };
                table.AddCell(cellTong);
                table.AddCell(new PdfPCell(new Phrase(Tien(hd.TongTien), fontHead)) { HorizontalAlignment = Element.ALIGN_RIGHT, Padding = 6 });

                doc.Add(table);
                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph($"Trạng thái: {hd.TenTrangThai}", fontHead));
                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph($"Footer: Xuất từ phần mềm Quản Lý Phòng Trọ - {DateTime.Now:dd/MM/yyyy HH:mm}", fontNorm)
                    { Alignment = Element.ALIGN_CENTER });
                doc.Close();
            });

            return duongDan;
        }

        // Crystal Report placeholder (thay thế bằng PDF)
        public Task<string> XuatHoaDonCrystalReportAsync(HoaDon hd) => XuatHoaDonPdfAsync(hd);

        // =================================================================
        // 2. Xuất báo cáo tháng → Excel
        // =================================================================
        public async Task<string> XuatBaoCaoThangExcelAsync(List<HoaDon> dsHoaDon)
        {
            if (!dsHoaDon.Any())
                throw new InvalidOperationException("Không có dữ liệu hóa đơn để xuất.");

            var thang = dsHoaDon.First().Thang;
            var nam   = dsHoaDon.First().Nam;
            string tenFile  = $"BaoCao_T{thang:00}-{nam}.xlsx";
            string duongDan = Path.Combine(_thuMucXuat, tenFile);

            await Task.Run(() =>
            {
                using var package = new ExcelPackage();
                var ws = package.Workbook.Worksheets.Add($"Tháng {thang}/{nam}");
                ws.HeaderFooter.OddHeader.CenteredText = $"Báo cáo doanh thu tháng {thang}/{nam}";
                ws.HeaderFooter.OddFooter.CenteredText = "Quản Lý Phòng Trọ";

                // Header
                ws.Cells["A1"].Value = $"BÁO CÁO DOANH THU THÁNG {thang}/{nam}";
                ws.Cells["A1:J1"].Merge = true;
                ws.Cells["A1"].Style.Font.Size = 14;
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                string[] headers = { "STT", "Phòng", "Tiền phòng", "Điện (kWh)", "Tiền điện", "Nước (m³)", "Tiền nước", "DV khác", "Tổng tiền", "Trạng thái" };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[3, i + 1].Value = headers[i];
                    ws.Cells[3, i + 1].Style.Font.Bold = true;
                    ws.Cells[3, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[3, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(21, 118, 210));
                    ws.Cells[3, i + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                    ws.Cells[3, i + 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                }

                int row = 4;
                foreach (var hd in dsHoaDon.OrderBy(h => h.Phong?.SoPhong))
                {
                    ws.Cells[row, 1].Value  = row - 3;
                    ws.Cells[row, 2].Value  = hd.Phong?.TenPhong ?? $"Phòng {hd.MaPhong}";
                    ws.Cells[row, 3].Value  = (double)hd.TienPhong;
                    ws.Cells[row, 4].Value  = hd.SoDienDung;
                    ws.Cells[row, 5].Value  = (double)hd.TienDien;
                    ws.Cells[row, 6].Value  = hd.SoNuocDung;
                    ws.Cells[row, 7].Value  = (double)hd.TienNuoc;
                    ws.Cells[row, 8].Value  = (double)hd.TienDichVuKhac;
                    ws.Cells[row, 9].Value  = (double)hd.TongTien;
                    ws.Cells[row, 10].Value = hd.TenTrangThai;

                    // Format tiền
                    for (int c = 3; c <= 9; c++)
                        ws.Cells[row, c].Style.Numberformat.Format = "#,##0";

                    if (row % 2 == 0)
                    {
                        ws.Cells[row, 1, row, 10].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        ws.Cells[row, 1, row, 10].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(240, 248, 255));
                    }
                    row++;
                }

                // Dòng tổng
                ws.Cells[row, 1].Value = "TỔNG CỘNG";
                ws.Cells[row, 1, row, 2].Merge = true;
                ws.Cells[row, 3].Formula = $"SUM(C4:C{row-1})";
                ws.Cells[row, 5].Formula = $"SUM(E4:E{row-1})";
                ws.Cells[row, 7].Formula = $"SUM(G4:G{row-1})";
                ws.Cells[row, 9].Formula = $"SUM(I4:I{row-1})";
                ws.Cells[row, 1, row, 10].Style.Font.Bold = true;
                for (int c = 1; c <= 10; c++)
                    ws.Cells[row, c].Style.Numberformat.Format = "#,##0";

                ws.View.FreezePanes(4, 1);
                ws.Cells[ws.Dimension.Address].AutoFitColumns();
                package.SaveAs(new FileInfo(duongDan));
            });

            return duongDan;
        }

        // =================================================================
        // 3. Xuất báo cáo năm nâng cao → PDF
        // =================================================================
        public async Task<string> XuatBaoCaoNamPdfAsync(int nam, List<HoaDon> dsHoaDon, List<Phong> dsPhong)
        {
            string tenFile  = $"BaoCaoNam_{nam}.pdf";
            string duongDan = Path.Combine(_thuMucXuat, tenFile);

            await Task.Run(() =>
            {
                using var doc = new Document(PageSize.A4.Rotate(), 30, 30, 40, 40);
                using var writer = PdfWriter.GetInstance(doc, new FileStream(duongDan, FileMode.Create));
                doc.Open();

                var baseFont = TaoBaseFont();
                var fontTitle = new Font(baseFont, 16, Font.BOLD);
                var fontHead  = new Font(baseFont, 10, Font.BOLD);
                var fontNorm  = new Font(baseFont, 9);
                var fontSmall = new Font(baseFont, 8);

                PdfPCell Cell(string text, Font font, int align = Element.ALIGN_LEFT)
                    => new(new Phrase(text, font)) { HorizontalAlignment = align, Padding = 5 };

                var tongPhaiThu = dsHoaDon.Sum(h => h.TongTien);
                var daThu = dsHoaDon.Sum(TinhDaThu);
                var chuaThu = dsHoaDon.Sum(TinhConLai);

                doc.Add(new Paragraph($"BÁO CÁO DOANH THU NĂM {nam}", fontTitle) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}", fontNorm) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph(" "));

                doc.Add(new Paragraph($"Tổng hóa đơn: {dsHoaDon.Count:#,##0}", fontNorm));
                doc.Add(new Paragraph($"Tổng phải thu: {Tien(tongPhaiThu)}", fontNorm));
                doc.Add(new Paragraph($"Đã thu: {Tien(daThu)}", fontNorm));
                doc.Add(new Paragraph($"Chưa thu/quá hạn: {Tien(chuaThu)}", fontNorm));
                doc.Add(new Paragraph(
                    $"Tình trạng phòng: Trống {dsPhong.Count(p => p.TrangThai == TrangThaiPhong.Trong)}, " +
                    $"Đang thuê {dsPhong.Count(p => p.TrangThai == TrangThaiPhong.DangThue)}, " +
                    $"Đang sửa {dsPhong.Count(p => p.TrangThai == TrangThaiPhong.DangSua)}",
                    fontNorm));
                doc.Add(new Paragraph(" "));

                var table = new PdfPTable(5) { WidthPercentage = 100, HorizontalAlignment = Element.ALIGN_CENTER };
                table.SetWidths(new float[] { 1.4f, 1.6f, 2.4f, 2.4f, 2.4f });
                table.AddCell(Cell("Tháng", fontHead, Element.ALIGN_CENTER));
                table.AddCell(Cell("Số HĐ", fontHead, Element.ALIGN_CENTER));
                table.AddCell(Cell("Đã thu", fontHead, Element.ALIGN_RIGHT));
                table.AddCell(Cell("Chưa thu", fontHead, Element.ALIGN_RIGHT));
                table.AddCell(Cell("Tổng phải thu", fontHead, Element.ALIGN_RIGHT));

                for (int i = 1; i <= 12; i++)
                {
                    var dsThang = dsHoaDon.Where(h => h.Thang == i).ToList();
                    var daThuThang = dsThang.Sum(TinhDaThu);
                    var tongThang = dsThang.Sum(h => h.TongTien);

                    table.AddCell(Cell($"Tháng {i}", fontNorm));
                    table.AddCell(Cell(dsThang.Count.ToString(), fontNorm, Element.ALIGN_CENTER));
                    table.AddCell(Cell(Tien(daThuThang), fontNorm, Element.ALIGN_RIGHT));
                    table.AddCell(Cell(Tien(dsThang.Sum(TinhConLai)), fontNorm, Element.ALIGN_RIGHT));
                    table.AddCell(Cell(Tien(tongThang), fontNorm, Element.ALIGN_RIGHT));
                }
                doc.Add(table);

                var noDong = dsHoaDon
                    .Where(h => h.TrangThaiThanhToan != TrangThaiThanhToan.DaThanhToan && TinhConLai(h) > 0)
                    .OrderByDescending(h => h.SoNgayQuaHan)
                    .ThenByDescending(TinhConLai)
                    .Take(10)
                    .ToList();
                if (noDong.Any())
                {
                    doc.Add(new Paragraph(" "));
                    doc.Add(new Paragraph("DANH SÁCH NỢ ĐỌNG/CHƯA THU", fontHead));

                    var tableNo = new PdfPTable(5) { WidthPercentage = 100 };
                    tableNo.SetWidths(new float[] { 2.2f, 1.4f, 1.2f, 2.2f, 1.4f });
                    tableNo.AddCell(Cell("Phòng", fontHead, Element.ALIGN_CENTER));
                    tableNo.AddCell(Cell("Tháng", fontHead, Element.ALIGN_CENTER));
                    tableNo.AddCell(Cell("Năm", fontHead, Element.ALIGN_CENTER));
                    tableNo.AddCell(Cell("Số tiền", fontHead, Element.ALIGN_RIGHT));
                    tableNo.AddCell(Cell("Trạng thái", fontHead, Element.ALIGN_CENTER));

                    foreach (var hd in noDong)
                    {
                        tableNo.AddCell(Cell(hd.Phong?.TenPhong ?? $"Phòng {hd.MaPhong}", fontSmall));
                        tableNo.AddCell(Cell(hd.Thang.ToString(), fontSmall, Element.ALIGN_CENTER));
                        tableNo.AddCell(Cell(hd.Nam.ToString(), fontSmall, Element.ALIGN_CENTER));
                        tableNo.AddCell(Cell(Tien(TinhConLai(hd)), fontSmall, Element.ALIGN_RIGHT));
                        tableNo.AddCell(Cell(hd.TenTrangThai, fontSmall, Element.ALIGN_CENTER));
                    }
                    doc.Add(tableNo);
                }

                doc.Add(new Paragraph(" "));
                doc.Add(new Paragraph("Footer: Báo cáo tạo tự động từ phần mềm Quản Lý Phòng Trọ.", fontSmall)
                    { Alignment = Element.ALIGN_CENTER });
                doc.Close();
            });

            return duongDan;
        }

        // Giữ tên cũ để các chỗ gọi cũ không lỗi; nội dung dùng PDF thay thế Crystal Report.
        public Task<string> XuatBaoCaoCrystalReportAsync(int nam)
            => XuatBaoCaoNamPdfAsync(nam, new List<HoaDon>(), new List<Phong>());

        // =================================================================
        // 4. Xuất báo cáo năm nâng cao → Excel nhiều sheet
        // =================================================================
        public async Task<string> XuatBaoCaoNamExcelAsync(int nam, List<HoaDon> dsHoaDon, List<Phong> dsPhong)
        {
            string tenFile = $"BaoCaoNam_{nam}.xlsx";
            string duongDan = Path.Combine(_thuMucXuat, tenFile);

            await Task.Run(() =>
            {
                using var package = new ExcelPackage();

                var ws = package.Workbook.Worksheets.Add("Tổng hợp");
                ws.HeaderFooter.OddHeader.CenteredText = $"Báo cáo doanh thu năm {nam}";
                ws.HeaderFooter.OddFooter.CenteredText = "Quản Lý Phòng Trọ";

                ws.Cells["A1"].Value = $"BÁO CÁO DOANH THU NĂM {nam}";
                ws.Cells["A1:F1"].Merge = true;
                ws.Cells["A1"].Style.Font.Bold = true;
                ws.Cells["A1"].Style.Font.Size = 15;
                ws.Cells["A1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                var tongPhaiThu = dsHoaDon.Sum(h => h.TongTien);
                var daThu = dsHoaDon.Sum(TinhDaThu);
                var chuaThu = dsHoaDon.Sum(TinhConLai);

                ws.Cells["A3"].Value = "Tổng hóa đơn";
                ws.Cells["B3"].Value = dsHoaDon.Count;
                ws.Cells["C3"].Value = "Tổng phải thu";
                ws.Cells["D3"].Value = (double)tongPhaiThu;
                ws.Cells["E3"].Value = "Đã thu";
                ws.Cells["F3"].Value = (double)daThu;
                ws.Cells["C4"].Value = "Chưa thu/quá hạn";
                ws.Cells["D4"].Value = (double)chuaThu;
                ws.Cells["A3:F4"].Style.Font.Bold = true;
                ws.Cells["D3:F4"].Style.Numberformat.Format = "#,##0";

                string[] headers = { "Tháng", "Số HĐ", "Đã thu", "Chưa thu", "Tổng phải thu", "Tỷ lệ thu" };
                for (int i = 0; i < headers.Length; i++)
                {
                    ws.Cells[6, i + 1].Value = headers[i];
                    ws.Cells[6, i + 1].Style.Font.Bold = true;
                    ws.Cells[6, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                    ws.Cells[6, i + 1].Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(21, 118, 210));
                    ws.Cells[6, i + 1].Style.Font.Color.SetColor(System.Drawing.Color.White);
                }

                for (int thang = 1; thang <= 12; thang++)
                {
                    int row = thang + 6;
                    var dsThang = dsHoaDon.Where(h => h.Thang == thang).ToList();
                    var daThuThang = dsThang.Sum(TinhDaThu);
                    var conLaiThang = dsThang.Sum(TinhConLai);
                    var tongThang = dsThang.Sum(h => h.TongTien);

                    ws.Cells[row, 1].Value = thang;
                    ws.Cells[row, 2].Value = dsThang.Count;
                    ws.Cells[row, 3].Value = (double)daThuThang;
                    ws.Cells[row, 4].Value = (double)conLaiThang;
                    ws.Cells[row, 5].Value = (double)tongThang;
                    ws.Cells[row, 6].Value = tongThang == 0 ? 0 : (double)(daThuThang / tongThang);
                    ws.Cells[row, 3, row, 5].Style.Numberformat.Format = "#,##0";
                    ws.Cells[row, 6].Style.Numberformat.Format = "0.0%";
                }

                int tongRow = 19;
                ws.Cells[tongRow, 1].Value = "TỔNG CỘNG";
                ws.Cells[tongRow, 2].Formula = "SUM(B7:B18)";
                ws.Cells[tongRow, 3].Formula = "SUM(C7:C18)";
                ws.Cells[tongRow, 4].Formula = "SUM(D7:D18)";
                ws.Cells[tongRow, 5].Formula = "SUM(E7:E18)";
                ws.Cells[tongRow, 6].Formula = "IF(E19=0,0,C19/E19)";
                ws.Cells[tongRow, 1, tongRow, 6].Style.Font.Bold = true;
                ws.Cells[tongRow, 3, tongRow, 5].Style.Numberformat.Format = "#,##0";
                ws.Cells[tongRow, 6].Style.Numberformat.Format = "0.0%";
                ws.View.FreezePanes(7, 1);

                var wsChiTiet = package.Workbook.Worksheets.Add("Chi tiết hóa đơn");
                string[] detailHeaders = { "Tháng", "Phòng", "Tiền phòng", "Tiền điện", "Tiền nước", "DV khác", "Tổng tiền", "Đã thu", "Còn lại", "Trạng thái" };
                for (int i = 0; i < detailHeaders.Length; i++)
                {
                    wsChiTiet.Cells[1, i + 1].Value = detailHeaders[i];
                    wsChiTiet.Cells[1, i + 1].Style.Font.Bold = true;
                }

                int detailRow = 2;
                foreach (var hd in dsHoaDon.OrderBy(h => h.Thang).ThenBy(h => h.Phong?.SoPhong))
                {
                    wsChiTiet.Cells[detailRow, 1].Value = hd.Thang;
                    wsChiTiet.Cells[detailRow, 2].Value = hd.Phong?.TenPhong ?? $"Phòng {hd.MaPhong}";
                    wsChiTiet.Cells[detailRow, 3].Value = (double)hd.TienPhong;
                    wsChiTiet.Cells[detailRow, 4].Value = (double)hd.TienDien;
                    wsChiTiet.Cells[detailRow, 5].Value = (double)hd.TienNuoc;
                    wsChiTiet.Cells[detailRow, 6].Value = (double)hd.TienDichVuKhac;
                    wsChiTiet.Cells[detailRow, 7].Value = (double)hd.TongTien;
                    wsChiTiet.Cells[detailRow, 8].Value = (double)TinhDaThu(hd);
                    wsChiTiet.Cells[detailRow, 9].Value = (double)TinhConLai(hd);
                    wsChiTiet.Cells[detailRow, 10].Value = hd.TenTrangThai;
                    wsChiTiet.Cells[detailRow, 3, detailRow, 9].Style.Numberformat.Format = "#,##0";
                    detailRow++;
                }
                wsChiTiet.View.FreezePanes(2, 1);

                var wsPhong = package.Workbook.Worksheets.Add("Tình trạng phòng");
                wsPhong.Cells["A1"].Value = "Trạng thái";
                wsPhong.Cells["B1"].Value = "Số lượng";
                wsPhong.Cells["A1:B1"].Style.Font.Bold = true;
                var trangThai = new[]
                {
                    ("Trống", dsPhong.Count(p => p.TrangThai == TrangThaiPhong.Trong)),
                    ("Đang thuê", dsPhong.Count(p => p.TrangThai == TrangThaiPhong.DangThue)),
                    ("Đang sửa", dsPhong.Count(p => p.TrangThai == TrangThaiPhong.DangSua)),
                };
                for (int i = 0; i < trangThai.Length; i++)
                {
                    wsPhong.Cells[i + 2, 1].Value = trangThai[i].Item1;
                    wsPhong.Cells[i + 2, 2].Value = trangThai[i].Item2;
                }

                foreach (var sheet in package.Workbook.Worksheets)
                    sheet.Cells[sheet.Dimension.Address].AutoFitColumns();

                package.SaveAs(new FileInfo(duongDan));
            });

            return duongDan;
        }
    }
}
