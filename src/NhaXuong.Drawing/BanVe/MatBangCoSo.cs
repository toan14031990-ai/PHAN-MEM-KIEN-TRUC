using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    public sealed class TuyChonMatBang
    {
        /// <summary>Ký hiệu tờ ghi trong khung tên. Bỏ trống thì lấy mặc định của từng tờ.</summary>
        public string? KyHieu { get; set; }
        public string KhoGiay { get; set; } = "A1";
        /// <summary>Mẫu số tỷ lệ cố định (100, 200…). Bỏ trống để tự chọn.</summary>
        public int? TyLe { get; set; }
        public string Ngay { get; set; } = DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
        public string SoTo { get; set; } = "01/01";
        /// <summary>Chế độ khung nhìn cho bộ hồ sơ: chỉ vẽ hình + tên hình + bảng (bảng xếp sát bên phải hình), không khung giấy, không khung tên.
        /// Tờ trả về có RongGiay × CaoGiay đúng bằng phạm vi nội dung (mm giấy), gốc (0, 0) ở góc dưới trái nội dung.</summary>
        public bool KhungNhin { get; set; }
        /// <summary>Chế độ khung nhìn: kiểm tra một khối W × H (mm giấy) có đặt được lên tờ trống của bộ hay không, để chọn tỷ lệ.</summary>
        public Func<double, double, bool>? VuaKhungNhin { get; set; }
        /// <summary>Chế độ khung nhìn: bề rộng tối đa (mm giấy) cho hình tự xếp nhiều hàng (chi tiết cửa).</summary>
        public double? RongKhungNhinToiDa { get; set; }
        /// <summary>Chế độ khung nhìn: bỏ các bảng cạnh hình (ghi chú, vật liệu), chỉ giữ hình – dùng cho xem trước.</summary>
        public bool BoBang { get; set; }
        /// <summary>Hình thu nhỏ trên khung xem trước: bỏ ghi chú có đường dẫn, mã cửa, ký hiệu lớp và kích thước từng cửa (đọc không được ở cỡ nhỏ);
        /// giữ trục, kích thước trục, kích thước tổng, cao độ.</summary>
        public bool Gon { get; set; }
    }


    /// <summary>Phần dùng chung của các tờ mặt bằng: chọn tỷ lệ và bố cục, khung, đầu trục, chuỗi kích thước tự tránh chữ, bảng, khung tên.</summary>
    public abstract class MatBangCoSo
    {
        /// <summary>Bước nét tô tường gạch như bản vẽ mẫu xưởng (ANSI31 tỷ lệ 400 = 50 mm thật, một họ nét 45°); tỷ lệ nhỏ thì thưa ra để in không bít.</summary>
        protected double BuocHatchGach => Math.Max(50, 0.5 * _sIn);

        protected readonly MoHinhDaDung _m;
        protected readonly ChuanBanVe _c;
        protected readonly TuyChonMatBang _tc;
        protected ToBanVe _to = new();
        protected ToGiay _g = null!;
        protected readonly List<Hop> _daDat = new(); // hộp chữ/đầu trục đã đặt quanh mặt bằng
        protected double _s; // mẫu số tỷ lệ
        protected const double ChoTieuDe = 18;
        protected const double KhoangHo = 8;

        protected MatBangCoSo(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc)
        {
            _m = m; _tc = tc ?? new TuyChonMatBang();
            _c = CoKhoGon ? c.ChoKho(_tc.KhoGiay) : c;
            _trongBo = c.HeSoGiay != 1;
        }
        /// <summary>Chuẩn đã đổi sang khổ nhỏ từ ngoài (bộ hồ sơ): giữ "mm trình bày", bộ hồ sơ đổi về giấy thật sau khi xếp tờ.</summary>
        protected readonly bool _trongBo;
        /// <summary>Tờ vẽ riêng: đổi về mm giấy thật ngay khi vẽ xong.</summary>
        protected ToBanVe Xong(ToBanVe to)
        {
            to.CoChuKichThuoc = _c.HeSoGiay != 1 ? _c.CoChu.KichThuoc * _c.HeSoGiay : null;
            if (!_trongBo) to.VeGiayThat();
            return to;
        }

        /// <summary>Tờ này có cách trình bày riêng cho khổ nhỏ (<see cref="ChuanBanVe.KhoGon"/>) hay không.</summary>
        protected virtual bool CoKhoGon => true;
        /// <summary>Cỡ chữ (mm trình bày) của một dòng ghi chú: khổ nhỏ dùng một cỡ chữ kỹ thuật thống nhất.</summary>
        protected double Co(double mm) => _c.HeSoGiay != 1 ? _c.CoChu.GhiChu : mm;
        /// <summary>Tỷ lệ ưu tiên của từng loại hình; khổ nhỏ lấy theo cấu hình khổ.</summary>
        protected virtual IReadOnlyList<int> TyLeThu => _c.HeSoGiay != 1 ? _c.TyLeUuTien.Where(t => t <= TyLeInLonNhat * _c.HeSoGiay + 1e-6).ToList() : TyLeUuTien;
        /// <summary>Mẫu số tỷ lệ lớn nhất còn đọc được của loại hình này trên khổ nhỏ.</summary>
        protected virtual int TyLeInLonNhat => int.MaxValue;
        /// <summary>1 mm trên giấy in tính ra mm thật, dùng cho bước nét tô tối thiểu (in không bít).</summary>
        protected double _sIn => _s / _c.HeSoGiay;

        protected KhoiNha K => _m.CongTrinh.KhoiNha;
        protected LuoiTruc Luoi => _m.LuoiTruc;
        protected double BaoChe => K.BaoChe?.MepNgoaiDenTruc ?? 0;
        protected double DaiNha => Luoi.ChieuDai;
        protected double RongNha => Luoi.ChieuRong;

        /// <summary>Khối văn phòng ngoài xưởng (null nếu không có hoặc nằm trong xưởng).</summary>
        protected VungVanPhong? VpNgoai => _m.KienTruc.VungVanPhong is { NgoaiXuong: true } v ? v : null;
        /// <summary>Hộp nhà gồm cả khối văn phòng ngoài xưởng (mép ngoài bao che / mép ngoài tường văn phòng).</summary>
        protected Hop HopNhaCoVp
        {
            get
            {
                double b = BaoChe, x0 = -b, y0 = -b, x1 = DaiNha + b, y1 = RongNha + b;
                if (VpNgoai is { } v)
                {
                    const double t = 150;
                    x0 = Math.Min(x0, v.X0 - t); y0 = Math.Min(y0, v.Y0 - t); x1 = Math.Max(x1, v.X1 + t); y1 = Math.Max(y1, v.Y1 + t);
                }
                return new Hop(x0, y0, x1, y1);
            }
        }
        /// <summary>Trục ngang để vẽ: trục xưởng + trục riêng của văn phòng ngoài xưởng (ghép hồi).</summary>
        protected List<Truc> TrucNgangCoVp => GhepTruc(Luoi.TrucNgang, VpNgoai?.TrucNgang);
        /// <summary>Trục dọc để vẽ: trục xưởng + trục riêng của văn phòng ngoài xưởng (ghép mặt trước / sau).</summary>
        protected List<Truc> TrucDocCoVp => GhepTruc(Luoi.TrucDoc, VpNgoai?.TrucDoc);
        protected static List<Truc> GhepTruc(List<Truc> xuong, List<Truc>? vp)
        {
            var ds = xuong.ToList();
            if (vp != null) ds.AddRange(vp.Where(t => xuong.All(x => x.Ten != t.Ten)));
            return ds.OrderBy(t => t.ToaDo).ToList();
        }

        /// <summary>Tên in dưới hình vẽ.</summary>
        protected abstract string TieuDeTo { get; }
        /// <summary>Loại hình và cách đổi toạ độ, ghi vào tờ cho bước nhập lại bản vẽ sửa tay.</summary>
        protected virtual ThongTinHinh? HinhCuaTo => null;
        /// <summary>Tầng của mặt bằng không nhập lại được từ bản vẽ sửa tay nhưng vẫn khoanh trích chi tiết được; null là không trích.</summary>
        protected virtual int? TangTrich => null;
        protected virtual string TenToKhungTen => TieuDeTo;
        protected abstract string KyHieuTo();
        /// <summary>Hộp mô hình của phần nhà cần căn giữa (không gồm chú thích).</summary>
        protected abstract Hop HopNha { get; }
        /// <summary>Bề rộng vùng chú thích quanh nhà ở mỗi phía, mm giấy, khi vẽ ở tỷ lệ 1:<paramref name="s"/>.</summary>
        protected abstract double Chan(Phia phia, double s);
        protected virtual IReadOnlyList<int> TyLeUuTien => _c.TyLeUuTien;
        protected abstract List<BangChuanBi> ChuanBiBang();
        protected abstract void VeNoiDung();

        public virtual ToBanVe Tao()
        {
            if (_tc.KhungNhin) return TaoKhungNhin();
            var (rong, cao) = _c.LayKhoGiay(_tc.KhoGiay);
            var bangs = ChuanBiBang();
            var (tyLe, boCucPhai, ghiChu) = ChonTyLe(rong, cao, bangs);
            _s = tyLe;
            _to = new ToBanVe { Ten = TieuDeTo, KhoGiay = _tc.KhoGiay, TyLe = tyLe, RongGiay = rong, CaoGiay = cao, KyHieu = KyHieuTo(), HeSoGiay = _c.HeSoGiay };
            _to.Hinh = HinhCuaTo; if (TangTrich is int tang) _to.LaMatBang(tang);
            if (ghiChu != null) { _to.GhiChuBoCuc.Add(ghiChu); _to.QuaKho = true; }
            _g = new ToGiay(_to, _c);

            var le = _c.Le;
            double x0 = le.Trai + KhoangHo, y0 = le.Duoi + KhoangHo;
            double x1 = rong - le.Phai - KhoangHo, y1 = cao - le.Tren - KhoangHo;
            if (boCucPhai) x1 -= _c.KhungTen.Rong + KhoangHo;
            else y0 += Math.Max(_c.KhungTen.Cao, CotBangDuoi(bangs).Max(CaoCot)) + KhoangHo;

            // Căn giữa khối mặt bằng (gồm chú thích) trong vùng
            var hop = HopNha;
            double wNha = hop.Rong / _s, hNha = hop.Cao / _s;
            double wKhoi = wNha + Chan(Phia.Trai, _s) + Chan(Phia.Phai, _s), hKhoi = hNha + Chan(Phia.Duoi, _s) + Chan(Phia.Tren, _s) + ChoTieuDe;
            double gx = x0 + (x1 - x0 - wKhoi) / 2 + Chan(Phia.Trai, _s);
            double gy = y0 + (y1 - y0 - hKhoi) / 2 + ChoTieuDe + Chan(Phia.Duoi, _s);
            KhoiGiay = new Hop(gx - Chan(Phia.Trai, _s), gy - Chan(Phia.Duoi, _s), gx + wNha + Chan(Phia.Phai, _s), gy + hNha + Chan(Phia.Tren, _s));
            _to.GocGiay = new Diem(hop.XMin - gx * _s, hop.YMin - gy * _s);
            VungVe = new Hop(x0, y0, x1, y1);

            _g.VeKhung();
            VeNoiDung();
            VeTieuDe(gx + wNha / 2, gy - Chan(Phia.Duoi, _s) - 3);
            VeBangVaKhungTen(bangs, boCucPhai);
            return Xong(_to);
        }

        /// <summary>Toạ độ mô hình ưu tiên làm đường cắt khi một hình phải tách sang nhiều tờ (trục ngang của mặt bằng, trục trên mặt đứng…).</summary>
        public virtual IReadOnlyList<double> DuongCatUuTien => Luoi.TrucNgang.Select(t => t.ToaDo).ToList();
        /// <summary>Toạ độ Y mô hình ưu tiên làm đường cắt khi tách hình theo chiều đứng (trục dọc của mặt bằng).</summary>
        public virtual IReadOnlyList<double> DuongCatUuTienY => Luoi.TrucDoc.Select(t => t.ToaDo).ToList();

        /// <summary>Kích thước khối khung nhìn (hình + chú thích + tên + cột bảng bên phải), mm giấy, ở tỷ lệ 1:<paramref name="s"/>.</summary>
        private (double W, double H) KichThuocKhungNhin(double s, List<BangChuanBi> bangs, bool bangDuoi = false)
        {
            var (w, h) = KichThuocKhoi(s);
            if (bangs.Count == 0) return (w, h);
            double wCot = bangs.Max(b => b.Rong), hCot = bangs.Sum(b => b.Cao + KhoangHo) - KhoangHo + 1;
            return bangDuoi ? (Math.Max(w, wCot), h + KhoangHo + hCot) : (w + KhoangHo + wCot, Math.Max(h, hCot));
        }

        /// <summary>Chế độ khung nhìn: chọn tỷ lệ lớn nhất trong danh sách ưu tiên mà khối vừa tờ trống của bộ (theo <see cref="TuyChonMatBang.VuaKhungNhin"/>);
        /// không vừa ở tỷ lệ nào thì dùng tỷ lệ nhỏ nhất và đánh dấu để bộ xếp tờ tách hình sang nhiều tờ.</summary>
        private ToBanVe TaoKhungNhin()
        {
            var bangs = ChuanBiBang();
            if (_tc.BoBang) bangs = new List<BangChuanBi>();
            int tyLe; bool canTach = false, bangDuoi = false;
            var vua = _tc.VuaKhungNhin ?? ((_, _) => true);
            bool Vua(int t, bool duoi) { var (w, h) = KichThuocKhungNhin(t, bangs, duoi); return vua(w, h); }
            if (_tc.TyLe is int coIn) { int co = _c.Quy(coIn); tyLe = co; bangDuoi = !Vua(co, false) && Vua(co, true); }
            else
            {
                // Bảng bên phải hình (ưu tiên), không vừa thì bảng xếp dưới hình.
                var thu = TyLeThu.Select(t => (t, duoi: !Vua(t, false) && Vua(t, true))).FirstOrDefault(x => Vua(x.t, x.duoi));
                if (thu.t > 0) { tyLe = thu.t; bangDuoi = thu.duoi; }
                else { tyLe = TyLeThu.Last(); canTach = true; }
            }
            _s = tyLe;
            var (W, H) = KichThuocKhungNhin(tyLe, bangs, bangDuoi);
            // Vẽ trên tờ tạm có lề như tờ thật (để các bước tự tránh khung vẫn đúng), sau đó thu về đúng phạm vi nội dung.
            double ox = _c.Le.Trai + 2, oy = _c.Le.Duoi + 2;
            _to = new ToBanVe { Ten = TieuDeTo, KhoGiay = _tc.KhoGiay, TyLe = tyLe, RongGiay = W + ox + _c.Le.Phai + 2, CaoGiay = H + oy + _c.Le.Tren + 2, KyHieu = KyHieuTo(), HeSoGiay = _c.HeSoGiay };
            if (canTach) _to.GhiChuBoCuc.Add($"{TieuDeTo}: không vừa một tờ {_tc.KhoGiay} ở tỷ lệ {string.Join("/", TyLeThu.Select(x => "1:" + Math.Round(x / _c.HeSoGiay)))}; vẽ 1:{_to.TyLeIn} và tách sang nhiều tờ.");
            _to.CanTach = canTach;
            _to.Hinh = HinhCuaTo; if (TangTrich is int tang) _to.LaMatBang(tang);
            _g = new ToGiay(_to, _c);

            var hop = HopNha;
            double wNha = hop.Rong / _s, hNha = hop.Cao / _s;
            double gx = ox + Chan(Phia.Trai, _s);
            double gy = oy + H - Chan(Phia.Tren, _s) - hNha;
            KhoiGiay = new Hop(gx - Chan(Phia.Trai, _s), gy - Chan(Phia.Duoi, _s), gx + wNha + Chan(Phia.Phai, _s), gy + hNha + Chan(Phia.Tren, _s));
            _to.GocGiay = new Diem(hop.XMin - gx * _s, hop.YMin - gy * _s);
            VungVe = new Hop(ox, oy, ox + W, oy + H);

            VeNoiDung();
            VeTieuDe(gx + wNha / 2, gy - Chan(Phia.Duoi, _s) - 3);
            double x = KhoiGiay.XMax + KhoangHo, y = oy + H;
            // Song ngữ, hình tách tờ: bảng cao thêm có thể xuống ngang đầu trục lệch ra ngoài, dời bảng qua khỏi đầu trục.
            if (canTach && Core.SongNgu.NgonNgu.DangDung != Core.SongNgu.NgonNguDich.Khong && bangs.Count > 0)
                foreach (var ck in _to.ThucThe.OfType<ChenKhoi>().Where(k => k.ThuocTinh != null))
                    x = Math.Max(x, (ck.ViTri.X - _to.GocGiay.X) / _s + _c.DauTruc.BanKinh * _c.HeSoGiay * ck.TyLe / _s + 3);
            if (bangDuoi) { x = ox; y = oy + H - KichThuocKhoi(_s).H - KhoangHo + 4; }
            foreach (var b in bangs)
            {
                _g.VeBang(b.TieuDe, x, y - 5, b.Cot, b.Hang, b.CoHangTieuDe, b.HHang ?? (b.TieuDe == "GHI CHÚ" ? 5.5 : 7), b.VeO);
                y -= b.Cao + KhoangHo;
            }
            var dc = DuongCatUuTien.Select(v => (v - _to.GocGiay.X) / _s).ToList();
            var dcy = DuongCatUuTienY.Select(v => (v - _to.GocGiay.Y) / _s).ToList();
            PhamViNoiDung.ThuGon(_to, dc, 1.5, dcy);
            return Xong(_to);
        }

        /// <summary>Vùng giấy dành cho hình vẽ (mm giấy), sau khi trừ bảng và khung tên.</summary>
        protected Hop VungVe { get; private set; }
        /// <summary>Khối hình vẽ gồm chú thích quanh nhà (mm giấy).</summary>
        protected Hop KhoiGiay { get; private set; }

        // ───────────────────────────── chọn tỷ lệ ─────────────────────────────

        protected (int TyLe, bool BoCucPhai, string? GhiChu) ChonTyLe(double rong, double cao, List<BangChuanBi> bangs)
        {
            int In(int t) => (int)Math.Round(t / _c.HeSoGiay);
            if (_tc.TyLe is int coIn && ChuanBanVe.QuyTyLe(coIn, _c.HeSoGiay) is int co) return (co, VuaBoCucPhai(co, rong, cao, bangs) || !VuaBoCucDuoi(co, rong, cao, bangs), null);
            foreach (var t in TyLeThu)
            {
                if (VuaBoCucPhai(t, rong, cao, bangs)) return (t, true, null);
                if (VuaBoCucDuoi(t, rong, cao, bangs)) return (t, false, null);
            }
            foreach (var t in _c.TyLeDuPhong)
            {
                var gc = $"Công trình quá lớn cho khổ {_tc.KhoGiay} ở tỷ lệ {string.Join("/", TyLeThu.Select(x => "1:" + In(x)))}; dùng tỷ lệ dự phòng 1:{In(t)}.";
                if (VuaBoCucPhai(t, rong, cao, bangs)) return (t, true, gc);
                if (VuaBoCucDuoi(t, rong, cao, bangs)) return (t, false, gc);
            }
            int cuoi = _c.TyLeDuPhong.LastOrDefault();
            return (cuoi, false, $"Không vừa khổ {_tc.KhoGiay} ở mọi tỷ lệ cấu hình; dùng 1:{In(cuoi)}, cần chọn khổ giấy lớn hơn.");
        }

        protected (double W, double H) KichThuocKhoi(double s) =>
            (HopNha.Rong / s + Chan(Phia.Trai, s) + Chan(Phia.Phai, s), HopNha.Cao / s + Chan(Phia.Duoi, s) + Chan(Phia.Tren, s) + ChoTieuDe);

        protected bool VuaBoCucPhai(double s, double rong, double cao, List<BangChuanBi> bangs)
        {
            var (w, h) = KichThuocKhoi(s);
            double wVung = rong - _c.Le.Trai - _c.Le.Phai - 3 * KhoangHo - _c.KhungTen.Rong;
            double hVung = cao - _c.Le.Tren - _c.Le.Duoi - 2 * KhoangHo;
            double hCot = bangs.Sum(b => b.Cao) + _c.KhungTen.Cao + KhoangHo * (bangs.Count + 1);
            return w <= wVung && h <= hVung && hCot <= cao - _c.Le.Tren - _c.Le.Duoi;
        }

        /// <summary>Bảng xếp thành dải dưới hình: mỗi bảng một cột; khổ nhỏ dồn vào hai cột cao gần bằng nhau để còn chỗ cho khung tên.</summary>
        private List<List<BangChuanBi>> CotBangDuoi(List<BangChuanBi> bangs)
        {
            var cot = new List<List<BangChuanBi>>();
            foreach (var b in _c.HeSoGiay != 1 ? bangs.OrderByDescending(b => b.Cao).ToList() : bangs)
                if (_c.HeSoGiay == 1 || cot.Count < 2) cot.Add(new List<BangChuanBi> { b });
                else cot.OrderBy(CaoCot).First().Add(b);
            return cot;
        }
        private static double CaoCot(List<BangChuanBi> cot) => cot.Sum(b => b.Cao) + KhoangHo * (cot.Count - 1);

        protected bool VuaBoCucDuoi(double s, double rong, double cao, List<BangChuanBi> bangs)
        {
            var cot = CotBangDuoi(bangs);
            var (w, h) = KichThuocKhoi(s);
            double hDai = Math.Max(_c.KhungTen.Cao, cot.Max(CaoCot));
            double wVung = rong - _c.Le.Trai - _c.Le.Phai - 2 * KhoangHo;
            double hVung = cao - _c.Le.Tren - _c.Le.Duoi - 3 * KhoangHo - hDai;
            double wDai = cot.Sum(c => c.Max(b => b.Rong) + KhoangHo) + _c.KhungTen.Rong;
            return w <= wVung && h <= hVung && wDai <= rong - _c.Le.Trai - _c.Le.Phai;
        }

        // ───────────────────────────── ký hiệu cột ─────────────────────────────

        protected static string TenKhoi(LoaiKhung k, LoaiCot c) => $"NX_COT_{(k == LoaiKhung.ThepTienChe ? "THEP" : "BTCT")}_{c.ToString().ToUpperInvariant()}";

        protected static string MaCot(LoaiCot c) => BoTriCot.MaCot(c);

        protected static string TenLoaiCot(LoaiCot c) => c switch
        {
            LoaiCot.Bien => "Cột biên (cột khung)",
            LoaiCot.Giua => "Cột giữa (cột khung)",
            LoaiCot.Hoi => "Cột hồi (sườn tường đầu hồi)",
            _ => "Cột khối văn phòng",
        };

        protected void TaoKhoiCot()
        {
            foreach (LoaiCot lc in Enum.GetValues(typeof(LoaiCot)))
            {
                var kt = _m.QuyTac.LayKichThuocCot(_m.CongTrinh, lc);
                double b = kt.B, h = kt.H;
                var khoi = new KhoiVe { Ten = TenKhoi(K.LoaiKhung, lc), RongX = b, CaoY = h };
                List<Diem> vien;
                if (K.LoaiKhung == LoaiKhung.ThepTienChe)
                {
                    double tf = Math.Max(h * 0.12, 20), tw = Math.Max(b * 0.28, 20);
                    vien = new List<Diem>
                    {
                        new(-b/2,-h/2), new(b/2,-h/2), new(b/2,-h/2+tf), new(tw/2,-h/2+tf), new(tw/2,h/2-tf), new(b/2,h/2-tf),
                        new(b/2,h/2), new(-b/2,h/2), new(-b/2,h/2-tf), new(-tw/2,h/2-tf), new(-tw/2,-h/2+tf), new(-b/2,-h/2+tf),
                    };
                }
                else vien = new List<Diem> { new(-b / 2, -h / 2), new(b / 2, -h / 2), new(b / 2, h / 2), new(-b / 2, h / 2) };
                // Cột thép tô đặc chữ I; cột bê tông vẽ khung và ký hiệu bê tông của bản vẽ mẫu.
                if (K.LoaiKhung == LoaiKhung.ThepTienChe) khoi.ThucThe.Add(new ToMau("KT-COT", vien, MauToMau.Dac));
                else khoi.ThucThe.AddRange(MauBeTong.Ve("KT-COT-HATCH", b, h));
                khoi.ThucThe.Add(new DaTuyen("KT-COT", vien, true));
                _to.Khoi[khoi.Ten] = khoi;
            }
        }

        protected void VeCot(bool coMa = true, Func<CotDinhVi, bool>? loc = null)
        {
            double ch = _c.CoChu.MaCot * _s;
            var dsTrucDoc = Luoi.TrucDocChinh.ToList();
            string trucDocCuoi = dsTrucDoc.Last().Ten;
            string trucNgangCuoi = Luoi.TrucNgangChinh.Last().Ten;
            foreach (var c in _m.Cot.Where(c => loc == null || loc(c)))
            {
                double goc = c.Loai == LoaiCot.Hoi ? 90 : 0;
                _to.Them(new ChenKhoi { Lop = "KT-COT", TenKhoi = TenKhoi(K.LoaiKhung, c.Loai), ViTri = new Diem(c.X, c.Y), Goc = goc, DoiTuong = c });
                if (!coMa) continue;

                // Mã cột đặt về phía trong nhà để không lấn vùng kích thước.
                int hx = 1, hy = 1;
                if (c.TrucNgang == trucNgangCuoi && c.Loai != LoaiCot.VanPhong) hx = -1;
                var khe = _m.KheNhiet.FirstOrDefault(k => k.TenTruc == c.TrucNgang);
                if (khe != null && c.X < khe.X) hx = -1;
                if (c.TrucDoc == trucDocCuoi) hy = -1;
                var vt = new Diem(c.X + hx * (c.KichThuocX / 2 + 0.6 * _s), c.Y + hy * (c.KichThuocY / 2 + 0.4 * _s));
                _to.Them(new Chu
                {
                    Lop = "KT-COT-TEN", NoiDung = MaCot(c.Loai), ViTri = vt, ChieuCao = ch, VaiTro = VaiTroChu.MaCot,
                    CanLe = (hx, hy) switch { (1, 1) => CanLe.TraiDuoi, (-1, 1) => CanLe.PhaiDuoi, (1, -1) => CanLe.TraiTren, _ => CanLe.PhaiTren },
                });
            }
        }

        protected static double KhoangTrongLonNhat(List<double> ds)
        {
            ds = ds.OrderBy(x => x).ToList();
            int iMax = 0; double gMax = -1;
            for (int i = 0; i + 1 < ds.Count; i++) if (ds[i + 1] - ds[i] > gMax) { gMax = ds[i + 1] - ds[i]; iMax = i; }
            return ds.Count < 2 ? ds.FirstOrDefault() : (ds[iMax] + ds[iMax + 1]) / 2;
        }

        protected enum Phia { Duoi, Tren, Trai, Phai }

        protected List<double> DatDauTruc(List<Truc> ds, double tamGoc, int huong, bool theoX)
        {
            double r = _c.DauTruc.BanKinh * _s;
            var kq = new List<double>();
            double? truoc = null; int hangTruoc = 0;
            foreach (var t in ds)
            {
                int hang = 0;
                if (truoc is double p && t.ToaDo - p < 2 * r + 0.8 * _s) hang = hangTruoc == 0 ? 1 : 0;
                kq.Add(tamGoc + huong * hang * (2 * r + 1.5 * _s));
                truoc = t.ToaDo; hangTruoc = hang;
            }
            return kq;
        }

        /// <summary>Tên block đầu trục của bản vẽ mẫu xưởng; thuộc tính TRUC là tên trục.</summary>
        public const string KhoiDauTruc = "K.H TRUC", ThuocTinhTruc = "TRUC";

        /// <summary>Đầu trục theo mẫu: block hai vòng tròn, đoạn nối về phía nhà, tên trục là thuộc tính của block.</summary>
        /// <param name="goc">Góc xoay block (độ): 0 = đầu trục phía dưới nhà (đoạn nối hướng lên), −90 = bên trái, 180 = phía trên, 90 = bên phải.</param>
        protected void VeVongTruc(Diem tam, string ten, double r, double goc = 0)
        {
            VeVongTruc(_to, _c, _s, tam, ten, r, goc);
            _daDat.Add(new Hop(tam.X - r, tam.Y - r, tam.X + r, tam.Y + r));
        }

        internal static void VeVongTruc(ToBanVe to, ChuanBanVe chuan, double s, Diem tam, string ten, double r, double goc = 0)
        {
            var dt = chuan.DauTruc;
            if (!to.Khoi.ContainsKey(KhoiDauTruc))
            {
                double f = chuan.HeSoGiay; // block luôn theo mm giấy in thật, dùng chung được cho các tờ khác khổ
                // Vẽ theo mm giấy, chèn phóng theo mẫu số tỷ lệ như block của mẫu.
                var k = new KhoiVe { Ten = KhoiDauTruc, RongX = 2 * dt.BanKinh * f, CaoY = 2 * dt.BanKinh * f };
                k.ThucThe.Add(new DuongTron("KT-DAUTRUC", new Diem(0, 0), dt.BanKinh * f));
                if (dt.BanKinhTrong > 0) k.ThucThe.Add(new DuongTron("KT-DAUTRUC-TRONG", new Diem(0, 0), dt.BanKinhTrong * f));
                if (dt.DoanNoi > 0) k.ThucThe.Add(new DuongThang("KT-DAUTRUC", new Diem(0, dt.BanKinh * f), new Diem(0, (dt.BanKinh + dt.DoanNoi) * f)));
                k.DinhNghiaThuocTinh = new Chu { Lop = "KT-DAUTRUC-TRONG", NoiDung = "1", ViTri = new Diem(0, 0), ChieuCao = chuan.CoChu.DauTruc * f, CanLe = CanLe.Giua, KieuChu = "NX_TRUC_TEN", TenThuocTinh = ThuocTinhTruc };
                to.Khoi[KhoiDauTruc] = k;
            }
            var c = new Chu { Lop = "KT-DAUTRUC-TRONG", NoiDung = ten, ViTri = tam, ChieuCao = chuan.CoChu.DauTruc * s, CanLe = CanLe.Giua, VaiTro = VaiTroChu.DauTruc, KieuChu = "NX_TRUC_TEN", TenThuocTinh = ThuocTinhTruc };
            // Tên dài (A'', 1a) thu nhỏ để nằm trong vòng tròn.
            double w = DoDacChu.ChieuRong(ten, c.ChieuCao), cho = 1.6 * (dt.BanKinhTrong > 0 ? r * dt.BanKinhTrong / dt.BanKinh : r);
            if (w > cho) c.ChieuCao *= cho / w;
            to.Them(new ChenKhoi { Lop = "KT-DAUTRUC", TenKhoi = KhoiDauTruc, ViTri = tam, Goc = goc, TyLe = r / (dt.BanKinh * chuan.HeSoGiay), ThuocTinh = c });
            to.Them(c);
        }

        /// <summary>Tạo một chuỗi kích thước liên tục và tự đặt chữ cho đoạn ngắn để không chồng nhau.</summary>
        /// <param name="heSo">Số mm thật ứng với một đơn vị mô hình (hình phóng to trên tờ chi tiết); khác 1 thì ghi chữ theo giá trị thật.</param>
        /// <param name="nhan">Chữ riêng cho đoạn thứ i (a, b là toạ độ mô hình hai đầu); trả về null để ghi giá trị.</param>
        /// <summary>Vị trí các đường trục chạy cắt qua chuỗi kích thước (theoX: trục đứng), để số của kích thước tổng né sang bên. Mặc định không có.</summary>
        protected virtual IEnumerable<double> TrucCatQuaKichThuoc(bool theoX) => Array.Empty<double>();

        protected void ChuoiKichThuoc(Phia phia, List<double> diem, double viTriDuong, double heSo = 1, Func<int, double, double, string?>? nhan = null, string lop = "KT-KICHTHUOC")
        {
            var ds = diem.Select(x => Math.Round(x, 3)).Distinct().OrderBy(x => x).ToList();
            bool theoX = phia is Phia.Duoi or Phia.Tren;
            double ch = _c.CoChu.KichThuoc * _s;
            double gong = _c.KichThuoc.DoDaiDuongGong * _s;
            int huongNha = phia is Phia.Duoi or Phia.Trai ? 1 : -1; // hướng từ đường kích thước về phía nhà
            double goc = theoX ? 0 : 90;
            double lech = _c.KichThuoc.KhoangCachChu * _s + ch / 2; // tâm chữ cách đường kích thước
            // Chữ nằm phía "trên" đường kích thước theo cách đọc: ngang → +Y, dọc (xoay 90°) → −X.
            double huongChu = theoX ? 1 : -1;

            var hopChuoi = new List<Hop>();
            var cho = new List<(KichThuocThang Kt, double A, double B, double W)>();
            for (int i = 0; i + 1 < ds.Count; i++)
            {
                double a = ds[i], b = ds[i + 1];
                Diem P(double t, double n) => theoX ? new Diem(t, n) : new Diem(n, t);
                var k = new KichThuocThang
                {
                    Lop = lop, Goc = goc, KieuKichThuoc = _c.KichThuoc.Ten,
                    Diem1 = P(a, viTriDuong + huongNha * gong), Diem2 = P(b, viTriDuong + huongNha * gong),
                    DiemDuongKichThuoc = P((a + b) / 2, viTriDuong),
                };
                var rieng = nhan?.Invoke(i, a, b);
                if (rieng != null) k.NoiDungChu = rieng;
                else if (Math.Abs(heSo - 1) > 1e-9) k.NoiDungChu = Math.Round((b - a) * heSo).ToString("0");
                double w = DoDacChu.ChieuRong(k.ChuHienThi, ch);
                cho.Add((k, a, b, w));
            }

            // Đoạn đủ chỗ: chữ ở giữa. Đoạn hẹp: thử lần lượt các vị trí lệch ra ngoài.
            Hop HopTai(double t, double n, double w) => theoX
                ? Hop.TuTamVaKichThuoc(new Diem(t, n), w, 1.2 * ch)
                : Hop.TuTamVaKichThuoc(new Diem(n, t), 1.2 * ch, w);
            double nTren = viTriDuong + huongChu * lech, nDuoi = viTriDuong - huongChu * lech;
            var hep = new List<int>();
            for (int i = 0; i < cho.Count; i++)
            {
                var (k, a, b, w) = cho[i];
                if (b - a >= w + 1.0 * _s)
                {
                    double t = (a + b) / 2;
                    if (cho.Count == 1)
                    {
                        double nua = w / 2 + 0.6 * _s;
                        foreach (var x in TrucCatQuaKichThuoc(theoX)) if (x > a + 1 && x < b - 1 && Math.Abs(x - t) < nua && x + 2 * nua < b) { t = x + nua; break; }
                    }
                    var h = HopTai(t, nTren, w);
                    k.ViTriChu = h.Tam; hopChuoi.Add(h);
                }
                else hep.Add(i);
            }
            foreach (var i in hep)
            {
                var (k, a, b, w) = cho[i];
                double m = (a + b) / 2, d = 0.8 * _s;
                // Đoạn đầu chuỗi ưu tiên đưa chữ ra phía ngoài (trái/dưới), các đoạn khác ưu tiên phía sau.
                var phai = (b + w / 2 + d, nTren); var trai = (a - w / 2 - d, nTren);
                // Đoạn hẹp ở giữa chuỗi (khe nhiệt…) ưu tiên ghi phía dưới đường kích thước, ngay giữa đoạn.
                bool giua = i > 0 && i < cho.Count - 1;
                var thu = new List<(double T, double N)>();
                if (giua) thu.Add((m, nDuoi));
                thu.AddRange(new[]
                {
                    // Chuỗi đứng: đoạn hẹp dưới cùng (vd chiều cao tường gạch) đưa chữ lên trên, phía dưới là kích thước trục.
                    i == 0 && theoX ? trai : phai, i == 0 && theoX ? phai : trai,
                    (m, nDuoi), (b + w / 2 + d, nDuoi), (a - w / 2 - d, nDuoi),
                    (b + w * 1.5 + 2 * d, nTren), (a - w * 1.5 - 2 * d, nTren),
                    // Nhiều đoạn hẹp liền nhau: ghi so le ở hàng thứ hai, vẫn ngay trên / dưới đoạn của nó.
                    (m, nDuoi - huongChu * 1.4 * ch), (m, nTren + huongChu * 1.4 * ch),
                    (b + w / 2 + d, nDuoi - huongChu * 1.4 * ch), (a - w / 2 - d, nDuoi - huongChu * 1.4 * ch),
                    (b + w / 2 + d, nTren + huongChu * 1.4 * ch), (a - w / 2 - d, nTren + huongChu * 1.4 * ch),
                });
                if (i == 0 && !theoX) thu = thu.OrderBy(v => v.T < a ? 1 : 0).ToList();
                Hop? chon = null;
                foreach (var (t, n) in thu)
                {
                    var h = HopTai(t, n, w);
                    // Kiểm tra với hộp nới thêm 1,5 mm dọc chuỗi để hai số không dính liền nhau khó đọc.
                    var hNoi = theoX ? new Hop(h.XMin - 1.5 * _s, h.YMin, h.XMax + 1.5 * _s, h.YMax) : new Hop(h.XMin, h.YMin - 1.5 * _s, h.XMax, h.YMax + 1.5 * _s);
                    if (!hopChuoi.Any(o => o.Cat(hNoi)) && !_daDat.Any(o => o.Cat(h))) { chon = h; break; }
                }
                var hc = chon ?? HopTai(thu[0].T, thu[0].N, w);
                k.ViTriChu = hc.Tam; hopChuoi.Add(hc);
            }
            foreach (var c in cho) _to.Them(c.Kt);
            _daDat.AddRange(hopChuoi);
        }

        protected void Them(Chu c)
        {
            _to.Them(c);
            _daDat.Add(DoDacChu.HopBao(c));
        }

        /// <summary>Nhóm của tên hình (tên + gạch chân + tỷ lệ): bộ xếp tờ bỏ nhóm này khi tách hình sang nhiều tờ và ghi tên từng phần.</summary>
        public const string NhomTieuDeHinh = "TIEUDE-HINH";

        protected void VeTieuDe(double xGiay, double yGiay)
        {
            _g.TenHinh(TieuDeTo, _tc.Gon ? "" : "TỶ LỆ 1:" + _to.TyLeIn, xGiay, yGiay, _c.CoChu.TenBanVe, _c.CoChu.TyLe, NhomTieuDeHinh);
            _to.ViTriTieuDe = new Diem(xGiay, yGiay);
        }

        protected sealed class BangChuanBi
        {
            public string TieuDe = "";
            public List<CotBang> Cot = new();
            public List<string[]> Hang = new();
            public bool CoHangTieuDe;
            public double Rong => Cot.Sum(c => c.Rong);
            public double Cao;
            public Action<int, int, double, double, double, double>? VeO;
            /// <summary>Chiều cao hàng tối thiểu, mm giấy (bỏ trống: 5,5 cho ghi chú, 7 cho bảng khác).</summary>
            public double? HHang;
            /// <summary>Chiều cao riêng của hàng tiêu đề, mm giấy (bỏ trống: như hàng khác).</summary>
            public double? HTieuDe;
        }

        protected static string MoTaDanhSach(IReadOnlyList<double> ds)
        {
            var nhom = new List<(double V, int N)>();
            foreach (var v in ds)
            {
                int n = nhom.Count - 1;
                if (n >= 0 && Math.Abs(nhom[n].V - v) < 0.5) nhom[n] = (nhom[n].V, nhom[n].N + 1);
                else nhom.Add((v, 1));
            }
            return string.Join(" + ", nhom.Select(g => (g.N > 1 ? g.N + " × " : "") + DinhDang.Met(g.V)));
        }

        /// <summary>Ghi đè ô tỷ lệ trong khung tên (tờ nhiều tỷ lệ ghi "NHƯ HÌNH").</summary>
        protected virtual string? TyLeKhungTen => null;

        protected void VeBangVaKhungTen(List<BangChuanBi> bangs, bool boCucPhai)
        {
            var nd = NoiDungKhungTen.TuMoHinh(_m.CongTrinh.ThongTin);
            nd.TyLe = TyLeKhungTen; nd.TenBanVe = TenToKhungTen; nd.KyHieu = _to.KyHieu; nd.Ngay = _tc.Ngay; nd.SoTo = _tc.SoTo;
            _g.VeKhungTen(nd);
            double xPhai = _to.RongGiay - _c.Le.Phai;
            if (boCucPhai)
            {
                double x = xPhai - _c.KhungTen.Rong;
                double y = _to.CaoGiay - _c.Le.Tren - KhoangHo;
                foreach (var b in bangs)
                {
                    _g.VeBang(b.TieuDe, x, y - 4, b.Cot, b.Hang, b.CoHangTieuDe, b.HHang ?? (b.TieuDe == "GHI CHÚ" ? 5.5 : 7), b.VeO);
                    y -= b.Cao + KhoangHo;
                }
            }
            else
            {
                double x = xPhai - _c.KhungTen.Rong - KhoangHo;
                var cot = CotBangDuoi(bangs);
                double yTren = _c.Le.Duoi + Math.Max(_c.KhungTen.Cao, cot.Max(CaoCot));
                foreach (var nhom in cot)
                {
                    x -= nhom.Max(b => b.Rong);
                    double y = yTren;
                    foreach (var b in nhom)
                    {
                        _g.VeBang(b.TieuDe, x, y - 4, b.Cot, b.Hang, b.CoHangTieuDe, b.TieuDe == "GHI CHÚ" ? 5.5 : 7, b.VeO);
                        y -= b.Cao + KhoangHo;
                    }
                    x -= KhoangHo;
                }
            }
        }
    }
}
