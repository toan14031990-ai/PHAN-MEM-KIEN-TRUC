using System.Linq;
using ClosedXML.Excel;
using NhaXuong.DuToan.MoHinh.LapDuToan;

namespace NhaXuong.DuToan.MoHinh.Xuat
{
    /// <summary>
    /// Tệp khối lượng để nhập vào G8 (chức năng nhập dữ liệu từ Excel): một sheet, dòng tiêu đề STT | Mã hiệu | Nội dung công việc | Đơn vị | Khối lượng,
    /// dòng hạng mục (A, B…) không có mã, dòng diễn giải để trống mã và đơn vị. Đơn vị và khối lượng theo đơn vị định mức (100m2, m3…) để G8 nhận đúng mã.
    /// Dự toán toàn bộ công trình có thêm dòng phần (I, II, III) trên các hạng mục, như cây hạng mục của G8.
    /// Bố cục này là cách nhập thông dụng của các phần mềm dự toán; chưa thử trên bản G8 thật nên có thể phải chỉnh tên cột khi ghép.
    /// </summary>
    public static class XuatNhapG8
    {
        public static void Xuat(KetQuaDuToan kq, string duongDan, bool kemDienGiai = true)
        {
            using var wb = new XLWorkbook();
            wb.Style.Font.FontName = "Times New Roman";
            var ws = wb.AddWorksheet("Khoi luong");
            ws.Cell(1, 1).Value = "STT"; ws.Cell(1, 2).Value = "Mã hiệu"; ws.Cell(1, 3).Value = "Nội dung công việc"; ws.Cell(1, 4).Value = "Đơn vị"; ws.Cell(1, 5).Value = "Khối lượng"; ws.Cell(1, 6).Value = "Ghi chú";
            ws.Range(1, 1, 1, 6).Style.Font.SetBold();
            int r = 2, hm = 0, ph = 0;
            string[] La = { "I", "II", "III", "IV", "V", "VI" };
            string? phanTruoc = null;
            foreach (var g in kq.Dong.GroupBy(d => (d.KhoiLuong.Phan, d.KhoiLuong.HangMuc)).Select(g => (Key: g.Key.HangMuc, Phan: g.Key.Phan, Ds: g.ToList())))
            {
                if (g.Phan.Length > 0 && g.Phan != phanTruoc)
                {
                    ws.Cell(r, 1).Value = La[System.Math.Min(ph++, La.Length - 1)];
                    ws.Cell(r, 3).Value = g.Phan;
                    ws.Range(r, 1, r, 6).Style.Font.SetBold().Font.SetFontSize(12);
                    r++;
                    phanTruoc = g.Phan;
                    hm = 0;
                }
                ws.Cell(r, 1).Value = ((char)('A' + hm++)).ToString();
                ws.Cell(r, 3).Value = g.Key;
                ws.Range(r, 1, r, 6).Style.Font.SetBold();
                r++;
                foreach (var d in g.Ds)
                {
                    ws.Cell(r, 1).Value = d.Stt;
                    ws.Cell(r, 2).Value = d.Ma?.MaHieu ?? "";
                    ws.Cell(r, 3).Value = d.KhoiLuong.MoTa;
                    ws.Cell(r, 4).Value = d.DonVi;
                    ws.Cell(r, 5).Value = System.Math.Round(d.KhoiLuongDm, 4);
                    ws.Cell(r, 6).Value = d.DanhDau;
                    r++;
                    if (!kemDienGiai) continue;
                    foreach (var dg in d.KhoiLuong.DienGiai)
                    {
                        ws.Cell(r, 3).Value = dg.NoiDung;
                        ws.Cell(r, 3).Style.Font.SetItalic();
                        r++;
                    }
                }
            }
            ws.Column(1).Width = 6; ws.Column(2).Width = 16; ws.Column(3).Width = 90; ws.Column(4).Width = 9; ws.Column(5).Width = 14; ws.Column(6).Width = 40;
            ws.Column(5).Style.NumberFormat.Format = "0.0000";
            wb.SaveAs(duongDan);
        }
    }
}
