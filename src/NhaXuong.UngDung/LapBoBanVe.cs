using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.Structural.HoSo;
using NhaXuong.TrichChiTiet;

namespace NhaXuong.UngDung
{
    /// <summary>Tuỳ chọn vẽ chọn trên hộp thoại (phần dưới cùng).</summary>
    public sealed class TuyChonVe
    {
        public bool BoKienTruc { get; set; } = true;
        public bool BoKetCau { get; set; }
        /// <summary>Bộ kết cấu: chạy thiết kế tiết diện (TCVN 5575 / 5574, móng) trước khi vẽ, như lệnh hosokc. Tắt: vẽ theo tiết diện sơ bộ.</summary>
        public bool ThietKeTietDien { get; set; } = true;
        /// <summary>Khổ của bộ kiến trúc. Bộ kết cấu chưa có cách trình bày khổ nhỏ nên khi chọn A3 vẫn xuất A1.</summary>
        public string KhoGiay { get; set; } = "A3";
        /// <summary>Ngày ghi trong khung tên (dd/MM/yyyy); trống = hôm nay.</summary>
        public string? Ngay { get; set; }
        /// <summary>Mỗi tờ một layout khổ giấy thật có viewport (mặc định). Tắt: chỉ vẽ hình vào model space.</summary>
        public bool TaoLayout { get; set; } = true;
        /// <summary>In, xuất PDF đen trắng (monochrome.ctb) để nộp hồ sơ. Tắt (mặc định): in màu theo layer, màu nhạt được đậm lại cho rõ trên giấy trắng.</summary>
        public bool InDenTrang { get; set; }
        /// <summary>Tệp chuẩn trình bày của công ty (layer, kiểu chữ, kiểu dim, khung tên). Trống = chuẩn mặc định.</summary>
        public string? TepChuanBanVe { get; set; }
        public string? TepThuVienCua { get; set; }
        public string? TepCauHinhHoSo { get; set; }
        /// <summary>Bảng giá vật liệu (.csv) cho nút "Xuất khối lượng". Trống = tìm du_lieu/gia/bang_gia_chung.csv.</summary>
        public string? TepBangGia { get; set; }
        /// <summary>Layer / kiểu chữ / kiểu dim / block đã có trong bản vẽ đang mở (bản vẽ tạo từ mẫu DWT công ty) thì giữ nguyên định nghĩa đó.</summary>
        public bool GiuDinhNghiaCoSan { get; set; } = true;
        /// <summary>Layout trùng tên đã có trong bản vẽ: true = xoá layout cũ rồi tạo lại; false = tạo layout mới thêm hậu tố "(2)".</summary>
        public bool GhiDeLayout { get; set; }

        /// <summary>Song ngữ: thứ tiếng ghi kèm dưới chữ Việt, trên layer riêng.</summary>
        public Core.SongNgu.NgonNguDich SongNgu { get; set; }

        public string NgayKy => string.IsNullOrWhiteSpace(Ngay) ? DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : Ngay!;
    }

    public sealed class BoBanVeDaLap
    {
        public string Ten { get; set; } = "";
        public string Phan { get; set; } = "";
        public BoHoSo Bo { get; set; } = null!;
        public List<string> LoiTuKiemTra { get; } = new();
    }

    public sealed class KetQuaLapBo
    {
        public MoHinhDaDung? MoHinh { get; set; }
        /// <summary>Mô hình mà bộ kiến trúc vẽ theo: đã mang tiết diện thiết kế nếu có lập bộ kết cấu.</summary>
        public MoHinhDaDung? MoHinhVe { get; set; }
        public ChuanBanVe Chuan { get; set; } = null!;
        public List<BoBanVeDaLap> Bo { get; } = new();
        public DanhSachThongBao ThongBao { get; } = new();
        public List<string> NhatKy { get; } = new();
        public bool ThanhCong => MoHinh != null && !ThongBao.CoLoi && Bo.Count > 0;
    }

