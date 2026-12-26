using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Cột đã định vị. X, Y là tâm cột (mm). KichThuocX/Y là kích thước ký hiệu theo hai phương.</summary>
    public sealed record CotDinhVi(
        LoaiCot Loai, double X, double Y, double KichThuocX, double KichThuocY,
        string TrucNgang, string TrucDoc, bool TaiKheNhiet)
    {
        /// <summary>Vị trí đọc được, ví dụ "2-A", "1-(A÷B)".</summary>
        public string ViTri => $"{TrucNgang}-{TrucDoc}";

        private readonly double? _xKhung;
        /// <summary>Mặt phẳng khung ngang chứa cột. Khung đầu hồi BTCT có cột rộng khác nhau: tâm cột lệch nhau vì mép ngoài
        /// cùng áp sát tường, nhưng vẫn thuộc một khung.</summary>
        public double XKhung { get => _xKhung ?? X; init => _xKhung = value; }
    }

    /// <summary>Khe nhiệt độ đã xác định: đặt tại trục ngang <see cref="TenTruc"/>.</summary>
    public sealed record KheNhietDinhVi(string TenTruc, double X, double BeRong);

    public static class BoTriCot
    {
        /// <summary>Mã ký hiệu cột trên bản vẽ theo loại.</summary>
        public static string MaCot(LoaiCot c) => c switch { LoaiCot.Bien => "C1", LoaiCot.Giua => "C2", LoaiCot.Hoi => "C3", _ => "C4" };

        /// <summary>Các khung ngang: cột biên, cột giữa cùng mặt phẳng khung, theo thứ tự dọc nhà.
        /// Cột thêm bằng tay đứng lẻ giữa hai khung không tự thành một khung.</summary>
        public static List<IGrouping<double, CotDinhVi>> NhomKhung(IEnumerable<CotDinhVi> cot) =>
            cot.Where(c => c.Loai is LoaiCot.Bien or LoaiCot.Giua).GroupBy(c => Math.Round(c.XKhung)).Where(g => g.Count() > 1).OrderBy(g => g.Key).ToList();

        /// <summary>Xác định vị trí khe nhiệt theo cấu hình (tự động) hoặc theo khai báo, kèm thông báo nêu giới hạn và nguồn tiêu chuẩn.</summary>
        public static List<KheNhietDinhVi> XacDinhKheNhiet(KhoiNha k, LuoiTruc luoi, QuyTacThietKe qt, DanhSachThongBao tb)
        {
            var kq = new List<KheNhietDinhVi>();
            var chinh = luoi.TrucNgangChinh.ToList();
            double L = luoi.ChieuDai, B = luoi.ChieuRong;
            var gh = qt.TimGioiHanKheNhiet(k);
            var kn = k.KheNhiet ?? new KheNhietKhaiBao();

            if (gh == null)
                tb.CanhBao("khoiNha.kheNhiet", "Không tìm thấy giới hạn khe nhiệt trong cấu hình cho loại khung/điều kiện này; bỏ qua kiểm tra khe nhiệt.");
            else
                tb.ThongTin("khoiNha.kheNhiet", $"Giới hạn khoảng cách khe nhiệt: dọc nhà {DinhDang.Met(gh.Doc)}, ngang nhà {DinhDang.Met(gh.Ngang)} ({gh.Nguon}).");

            switch (kn.CheDo)
            {
                case CheDoKheNhiet.Khong:
                    break;
                case CheDoKheNhiet.TheoKhaiBao:
                    foreach (var ten in kn.TaiTruc.Distinct())
                    {
                        var t = chinh.FirstOrDefault(x => x.Ten == ten);
                        if (t != null) kq.Add(new KheNhietDinhVi(t.Ten, t.ToaDo, kn.BeRong));
                    }
                    if (gh != null && L <= gh.Doc && kq.Count > 0)
                        tb.ThongTin("khoiNha.kheNhiet.taiTruc", $"Khe nhiệt đặt theo khai báo; chiều dài {DinhDang.Met(L)} chưa vượt giới hạn {DinhDang.Met(gh.Doc)} nên tiêu chuẩn không bắt buộc.");
                    break;
                default:
                    if (gh != null && L > gh.Doc)
                    {
                        int soKhoi = (int)Math.Ceiling(L / gh.Doc);
                        var trong = chinh.Skip(1).Take(chinh.Count - 2).ToList();
                        for (int i = 1; i < soKhoi; i++)
                        {
                            double muc = L * i / soKhoi;
                            var t = trong.Where(x => kq.All(q => q.TenTruc != x.Ten)).OrderBy(x => Math.Abs(x.ToaDo - muc)).FirstOrDefault();
                            if (t != null) kq.Add(new KheNhietDinhVi(t.Ten, t.ToaDo, kn.BeRong));
                        }
                        kq.Sort((a, b) => a.X.CompareTo(b.X));
                        tb.ThongTin("khoiNha.kheNhiet", $"Chiều dài nhà {DinhDang.Met(L)} vượt {DinhDang.Met(gh.Doc)}: tự đặt khe nhiệt tại trục {string.Join(", ", kq.Select(q => q.TenTruc))}.");
                    }
                    break;
            }

            if (gh != null)
            {
                var moc = new List<double> { 0 };
                moc.AddRange(kq.Select(q => q.X));
                moc.Add(L);
                for (int i = 1; i < moc.Count; i++)
                    if (moc[i] - moc[i - 1] > gh.Doc + 0.5)
                        tb.CanhBao("khoiNha.kheNhiet", $"Đoạn nhà dài {DinhDang.Met(moc[i] - moc[i - 1])} giữa hai khe/đầu hồi vượt giới hạn {DinhDang.Met(gh.Doc)} ({gh.Nguon}).");
                if (B > gh.Ngang)
                    tb.CanhBao("khoiNha.nhip", $"Bề rộng nhà {DinhDang.Met(B)} vượt giới hạn khe nhiệt theo phương ngang {DinhDang.Met(gh.Ngang)}: cần khe nhiệt dọc (chưa tự động ở mốc 1).");
            }
            return kq;
        }

        /// <summary>Bố trí cột biên, cột giữa, cột hồi, cột đôi tại khe nhiệt và cột khối văn phòng.</summary>
        public static List<CotDinhVi> BoTri(CongTrinh ct, LuoiTruc luoi, IReadOnlyList<KheNhietDinhVi> khe, QuyTacThietKe qt)
        {
            var k = ct.KhoiNha;
            var ds = new List<CotDinhVi>();
            var ngang = luoi.TrucNgangChinh.ToList();
            var doc = luoi.TrucDocChinh.ToList();
            var kBien = qt.LayKichThuocCot(ct, LoaiCot.Bien);
            var kGiua = qt.LayKichThuocCot(ct, LoaiCot.Giua);
            var kHoi = qt.LayKichThuocCot(ct, LoaiCot.Hoi);
            var kVp = qt.LayKichThuocCot(ct, LoaiCot.VanPhong);
            double? luiDauHoi = qt.LayTamCotDauHoiCachTruc(k.LoaiKhung);

            // 1. Cột khung: mỗi giao trục ngang chính × trục dọc chính.
            for (int i = 0; i < ngang.Count; i++)
            {
                var tn = ngang[i];
                bool dau = i == 0, cuoi = i == ngang.Count - 1;
                for (int j = 0; j < doc.Count; j++)
                {
                    var td = doc[j];
                    bool bien = j == 0 || j == doc.Count - 1;
                    var kt = bien ? kBien : kGiua;
                    // Phương mặt phẳng khung là Y: cạnh h theo Y, cạnh b theo X.
                    double y = td.ToaDo;
                    if (bien && qt.CotBienMepNgoaiTrungTruc)
                        y += (j == 0 ? 1 : -1) * kt.H / 2;
                    double x = tn.ToaDo, xKhung = x;
                    if (dau || cuoi)
                    {
                        // Mép ngoài cột trùng trục hồi, sát mặt trong tường (tường xây ngoài cột).
                        // Khung thép: tim bụng mọi cột phải cùng mặt phẳng với kèo nên lùi theo cột có cánh rộng nhất.
                        double luiKhung = luiDauHoi ?? Math.Max(kBien.B, kGiua.B) / 2;
                        double lui = luiDauHoi ?? (k.LoaiKhung == LoaiKhung.Btct ? kt.B / 2 : luiKhung);
                        int huong = dau ? 1 : -1;
                        xKhung = x + huong * luiKhung;
                        x += huong * lui;
                    }
                    var loai = bien ? LoaiCot.Bien : LoaiCot.Giua;
                    var kn = khe.FirstOrDefault(q => q.TenTruc == tn.Ten);
                    if (kn != null)
                    {
                        ds.Add(new CotDinhVi(loai, x - kn.BeRong / 2, y, kt.B, kt.H, tn.Ten, td.Ten, true));
                        ds.Add(new CotDinhVi(loai, x + kn.BeRong / 2, y, kt.B, kt.H, tn.Ten, td.Ten, true));
                    }
                    else ds.Add(new CotDinhVi(loai, x, y, kt.B, kt.H, tn.Ten, td.Ten, false) { XKhung = xKhung });
                }
            }

            // 2. Cột hồi (cột sườn tường đầu hồi): chia đều từng nhịp theo bước cột hồi tối đa.
            double buocHoi = k.BuocCotHoiToiDa ?? qt.LayBuocCotHoiToiDa(k.LoaiKhung);
            foreach (var (tn, huong) in new[] { (ngang[0], 1), (ngang[ngang.Count - 1], -1) })
            {
                for (int j = 0; j + 1 < doc.Count; j++)
                {
                    double y0 = doc[j].ToaDo, y1 = doc[j + 1].ToaDo, nhip = y1 - y0;
                    int n = (int)Math.Ceiling(nhip / buocHoi - 1e-9);
                    for (int m = 1; m < n; m++)
                    {
                        double y = y0 + nhip * m / n;
                        // Cột hồi: cạnh h theo X (chịu gió lên tường hồi), mép ngoài trùng trục hồi.
                        double x = tn.ToaDo + huong * kHoi.H / 2;
                        var trucPhu = luoi.TrucDoc.FirstOrDefault(t => t.LaTrucPhu && Math.Abs(t.ToaDo - y) < 1);
                        string tenDoc = trucPhu?.Ten ?? $"({doc[j].Ten}÷{doc[j + 1].Ten})";
                        ds.Add(new CotDinhVi(LoaiCot.Hoi, x, y, kHoi.H, kHoi.B, tn.Ten, tenDoc, false));
                    }
                }
            }

            // 3. Cột khối văn phòng: mọi giao trục (kể cả trục phụ) trong phạm vi văn phòng chưa có cột.
            var vp = ct.KhoiVanPhong;
            if (vp != null)
            {
                var vung = VungVanPhong.Tinh(ct, luoi, qt);
                if (vung != null)
                {
                    foreach (var tn in vung.TrucNgang)
                        foreach (var td in vung.TrucDoc)
                        {
                            // Đã có cột (khung, hồi, cột đôi khe nhiệt) phục vụ giao trục này: cột lệch trục tối đa ~ nửa khe/lùi đầu hồi.
                            const double dungSai = 600;
                            bool daCo = !vung.NgoaiXuong && ds.Any(q => Math.Abs(q.Y - td.ToaDo) <= q.KichThuocY / 2 + dungSai &&
                                                    Math.Abs(q.X - tn.ToaDo) <= q.KichThuocX / 2 + dungSai);
                            if (!daCo) ds.Add(new CotDinhVi(LoaiCot.VanPhong, tn.ToaDo, td.ToaDo, kVp.B, kVp.H, tn.Ten, td.Ten, false));
                        }
                }
            }
            return ds;
        }
    }
}
