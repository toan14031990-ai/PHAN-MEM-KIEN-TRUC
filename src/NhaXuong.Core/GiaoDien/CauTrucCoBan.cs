using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.GiaoDien
{
    /// <summary>
    /// Ô "Cầu trục" của giao diện gọn: có / không, sức nâng, nhịp có cầu trục. Khoảng cách tim ray (λ), nhịp cầu trục và đỉnh ray do
    /// phần mềm chọn, tự chọn lại khi kích thước nhà đổi. Cầu trục có số nhập tay (trang "Cầu trục" đầy đủ) được giữ nguyên.
    /// Tắt cầu trục hay bỏ bớt nhịp rồi bật lại trong lúc hộp thoại còn mở thì được số cũ.
    /// </summary>
    public sealed class CauTrucCoBan
    {
        public static readonly double[] SucNangHayDung = { 1, 2, 3.2, 5, 10, 16, 20, 32, 50 };
        public const double SucNangMacDinh = 5, SucNangToiDa = 500;
        /// <summary>Tầng trên cùng của nhà nhiều tầng: đỉnh ray cách sàn ít nhất bằng này (cùng mức với kiểm tra của mô hình), mm.</summary>
        private const double RayTrenSanMin = 3500;
        /// <summary>Nhà một tầng: đỉnh ray thấp hơn mức này thì móc cẩu dưới 3 m, mm.</summary>
        private const double RayTrenNenMin = 4000;
        private const double LamDaDau = 1000, LamDaBuoc = 250, LamDaToiDa = 1500;

        private readonly QuyTacKienTruc _qkt = QuyTacKienTruc.MacDinh();
        private readonly Dictionary<CauTruc, (double LamDa, double Lk, double Ray)> _tuDong = new();
        private readonly Dictionary<int, CauTruc> _nhipDaBo = new();
        private List<CauTruc> _daTat = new();
        private string? _dauVao;
        private int _soNhip;
        /// <summary>Khoảng từ đỉnh ray lên đỉnh cột cần cho cầu trục lớn nhất, mm; null = chưa tính được.</summary>
        private double? _khoangTrenRay;

        public CauTrucCoBan(CongTrinh ct) { CongTrinh = ct; _soNhip = SoNhip; }

        public CongTrinh CongTrinh { get; }
        public bool Co => CongTrinh.CauTruc.Count > 0;
        public int SoNhip => CongTrinh.KhoiNha.Nhip?.Count ?? 0;
        public bool CoTaiNhip(int nhip) => CongTrinh.CauTruc.Any(c => c.Nhip == nhip);

        /// <summary>Sức nâng chung, tấn; null = các nhịp khác nhau hoặc không có cầu trục.</summary>
        public double? SucNang => CongTrinh.CauTruc.Select(c => c.SucNang).Distinct().Count() == 1 ? CongTrinh.CauTruc[0].SucNang : null;

        /// <summary>Bật thì trả lại cầu trục đã tắt trước đó; chưa từng có thì đặt 5 T ở mọi nhịp.</summary>
        public void DatCo(bool co)
        {
            var ds = CongTrinh.CauTruc;
            if (co == Co) return;
            if (!co) { _daTat = ds.ToList(); ds.Clear(); }
            else
            {
                CapNhatSoNhip();
                ds.AddRange(_daTat.Where(c => c.Nhip <= SoNhip));
                if (ds.Count == 0) for (int n = 1; n <= SoNhip; n++) ds.Add(Tao(n, null));
            }
            _dauVao = null;
        }

        /// <summary>Ghi sức nâng cho mọi cầu trục của nhà. Trả về lỗi, null nếu ghi được.</summary>
        public string? DatSucNang(double tan)
        {
            if (!(tan > 0 && tan <= SucNangToiDa)) return $"Sức nâng tính bằng tấn, lớn hơn 0 và không quá {SucNangToiDa:0}.";
            foreach (var c in CongTrinh.CauTruc)
            {
                if (c.DamCauTruc != null && c.DamCauTruc.BeRongCanh == RongCanhDam(c.SucNang)) c.DamCauTruc.BeRongCanh = RongCanhDam(tan);
                c.SucNang = tan;
            }
            return null;
        }

        /// <summary>Đặt hoặc bỏ cầu trục ở một nhịp. Nhịp cuối cùng không bỏ được (muốn bỏ hết thì chọn "Không"): trả về false.</summary>
        public bool DatNhip(int nhip, bool co)
        {
            var ds = CongTrinh.CauTruc;
            if (co == CoTaiNhip(nhip)) return true;
            if (co) { Them(nhip); return true; }
            if (ds.All(c => c.Nhip == nhip)) return false;
            Bo(c => c.Nhip == nhip);
            return true;
        }

        /// <summary>Chọn lại λ, nhịp cầu trục và đỉnh ray theo kích thước nhà hiện tại; gọi trước mỗi lần dựng mô hình. Trả về true nếu có sửa mô hình.</summary>
        public bool CapNhat()
        {
            if (!Co) return false;
            string dau = JsonTuyChon.Ghi(CongTrinh);
            if (dau == _dauVao) return false;
            CapNhatSoNhip();
            var thu = JsonTuyChon.Doc<CongTrinh>(JsonTuyChon.Ghi(CongTrinh));
            var ds = CongTrinh.CauTruc;
            // Cầu trục chưa gặp (mới mở tệp): xem số đang có trùng cách phần mềm chọn thì từ nay tự chọn theo nhà.
            var chuaGap = ds.Where(c => !_tuDong.ContainsKey(c)).ToList();
            var tuChon = ds.Select(c => chuaGap.Contains(c) || LaTuDong(c)).ToList();
            _khoangTrenRay = null;
            if (tuChon.Any(x => x) && Giai(thu, tuChon))
                for (int i = 0; i < ds.Count; i++)
                {
                    if (!tuChon[i]) continue;
                    var (c, t) = (ds[i], thu.CauTruc[i]);
                    if (chuaGap.Contains(c))
                    {
                        if (c.TimRayDenTruc == t.TimRayDenTruc && Math.Abs(c.NhipCauTruc - t.NhipCauTruc) <= 1 && Math.Abs(c.CaoDoDinhRay - t.CaoDoDinhRay) <= 100) GhiNho(c);
                        else _tuDong[c] = (double.NaN, 0, 0);
                        continue;
                    }
                    (c.TimRayDenTruc, c.NhipCauTruc, c.CaoDoDinhRay) = (t.TimRayDenTruc, t.NhipCauTruc, t.CaoDoDinhRay);
                    GhiNho(c);
                }
            _dauVao = JsonTuyChon.Ghi(CongTrinh);
            return _dauVao != dau;
        }

        /// <summary>Dòng ghi dưới ô: đỉnh ray phần mềm đã chọn, hoặc nhà còn thiếu bao nhiêu chiều cao.</summary>
        public (string Chu, bool Thieu) MoTa()
        {
            if (!Co) return ("", false);
            string M(double mm) => (mm / 1000).ToString("0.0##", CultureInfo.InvariantCulture);
            var k = CongTrinh.KhoiNha;
            double san = k.LaNhieuTang ? k.NhieuTang!.CaoDoSan(k.NhieuTang.SoTang) : 0;
            double thapNhat = CongTrinh.CauTruc.Min(c => c.CaoDoDinhRay);
            var tan = string.Join(", ", CongTrinh.CauTruc.Select(c => c.SucNang.ToString("0.##", CultureInfo.InvariantCulture) + " T").Distinct());
            if (thapNhat - san < (k.LaNhieuTang ? RayTrenSanMin : RayTrenNenMin))
            {
                string noi = k.LaNhieuTang ? $"Cầu trục {tan} chạy ở tầng trên cùng, tầng {k.NhieuTang!.SoTang}" : $"Nhà thấp so với cầu trục {tan}: nhà";
                double dangCo = k.CaoDoDinhCot - san;
                double can = Math.Ceiling(((k.LaNhieuTang ? RayTrenSanMin : RayTrenNenMin) + (_khoangTrenRay ?? 0)) / 100) * 100;
                return (_khoangTrenRay != null && can > dangCo ? $"{noi} cần cao từ {M(can)} m (đang {M(dangCo)} m)." : $"{noi} chưa đủ cao, đỉnh ray chỉ ở +{M(thapNhat)} m.", true);
            }
            string ray = "Đỉnh ray " + string.Join(", ", CongTrinh.CauTruc.Select(c => "+" + M(c.CaoDoDinhRay)).Distinct()) + " m";
            if (SucNang == null) ray = $"Sức nâng theo nhịp: {string.Join(", ", CongTrinh.CauTruc.Select(c => $"nhịp {c.Nhip} {c.SucNang.ToString("0.##", CultureInfo.InvariantCulture)} T"))}. {ray}";
            return ("→ " + ray + (CongTrinh.CauTruc.All(LaTuDong) ? " (phần mềm tự chọn)" : " (số nhập tay)"), false);
        }

        // ───────────────────────────── trong lớp ─────────────────────────────

        private bool LaTuDong(CauTruc c) => _tuDong.TryGetValue(c, out var t) && t == (c.TimRayDenTruc, c.NhipCauTruc, c.CaoDoDinhRay);
        private void GhiNho(CauTruc c) => _tuDong[c] = (c.TimRayDenTruc, c.NhipCauTruc, c.CaoDoDinhRay);
        private static double RongCanhDam(double tan) => tan <= 5 ? 200 : 250;

        private CauTruc Tao(int nhip, CauTruc? theo)
        {
            var k = CongTrinh.KhoiNha;
            double buoc = k.BuocCot is { Count: > 0 } b ? b.Max() : k.ChiaBuoc?.BuocMongMuon ?? 6000, tan = theo?.SucNang ?? SucNangMacDinh;
            var c = new CauTruc
            {
                Nhip = nhip, SoLuong = theo?.SoLuong ?? 1, SucNang = tan, CheDoLamViec = theo?.CheDoLamViec ?? CheDoLamViec.TrungBinh,
                TimRayDenTruc = LamDaDau, NhipCauTruc = k.Nhip[nhip - 1] - 2 * LamDaDau, CaoDoDinhRay = Math.Max(100, k.CaoDoDinhCot - 2000),
                DamCauTruc = new DamCauTruc { ChieuCao = Math.Max(450, Math.Ceiling(buoc / 12 / 50) * 50), BeRongCanh = RongCanhDam(tan) },
            };
            GhiNho(c);
            return c;
        }

        private void Them(int nhip)
        {
            var ds = CongTrinh.CauTruc;
            var theo = ds.FirstOrDefault();
            if (!_nhipDaBo.TryGetValue(nhip, out var c)) c = Tao(nhip, theo);
            else
            {
                _nhipDaBo.Remove(nhip);
                if (theo != null && LaTuDong(c)) { c.SucNang = theo.SucNang; if (c.DamCauTruc != null) c.DamCauTruc.BeRongCanh = RongCanhDam(theo.SucNang); }
            }
            int i = ds.FindIndex(x => x.Nhip > nhip);
            ds.Insert(i < 0 ? ds.Count : i, c);
        }

        private void Bo(Func<CauTruc, bool> dk)
        {
            foreach (var c in CongTrinh.CauTruc.Where(dk)) _nhipDaBo[c.Nhip] = c;
            CongTrinh.CauTruc.RemoveAll(c => dk(c));
        }

        /// <summary>Chia lại nhịp theo chiều rộng đang nhập (như lúc dựng mô hình), rồi bỏ cầu trục ở nhịp không còn; nhà đang có cầu trục ở mọi nhịp thì nhịp mới cũng có.</summary>
        private void CapNhatSoNhip()
        {
            if (CongTrinh.KhoiNha.ChieuRong is > 0) KiemTraNhapLieu.KiemTra(CongTrinh, QuyTacThietKe.MacDinh());
            int moi = SoNhip, cu = _soNhip;
            _soNhip = moi;
            if (moi == 0 || !Co) return;
            bool moiNhip = cu > 0 && Enumerable.Range(1, cu).All(CoTaiNhip);
            if (CongTrinh.CauTruc.Any(c => c.Nhip > moi))
            {
                if (CongTrinh.CauTruc.All(c => c.Nhip > moi)) Them(moi); // nhà vẫn "có cầu trục": dời sang nhịp cuối
                Bo(c => c.Nhip > moi);
            }
            if (moiNhip) for (int n = cu + 1; n <= moi; n++) if (!CoTaiNhip(n)) Them(n);
        }

        /// <summary>
        /// Tìm λ nhỏ nhất và đỉnh ray cao nhất còn đủ khe hở, đọc thẳng khe hở từ mô hình dựng thử nên chỉ cần vài lần dựng.
        /// Nhà quá thấp không dựng được thì đo trên nhà nâng cao tạm để biết cầu trục cần bao nhiêu chiều cao.
        /// </summary>
        private bool Giai(CongTrinh thu, List<bool> tuChon)
        {
            var k = thu.KhoiNha;
            double dinhThat = k.CaoDoDinhCot, hoRay = QuyTacThietKe.MacDinh().GioiHanNhapLieu.KhoangHoDinhRayDenDinhCotMin;
            var ds = thu.CauTruc;
            for (int i = 0; i < ds.Count; i++) if (tuChon[i]) { DatLamDa(k, ds[i], LamDaDau); ds[i].CaoDoDinhRay = dinhThat - Math.Max(hoRay, 2000); }
            var m = Dung(thu);
            if (m == null)
            {
                k.CaoDoDinhCot = Math.Max(dinhThat, (k.LaNhieuTang ? k.NhieuTang!.CaoDoSan(k.NhieuTang.SoTang) : 0) + 12000);
                for (int i = 0; i < ds.Count; i++) if (tuChon[i]) ds[i].CaoDoDinhRay = k.CaoDoDinhCot - 2000;
                if ((m = Dung(thu)) == null) return false;
            }
            for (int lan = 0; lan < 8; lan++)
            {
                bool doi = false;
                foreach (var h in m.KienTruc.Mai.KheHoCauTruc)
                {
                    if (!tuChon[h.ChiSo]) continue;
                    var c = ds[h.ChiSo];
                    if (Math.Min(h.KheHoNgangTrai, h.KheHoNgangPhai) < _qkt.CauTruc.KheHoNgangToiThieu && c.TimRayDenTruc < LamDaToiDa) { DatLamDa(k, c, c.TimRayDenTruc + LamDaBuoc); doi = true; }
                    double ray = Math.Min(c.CaoDoDinhRay + h.KheHoDung - _qkt.CauTruc.KheHoDinhToiThieu, k.CaoDoDinhCot - hoRay);
                    ray = Math.Floor(ray / 100 + 1e-6) * 100;
                    // Lần đầu lấy đúng mức cao nhất; sau đó chỉ hạ, để không dao động khi cỡ kèo đổi theo đỉnh ray.
                    if (lan == 0 ? ray != c.CaoDoDinhRay : ray < c.CaoDoDinhRay) { c.CaoDoDinhRay = ray; doi = true; }
                }
                if (!doi || (m = Dung(thu)) == null) break;
            }
            _khoangTrenRay = ds.Where((_, i) => tuChon[i]).Max(c => k.CaoDoDinhCot - c.CaoDoDinhRay);
            foreach (var c in ds.Where((_, i) => tuChon[i])) c.CaoDoDinhRay = Math.Max(100, c.CaoDoDinhRay - (k.CaoDoDinhCot - dinhThat));
            return true;
        }

        private static void DatLamDa(KhoiNha k, CauTruc c, double lamDa) { c.TimRayDenTruc = lamDa; c.NhipCauTruc = k.Nhip[c.Nhip - 1] - 2 * lamDa; }

        private MoHinhDaDung? Dung(CongTrinh ct)
        {
            try { return DungMoHinh.Dung(ct, null, _qkt).MoHinh; }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or NullReferenceException or IndexOutOfRangeException) { return null; }
        }
    }
}
