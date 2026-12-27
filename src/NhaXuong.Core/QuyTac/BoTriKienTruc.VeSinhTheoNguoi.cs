using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Số thiết bị vệ sinh cho một tầng theo số người mỗi ca.</summary>
    public sealed record SoThietBiVeSinh(int XiNam, int TieuNam, int VoiNam, int XiNu, int VoiNu)
    {
        public MauVeSinh Mau { get; init; }
        public const string CanCu = "Thông tư 58/2026/TT-BYT, Phụ lục I (hiệu lực từ 15/01/2027)";
        /// <summary>Quy mô đổi mức tính, người.</summary>
        public const int MocQuyMo = 300;

        /// <summary>Đến 300 người: 20 nam/xí, 20 nam/tiểu, 20 người/vòi; trên 300 người: 35. Xí nữ luôn 30 người/buồng.
        /// Quy mô xét trên số người của tầng, vì mỗi tầng tự đủ thiết bị. Đó là mức tối thiểu; xí nữ lấy nhiều hơn xí nam (nam còn có tiểu nam),
        /// dừng ở khoảng một buồng cho 10 nữ (17 nữ khi trên 300 người), bằng mật độ xí và tiểu của nam, để nhà rất ít nữ không thừa buồng.</summary>
        public static SoThietBiVeSinh Tinh(int nam, int nu)
        {
            int muc = nam + nu > MocQuyMo ? 35 : 20;
            static int Chia(int nguoi, int moi) => (nguoi + moi - 1) / moi;
            return new SoThietBiVeSinh(Chia(nam, muc), Chia(nam, muc), Chia(nam, muc), nu == 0 ? 0 : Math.Max(XiNuToiThieu(nu), Math.Min(Chia(nam, muc) + 1, 2 * nu / muc + 1)), Chia(nu, muc));
        }

        /// <summary>Số buồng xí nữ ít nhất theo quy định.</summary>
        public static int XiNuToiThieu(int nu) => (nu + 29) / 30;

        public string MoTa => string.Join(", ", new[] { (XiNam, "xí nam"), (TieuNam, "tiểu nam"), (XiNu, "xí nữ"), (VoiNam + VoiNu, "vòi rửa tay") }.Where(x => x.Item1 > 0).Select(x => $"{x.Item1} {x.Item2}"));

        /// <summary>Phần của khu thứ <paramref name="i"/> (từ 0) khi chia đều cho <paramref name="k"/> khu; khu nào cũng đủ loại thiết bị.</summary>
        internal SoThietBiVeSinh Phan(int i, int k)
        {
            int P(int n) => n == 0 ? 0 : Math.Max(1, n / k + (i < n % k ? 1 : 0));
            int xiNam = P(XiNam);
            return new SoThietBiVeSinh(xiNam, P(TieuNam), P(VoiNam), XiNam > 0 && XiNu > XiNam ? Math.Max(P(XiNu), xiNam + 1) : P(XiNu), P(VoiNu)) { Mau = Mau };
        }

        /// <summary>Tổng số đặt thật khi chia thành <paramref name="k"/> khu.</summary>
        public SoThietBiVeSinh KhiChia(int k) => k <= 1 ? this : Enumerable.Range(0, k).Select(i => Phan(i, k))
            .Aggregate((a, b) => new SoThietBiVeSinh(a.XiNam + b.XiNam, a.TieuNam + b.TieuNam, a.VoiNam + b.VoiNam, a.XiNu + b.XiNu, a.VoiNu + b.VoiNu) { Mau = Mau });
    }

    public sealed partial class BoTriKienTruc
    {
        private const double SauBuongXi = 1500, RongBuongXi = 900, RongBuongXiToiDa = 1100, BuocTieu = 770, BuocLavabo = 750,
            LoiTruocBuongXi = 700, RongPhongWcToiThieu = 2200, DayVachWc = 200, CaoVachWc = 3000;
        /// <summary>Cửa sát tường đầu hồi (chừa <see cref="MaCuaWc"/>), cánh mở áp vào tường nên không quệt bàn lavabo áp cùng tường với cửa.
        /// Mẫu vách che: vách dài <see cref="RongVachCheWc"/> từ tường đầu hồi ra che hết tiểu nam.</summary>
        internal const double RongVachCheWc = 1200, MaCuaWc = 100, RongCuaWc = 900, CachCuaLavabo = 50;
        /// <summary>Khoang rửa tay chung: sâu thông thuỷ (bàn lavabo 600, đứng rửa tay và đi lại 1500), lối vào không cửa ở giữa.</summary>
        public const double SauRuaTayWc = 2100, RongLoiVaoWc = 1200;

        /// <summary>Mẫu một dãy, kích thước theo bản vẽ A-X2-20: buồng xí rộng 1000, tim tiểu cách nhau 850 và cách đầu dãy 325, tim lavabo 950, lòng khu sâu 600 + 1310 + 1500;
        /// hộp kỹ thuật lòng rộng 270, vách 110.</summary>
        private const double RongBuongXiMotDay = 1000, BuocTieuMotDay = 850, DauDayTieuMotDay = 325, BuocLavaboMotDay = 950, SauLongMotDay = 3410, DayVachHopKt = 110;
        public const double RongHopKt = 270;
        /// <summary>Hộp kỹ thuật chiếm chừng này bề rộng phòng nữ.</summary>
        private const double RongChiemHopKt = RongHopKt + DayVachHopKt;
        /// <summary>Mẫu khoảng đệm: lòng khoảng đệm rộng × sâu, vách 110, cửa hai cánh ở hai bên; lối đi trước buồng xí, bước buồng xí (900 + vách),
        /// bề rộng dải tiểu nam cạnh buồng xí và bước tiểu nam lấy theo bản vẽ gốc.</summary>
        public const double RongKhoangDem = 2000, SauKhoangDem = 1200, DayVachDem = 110;
        private const double RongCuaDem = 1000, LoiDiDem = 1000, RongBuongXiDem = 1000, RongDaiTieuDem = 1420, BuocTieuDem = 700, HoTieuLavaboDem = 150, HoLavaboXiDem = 450, LoiTruocTieuDem = 700;
        /// <summary>Lối giữa khoảng đệm và lavabo ở tường đầu hồi: 900 để khu nhỏ nhất lọt gian 6 m.</summary>
        private const double LoiLavaboDem = 900;
        private const double SauLongDemToiThieu = SauKhoangDem + DayVachDem + LoiDiDem + SauBuongXi;
        /// <summary>Phần khoảng đệm lấn vào mỗi phòng, đo từ mặt vách chung, kể cả vách.</summary>
        internal const double LanKhoangDem = RongKhoangDem / 2 + DayVachDem - DayVachWc / 2;

        /// <summary>Mẫu khoảng đệm: lavabo để ở tường đầu hồi nếu còn chỗ sau tiểu nam (hoặc trước dãy buồng xí), không thì sang tường có lối vào.</summary>
        private static bool LavaboTuongHoi(int tieu, int voi, double sauLong) => tieu > 0
            ? voi * BuocLavabo + HoTieuLavaboDem + tieu * BuocTieuDem <= sauLong
            : voi * BuocLavabo + HoLavaboXiDem <= sauLong - SauBuongXi;
        /// <summary>Bề rộng dãy tiểu nam trên tường ngoài.</summary>
        private static double RongDayTieu(int tieu) => tieu == 0 ? 0 : 2 * DauDayTieuMotDay + (tieu - 1) * BuocTieuMotDay;

        /// <summary>Khoảng từ tường có cửa tới đầu dãy tiểu nam.</summary>
        internal static double SauDemWc(MauVeSinh mau) => mau switch
        {
            MauVeSinh.VachChe => 1800, // bàn lavabo 600, đứng rửa tay 500, lối đi 700
            MauVeSinh.RuaTayChung => 1100, // cánh cửa 900
            _ => 1400, // bàn lavabo 600, đứng rửa tay 800
        };
        /// <summary>Khu vệ sinh cách mép cửa ít nhất chừng này, mm.</summary>
        internal const double BenCuaWc = 300;
        /// <summary>Lần dựng thử chưa có khu vệ sinh, chỉ để biết chỗ của cửa và thang.</summary>
        private bool _dungThu;
        /// <summary>Lần dựng thử để xem cửa đi tự bố trí nhường chỗ được không: chỗ các khu vệ sinh đang định đặt.</summary>
        private List<KhuVeSinhDinhVi> _khuThu = new();
        /// <summary>Khu vệ sinh chỉ đẩy cửa đi tự bố trí sang gian khác khi nhờ vậy gần thang hơn ít nhất chừng này, mm.</summary>
        private const double LoiKhiDoiCua = 500;

        /// <summary>Kích thước khu theo mặt ngoài vách: dài dọc nhà, sâu tính từ mặt trong tường bao; bề rộng lòng phòng nam, nữ (0: không có phòng đó).</summary>
        private static (double Dai, double Sau, double Nam, double Nu) CoKhuWc(SoThietBiVeSinh s)
        {
            double vach = DayVachWc * (s.XiNam > 0 && s.XiNu > 0 ? 3 : 2);
            if (s.Mau == MauVeSinh.MotDay)
            {
                double RongDay(int xi, double them, int voi) => xi == 0 ? 0 : Math.Max(xi * RongBuongXiMotDay + them, MaCuaWc + RongCuaWc + CachCuaLavabo + voi * BuocLavabo);
                double a = RongDay(s.XiNam, RongDayTieu(s.TieuNam), s.VoiNam), b = RongDay(s.XiNu, RongChiemHopKt, s.VoiNu);
                return (a + b + vach, SauLongMotDay + DayVachWc, a, b);
            }
            if (s.Mau == MauVeSinh.KhoangDem)
            {
                double d = LavaboTuongHoi(s.TieuNam, s.VoiNam, SauLongDemToiThieu) ? SauLongDemToiThieu
                    : Math.Max(SauLongDemToiThieu, SauBanLavabo + LoiTruocTieuDem + s.TieuNam * BuocTieuDem);
                // Lavabo trên tường có lối vào: chừa phần khoảng đệm và cánh cửa mở vào phòng.
                double RongDem(int xi, int tieu, int voi) => new[] { xi * RongBuongXiDem + (tieu > 0 ? RongDaiTieuDem : 0), LanKhoangDem + SauBanLavabo + LoiLavaboDem,
                    LavaboTuongHoi(tieu, voi, d) ? 0 : LanKhoangDem + RongCuaDem / 2 + CachCuaLavabo + voi * BuocLavabo }.Max();
                double a = RongDem(s.XiNam, s.TieuNam, s.VoiNam), b = RongDem(s.XiNu, 0, s.VoiNu);
                return (a + b + vach, d + DayVachWc, a, b);
            }
            // Phòng đủ rộng cho dãy buồng xí, và cho cửa cộng dãy lavabo trên cùng một tường.
            // Rửa tay chung: dãy lavabo của mỗi bên nằm giữa tường đầu hồi và lối vào ở giữa khu.
            bool chung = s.Mau == MauVeSinh.RuaTayChung;
            double Rong(int xi, int voi) => xi == 0 ? 0 : new[] { RongPhongWcToiThieu, xi * RongBuongXi, voi * BuocLavabo + CachCuaLavabo + (chung ? (RongLoiVaoWc - DayVachWc) / 2 : MaCuaWc + RongCuaWc) }.Max();
            double nam = Rong(s.XiNam, s.VoiNam), nu = Rong(s.XiNu, s.VoiNu);
            // Phần sâu trước dãy buồng xí: khoang cửa vào rồi tới tiểu nam.
            double day = SauDemWc(s.Mau) + (nam > 0 ? s.TieuNam * BuocTieu : 0);
            return (nam + nu + vach, Math.Ceiling((SauBuongXi + LoiTruocBuongXi + day) / 50) * 50 + DayVachWc + (chung ? SauRuaTayWc + DayVachWc : 0), nam, nu);
        }

        private const string PathWc = "kienTruc.veSinhTheoNguoi";

        /// <summary>Mẫu có khoảng dùng chung cho hai phòng nên phải có cả nam và nữ.</summary>
        private static bool CanHaiPhong(MauVeSinh mau) => mau is MauVeSinh.RuaTayChung or MauVeSinh.KhoangDem;
        private static string LoiCanHaiPhong(MauVeSinh mau) => $"Mẫu {(mau == MauVeSinh.KhoangDem ? "khoảng đệm giữa" : "rửa tay chung")} cần có cả nam và nữ. Khu chỉ có một phòng nên vẽ theo mẫu 1.";

        /// <summary>
        /// Khu vệ sinh theo số người (kienTruc.veSinhTheoNguoi): mọi tầng cùng một chỗ để đường ống đi thẳng, áp mặt dọc nhà, lọt giữa hai cột, gần cầu thang nhất,
        /// tránh thang, cửa xe, cửa đi, cột, vách, phòng đã có. Cửa đi do phần mềm tự đặt nhường gian cạnh thang cho khu vệ sinh nếu các cửa còn lại vẫn đủ gần nhau. Một gian không đủ thì chia thành nhiều khu, mỗi khu gần một thang.
        /// </summary>
        private void DungVeSinhTheoNguoi()
        {
            var kb = _kt.VeSinhTheoNguoi;
            int nam = kb.SoNam ?? 0, nu = kb.SoNu ?? 0;
            if (nam < 0 || nam > 5000) { _tb.Loi(PathWc + ".soNam", "Số nam mỗi ca phải từ 0 đến 5000."); return; }
            if (nu < 0 || nu > 5000) { _tb.Loi(PathWc + ".soNu", "Số nữ mỗi ca phải từ 0 đến 5000."); return; }
            if (nam + nu == 0) return;
            if (_ct.LaNhaVanPhong) { _tb.ThongTin(PathWc, "Nhà văn phòng: khu vệ sinh nam, nữ mỗi tầng đã đặt cạnh thang, không tính theo số người mỗi ca."); return; }

            var thu = DungThu(new List<KhuVeSinhDinhVi>());
            var cung = VatCanWc(thu, boCuaTuDat: true); var cuaTuDat = VatCanWc(thu).Except(cung).ToList();
            var mau = kb.Mau;
            if (CanHaiPhong(mau) && (nam == 0 || nu == 0))
            {
                _tb.ThongTin(PathWc + ".mau", LoiCanHaiPhong(mau));
                mau = MauVeSinh.TieuVachGiua;
            }
            var tong = SoThietBiVeSinh.Tinh(nam, nu) with { Mau = mau };
            int soGian = 2 * (_l.TrucNgangChinh.Count() - 1);
            var baoDoi = new List<(string Path, string Loi)>();
            List<(int Thu, SoThietBiVeSinh So, Mat M, double X0)>? Chon(bool cachThang)
            {
                List<(int Thu, SoThietBiVeSinh So, Mat M, double X0)>? chon = null;
                // Trước hết coi cửa đi tự bố trí là dời được; dời mà thiếu cửa hoặc cửa cách nhau quá xa thì giữ nguyên cửa.
                foreach (bool doiCua in new[] { true, false })
                {
                    if (chon != null) break;
                    for (int k = 1; k <= soGian && chon == null; k++)
                    {
                        baoDoi.Clear();
                        chon = XepKhuWc(tong, k, doiCua ? cung : cung.Concat(cuaTuDat).ToList(), doiCua ? cuaTuDat : new List<(Hinh4 O, string Ten)>(), thu, baoDoi, cachThang);
                    }
                    if (doiCua && chon != null && !CuaNhuongDuoc(chon.Select(c => KhuTai(c.Thu, c.So, c.M, c.X0)).ToList(), cuaTuDat, thu)) chon = null;
                }
                return chon;
            }
            var chon = Chon(false);
            // Khu vệ sinh liền buồng thang thành đoạn tường dài không mở được lối vào chữa cháy từ trên cao: thử để cách thang một gian, thưa chỗ hơn thì mới dời.
            if (chon != null && NT != null)
            {
                int Thua(List<(int Thu, SoThietBiVeSinh So, Mat M, double X0)> c) { var b = Thu(c.Select(q => KhuTai(q.Thu, q.So, q.M, q.X0)).ToList()); b.Chay(); return b._loiVaoThua; }
                int cu = Thua(chon); var baoCu = baoDoi.ToList();
                if (cu > 0)
                {
                    if (Chon(true) is { } moi && Thua(moi) < cu) chon = moi;
                    else { baoDoi.Clear(); baoDoi.AddRange(baoCu); }
                }
            }
            if (chon == null)
            {
                _tb.CanhBao(PathWc, $"Không tìm được chỗ cho khu vệ sinh {nam} nam, {nu} nữ mỗi tầng ({tong.MoTa}): các gian dọc hai mặt dài đều vướng cột, cửa hoặc thang. Bản vẽ chưa có khu vệ sinh này; hãy tăng bước cột, dời bớt cửa{(mau == MauVeSinh.RuaTayChung ? ", chọn mẫu 1 hoặc mẫu 3 (đỡ sâu hơn)" : mau == MauVeSinh.KhoangDem ? ", chọn mẫu 1 hoặc mẫu 3 (đỡ dài hơn)" : "")} hoặc giảm số người.");
                return;
            }
            foreach (var (p, loi) in baoDoi) _tb.CanhBao(p, loi);
            foreach (var c in chon) DungMotKhuWc(c.Thu, c.So, c.M, c.X0);
            int soTang = _kq.SoTangXuong, min = SoThietBiVeSinh.XiNuToiThieu(nu); var dat = tong.KhiChia(chon.Count);
            _tb.ThongTin(PathWc, $"Khu vệ sinh cho {nam} nam, {nu} nữ mỗi ca{(soTang > 1 ? ", mỗi tầng" : "")}: {dat.MoTa}{(chon.Count > 1 ? $", chia {chon.Count} khu" : "")}.{(dat.XiNu > min ? $" Xí nữ theo quy định ít nhất {min}, chọn {dat.XiNu} để nữ nhiều hơn nam." : "")} Căn cứ {SoThietBiVeSinh.CanCu}.");
        }

        /// <summary>Dựng thử nhà (không báo lỗi) với các khu vệ sinh cho trước, để biết chỗ của cửa và thang.</summary>
        private MoHinhKienTruc DungThu(List<KhuVeSinhDinhVi> khu)
        {
            var b = Thu(khu); b.Chay();
            return b._kq;
        }

        private BoTriKienTruc Thu(List<KhuVeSinhDinhVi> khu) => new(_ct, _l, _cot, _khe, _qt, _q, new DanhSachThongBao()) { _dungThu = true, _khuThu = khu };

        private KhuVeSinhDinhVi KhuTai(int thu, SoThietBiVeSinh so, Mat m, double x0)
        {
            var h = KhungKhuWc(m, x0, so);
            return new KhuVeSinhDinhVi(thu, m.Truc, h.X0, h.Y0, h.X1, h.Y1);
        }

        /// <summary>Đặt các khu này xong, cửa đi tự bố trí có sang được gian khác mà vẫn đủ số cửa và không cách nhau quá giới hạn (hoặc quá khoảng cách đang có) không.</summary>
        private bool CuaNhuongDuoc(List<KhuVeSinhDinhVi> khu, List<(Hinh4 O, string Ten)> cuaTuDat, MoHinhKienTruc cu)
        {
            if (!khu.Any(k => cuaTuDat.Any(c => Cham(c.O, new Hinh4(k.X0, k.Y0, k.X1, k.Y1))))) return true;
            var moi = DungThu(khu); double gh = CfgCua().CuaThoatHiem.KhoangCachToiDa * NoiKhoangCua;
            foreach (var m in _mat.Where(x => x.TheoX))
            {
                List<double> Cho(MoHinhKienTruc k) => k.Cua.Where(c => c.SoThuTu != null && c.Loai == LoaiCua.CuaThoatHiem && c.Tuong?.Truc == m.Truc).Select(c => c.Tam.X).OrderBy(x => x).ToList();
                double XaNhat(List<double> x) => x.Zip(x.Skip(1), (a, b) => b - a).DefaultIfEmpty(0).Max();
                var truoc = Cho(cu); var sau = Cho(moi);
                if (sau.Count < truoc.Count || XaNhat(sau) > Math.Max(gh, XaNhat(truoc)) + 1) return false;
            }
            return true;
        }

        private static bool Cham(Hinh4 a, Hinh4 b) => a.X1 > b.X0 + 1 && a.X0 < b.X1 - 1 && a.Y1 > b.Y0 + 1 && a.Y0 < b.Y1 - 1;

        private List<(int Thu, SoThietBiVeSinh So, Mat M, double X0)>? XepKhuWc(SoThietBiVeSinh tong, int k, List<(Hinh4 O, string Ten)> vat, List<(Hinh4 O, string Ten)> cuaTuDat, MoHinhKienTruc thu, List<(string, string)> bao, bool cachThang)
        {
            var kq = new List<(int Thu, SoThietBiVeSinh So, Mat M, double X0)>();
            var ban = new List<(Hinh4 O, string Ten)>(vat);
            void Nhan(int i, SoThietBiVeSinh so, Mat m, double x0) { kq.Add((i + 1, so, m, x0)); ban.Add((KhungKhuWc(m, x0, so), $"khu vệ sinh WC{i + 1}")); }
            // Khu người dùng đã kéo được giữ chỗ trước.
            var conLai = new List<int>();
            for (int i = 0; i < k; i++)
            {
                var so = tong.Phan(i, k);
                int j = _kt.VeSinhTheoNguoi.Doi.FindIndex(d => d.Thu == i + 1);
                if (j < 0) { conLai.Add(i); continue; }
                var d = _kt.VeSinhTheoNguoi.Doi[j];
                var m = _mat.FirstOrDefault(x => x.TheoX && x.Truc == d.SangTruc);
                var t = _l.TrucNgangChinh.ToList(); int g = t.FindIndex(x => x.Ten == d.SangTuTruc);
                string? lyDo = m == null || g < 0 || g >= t.Count - 1 ? "không còn gian này" : LyDoVuongWc(m, t[g].ToaDo, t[g + 1].ToaDo, t[g].ToaDo + d.Cach, so, ban);
                if (lyDo == null) { Nhan(i, so, m!, t[g].ToaDo + d.Cach); continue; }
                bao.Add(($"{PathWc}.doi[{j}]", $"Khu vệ sinh WC{i + 1} đã dời sang trục {d.SangTruc}, gian {d.SangTuTruc}: {lyDo}. Khu về chỗ phần mềm chọn."));
                conLai.Add(i);
            }
            var thang = (thu.NhieuTang?.Buong ?? new List<BuongThangDinhVi>()).Where(b => !b.LaThangMay).Select(b => new Hinh4(b.X0, b.Y0, b.X1, b.Y1)).ToList();
            if (thang.Count == 0) thang = thu.CauThang.Where(t => !t.TrongVanPhong).Select(t => { var h = t.HopBao; return new Hinh4(h.X0, h.Y0, h.X1, h.Y1); }).ToList();
            if (thang.Count == 0) thang.Add(new Hinh4(0, B, 0, B)); // nhà không có thang: góc nhà phía mặt sau
            foreach (int i in conLai)
            {
                var so = tong.Phan(i, k); var (dai, _, _, _) = CoKhuWc(so); var dich = k == 1 ? thang : new List<Hinh4> { thang[i % thang.Count] }; // một khu: gần thang nào cũng được
                (Mat M, double X0)? tot = null; double gan = double.MaxValue;
                foreach (var m in _mat.Where(x => x.TheoX))
                    foreach (var (a, b) in GianWc(m))
                        foreach (double x0 in ChoTrongWc(m, a, b, so, ban).SelectMany(q => new[] { q.A, q.B - dai }))
                        {
                            var h = KhungKhuWc(m, x0, so);
                            if (cachThang && thang.Any(q => q.Y0 < h.Y1 && q.Y1 > h.Y0 && Math.Max(h.X0 - q.X1, q.X0 - h.X1) < 3000)) continue;
                            double cach = dich.Min(q => Math.Max(0, Math.Max(h.X0 - q.X1, q.X0 - h.X1)) + Math.Max(0, Math.Max(h.Y0 - q.Y1, q.Y0 - h.Y1))) + (cuaTuDat.Any(v => Cham(v.O, h)) ? LoiKhiDoiCua : 0);
                            if (cach < gan - 1) { gan = cach; tot = (m, x0); }
                        }
                if (tot is not { } c) return null;
                Nhan(i, so, c.M, c.X0);
            }
            return kq.OrderBy(x => x.Thu).ToList();
        }

        private IEnumerable<(double A, double B)> GianWc(Mat m) { var t = _l.TrucNgangChinh.ToList(); return t.Zip(t.Skip(1), (a, b) => (a.ToaDo, b.ToaDo)); }

        /// <summary>Hộp khu vệ sinh từ trục tường bao vào trong; <paramref name="x0"/> là mặt ngoài vách đầu.</summary>
        private Hinh4 KhungKhuWc(Mat m, double x0, SoThietBiVeSinh so)
        {
            var (dai, sau, _, _) = CoKhuWc(so);
            double yTrong = MatTrongBao(m) + m.N.Y * sau;
            return new Hinh4(x0, Math.Min(m.ToaDoTruc, yTrong), x0 + dai, Math.Max(m.ToaDoTruc, yTrong));
        }

        /// <summary>Mặt trong tường bao xây của một mặt dọc nhà.</summary>
        private double MatTrongBao(Mat m) =>
            m.ToaDoTruc + m.N.Y * (-bc + _kq.Tuong.Where(w => w.Loai == LoaiTuong.BaoChe && w.Truc == m.Truc).Select(w => w.Day).DefaultIfEmpty(200).Max());

        /// <summary>Khoảng lọt giữa hai cột của gian [a, b] ở mặt dọc nhà; gian đầu nhà tính cả mặt trong tường hồi.</summary>
        internal static (double A, double B) LongGian(IEnumerable<CotDinhVi> cot, double yTruc, double a, double b)
        {
            double fa = a, fb = b, g = (a + b) / 2;
            foreach (var q in cot.Where(q => Math.Abs(q.Y - yTruc) < 1500))
            {
                if (q.X < g) fa = Math.Max(fa, q.X + q.KichThuocX / 2); else fb = Math.Min(fb, q.X - q.KichThuocX / 2);
            }
            return (Math.Ceiling(fa), Math.Floor(fb));
        }

        /// <summary>Các khoảng còn đặt được khu vệ sinh trong gian [a, b].</summary>
        private List<(double A, double B)> ChoTrongWc(Mat m, double a, double b, SoThietBiVeSinh so, List<(Hinh4 O, string Ten)> vat)
        {
            var (fa, fb) = LongGian(_cot, m.ToaDoTruc, a, b);
            double dai = CoKhuWc(so).Dai; var h = KhungKhuWc(m, fa, so);
            if (fb - fa < dai) return new List<(double, double)>();
            var chan = vat.Where(v => v.O.Y1 > h.Y0 + 1 && v.O.Y0 < h.Y1 - 1 && v.O.X1 > fa + 1 && v.O.X0 < fb - 1).Select(v => (v.O.X0 - fa, v.O.X1 - fa));
            return TuongDinhVi.CacDoanDac(fb - fa, chan).Select(d => (A: Math.Ceiling(d.A + fa), B: Math.Floor(d.B + fa))).Where(d => d.B - d.A >= dai).ToList();
        }

        private string? LyDoVuongWc(Mat m, double a, double b, double x0, SoThietBiVeSinh so, List<(Hinh4 O, string Ten)> vat)
        {
            var (fa, fb) = LongGian(_cot, m.ToaDoTruc, a, b); var h = KhungKhuWc(m, x0, so);
            if (fb - fa < h.X1 - h.X0) return $"gian chỉ còn {DinhDang.Met(fb - fa)} giữa hai cột, khu vệ sinh dài {DinhDang.Met(h.X1 - h.X0)}";
            if (x0 < fa - 1 || h.X1 > fb + 1) return "vướng cột";
            foreach (var (o, ten) in vat) if (Cham(o, h)) return "vướng " + ten;
            return null;
        }

        /// <summary>Những chỗ khu vệ sinh phải tránh, gộp mọi tầng: thang và lối vào thang, cửa xe và khoảng xe ra vào, cửa đi, cột trong nhà, vách, phòng đã có.
        /// <paramref name="boCuaTuDat"/>: không kể cửa đi do phần mềm tự đặt (người dùng chưa kéo).</summary>
        private List<(Hinh4 O, string Ten)> VatCanWc(MoHinhKienTruc k, bool boCuaTuDat = false)
        {
            const double loiThang = 1500, loiCuaDi = 1500, loiXe = 4000, ben = BenCuaWc;
            var kq = new List<(Hinh4, string)>();
            var buong = k.NhieuTang?.Buong ?? new List<BuongThangDinhVi>();
            foreach (var b in buong)
            {
                bool dau = (b.Y0 + b.Y1) / 2 < B / 2;
                kq.Add((new Hinh4(b.X0, b.Y0 - (dau ? 0 : loiThang), b.X1, b.Y1 + (dau ? loiThang : 0)), b.LaThangMay ? "thang máy" : $"buồng thang {b.Ma}"));
            }
            foreach (var t in k.CauThang.Where(t => !t.TrongVanPhong))
            {
                var h = t.HopBao; var tam = new Diem2((h.X0 + h.X1) / 2, (h.Y0 + h.Y1) / 2);
                if (buong.Any(b => new Hinh4(b.X0, b.Y0, b.X1, b.Y1).Chua(tam))) continue;
                kq.Add((new Hinh4(h.X0 - 1000, h.Y0 - 1000, h.X1 + 1000, h.Y1 + 1000), $"cầu thang {t.Ma}"));
            }
            foreach (var c in k.Cua.Where(c => c.LaCuaDi && c.Tuong != null && !c.GanBuongThang))
            {
                if (boCuaTuDat && c.TuDong && c.SoThuTu != null && c.Loai == LoaiCua.CuaThoatHiem && !LaCuaDiDoi(c)) continue;
                var o = Hinh4.QuanhTuong(c.Tuong!.Ngang, c.Tam, c.Rong + 2 * ben, c.LaCuaXe ? loiXe : loiCuaDi);
                // Gian có cửa xe ở mặt dọc nhà để trống cả gian cho xe ra vào.
                if (c.LaCuaXe && c.Tuong.Ngang && GianWc(_mat[0]).FirstOrDefault(g => c.Tam.X > g.A && c.Tam.X < g.B) is { } gian && gian.B > gian.A) o = o with { X0 = gian.A, X1 = gian.B };
                kq.Add((o, c.LaCuaXe ? $"cửa xe {c.Ma}" : $"cửa đi {c.Ma}"));
            }
            foreach (var w in k.Tuong.Where(w => w.Loai != LoaiTuong.BaoChe && !w.Ma.StartsWith("VT-", StringComparison.Ordinal)))
                kq.Add((new Hinh4(Math.Min(w.Dau.X, w.Cuoi.X) - w.Day / 2, Math.Min(w.Dau.Y, w.Cuoi.Y) - w.Day / 2, Math.Max(w.Dau.X, w.Cuoi.X) + w.Day / 2, Math.Max(w.Dau.Y, w.Cuoi.Y) + w.Day / 2), "vách " + w.Ma));
            foreach (var p in k.Phong) kq.Add((new Hinh4(p.X0, p.Y0, p.X1, p.Y1), "phòng " + p.Ten));
            if (k.VanPhong is { } v) kq.Add((new Hinh4(v.X0, v.Y0, v.X1, v.Y1), "khối văn phòng"));
            foreach (var q in _cot) kq.Add((new Hinh4(q.X - q.KichThuocX / 2, q.Y - q.KichThuocY / 2, q.X + q.KichThuocX / 2, q.Y + q.KichThuocY / 2), "cột"));
            return kq;
        }

        /// <summary>Ô thoáng (chớp thông gió) của phòng vệ sinh, mm: bậu trên đầu vách compact để kín đáo; phòng dài thì cứ 3 m thêm 1,2 m chớp, hai đoạn gộp một ô cho mặt đứng gọn.</summary>
        private const double RongOThoang = 1200, CaoOThoang = 600, BauOThoang = 2200, BauOThoangToiThieu = 2000, BuocOThoang = 3000;

        /// <summary>Mỗi phòng vệ sinh theo số người có ô thoáng trên cao ở tường ngoài, mọi tầng. Chạy sau khi cửa sổ đã lặp lên các tầng.</summary>
        private void ThongGioWc()
        {
            foreach (var r in _kq.Phong.Where(p => p.ThietBiWc is { LaKhoangRuaTay: false }).ToList())
            {
                var khu = _kq.KhuVeSinh.First(k => r.X0 >= k.X0 && r.X1 <= k.X1 && r.Y0 >= k.Y0 - 1 && r.Y1 <= k.Y1 + 1);
                var w = TuongMat(_mat.First(m => m.Truc == khu.Truc), (r.X0 + r.X1) / 2);
                if (w == null || !w.CoTang(r.Tang)) continue;
                double a = r.X0 + DayVachWc / 2, dai = r.X1 - r.X0 - DayVachWc, bau = Math.Min(BauOThoang, DinhCuaToiDa(r.Tang, true) - CaoOThoang);
                if (bau < BauOThoangToiThieu) { _tb.CanhBao(PathWc, $"Tầng {r.Tang}, {r.Ten}: tường thấp, không đủ chỗ cho ô thoáng trên cao. Cần quạt hút."); continue; }
                int n = Math.Max(1, (int)Math.Round(dai / BuocOThoang));
                // Mẫu một dãy: cửa sổ 2000 × 1000 bậu 2000 như bản vẽ gốc; tường thấp thì về ô thoáng thường.
                double rong = RongOThoang, cao = CaoOThoang; var loai = LoaiCua.Louver;
                if (r.ThietBiWc!.Mau == MauVeSinh.MotDay && DinhCuaToiDa(r.Tang, true) >= 3000)
                {
                    rong = Math.Min(2000, Math.Floor((dai - 200) / 100) * 100); cao = 1000; bau = 2000; loai = LoaiCua.CuaSo;
                }
                else if (n % 2 == 0) { rong *= 2; n /= 2; }
                for (int i = 0; i < n; i++)
                {
                    double s = Math.Round(a + dai * (2 * i + 1) / (2 * n));
                    // Cửa sổ người dùng tự đặt ở đây thì đã có thông gió.
                    if (_kq.Cua.Any(c => c.Tang == r.Tang && c.Tuong == w && Math.Abs(c.Tam.X - s) < (c.Rong + rong) / 2 + 100)) continue;
                    var o = TaoCua(loai, rong, cao, bau, w, s, r.Tang, PathWc + " (ô thoáng)", true);
                    o.ViTri = $"{(r.Tang > 1 ? $"tầng {r.Tang}, " : "")}ô thoáng khu vệ sinh WC{khu.Thu}, {r.Ten}";
                }
            }
        }

        private void DungMotKhuWc(int thu, SoThietBiVeSinh so, Mat m, double x0)
        {
            const double v = DayVachWc;
            var (dai, sau, rNam, rNu) = CoKhuWc(so);
            var khung = KhungKhuWc(m, x0, so);
            string ma = $"WC{thu}";
            _khuWc.Add((khung.X0, khung.Y0, khung.X1, khung.Y1));
            _kq.KhuVeSinh.Add(new KhuVeSinhDinhVi(thu, m.Truc, khung.X0, khung.Y0, khung.X1, khung.Y1));
            double yBao = MatTrongBao(m), yVach = yBao + m.N.Y * (sau - v / 2), yHet = yVach - m.N.Y * v / 2, xA = x0 + v / 2, xB = x0 + dai - v / 2;
            bool hai = rNam > 0 && rNu > 0;
            double xG = xA + rNam + v;
            // Mẫu rửa tay chung: tường ngăn trong tách khoang rửa tay với hai phòng; cửa phòng nằm trên tường này.
            bool chung = so.Mau == MauVeSinh.RuaTayChung, dem = so.Mau == MauVeSinh.KhoangDem;
            double yCua = chung ? yVach - m.N.Y * (v + SauRuaTayWc) : yVach;
            var nt = _kq.NhieuTang == null ? null : _ct.KhoiNha.NhieuTang;
            for (int t = 1; t <= _kq.SoTangXuong; t++)
            {
                double cao = nt == null ? CaoVachWc : Math.Min(CaoVachWc, (t < nt.SoTang ? nt.CaoTang(t) : _ct.KhoiNha.CaoDoDinhCot - nt.CaoDoSan(t)) - _kq.NhieuTang!.DaySan);
                TuongDinhVi Vach(string so1, Diem2 a, Diem2 b, Diem2 n)
                {
                    var w = new TuongDinhVi { Ma = $"{ma}-T{t}-{so1}", Loai = LoaiTuong.VachNgan, Dau = a, Cuoi = b, PhapTuyenTrong = n, Day = v, VatLieu = VatLieuCat.Block, CaoXay = cao, TangTu = t, TangDen = t, Nguon = PathWc };
                    _kq.Tuong.Add(w); return w;
                }
                Vach("1", new Diem2(xA, yBao), new Diem2(xA, yHet), new Diem2(1, 0));
                Vach("2", new Diem2(xB, yBao), new Diem2(xB, yHet), new Diem2(-1, 0));
                if (hai) Vach("3", new Diem2(xG, yBao), new Diem2(xG, yCua - m.N.Y * (v / 2 + (dem ? SauKhoangDem + DayVachDem : 0))), new Diem2(1, 0));
                TuongDinhVi? truoc = null;
                var vachDem = new Dictionary<int, TuongDinhVi>();
                if (chung)
                {
                    Vach("4", new Diem2(xA - v / 2, yVach), new Diem2(xG - RongLoiVaoWc / 2, yVach), new Diem2(0, -m.N.Y));
                    Vach("5", new Diem2(xG + RongLoiVaoWc / 2, yVach), new Diem2(xB + v / 2, yVach), new Diem2(0, -m.N.Y));
                    truoc = Vach("6", new Diem2(xA + v / 2, yCua), new Diem2(xB - v / 2, yCua), new Diem2(0, -m.N.Y));
                    _kq.Phong.Add(new PhongDinhVi { Ten = "RỬA TAY", Tang = t, X0 = xA, X1 = xB, Y0 = Math.Min(yCua, yVach), Y1 = Math.Max(yCua, yVach), LaWc = true,
                        ThietBiWc = new ThietBiPhongWc(0, 0, so.VoiNam + so.VoiNu, xG) { Mau = so.Mau, VoiTrai = so.VoiNam } });
                }
                else if (dem)
                {
                    // Khoảng đệm lõm vào giữa khu: vách sau ở trước dãy buồng xí, hai cửa trên hai vách bên quay mặt vào nhau.
                    double yMat = yVach - m.N.Y * v / 2, yLung = yMat - m.N.Y * (SauKhoangDem + DayVachDem / 2), nua = RongKhoangDem / 2;
                    Vach("4", new Diem2(xA - v / 2, yVach), new Diem2(xG - nua, yVach), new Diem2(0, -m.N.Y));
                    Vach("5", new Diem2(xG + nua, yVach), new Diem2(xB + v / 2, yVach), new Diem2(0, -m.N.Y));
                    Vach("6", new Diem2(xG - nua - DayVachDem, yLung), new Diem2(xG + nua + DayVachDem, yLung), new Diem2(0, -m.N.Y)).Day = DayVachDem;
                    foreach (int ben in new[] { -1, 1 })
                    {
                        double x = xG + ben * (nua + DayVachDem / 2);
                        vachDem[ben] = Vach(ben < 0 ? "7" : "8", new Diem2(x, yMat), new Diem2(x, yMat - m.N.Y * SauKhoangDem), new Diem2(ben, 0)); vachDem[ben].Day = DayVachDem;
                    }
                }
                else truoc = Vach("4", new Diem2(xA - v / 2, yVach), new Diem2(xB + v / 2, yVach), new Diem2(0, -m.N.Y));
                void Phong(string ten, double a, double b, ThietBiPhongWc tb)
                {
                    _kq.Phong.Add(new PhongDinhVi { Ten = ten, Tang = t, X0 = a, X1 = b, Y0 = Math.Min(m.ToaDoTruc, yCua), Y1 = Math.Max(m.ToaDoTruc, yCua), LaWc = true, ThietBiWc = tb });
                    if (dem)
                    {
                        var cd = TaoCua(LoaiCua.CuaDi2Canh, RongCuaDem, 2100, 0, vachDem[ten == "WC NAM" ? -1 : 1], yVach - m.N.Y * (v / 2 + SauKhoangDem / 2), t, PathWc + $" (cửa {ten})", true);
                        cd.DatSoCanh(SoCanhCua.HaiCanh); // mỗi cánh 500 như bản vẽ gốc, bật hai chiều nên không cần rộng hơn
                        cd.VatLieu = "Cửa pano nhôm, hai cánh bật hai chiều";
                        cd.ViTri = $"{(t > 1 ? $"tầng {t}, " : "")}khu vệ sinh {ma}, {ten}";
                        return;
                    }
                    // Vách chung ở một bên, cửa ở bên kia (mẫu một dãy: cửa ngay cạnh vách chung), bản lề sát tường.
                    bool cuaBenTrai = tb.XUot > (a + b) / 2 != (so.Mau == MauVeSinh.MotDay);
                    double cach = v / 2 + MaCuaWc + RongCuaWc / 2;
                    var c = TaoCua(LoaiCua.CuaDi1Canh, RongCuaWc, 2100, 0, truoc!, cuaBenTrai ? a + cach : b - cach, t, PathWc + $" (cửa {ten})", true, banLe: cuaBenTrai ? BanLeCua.Trai : BanLeCua.Phai);
                    c.ViTri = $"{(t > 1 ? $"tầng {t}, " : "")}khu vệ sinh {ma}, {ten}";
                }
                double dienTichDem = dem ? LanKhoangDem * (SauKhoangDem + DayVachDem) / 1e6 : 0;
                if (rNam > 0) Phong("WC NAM", xA, hai ? xG : xB, new ThietBiPhongWc(so.XiNam, so.TieuNam, chung ? 0 : so.VoiNam, hai ? xG : xB) { Mau = so.Mau, DienTichHopKt = dienTichDem });
                double hopKt = dienTichDem;
                if (rNu > 0 && so.Mau == MauVeSinh.MotDay)
                {
                    // Hộp kỹ thuật cạnh vách chung, sâu bằng buồng xí.
                    double xMat = (hai ? xG : xA) + v / 2, xVach = xMat + RongHopKt + DayVachHopKt / 2, yMieng = yBao + m.N.Y * SauBuongXi;
                    var ben = Vach("7", new Diem2(xVach, yBao), new Diem2(xVach, yMieng), new Diem2(1, 0));
                    var truocHop = Vach("8", new Diem2(xMat, yMieng - m.N.Y * DayVachHopKt / 2), new Diem2(xMat + RongHopKt, yMieng - m.N.Y * DayVachHopKt / 2), new Diem2(0, m.N.Y));
                    foreach (var w in new[] { ben, truocHop }) { w.Day = DayVachHopKt; w.LaHopKyThuat = true; }
                    hopKt = RongChiemHopKt * SauBuongXi / 1e6;
                }
                if (rNu > 0) Phong("WC NỮ", hai ? xG : xA, xB, new ThietBiPhongWc(so.XiNu, 0, chung ? 0 : so.VoiNu, hai ? xG : xA) { Mau = so.Mau, DienTichHopKt = hopKt });
            }
        }
    }
}