    /// <summary>
    /// Từ phương án (mô hình .json) lập các bộ hồ sơ cần vẽ – dùng chung cho plugin AutoCAD và chương trình hộp thoại độc lập.
    /// Bộ kiến trúc: như lệnh <c>xuat</c>; bộ kết cấu: như lệnh <c>hosokc</c> (thiết kế tiết diện rồi vẽ theo mô hình đã thiết kế).
    /// </summary>
    public static class LapBoBanVe
    {
        public static ChuanBanVe DocChuan(TuyChonVe tc) =>
            string.IsNullOrWhiteSpace(tc.TepChuanBanVe) ? ChuanBanVe.MacDinh() : ChuanBanVe.DocTep(tc.TepChuanBanVe!);

        /// <summary>Lần thiết kế gần nhất trong phiên làm việc (phương án → phương án mang tiết diện đã tính): nhập lại bản vẽ vừa xuất khỏi phải tính lại.</summary>
        internal static (string PhuongAn, string DaThietKe, bool Dat)? ThietKeGanNhat { get; private set; }

        public static KetQuaLapBo Lap(CongTrinh ct, TuyChonVe tc, Action<string>? log = null)
        {
            log ??= _ => { };
            using var songNgu = Core.SongNgu.NgonNgu.Dung(tc.SongNgu);
            var kq = new KetQuaLapBo { Chuan = DocChuan(tc) };
            void Ghi(string s) { kq.NhatKy.Add(s); log!(s); }
            kq.Chuan.LayKhoGiay(tc.KhoGiay);

            BlockCua.DienKichThuoc(ct, kq.ThongBao);
            var dung = DungMoHinh.Dung(ct);
            kq.ThongBao.AddRange(dung.ThongBao);
            if (!dung.ThanhCong) { Ghi("Dữ liệu nhập có lỗi, không vẽ."); return kq; }
            kq.MoHinh = dung.MoHinh;
            var tv = string.IsNullOrWhiteSpace(tc.TepThuVienCua) ? ThuVienCua.MacDinh() : ThuVienCua.DocTep(tc.TepThuVienCua!);

            MoHinhDaDung mHoSo = dung.MoHinh!;
            if (tc.BoKetCau)
            {
                MoHinhDaDung m = dung.MoHinh!;
                var chKc = CauHinhHoSo.MacDinhKetCau();
                chKc.KhoGiay = kq.Chuan.KhoGon.ContainsKey(tc.KhoGiay) ? "A1" : tc.KhoGiay;
                if (chKc.KhoGiay != tc.KhoGiay) Ghi($"Bộ kết cấu xuất khổ {chKc.KhoGiay} (chưa có cách trình bày cho khổ {tc.KhoGiay}).");
                var bangThem = new List<BangThemHoSo>();
                if (tc.ThietKeTietDien)
                {
                    string tam = Path.Combine(Path.GetTempPath(), "nhaxuong_hopthoai_" + Guid.NewGuid().ToString("N") + ".json");
                    try
                    {
                        DocGhiMoHinh.GhiTep(ct, tam);
                        Ghi("Đang thiết kế tiết diện (TCVN 5575 / 5574, móng)…");
                        var tk = ThietKeTongHop.Chay(tam, tc.NgayKy, "THUYET-MINH.pdf", Ghi);
                        Ghi(tk.Dat ? "Thiết kế xong: mọi cấu kiện ĐẠT." : "Thiết kế xong: CÒN CẤU KIỆN KHÔNG ĐẠT (xem bảng cảnh báo trên bản vẽ).");
                        foreach (var d in tk.KhongDat) kq.ThongBao.CanhBao("ketCau", "Không đạt: " + d + ".");
                        if (tk.Thep != null) foreach (var d in tk.Thep.ThongBao.Where(x => x.MucDo == MucDo.CanhBao).GroupBy(x => x.NoiDung).Select(g => g.First())) kq.ThongBao.CanhBao(d.DuongDan == "" ? "ketCau" : d.DuongDan, d.NoiDung);
                        foreach (var d in tk.DieuChinh) kq.ThongBao.ThongTin("cauTruc", d);
                        foreach (var d in tk.CanhBaoKheHo) kq.ThongBao.CanhBao("cauTruc", "Khe hở cầu trục với tiết diện đã tính: " + d);
                        ThietKeGanNhat = (JsonTuyChon.Ghi(ct), tk.JsonDaThietKe, tk.Dat);
                        var doc = DocGhiMoHinh.DocChuoi(tk.JsonDaThietKe);
                        if (doc.CongTrinh != null) BlockCua.DienKichThuoc(doc.CongTrinh, new DanhSachThongBao()); // số cánh đo từ block không đi qua JSON
                        var d2 = doc.CongTrinh == null ? null : DungMoHinh.Dung(doc.CongTrinh);
                        if (d2?.ThanhCong == true) m = d2.MoHinh!;
                        else kq.ThongBao.CanhBao("ketCau", "Không đọc lại được mô hình đã thiết kế; vẽ kết cấu theo tiết diện sơ bộ.");
                        foreach (var b in tk.BangGhiChu) bangThem.Add(new BangThemHoSo { TieuDe = b.TieuDe, Cot = b.Cot, Rong = b.Rong, Hang = b.Hang });
                    }
                    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.Text.Json.JsonException)
                    {
                        kq.ThongBao.CanhBao("ketCau", "Thiết kế tiết diện không chạy được (" + ex.Message + "); vẽ kết cấu theo tiết diện sơ bộ.");
                    }
                    finally { try { File.Delete(tam); } catch (IOException) { } }
                }
                var xep = new XepHoSo(m, kq.Chuan, chKc, null, tc.NgayKy, ketCau: true);
                xep.BangThem.AddRange(bangThem);
                var bo = xep.Tao();
                var muc = new BoBanVeDaLap { Ten = "KC", Phan = chKc.Phan, Bo = bo };
                muc.LoiTuKiemTra.AddRange(KiemTraHoSo.KiemTra(bo, kq.Chuan, xep.VungDung, xep.OKhungTen));
                foreach (var g in bo.CanhBao) kq.ThongBao.CanhBao("", g);
                kq.Bo.Add(muc);
                Ghi($"Bộ hồ sơ kết cấu: {bo.To.Count} tờ, khổ {bo.KhoGiay}.");
                mHoSo = m;
            }
            // Bộ kiến trúc vẽ SAU khi thiết kế, từ cùng mô hình cuối: nếu thiết kế phải điều chỉnh (vd hạ ray cầu trục)
            // thì mặt cắt kiến trúc và bản vẽ kết cấu vẫn khớp nhau.
            kq.MoHinhVe = mHoSo;
            if (tc.BoKienTruc)
            {
                var ch = string.IsNullOrWhiteSpace(tc.TepCauHinhHoSo) ? CauHinhHoSo.MacDinh() : CauHinhHoSo.DocTep(tc.TepCauHinhHoSo!);
                ch.KhoGiay = tc.KhoGiay;
                var xep = new XepHoSo(mHoSo, kq.Chuan, ch, tv, tc.NgayKy);
                ThemTrich(xep, mHoSo, kq.Chuan, tv, g => kq.ThongBao.CanhBao("kienTruc.trichChiTiet", g));
                var bo = xep.Tao();
                var muc = new BoBanVeDaLap { Ten = "KT", Phan = ch.Phan, Bo = bo };
                muc.LoiTuKiemTra.AddRange(KiemTraHoSo.KiemTra(bo, kq.Chuan, xep.VungDung, xep.OKhungTen));
                foreach (var g in bo.CanhBao) kq.ThongBao.CanhBao("", g);
                kq.Bo.Insert(0, muc);
                Ghi($"Bộ hồ sơ kiến trúc: {bo.To.Count} tờ (bìa + {bo.ToDanhSo.Count()} tờ đánh số), khổ {bo.KhoGiay}.");
            }

