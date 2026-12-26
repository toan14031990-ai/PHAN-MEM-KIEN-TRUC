using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.MoHinh3D;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Diện tích sử dụng đất, m². Các phần cộng lại bằng diện tích khu đất.</summary>
    public sealed record DienTichDat(double KhuDat, double Nha, double NhaBaoVe, double NhaXe, double Nhua, double Lat, double Co, double Khac)
    {
        public double XayDung => Nha + NhaBaoVe + NhaXe;
        /// <summary>Mật độ xây dựng, %.</summary>
        public double MatDo => XayDung / KhuDat * 100;
    }

    public sealed partial class SanDuongDinhVi
    {
        /// <summary>Phòng trực trong khối nhà bảo vệ lấy từ mô hình mẫu, tính từ góc trước bên trái.</summary>
        public const double RongNhaBaoVe = 4250, SauNhaBaoVe = 3500;
        /// <summary>Kết cấu mặt đường tạm tính để lập dự toán, mm; thiết kế thật phải theo tải trọng trục xe và nền đất của khu đất.</summary>
        public const double DayCapPhoiDuoi = 250, DayCapPhoiTren = 150, DayNhuaDuoi = 70, DayNhuaTren = 50, DayDatMau = 300, DayLotLat = 100;

        /// <summary>Đổi điểm mặt bằng của mô hình sang hệ mặt tiền.</summary>
        public Diem Doi(double x, double y) { var p = new Diem3(x, y, Goc.Z) - Goc; return new Diem(p.Nhan(Ux), p.Nhan(Uy)); }
        public Hop Doi(Hop h) => Hop.BaoQuanh(new[] { Doi(h.XMin, h.YMin), Doi(h.XMax, h.YMax) });

        /// <summary>Các khối nhà trên mặt đất trong hệ mặt tiền: xưởng, khối văn phòng ngoài xưởng.</summary>
        public IReadOnlyList<Hop> KhoiNha
        {
            get
            {
                double b = _m.CongTrinh.KhoiNha.BaoChe?.MepNgoaiDenTruc ?? 0; const double tuongVp = 150;
                var ds = new List<Hop> { Doi(new Hop(-b, -b, _m.LuoiTruc.ChieuDai + b, _m.LuoiTruc.ChieuRong + b)) };
                if (_m.KienTruc.VungVanPhong is { NgoaiXuong: true } v) ds.Add(Doi(new Hop(v.X0 - tuongVp, v.Y0 - tuongVp, v.X1 + tuongVp, v.Y1 + tuongVp)));
                return ds;
            }
        }
        /// <summary>Nhà bảo vệ ở mặt rào, bên trái cổng.</summary>
        public Hop NhaBaoVe { get { double x = TimCong - RongCong / 2 - DaiBienCong - DaiNhaBaoVe, y = Rao.YMin; return new Hop(x, y - 300, x + RongNhaBaoVe, y - 300 + SauNhaBaoVe); } }

        private static double DienTichHop(Hop h) => h.Rong * h.Cao;
        private static double DienTichDaGiac(IReadOnlyList<Diem3> p)
        {
            double t = 0; for (int i = 0; i < p.Count; i++) { var a = p[i]; var b = p[(i + 1) % p.Count]; t += a.X * b.Y - b.X * a.Y; }
            return Math.Abs(t) / 2;
        }
        private IEnumerable<TamSan> Tam(VatLieuSan v) => Vat.OfType<TamSan>().Where(t => t.VatLieu == v);
        private static double S(TamSan t) => (t.X1 - t.X0) * (t.Y1 - t.Y0);

        /// <summary>Tấm lát nằm trên mặt nhựa (sân đón), không phải trên thảm cỏ.</summary>
        private static bool TrenNhua(TamSan t) => t.Z1 < CaoVia;

        public DienTichDat DienTich()
        {
            double dat = (X1 - X0) * (Y1 - Y0), vung = Rong * Sau, dao = Vat.OfType<DaoSan>().Sum(d => DienTichDaGiac(BoGoc(d.Dinh, 0)));
            var kn = KhoiNha; double nha = kn.Sum(DienTichHop);
            for (int i = 0; i < kn.Count; i++) for (int j = i + 1; j < kn.Count; j++) nha -= Math.Max(0, Math.Min(kn[i].XMax, kn[j].XMax) - Math.Max(kn[i].XMin, kn[j].XMin)) * Math.Max(0, Math.Min(kn[i].YMax, kn[j].YMax) - Math.Max(kn[i].YMin, kn[j].YMin));
            double bv = RongNhaBaoVe * SauNhaBaoVe, xe = NhaXe is { } q ? q.Sau * q.Dai : 0;
            var lat = Tam(VatLieuSan.LatGach).Concat(Tam(VatLieuSan.LatDa)).ToList();
            double latNhua = lat.Where(TrenNhua).Sum(S), latCo = lat.Where(t => !TrenNhua(t)).Sum(S);
            return new DienTichDat(dat / 1e6, nha / 1e6, bv / 1e6, xe / 1e6, (dat - vung - dao - latNhua) / 1e6, (latNhua + latCo - bv) / 1e6, (dao - latCo - xe) / 1e6, (vung - nha) / 1e6);
        }

        /// <summary>Chiều dài bó vỉa, mm: chu vi các đảo trừ những cạnh giáp nhà, giáp rào không có bó vỉa.</summary>
        public double DaiBoVia()
        {
            double kq = 0;
            foreach (var d in Vat.OfType<DaoSan>())
            {
                var p = BoGoc(d.Dinh, 0); for (int i = 0; i < p.Count; i++) kq += (p[(i + 1) % p.Count] - p[i]).DoDai;
                int n = d.Dinh.Count;
                for (int i = 0; i < n; i++)
                    if (!d.Dinh[i].Via) { var a = d.Dinh[i]; var b = d.Dinh[(i + 1) % n]; kq -= Math.Abs(b.X - a.X) + Math.Abs(b.Y - a.Y); }
            }
            return kq;
        }

        /// <summary>Khối lượng sân đường cho dự toán, tiến độ (mô tả kiểu dự toán, đơn vị, diễn giải, giá trị). Cùng hình với mặt bằng tổng thể và mô hình 3D.</summary>
        public List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> KhoiLuong()
        {
            var vi = new System.Globalization.CultureInfo("vi-VN"); string F(double v) => v.ToString("#,##0.00", vi); string Cm(double mm) => (mm / 10).ToString("0.#", vi);
            var kq = new List<(string, string, string, double)>(); void Them(string mo, string dv, string dg, double v) { if (v > 1e-6) kq.Add((mo, dv, dg, v)); }
            var s = DienTich(); const string tam = "kết cấu áo đường tạm tính"; string sNhua = $"S mặt đường {F(s.Nhua)}";
            Them($"Làm móng đường cấp phối đá dăm lớp dưới, lu lèn chặt, dày {Cm(DayCapPhoiDuoi)} cm", "m3", $"{sNhua} × {F(DayCapPhoiDuoi / 1000)}; {tam}", s.Nhua * DayCapPhoiDuoi / 1000);
            Them($"Làm móng đường cấp phối đá dăm lớp trên, lu lèn chặt, dày {Cm(DayCapPhoiTren)} cm", "m3", $"{sNhua} × {F(DayCapPhoiTren / 1000)}; {tam}", s.Nhua * DayCapPhoiTren / 1000);
            Them("Tưới nhựa thấm bám trên móng cấp phối đá dăm", "m2", sNhua, s.Nhua);
            Them($"Rải thảm mặt đường bê tông nhựa chặt C19 dày {Cm(DayNhuaDuoi)} cm", "m2", $"{sNhua}; {tam}", s.Nhua);
            Them("Tưới nhựa dính bám giữa hai lớp bê tông nhựa", "m2", sNhua, s.Nhua);
            Them($"Rải thảm mặt đường bê tông nhựa chặt C12,5 dày {Cm(DayNhuaTren)} cm", "m2", $"{sNhua}; {tam}", s.Nhua);
            double via = DaiBoVia() / 1000;
            Them("Cung cấp, lắp đặt bó vỉa bê tông đúc sẵn 150x250, kể cả lót móng", "m", $"ΣL theo mép {Vat.OfType<DaoSan>().Count()} đảo cỏ, vỉa hè", via);
            double co = Math.Max(0, s.Co - via * RongVia / 1000);
            Them($"Đắp đất màu trồng cỏ dày {Cm(DayDatMau)} cm", "m3", $"S thảm cỏ {F(co)} × {F(DayDatMau / 1000)}", co * DayDatMau / 1000);
            Them("Trồng thảm cỏ, kể cả chăm sóc đến khi nghiệm thu", "m2", $"Đảo cỏ trừ bó vỉa, vỉa hè, nhà để xe: {F(s.Co)} − {F(via)} × {F(RongVia / 1000)}", co);
            double gach = Tam(VatLieuSan.LatGach).Sum(S) / 1e6 - s.NhaBaoVe, da = Tam(VatLieuSan.LatDa).Sum(S) / 1e6;
            Them($"Bê tông lót nền vỉa hè, sân lát rộng ≤250cm, đá 1x2 mác 150 dày {Cm(DayLotLat)} cm", "m3", $"({F(gach)} + {F(da)}) × {F(DayLotLat / 1000)}", (gach + da) * DayLotLat / 1000);
            Them("Lát gạch vỉa hè, sân nhà bảo vệ", "m2", "Vỉa hè quanh nhà, sân nhà bảo vệ trừ nhà", gach);
            Them("Lát đá tự nhiên sân đón, bệ cột cờ", "m2", "Sân đón trước cửa chính, mặt bệ cột cờ", da);
            const double vien = 0.15; double b = RongBaiChuaChay / 1000;
            double sonBai = Bai.Sum(q => 2 * (q.Dai / 1000 + b - 2 * vien) * vien), son = Tam(VatLieuSan.SonTrang).Sum(S) / 1e6;
            Them("Sơn kẻ đường bằng sơn dẻo nhiệt phản quang dày 2 mm", "m2", $"Vạch tim, vạch dừng, ô đỗ {F(son)}; viền {Bai.Count} bãi đỗ xe chữa cháy {F(sonBai)} (chưa kể chữ, mũi tên)", son + sonBai);
            int Dem(LoaiVatSan l) => Vat.OfType<VatDat>().Count(v => v.Loai == l); int DemCay(string ten) => Vat.OfType<VatDat>().Count(v => v.Loai == LoaiVatSan.Cay && v.Ten == ten);
            void Bo(string mo, string dv, int n, string dg = "Đếm trên mặt bằng tổng thể") => Them(mo, dv, dg, n);
            Bo("Cung cấp, lắp đặt biển báo bãi đỗ xe chữa cháy, kể cả cột và móng", "bộ", Dem(LoaiVatSan.BienChuaChay));
            Bo("Cung cấp, lắp đặt cột đèn đường, kể cả móng, đèn LED (chưa kể cáp)", "bộ", Dem(LoaiVatSan.Den));
            Bo("Cung cấp, lắp đặt cột cờ inox, kể cả móng", "bộ", Dem(LoaiVatSan.CotCo) + Dem(LoaiVatSan.CotCoToQuoc));
            Bo("Trồng cây bóng mát, kể cả đất, cọc chống", "cây", DemCay("Cây bóng mát")); Bo("Trồng cây tán hẹp, kể cả đất, cọc chống", "cây", DemCay("Cây tán hẹp")); Bo("Trồng cây bụi trang trí", "cây", DemCay("Bụi"));
            Them("Nhà để xe khung thép mái tôn, trọn bộ", "m2", NhaXe is { } nx ? $"{F(nx.Sau / 1000)} × {F(nx.Dai / 1000)}" : "", s.NhaXe);
            Them("Nhà bảo vệ một tầng, trọn bộ", "m2", $"{F(RongNhaBaoVe / 1000)} × {F(SauNhaBaoVe / 1000)}", s.NhaBaoVe);
            var r = Rao; double rao = (2 * (r.Rong + r.Cao) - RongCong - DaiNhaBaoVe - DaiBienCong) / 1000;
            Them("Hàng rào trụ bê tông, chân tường xây, hoa sắt, cao 2,5 m, trọn bộ", "m", $"2 × ({F(r.Rong / 1000)} + {F(r.Cao / 1000)}) − cổng, biển cổng, nhà bảo vệ {F((RongCong + DaiNhaBaoVe + DaiBienCong) / 1000)}", rao);
            Bo("Cổng xếp tự động rộng 12 m, kể cả đầu máy, ray", "bộ", 1, "Cổng chính"); Bo("Tường biển cổng ốp đá, bảng tên", "bộ", 1, "Cạnh cổng chính"); Bo("Cổng phụ thép sơn đen", "bộ", 1, "Cạnh nhà bảo vệ");
            return kq;
        }
    }
}