            return kq;
        }

        /// <summary>Thêm tờ cho các chỗ người dùng đã khoanh trích chi tiết (kienTruc.trichChiTiet).</summary>
        public static void ThemTrich(XepHoSo xep, MoHinhDaDung m, ChuanBanVe chuan, ThuVienCua tv, Action<string> canhBao)
        {
            var vung = m.CongTrinh.KienTruc?.TrichChiTiet.Select(VungTrich.Tu).ToList();
            if (vung is { Count: > 0 }) BoTrich.Them(xep, new NguonTrich(m, chuan, tv), vung, canhBao);
        }
    }

    /// <summary>Các hình xem trước trên hộp thoại (vẽ nhanh một tờ, không xếp hồ sơ).</summary>
    public static class XemTruoc
    {
        /// <summary>Độ dài các đoạn nét đứt trên màn hình (pixel, xen kẽ nét / hở) của kiểu nét <paramref name="doan"/> (mm giấy) trong hình tỷ lệ 1:<paramref name="tyLe"/>,
        /// khi 1 mm thật bằng <paramref name="k"/> pixel. Thu nhỏ quá thì giữ cỡ nhỏ nhất còn nhìn ra nét đứt; null = nét liền.</summary>
        public static float[]? NetTrenManHinh(IReadOnlyList<double>? doan, double tyLe, double k)
        {
            if (doan == null || doan.Count < 2 || doan.Count % 2 != 0) return null;
            const double khoNhoNhat = 2; // đoạn ngắn nhất, pixel
            double nho = doan.Min(d => Math.Abs(d)) * tyLe * k;
            if (nho <= 0) return null;
            double phong = Math.Max(1, khoNhoNhat / nho);
            return doan.Select(d => (float)(Math.Abs(d) * tyLe * k * phong)).ToArray();
        }

        public const string HinhKienTruc = "Mặt bằng kiến trúc", HinhTongThe = "Mặt bằng tổng thể";
        public static IReadOnlyList<string> CacHinh(MoHinhDaDung m)
        {
            var ds = new List<string> { "Mặt bằng định vị", HinhKienTruc };
            ds.InsertRange(0, CacTongHop(m));
            if (MatBangTongThe.CanLap(m)) ds.Add(HinhTongThe);
            for (int t = 2; t <= (m.KienTruc.NhieuTang?.SoTang ?? 1); t++) ds.Add($"Mặt bằng tầng {t}");
            for (int t = 1; t <= (m.CongTrinh.KhoiVanPhong?.SoTang ?? 0); t++) ds.Add($"Mặt bằng văn phòng tầng {t}");
            ds.Add("Mặt bằng mái");
            for (int i = 0; i < m.KienTruc.MatDung.Count; i++) ds.Add($"Mặt đứng {i + 1}");
            foreach (var (_, tenMd) in MatDungVanPhong.CacMat(m)) ds.Add(tenMd[0] + tenMd.Substring(1).ToLowerInvariant());
            foreach (var mc in m.KienTruc.MatCat) ds.Add($"Mặt cắt {mc.Ten}");
            ds.AddRange(CacHinhTran(m));
            for (int i = 1; i <= VungDaKhoanh(m).Count; i++) ds.Add(ChiTiet + i);
            return ds;
        }

        /// <summary>Tên mục xem trước của chi tiết đã trích, kèm số.</summary>
        public const string ChiTiet = "Chi tiết ";

        private static List<VungTrich> VungDaKhoanh(MoHinhDaDung m) => m.CongTrinh.KienTruc?.TrichChiTiet.Select(VungTrich.Tu).ToList() ?? new();

        // Khoanh thử, xem, rồi khoanh tiếp trên cùng một mô hình thì chỉ dựng 3D một lần.
        private static NguonTrich? _nguon;

        /// <summary>Hình chi tiết của một vùng khoanh.</summary>
        /// <exception cref="InvalidOperationException">Không trích được, kèm lý do.</exception>
        public static ToBanVe TaoChiTiet(MoHinhDaDung m, ChuanBanVe c, VungTrich v, int so, string khoGiay)
        {
            if (_nguon == null || _nguon.MoHinh != m || _nguon.Chuan != c) _nguon = new NguonTrich(m, c);
            var (bo, _, cb) = BoTrich.Rieng(_nguon, new[] { v }, khoGiay, null, so);
            return bo.To.Count > 0 ? bo.To[0].KhungNhin[0].Nguon : throw new InvalidOperationException(cb.Count > 0 ? Regex.Replace(cb[0], @"^Chi tiết \d+: ", "") : "Không lập được tờ chi tiết ở chỗ này.");
        }

        /// <summary>Mặt bằng trần, đèn: mỗi cụm phòng một hình; tầng giống nhau chung một hình.</summary>
        private static List<string> CacHinhTran(MoHinhDaDung m)
        {
            int n = m.KienTruc.Tran.Count + m.KienTruc.KhuDen.Count == 0 ? 0 : new MatBangTran(m, ChuanBanVe.MacDinh()).CacCum().Count;
            return Enumerable.Range(1, n).Select(i => n == 1 ? HinhTran : $"{HinhTran} {i}").ToList();
        }
        public const string HinhTran = "Mặt bằng trần, đèn";

        /// <summary>Tờ gộp mặt bằng, hai mặt đứng (mặt dài, đầu hồi) và hai mặt cắt (ngang, dọc); nhà nhiều tầng có một mục cho mặt bằng mỗi tầng.</summary>
        public static IReadOnlyList<string> CacTongHop(MoHinhDaDung m)
        {
            int n = m.KienTruc.NhieuTang?.SoTang ?? 1;
            return Enumerable.Range(1, n).Select(t => n == 1 ? TongHop : $"{TongHop} – mặt bằng tầng {t}").ToList();
        }
        public const string TongHop = "Tờ tổng hợp";
        public static bool LaTongHop(string ten) => ten.StartsWith(TongHop, StringComparison.Ordinal);

        /// <summary>Tầng của mặt bằng kiến trúc trong hình đang xem (hình đứng riêng, hoặc hình đầu của tờ tổng hợp); 0 khi hình không có mặt bằng xưởng.</summary>
        public static int TangMatBang(MoHinhDaDung m, string ten)
        {
            if (ten == HinhKienTruc) return 1;
            int i = CacTongHop(m).ToList().IndexOf(ten);
            if (i >= 0) return i + 1;
            const string dau = "Mặt bằng tầng ";
            return ten.StartsWith(dau, StringComparison.Ordinal) && int.TryParse(ten.Substring(dau.Length), out var t) ? t : 0;
        }

        /// <summary>Tầng của khối văn phòng khi hình đang xem là mặt bằng riêng của khối văn phòng; 0 với hình khác.</summary>
        public static int TangVanPhong(string ten)
        {
            const string dau = "Mặt bằng văn phòng tầng ";
            return ten.StartsWith(dau, StringComparison.Ordinal) && int.TryParse(ten.Substring(dau.Length), out var t) ? t : 0;
        }

        /// <summary>Các hình của tờ tổng hợp theo thứ tự: mặt bằng, mặt đứng dài, mặt đứng đầu hồi, mặt cắt ngang, mặt cắt dọc, rồi các mặt cắt thêm. Cùng tỷ lệ, không bảng, không khung giấy.</summary>
        public static List<ToBanVe> TaoTongHop(MoHinhDaDung m, ChuanBanVe c, string ten)
        {
            int cat = ten.LastIndexOf("tầng ", StringComparison.Ordinal);
            int tang = cat > 0 && int.TryParse(ten.Substring(cat + 5), out var t) ? t : 1;
            double dai = Math.Max(m.LuoiTruc.ChieuDai, m.LuoiTruc.ChieuRong);
            // Tỷ lệ nhỏ hơn lúc in để chữ, số kích thước còn đọc được khi cả các hình nằm trong khung xem trước.
            int tyLe = dai <= 40000 ? 250 : dai <= 60000 ? 350 : dai <= 95000 ? 450 : dai <= 140000 ? 600 : 800;
            TuyChonMatBang Tc() => new() { KhungNhin = true, BoBang = true, Gon = true, TyLe = tyLe };
            var mcs = m.KienTruc.MatCat;
            ToBanVe Cat(int i) => new MatCat(m, c, Tc(), i).Tao();
            int iNgang = mcs.FindIndex(x => x.CatNgang), iDoc = mcs.FindIndex(x => !x.CatNgang);
            var mb = new MatBangKienTruc(m, c, Tc());
            if (tang > 1) mb.TangXuong = tang;
            var ds = new List<ToBanVe> { mb.Tao(), new MatDung(m, c, Tc(), 0).Tao(), new MatDung(m, c, Tc(), 2).Tao(), Cat(iNgang), Cat(iDoc) };
            ds.AddRange(Enumerable.Range(0, mcs.Count).Where(i => i != iNgang && i != iDoc).Select(Cat));
            foreach (var to in ds) BoTrich.DanhDau(to, VungDaKhoanh(m), c);
            return ds;
        }

        /// <summary>Xếp các hình (rộng × cao, Neo = khoảng từ mép trái hình đến trục đầu nhà) vào một tờ sao cho phóng được to nhất trong khung có tỷ số rộng / cao cho trước.
        /// Trả về góc dưới trái từng hình; mặt bằng, mặt đứng dài, mặt cắt dọc luôn xếp chồng từ trên xuống và thẳng trục với nhau; mặt cắt thêm xếp thành hàng bên dưới.</summary>
        public static List<(double X, double Y)> XepTongHop(IReadOnlyList<(double W, double H, double Neo)> h, double tyLeKhung, double ho)
        {
            double Hep(double w, double c) => Math.Min(tyLeKhung / w, 1 / c);
            var (mb, md, hoi, ngang, doc) = (h[0], h[1], h[2], h[3], h[4]);
            double neo = Math.Max(Math.Max(mb.Neo, md.Neo), doc.Neo);
            double X((double W, double H, double Neo) x) => neo - x.Neo;
            double wCot = Math.Max(Math.Max(X(mb) + mb.W, X(md) + md.W), X(doc) + doc.W), hCot = mb.H + ho + md.H + ho + doc.H;
            List<(double, double)> Xep(double dinh, (double, double) choHoi, (double, double) choNgang) => new()
            {
                (X(mb), dinh - mb.H), (X(md), dinh - mb.H - ho - md.H), choHoi, choNgang, (X(doc), dinh - hCot),
            };
            // A: cột mặt bằng / mặt đứng dài / mặt cắt dọc, dưới cùng là (đầu hồi | mặt cắt ngang).
            double hDuoi = Math.Max(hoi.H, ngang.H), wA = Math.Max(wCot, hoi.W + ho + ngang.W), hA = hCot + ho + hDuoi;
            // B: hai cột, (đầu hồi / mặt cắt ngang) nằm bên phải.
            double hB = Math.Max(hCot, hoi.H + ho + ngang.H), wB = wCot + ho + Math.Max(hoi.W, ngang.W), xB = wCot + ho;
            var a = Them(Xep(hA, (0, 0), (hoi.W + ho, 0)), wA, 0, 0, 0);
            var b = Them(Xep(hB, (xB, hB - hoi.H), (xB, hB - hoi.H - ho - ngang.H)), wB, xB, Math.Max(hoi.W, ngang.W), hB - hoi.H - ngang.H - 2 * ho);
            return Hep(wA, hA + a.Cao) >= Hep(wB, hB + b.Cao) ? a.Cho : b.Cho;

            // Mặt cắt thêm: hình nào vừa thì lấp chỗ trống dưới cột phải (từ xCot, rộng wTrong, đỉnh ở dinh), còn lại xếp lần lượt từ trái sang, hết bề rộng thì xuống hàng.
            (List<(double X, double Y)> Cho, double Cao) Them(List<(double, double)> cho, double rong, double xCot, double wTrong, double dinh)
            {
                double y = 0;
                for (int i = 5; i < h.Count;)
                {
                    if (h[i].W <= wTrong + 1 && h[i].H <= dinh) { cho.Add((xCot, dinh - h[i].H)); dinh -= h[i].H + ho; i++; continue; }
                    int j = i; double w = 0, cao = 0;
                    while (j < h.Count && (j == i || w + h[j].W <= rong + 1 && !(h[j].W <= wTrong + 1 && h[j].H <= dinh))) { w += h[j].W + ho; cao = Math.Max(cao, h[j].H); j++; }
                    y -= ho + cao;
                    for (double x = 0; i < j; x += h[i].W + ho, i++) cho.Add((x, y + cao - h[i].H));
                }
                return (cho, -y);
            }
        }

        /// <summary>Dựng tờ xem trước theo tên trong <see cref="CacHinh"/>.</summary>
        public static ToBanVe Tao(MoHinhDaDung m, ChuanBanVe c, string ten, string khoGiay = "A3")
        {
            var vung = VungDaKhoanh(m);
            if (ten.StartsWith(ChiTiet, StringComparison.Ordinal) && int.TryParse(ten.Substring(ChiTiet.Length), out int so) && so >= 1 && so <= vung.Count) return TaoChiTiet(m, c, vung[so - 1], so, khoGiay);
            var to = TaoHinh(m, c, ten, khoGiay);
            BoTrich.DanhDau(to, vung, c);
            return to;
        }

        private static ToBanVe TaoHinh(MoHinhDaDung m, ChuanBanVe c, string ten, string khoGiay)
        {
            var tc = new TuyChonMatBang { KhoGiay = khoGiay };
            if (ten == "Mặt bằng kiến trúc") return new MatBangKienTruc(m, c, tc).Tao();
            if (ten.StartsWith("Mặt bằng tầng ", StringComparison.Ordinal))
                return new MatBangKienTruc(m, c, tc) { TangXuong = int.Parse(ten.Substring("Mặt bằng tầng ".Length), CultureInfo.InvariantCulture) }.Tao();
            if (ten.StartsWith("Mặt bằng văn phòng tầng ", StringComparison.Ordinal))
                return new MatBangKienTruc(m, c, tc, null, int.Parse(ten.Substring("Mặt bằng văn phòng tầng ".Length), CultureInfo.InvariantCulture)).Tao();
            if (ten == "Mặt bằng mái") return new MatBangMai(m, c, tc).Tao();
            foreach (var (canh, tenMd) in MatDungVanPhong.CacMat(m))
                if (string.Equals(ten, tenMd, StringComparison.OrdinalIgnoreCase)) return new MatDungVanPhong(m, c, tc, canh, tenMd).Tao();
            if (ten.StartsWith("Mặt đứng ", StringComparison.Ordinal))
                return new MatDung(m, c, tc, int.Parse(ten.Substring("Mặt đứng ".Length), CultureInfo.InvariantCulture) - 1).Tao();
            if (ten.StartsWith("Mặt cắt ", StringComparison.Ordinal))
            {
                var i = m.KienTruc.MatCat.FindIndex(x => x.Ten == ten.Substring("Mặt cắt ".Length));
                if (i >= 0) return new MatCat(m, c, tc, i).Tao();
            }
            if (ten.StartsWith(HinhTran, StringComparison.Ordinal))
            {
                int i = CacHinhTran(m).IndexOf(ten);
                if (i >= 0) return new MatBangTran(m, c, new TuyChonMatBang { KhoGiay = khoGiay, KhungNhin = true }).TaoTatCa()[i];
            }
            if (ten == HinhTongThe && MatBangTongThe.CanLap(m)) return new MatBangTongThe(m, c, tc).Tao();
            return new MatBangDinhVi(m, c, tc).Tao();
        }
    }
}
