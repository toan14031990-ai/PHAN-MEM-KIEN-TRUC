using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.HoSo
{
    /// <summary>Dựng bộ hồ sơ kiến trúc từ mô hình: sinh từng hình ở chế độ khung nhìn, chọn tỷ lệ cho vừa khổ, xếp nhiều hình lên một tờ
    /// (cùng nhóm), tách hình quá lớn sang nhiều tờ (đường cắt ưu tiên tại trục), đánh số tờ, thêm bìa, danh mục, ghi chú chung, khung tên.
    /// Tham chiếu chéo ("xem tờ …") được tính lại cho đến khi số tờ ổn định.</summary>
    public sealed class XepHoSo
    {
        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly CauHinhHoSo _ch;
        private readonly ThuVienCua _tv;
        private readonly string _ngay;
        private readonly double _w, _h, _gap;
        private readonly Hop _vung, _khungTen, _vungA, _vungB, _khungTenThat;
        private readonly bool _ketCau;
        /// <summary>Bộ hồ sơ dùng khung tên đứng (cột bên phải).</summary>
        private readonly bool _dung;
        /// <summary>Chuẩn dùng khi sinh từng tờ: khung tên cao thêm dải cảnh báo để hình / bảng chừa chỗ.</summary>
        private readonly ChuanBanVe _cSinh;

        /// <summary>Bộ hồ sơ KẾT CẤU (tờ KC dựng sẵn từ mô hình kết cấu) thay vì kiến trúc.</summary>
        public bool LaKetCau => _ketCau;

        /// <summary>Bảng thêm vào tờ ghi chú chung (bộ KC: vật liệu, tải trọng, tiết diện đã chọn từ kết quả tính).</summary>
        public List<BangThemHoSo> BangThem { get; } = new();

        /// <summary>Hình thêm vào cuối bộ (chi tiết người dùng khoanh trên bản vẽ), mỗi hình một tờ.</summary>
        public List<HinhThemHoSo> HinhThem { get; } = new();

        /// <summary>Chỉ xếp <see cref="HinhThem"/>, không bìa, danh mục, ghi chú chung và các hình khác của công trình.</summary>
        public bool ChiHinhThem { get; set; }

        /// <summary>Gọi khi mọi tờ đã có số, trước khi vẽ khung tên: chỗ để thêm ký hiệu dẫn sang tờ khác vào các hình.</summary>
        public Action<BoHoSo>? KhiDaDanhSo { get; set; }

        public XepHoSo(MoHinhDaDung m, ChuanBanVe c, CauHinhHoSo? ch = null, ThuVienCua? tv = null, string? ngay = null, bool ketCau = false)
        {
            c.ThemDich(Core.SongNgu.NgonNgu.DangDung);
            _m = m; _ch = ch ?? (ketCau ? CauHinhHoSo.MacDinhKetCau() : CauHinhHoSo.MacDinh()); _tv = (tv ?? ThuVienCua.MacDinh()).VoiBlockCua(m);
            _ketCau = ketCau;
            _ngay = ngay ?? DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            // Khổ nhỏ (A3): xếp cả bộ bằng "mm trình bày", xong mới đổi về mm giấy thật (DoiGiayThat). Tờ KC dựng sẵn chưa có cách trình bày này.
            _c = ketCau ? c : c.ChoKho(_ch.KhoGiay);
            (_w, _h) = _c.LayKhoGiay(_ch.KhoGiay);
            _gap = _ch.KhoangCachHinh;
            var le = _c.Le; double t = _ch.LeTrongKhung;
            _vung = new Hop(le.Trai + t, le.Duoi + t, _w - le.Phai - t, _h - le.Tren - t);
            double cb = string.IsNullOrWhiteSpace(_ch.CanhBao) ? 0 : _ch.CaoCanhBao;
            _cSinh = _c;
            // Khổ A3 hẹp: cột khung tên đứng chiếm quá nhiều bề rộng (tờ chi tiết thang không còn chỗ), dùng khung tên ngang.
            _dung = _c.KhungTen.LaDung && _w * _c.HeSoGiay >= 590;
            if (_dung)
            {
                // Khung tên đứng: cột suốt chiều cao trong khung, sát lề phải; dải cảnh báo nằm trong ô ghi chú của cột.
                double rd = _c.KhungTen.LayRongDung(_ch.KhoGiay);
                _khungTenThat = new Hop(_w - le.Phai - rd, le.Duoi, _w - le.Phai, _h - le.Tren);
                _khungTen = _khungTenThat;
                _vung = new Hop(_vung.XMin, _vung.YMin, _khungTen.XMin - t, _vung.YMax);
                // Tờ KC dựng sẵn tự chừa lề phải bằng cột khung tên.
                _cSinh = _c.SaoChep();
                _cSinh.Le.Phai += rd;
                _cSinh.KhungTen.Kieu = "Ngang"; _cSinh.KhungTen.NgoaiVungVe = true;
                _vungA = new Hop(_vung.XMin, _vung.YMin, _vung.XMax, _vung.YMax);
                _vungB = _vungA;
                return;
            }
            _khungTenThat = new Hop(_w - le.Phai - _c.KhungTen.Rong, le.Duoi, _w - le.Phai, le.Duoi + _c.KhungTen.Cao);
            _khungTen = new Hop(_khungTenThat.XMin, _khungTenThat.YMin, _khungTenThat.XMax, _khungTenThat.YMax + cb);
            if (cb > 0)
            {
                _cSinh = _c.SaoChep();
                _cSinh.KhungTen.Cao += cb;
            }
            _vungA = new Hop(_vung.XMin, _khungTen.YMax + _gap, _vung.XMax, _vung.YMax);
            _vungB = new Hop(_vung.XMin, _vung.YMin, _khungTen.XMin - _gap, _vung.YMax);
        }

        /// <summary>Vùng giấy dùng được (trong khung, trừ lề) và ô khung tên, mm.</summary>
        public Hop VungDung => Thu(_vung);
        public Hop OKhungTen => Thu(_khungTen);
        private Hop Thu(Hop o) => new(o.XMin * _c.HeSoGiay, o.YMin * _c.HeSoGiay, o.XMax * _c.HeSoGiay, o.YMax * _c.HeSoGiay);

        /// <summary>Chiều cao lớn nhất cho một khối rộng <paramref name="w"/> trên tờ trống.</summary>
        private double CaoToiDa(double w) => Math.Max(w <= _vungA.Rong + 1e-6 ? _vungA.Cao : 0, w <= _vungB.Rong + 1e-6 ? _vungB.Cao : 0);

        private bool Vua(double w, double h) => (w <= _vungA.Rong + 1e-6 && h <= _vungA.Cao + 1e-6) || (w <= _vungB.Rong + 1e-6 && h <= _vungB.Cao + 1e-6);

        private sealed class Hinh
        {
            public string Ma = "", Nhom = "";
            public ToBanVe To = null!;
            public bool ToRieng, NhieuTyLe;
            /// <summary>Tỷ lệ ghi khung tên khi tờ dựng sẵn (KC): null = theo NhieuTyLe / tỷ lệ hình.</summary>
            public string? TyLeGhi;
            /// <summary>Nhóm hình nhỏ xếp thành ô kín tờ (hàm dựng theo mức tỷ lệ); khi có thì không dùng <see cref="To"/>.</summary>
            public List<Func<int, ToBanVe>>? CacO;
            public string TenO = "";
            public int SoMucO;
        }

        public string TienToKyHieu => string.IsNullOrWhiteSpace(_m.CongTrinh.ThongTin.MaHoSo) ? "" : _m.CongTrinh.ThongTin.MaHoSo + "-";
        public string KyHieu(int so) => $"{TienToKyHieu}{_ch.TienToSoTo}-{so.ToString(new string('0', Math.Max(1, _ch.SoChuSo)), CultureInfo.InvariantCulture)}";

        // ───────────────────────────── luồng chính ─────────────────────────────

        /// <summary>Kết quả ghi bản dịch của lần <see cref="Tao"/> gần nhất (song ngữ).</summary>
        public DichBanVe.KetQua Dich { get; private set; } = new();

        public BoHoSo Tao()
        {
            var thamChieu = new Dictionary<string, string>();
            BoHoSo bo = null!;
            for (int lan = 0; lan < 4; lan++)
            {
                bo = Xep(TaoHinh(thamChieu));
                DanhSo(bo);
                var moi = new Dictionary<string, string>();
                foreach (var t in bo.To) foreach (var ma in t.MaHinh) if (!moi.ContainsKey(ma)) moi[ma] = t.KyHieu;
                bool onDinh = moi.Count == thamChieu.Count && moi.All(kv => thamChieu.TryGetValue(kv.Key, out var v) && v == kv.Value);
                thamChieu = moi;
                if (onDinh) break;
            }
            KhiDaDanhSo?.Invoke(bo);
            HoanThien(bo);
            DoiGiayThat(bo);
            Dich = DichBanVe.Them(bo, _c, Core.SongNgu.NgonNgu.DangDung);
            if (Dich.HetCho.Count > 0) bo.CanhBao.Add($"Song ngữ: {Dich.HetCho.Count}/{Dich.SoCau} chữ không còn chỗ ghi bản dịch, vd \"{string.Join("\", \"", Dich.HetCho.Distinct().Take(3))}\".");
            if (Dich.ChuaDich.Count > 0) bo.CanhBao.Add($"Song ngữ: {Dich.ChuaDich.Distinct().Count()} câu chưa có trong từ điển, vd \"{string.Join("\", \"", Dich.ChuaDich.Distinct().Take(3))}\". Thêm vào tệp {Core.SongNgu.TuDienDich.TenTepRieng}.");
            return bo;
        }

        /// <summary>Đổi cả bộ từ mm trình bày về mm giấy thật: phần giấy thu theo hệ số, hình trong model space giữ nguyên và ghi tỷ lệ in thật.</summary>
        private void DoiGiayThat(BoHoSo bo)
        {
            if (_c.HeSoGiay == 1) return;
            double coKt = _c.CoChu.KichThuoc * _c.HeSoGiay;
            bo.Rong *= _c.HeSoGiay; bo.Cao *= _c.HeSoGiay;
            foreach (var n in bo.To.SelectMany(t => t.KhungNhin).Select(k => k.Nguon).Distinct()) { n.CoChuKichThuoc = coKt; n.VeGiayThat(); }
            foreach (var t in bo.To)
            {
                t.Giay.CoChuKichThuoc = coKt; t.Giay.VeGiayThat();
                foreach (var k in t.KhungNhin) { k.CuaSo = Thu(k.CuaSo); k.ViTri = Thu(k.ViTri); }
                for (int i = 0; i < t.KhoiDat.Count; i++) t.KhoiDat[i] = (t.KhoiDat[i].Khoi, Thu(t.KhoiDat[i].ViTri));
            }
        }

        /// <summary>Các tờ đã trình bày nguyên tờ (không phải khung nhìn), chờ đưa vào bộ như tờ riêng.</summary>
        private readonly HashSet<ToBanVe> _nguyenTo = new();

        private string Tc(Dictionary<string, string> tc, string ma) => tc.TryGetValue(ma, out var v) ? v : KyHieu(0);

        private TuyChonMatBang TuyChonKhungNhin() => new() { KhoGiay = _ch.KhoGiay, KhungNhin = true, VuaKhungNhin = Vua, RongKhungNhinToiDa = _vungA.Rong, Ngay = _ngay, KyHieu = "", SoTo = "" };

        /// <summary>Sinh một hình ở chế độ khung nhìn; nếu ở tỷ lệ đã chọn bước tự kiểm tra còn chữ chồng chữ thì thử tỷ lệ nhỏ hơn kế tiếp
        /// (chữ chú thích có thêm chỗ), vẫn phải vừa tờ.</summary>
        private ToBanVe Chon(Func<ChuanBanVe, TuyChonMatBang, ToBanVe> tao)
        {
            var r = tao(_c, TuyChonKhungNhin());
            // Khổ nhỏ: hình phải tách tờ hoặc phải thu tỷ lệ thì thử trình bày nguyên tờ như khi xuất tờ rời (bảng xếp dưới hình, cạnh khung tên).
            if (_c.HeSoGiay != 1)
            {
                var ca = tao(_cSinh, new TuyChonMatBang { KhoGiay = _ch.KhoGiay, Ngay = _ngay, KyHieu = KyHieu(0), SoTo = "" });
                // Mặt bằng văn phòng cần 1:100 mới đủ chỗ cho chữ trong phòng: tách tờ chứ không thu nhỏ.
                bool songNgu = Core.SongNgu.NgonNgu.DangDung != Core.SongNgu.NgonNguDich.Khong; // bảng cao thêm dòng dịch: chỉ nhận khi không chạm hình
                if (r.CanTach ? (!ca.QuaKho || (r.TyLeIn > 100 && ca.TyLeIn <= 500)) && (!songNgu || KiemTraBanVe.KiemTra(ca, _cSinh).Count == 0) : !ca.QuaKho && ca.TyLeIn < r.TyLeIn && KiemTraBanVe.KiemTra(ca, _cSinh).Count == 0) { ca.ThucThe.RemoveAll(e => e.ThuocKhungTen); _nguyenTo.Add(ca); return ca; }
            }
            if (r.CanTach) return r;
            // Chú thích thật có thể cao hơn dự tính lúc chọn tỷ lệ (nhà ngắn, sâu): thử tỷ lệ kế tiếp trước khi phải tách tờ.
            bool vua = Vua(r.RongGiay, r.CaoGiay);
            if (vua && KiemTraBanVe.KiemTra(r, _c, true).Count == 0) return r;
            var thu = _c.HeSoGiay == 1 ? new List<int> { 50, 100, 150, 200 } : _c.KhoGon[_ch.KhoGiay].TyLe;
            foreach (var t in thu.Where(t => t > r.TyLeIn))
            {
                var tc = TuyChonKhungNhin(); tc.TyLe = t;
                var r2 = tao(_c, tc);
                if (!Vua(r2.RongGiay, r2.CaoGiay)) { if (vua) break; continue; }
                if (KiemTraBanVe.KiemTra(r2, _c, true).Count == 0) return r2;
                if (!vua) { r = r2; vua = true; }
            }
            return r;
        }

        /// <summary>Sinh mọi hình theo thứ tự bộ: MB định vị, MB kiến trúc, MB tầng văn phòng, MB mái, mặt đứng, mặt cắt, chi tiết thang, thống kê + chi tiết cửa.</summary>
        /// <summary>Bộ KC: mỗi tờ KC dựng sẵn (nhiều hình, bảng, ghi chú) đặt nguyên tờ; ký hiệu tờ chi tiết lấy từ số tờ của bộ.</summary>
        private List<Hinh> TaoHinhKetCau(Dictionary<string, string> tc)
        {
            var ds = new List<Hinh>();
            var tcm = new TuyChonMatBang { KhoGiay = _ch.KhoGiay, Ngay = _ngay, KyHieu = KyHieu(0), SoTo = "" };
            foreach (var muc in NhaXuong.Drawing.BanVe.KetCau.BoBanVeKetCau.Lap(_m, _cSinh, tcm, ma => Tc(tc, ma)))
            {
                var to = muc.Tao();
                to.ThucThe.RemoveAll(e => e.ThuocKhungTen);
                ds.Add(new Hinh { Ma = muc.Duoi, Nhom = "KC", To = to, ToRieng = true, NhieuTyLe = muc.TyLeGhi != null, TyLeGhi = muc.TyLeGhi });
            }
            return ds;
        }

        private List<Hinh> TaoHinh(Dictionary<string, string> tc)
        {
            if (_ketCau) return TaoHinhKetCau(tc);
            var m = _m;
            var ds = new List<Hinh>();
            void ThemRieng()
            {
                foreach (var h in HinhThem)
                {
                    var to = h.Tao(_c, new VungVeTo(_ch.KhoGiay, _w, _h, _vung, _khungTen.No(_gap / 2)));
                    ds.Add(new Hinh { Ma = h.Ma, Nhom = "Trich", To = to, ToRieng = true });
                }
            }
            if (ChiHinhThem) { ThemRieng(); return ds; }
            string toTk = Tc(tc, "THONG-KE-CUA");
            var maThang = m.KienTruc.CauThang.Select(c => c.Ma).Distinct().ToList();
            var toThang = maThang.ToDictionary(ma => ma, ma => Tc(tc, "CT-THANG-" + ma));
            void Them(string ma, string nhom, ToBanVe to, bool rieng = false, bool nhieu = false) => ds.Add(new Hinh { Ma = ma, Nhom = nhom, To = to, ToRieng = rieng || _nguyenTo.Remove(to), NhieuTyLe = nhieu });

            if (MatBangTongThe.CanLap(m))
            {
                // Trình bày nguyên tờ: bảng diện tích nằm trên khung tên, hình khu đất dùng hết chiều cao tờ.
                var to = new MatBangTongThe(m, _cSinh, new TuyChonMatBang { KhoGiay = _ch.KhoGiay, Ngay = _ngay, KyHieu = KyHieu(0), SoTo = "" }).Tao();
                to.ThucThe.RemoveAll(e => e.ThuocKhungTen);
                Them("MB-TONG-THE", "TongThe", to, rieng: true);
            }
            Them("MB-DINH-VI", "DinhVi", Chon((c0, tc0) => new MatBangDinhVi(m, c0, tc0).Tao()));
            Them("MB-KIEN-TRUC", "MatBang", Chon((c0, tc0) => new MatBangKienTruc(m, c0, tc0, _tv, null, toTk) { ToChiTietThang = toThang }.Tao()));
            for (int t = 2; t <= (m.KienTruc.NhieuTang?.SoTang ?? 1); t++)
                Them($"MB-TANG-{t}", "MatBang", Chon((c0, tc0) => new MatBangKienTruc(m, c0, tc0, _tv, null, toTk) { ToChiTietThang = toThang, TangXuong = t }.Tao()));
            int soTangVp = m.CongTrinh.KhoiVanPhong?.SoTang ?? 0;
            for (int t = 1; t <= soTangVp; t++)
                Them($"MB-VP-TANG-{t}", "MatBang", Chon((c0, tc0) => new MatBangKienTruc(m, c0, tc0, _tv, t, toTk) { ToChiTietThang = toThang }.Tao()));
            Them("MB-MAI", "Mai", Chon((c0, tc0) => new MatBangMai(m, c0, tc0).Tao()));
            for (int i = 0; i < m.KienTruc.MatDung.Count; i++)
                Them($"MAT-DUNG-{i + 1}", "MatDung", Chon((c0, tc0) => new MatDung(m, c0, tc0, i, toTk).Tao()));
            foreach (var (canh, tenMd) in MatDungVanPhong.CacMat(m))
                Them($"MAT-DUNG-VP-{canh + 1}", "MatDung", Chon((c0, tc0) => new MatDungVanPhong(m, c0, tc0, canh, tenMd).Tao()));
            for (int i = 0; i < m.KienTruc.MatCat.Count; i++)
                Them($"MAT-CAT-{m.KienTruc.MatCat[i].Ten}", "MatCat", Chon((c0, tc0) => new MatCat(m, c0, tc0, i).Tao()));
            foreach (var ma in maThang)
            {
                var lq = new Dictionary<string, string>();
                var dsT = m.KienTruc.CauThang.Where(c => c.Ma == ma).ToList();
                if (dsT.Any(c => c.TrongVanPhong))
                    foreach (var t in dsT.SelectMany(c => new[] { c.TangChan, c.TangDinh }).Distinct().OrderBy(x => x)) lq[$"MB tầng {t} văn phòng"] = Tc(tc, $"MB-VP-TANG-{t}");
                else
                {
                    lq["MB kiến trúc"] = Tc(tc, "MB-KIEN-TRUC");
                    foreach (var t in dsT.SelectMany(c => new[] { c.TangChan, c.TangDinh }).Distinct().Where(t => t >= 2).OrderBy(x => x)) lq[$"MB tầng {t}"] = Tc(tc, $"MB-TANG-{t}");
                }
                var tcT = new TuyChonMatBang { KhoGiay = _ch.KhoGiay, Ngay = _ngay, KyHieu = KyHieu(0), SoTo = "" };
                foreach (var to in new ChiTietCauThang(m, _cSinh, tcT, ma, lq).TaoNhieuTo())
                {
                    to.ThucThe.RemoveAll(e => e.ThuocKhungTen);
                    Them("CT-THANG-" + ma, "Thang", to, rieng: true, nhieu: true);
                }
            }

            // Mặt bằng bố trí thiết bị vệ sinh 1:50 (mỗi cụm WC một hình).
            foreach (var wc in new ChiTietWc(m, _c, TuyChonKhungNhin(), _tv).TaoTatCa())
                Them("CT-WC", "Wc", wc);

            // Mặt bằng trần và bố trí đèn, bảng độ rọi từng phòng.
            foreach (var tr in new MatBangTran(m, _c, TuyChonKhungNhin(), _tv).TaoTatCa())
                Them("MB-TRAN", "Tran", tr);
            var tkTran = new BangThongKeTran(m, _c, new TuyChonMatBang { KhoGiay = _ch.KhoGiay, Ngay = _ngay });
            for (int tu = 0; tu < tkTran.SoDong;)
            {
                int den = tu + 1;
                while (den < tkTran.SoDong && tkTran.CaoKhungNhin(tu, den + 1) <= CaoToiDa(tkTran.RongBang + 12) - 2) den++;
                Them("THONG-KE-TRAN", "Tran", tkTran.TaoKhungNhin(tu, den));
                tu = den;
            }

            // Chi tiết bao che mái: máng thoát nước, nẹp đầu hồi, chân tường tôn.
            ds.Add(new Hinh { Ma = "CT-MAI", Nhom = "ChiTietMai", TenO = "CHI TIẾT BAO CHE MÁI", CacO = new ChiTietMai(m, _c, TuyChonKhungNhin()).CacHinh(), SoMucO = ChiTietMai.TyLeThu.Length });

            // Chi tiết cửa sổ, mái hiên, cửa trượt, ốp góc, úp nóc, đai ống, hè rãnh, đường dốc.
            if (new ChiTietMai(m, _c, TuyChonKhungNhin()).CacHinhXuong() is { Count: > 0 } xuong)
                ds.Add(new Hinh { Ma = "CT-XUONG", Nhom = "ChiTietMai", TenO = m.CongTrinh.LaNhaVanPhong ? "CHI TIẾT KIẾN TRÚC" : "CHI TIẾT KIẾN TRÚC XƯỞNG", CacO = xuong, SoMucO = ChiTietMai.TyLeThu.Length });

            // Thống kê cửa: chia dòng cho vừa chiều cao tờ.
            var tk = new BangThongKeCua(m, _c, new TuyChonMatBang { KhoGiay = _ch.KhoGiay, Ngay = _ngay }, _tv);
            if (tk.SoDong > 0)
            {
                double hMax = CaoToiDa(tk.RongBang + 12) - 2;
                int tu = 0;
                while (tu < tk.SoDong)
                {
                    int den = tu + 1;
                    while (den < tk.SoDong && tk.CaoKhungNhin(tu, den + 1) <= hMax) den++;
                    Them("THONG-KE-CUA", "Cua", tk.TaoKhungNhin(tu, den));
                    tu = den;
                }
            }
            var chiTiet = new ChiTietCua(m, _c, TuyChonKhungNhin(), _tv, toTk);
            if (chiTiet.Tao() is { } ctc) Them("CHI-TIET-CUA", "Cua", ctc);
            if (chiTiet.TaoBienLoiVao() is { } bien) Them("CHI-TIET-CUA", "Cua", bien);
            ThemRieng();
            return ds;
        }

        // ───────────────────────────── xếp tờ ─────────────────────────────

        private string? KhoaNhom(string nhom)
        {
            for (int i = 0; i < _ch.NhomXepChung.Count; i++) if (_ch.NhomXepChung[i].Contains(nhom)) return "N" + i;
            return null;
        }

        private ToHoSo ToMoi(LoaiToHoSo loai, string nhom) => new()
        {
            Loai = loai, Nhom = nhom,
            Giay = new ToBanVe { KhoGiay = _ch.KhoGiay, TyLe = 1, RongGiay = _w, CaoGiay = _h, HeSoGiay = _c.HeSoGiay, GocGiay = new Diem(0, 0) },
        };

        private BoHoSo Xep(List<Hinh> hinh)
        {
            var bo = new BoHoSo { KhoGiay = _ch.KhoGiay, Rong = _w, Cao = _h };
            bo.To.Add(ToMoi(LoaiToHoSo.Bia, "Bia"));
            var dacBiet = new ToDacBiet(_m, _c, _ch, _ngay, this);
            // Ghi chú chung: xếp các khối (ghi chú, ký hiệu, quy cách vật liệu) như xếp hình, tràn thì sang tờ tiếp.
            {
                ToHoSo? t = null; var tr = new List<Hop>();
                foreach (var k in dacBiet.KhoiGhiChuChung(_vungA.Rong))
                {
                    if (t == null || !DatVao(tr, k.Rong, k.Cao, out var p))
                    {
                        t = ToMoi(LoaiToHoSo.GhiChuChung, "GhiChu"); t.Ten = _ch.GhiChuChung.TieuDe; bo.To.Add(t); tr = new List<Hop> { _vungA, _vungB };
                        if (!DatVao(tr, k.Rong, k.Cao, out p)) { p = new Hop(_vung.XMin, _vung.YMax - k.Cao, _vung.XMin + k.Rong, _vung.YMax); bo.CanhBao.Add("Khối ghi chú chung quá lớn cho khổ " + _ch.KhoGiay + "."); }
                    }
                    t.KhoiDat.Add((k, p));
                }
            }

            ToHoSo? hienTai = null; string? khoa = null; List<Hop> trong = new();
            var canCanGiua = new List<ToHoSo>();
            foreach (var h in hinh)
            {
                if (h.CacO != null) { XepCacO(bo, h); hienTai = null; continue; }
                foreach (var g in h.To.GhiChuBoCuc) if (!bo.CanhBao.Contains(g)) bo.CanhBao.Add(g);
                if (h.ToRieng)
                {
                    var t = ToMoi(LoaiToHoSo.BanVe, h.Nhom);
                    var cs = PhamViNoiDung.HopGiay(h.To) ?? new Hop(0, 0, h.To.RongGiay, h.To.CaoGiay);
                    t.KhungNhin.Add(new KhungNhinDat(h.To, cs, cs, h.To.Ten) { ToRieng = true });
                    t.MaHinh.Add(h.Ma); t.Ten = h.To.Ten; t.TyLe = h.TyLeGhi ?? (h.NhieuTyLe ? "NHƯ HÌNH" : "1:" + h.To.TyLeIn);
                    bo.To.Add(t); hienTai = null;
                    continue;
                }
                double w = h.To.RongGiay, ht = h.To.CaoGiay;
                if (h.To.CanTach || !Vua(w, ht)) { Tach(bo, h); hienTai = null; continue; }
                var k = KhoaNhom(h.Nhom);
                if (hienTai != null && _ch.XepNhieuHinhMotTo && k != null && k == khoa && DatVao(trong, w, ht, out var p))
                {
                    hienTai.KhungNhin.Add(new KhungNhinDat(h.To, new Hop(0, 0, w, ht), p, h.To.Ten));
                    hienTai.MaHinh.Add(h.Ma);
                    continue;
                }
                hienTai = ToMoi(LoaiToHoSo.BanVe, h.Nhom); khoa = k;
                trong = new List<Hop> { _vungA, _vungB };
                if (!DatVao(trong, w, ht, out var p0)) p0 = new Hop(_vung.XMin, _vung.YMax - ht, _vung.XMin + w, _vung.YMax);
                hienTai.KhungNhin.Add(new KhungNhinDat(h.To, new Hop(0, 0, w, ht), p0, h.To.Ten));
                hienTai.MaHinh.Add(h.Ma);
                bo.To.Add(hienTai); canCanGiua.Add(hienTai);
            }
            foreach (var t in canCanGiua) CanGiua(t);
            foreach (var t in bo.To.Where(t => t.Loai == LoaiToHoSo.BanVe && t.Ten.Length == 0))
            {
                t.Ten = TenTo(t.KhungNhin.Select(k => k.Ten).ToList());
                var tl = t.CacTyLe.ToList();
                t.TyLe = tl.Count == 0 ? "—" : tl.Count == 1 ? "1:" + tl[0] : "NHƯ HÌNH";
            }
            if (ChiHinhThem) { bo.To.RemoveAll(t => t.Loai != LoaiToHoSo.BanVe); return bo; }
            // Danh mục: số tờ danh mục phụ thuộc tổng số tờ (kể cả chính nó) → thử 1, 2, … tờ.
            for (int k = 1; k <= 10; k++)
            {
                var dm = Enumerable.Range(0, k).Select(_ => ToMoi(LoaiToHoSo.DanhMuc, "DanhMuc")).ToList();
                foreach (var d in dm) d.Ten = _ch.DanhMuc.TieuDe;
                var ds = dm.Concat(bo.To.Where(t => t.Loai != LoaiToHoSo.Bia)).ToList();
                if (XepDanhMuc(dacBiet, dm, ds, KyHieu(0)) || k == 10) { bo.To.InsertRange(1, dm); break; }
            }
            return bo;
        }

        /// <summary>Xếp bảng danh mục lên các tờ danh mục; false nếu không đủ tờ.</summary>
        private bool XepDanhMuc(ToDacBiet db, List<ToHoSo> dm, List<ToHoSo> ds, string kyHieuTam)
        {
            foreach (var d in dm) d.KhoiDat.Clear();
            var cu = ds.Select(t => t.KyHieu).ToList();
            foreach (var t in ds) if (t.KyHieu == "") t.KyHieu = kyHieuTam;
            var khoi = db.KhoiDanhMuc(ds, _ch.KhoGiay, CaoToiDa(db.RongDanhMuc) - 2, true);
            for (int i = 0; i < ds.Count; i++) ds[i].KyHieu = cu[i];
            int j = 0;
            foreach (var d in dm)
            {
                var tr = new List<Hop> { _vungA, _vungB };
                while (j < khoi.Count && DatVao(tr, khoi[j].Rong, khoi[j].Cao, out var p)) { d.KhoiDat.Add((khoi[j], p)); j++; }
            }
            return j >= khoi.Count;
        }

        /// <summary>Gộp tên các hình trên tờ: cùng tiền tố ("MẶT ĐỨNG TRỤC ") thì ghi tiền tố một lần.</summary>
        public static string TenTo(IReadOnlyList<string> ten)
        {
            var ds = ten.Distinct().ToList();
            // Tờ thiết bị vệ sinh: khung tên chỉ ghi tên chung, số hình, nơi và tầng đã có ở tên từng hình (ghi đủ thì tràn ô tên bản vẽ).
            if (ds.All(t => t.StartsWith(ChiTietWc.TenBanVe + " ", StringComparison.Ordinal)))
                return ds.Count > 1 ? ChiTietWc.TenBanVe : ds[0].Substring(0, ChiTietWc.TenBanVe.Length + 3);
            if (ds.Count == 1) return ds[0];
            // Nhiều hình trần trên một tờ: chỉ ghi các tầng, khu đã có ở tên từng hình.
            if (ds.All(t => t.StartsWith(MatBangTran.TenBanVe + " TẦNG ", StringComparison.Ordinal)))
                return MatBangTran.TenBanVe + " TẦNG " + string.Join(", ", ds.SelectMany(t => t.Substring(MatBangTran.TenBanVe.Length + 6).Split('–')[0].Split(',')).Select(t => t.Trim()).Distinct().OrderBy(t => t.Length).ThenBy(t => t, StringComparer.Ordinal));
            var tu = ds.Select(t => t.Split(' ')).ToList();
            int n = 0;
            while (tu.All(t => t.Length > n + 1) && tu.All(t => t[n] == tu[0][n])) n++;
            if (n >= 2) return string.Join(" ", tu[0].Take(n)) + " " + string.Join(", ", tu.Select(t => string.Join(" ", t.Skip(n))));
            return string.Join("; ", ds);
        }

        private static bool Cat(Hop a, Hop b) => a.XMin < b.XMax - 1e-6 && a.XMax > b.XMin + 1e-6 && a.YMin < b.YMax - 1e-6 && a.YMax > b.YMin + 1e-6;
        private static bool Chua(Hop a, Hop b) => b.XMin >= a.XMin - 1e-6 && b.XMax <= a.XMax + 1e-6 && b.YMin >= a.YMin - 1e-6 && b.YMax <= a.YMax + 1e-6;

        /// <summary>Xếp kiểu "max rects": đặt khối vào vùng trống có mép trên cao nhất (rồi trái nhất), cắt lại các vùng trống.</summary>
        private bool DatVao(List<Hop> trong, double w, double h, out Hop p)
        {
            Hop? chon = null;
            foreach (var f in trong)
            {
                if (f.Rong < w - 1e-6 || f.Cao < h - 1e-6) continue;
                var c = new Hop(f.XMin, f.YMax - h, f.XMin + w, f.YMax);
                if (chon is not Hop b || c.YMax > b.YMax + 1e-6 || (Math.Abs(c.YMax - b.YMax) <= 1e-6 && c.XMin < b.XMin)) chon = c;
            }
            p = chon ?? default;
            if (chon == null) return false;
            var chiem = p.No(_gap);
            var moi = new List<Hop>();
            foreach (var f in trong)
            {
                if (!Cat(f, chiem)) { moi.Add(f); continue; }
                if (chiem.XMin > f.XMin) moi.Add(new Hop(f.XMin, f.YMin, chiem.XMin, f.YMax));
                if (chiem.XMax < f.XMax) moi.Add(new Hop(chiem.XMax, f.YMin, f.XMax, f.YMax));
                if (chiem.YMin > f.YMin) moi.Add(new Hop(f.XMin, f.YMin, f.XMax, chiem.YMin));
                if (chiem.YMax < f.YMax) moi.Add(new Hop(f.XMin, chiem.YMax, f.XMax, f.YMax));
            }
            moi = moi.Where(f => f.Rong > 1 && f.Cao > 1).ToList();
            trong.Clear();
            trong.AddRange(moi.Where((f, i) => !moi.Where((g, j) => j != i && Chua(g, f) && !(Chua(f, g) && j > i)).Any()));
            return true;
        }

        /// <summary>Dời cả cụm hình về giữa vùng dùng được, không đè khung tên.</summary>
        private void CanGiua(ToHoSo t)
        {
            if (t.KhungNhin.Count == 0) return;
            var u = t.KhungNhin.Select(k => k.ViTri).Aggregate((a, b) => a.Gop(b));
            var cam = _khungTen.No(_gap);
            foreach (var v in new[] { _vung, _vungA, _vungB })
            {
                if (u.Rong > v.Rong + 1e-6 || u.Cao > v.Cao + 1e-6) continue;
                double dx = v.Tam.X - u.Tam.X, dy = v.Tam.Y - u.Tam.Y;
                // Hình thấp hơn nhiều so với vùng: kéo lên phía trên một chút cho cân (không căn giữa tuyệt đối theo chiều đứng).
                if (t.KhungNhin.All(k => !Cat(new Hop(k.ViTri.XMin + dx, k.ViTri.YMin + dy, k.ViTri.XMax + dx, k.ViTri.YMax + dy), cam)))
                {
                    foreach (var k in t.KhungNhin) k.ViTri = new Hop(k.ViTri.XMin + dx, k.ViTri.YMin + dy, k.ViTri.XMax + dx, k.ViTri.YMax + dy);
                    return;
                }
            }
        }

        /// <summary>Xếp nhóm hình nhỏ thành ô kín tờ, mỗi hình phóng to hết mức; gom một tờ nếu mọi hình còn đọc rõ, không thì chia đôi nhóm.</summary>
        private void XepCacO(BoHoSo bo, Hinh h)
        {
            const double dem = 5;
            const int mucRo = 1; // mức nhỏ nhất còn chấp nhận khi gom chung một tờ
            var le = _c.Le; double tren = _h - le.Tren, phai = _dung ? _khungTen.XMin : _w - le.Phai;
            var vungO = _dung ? new[] { new Hop(le.Trai, le.Duoi, phai, tren) }
                : new[] { new Hop(le.Trai, _khungTen.YMax, phai, tren), new Hop(le.Trai, le.Duoi, _khungTen.XMin, tren) };
            var muc = h.CacO!.Select(f => Enumerable.Range(0, h.SoMucO).Select(f).ToArray()).ToList();
            (XepO.KetQua Kq, Hop Vung)? Thu(int tu, int den)
            {
                var kt = muc.Skip(tu).Take(den - tu).Select(m => m.Select(t => (t.RongGiay + 2 * dem, t.CaoGiay + 2 * dem)).ToArray()).ToList();
                return vungO.Select(v => (Kq: XepO.Chon(kt, Enumerable.Range(0, kt.Count).ToList(), v), Vung: v)).Where(x => x.Kq != null)
                    .OrderBy(x => x.Kq!.Muc.Sum()).ThenByDescending(x => x.Vung.Rong * x.Vung.Cao).Select(x => ((XepO.KetQua, Hop)?)(x.Kq!, x.Vung)).FirstOrDefault();
            }
            var trang = new List<(int Tu, int Den, XepO.KetQua Kq, Hop Vung)>();
            void Chia(int tu, int den)
            {
                var kq = Thu(tu, den);
                if (kq is var (k, v) && (den - tu == 1 || k.Muc.Max() <= mucRo)) { trang.Add((tu, den, k, v)); return; }
                if (den - tu == 1) { bo.CanhBao.Add($"{muc[tu][0].Ten}: hình không vừa khổ {_ch.KhoGiay}."); return; }
                int giua = (tu + den) / 2; Chia(tu, giua); Chia(giua, den);
            }
            if (muc.Count > 0) Chia(0, muc.Count);
            for (int p = 0; p < trang.Count; p++)
            {
                var (tu, den, kq, vung) = trang[p];
                var t = ToMoi(LoaiToHoSo.BanVe, h.Nhom);
                t.Ten = trang.Count == 1 ? h.TenO : $"{h.TenO} (TỜ {p + 1}/{trang.Count})";
                var tos = Enumerable.Range(tu, den - tu).Select(i => muc[i][kq.Muc[i - tu]]).ToList();
                for (int i = 0; i < tos.Count; i++)
                {
                    // Các ô cùng hàng: chân hình (tên hình) đặt cùng cao độ.
                    var o = kq.O[i];
                    double ho = Enumerable.Range(0, tos.Count).Where(j => Math.Abs(kq.O[j].YMin - o.YMin) < 1e-6 && Math.Abs(kq.O[j].Cao - o.Cao) < 1e-6).Min(j => (o.Cao - tos[j].CaoGiay) / 2);
                    double w = tos[i].RongGiay, c = tos[i].CaoGiay, x = o.Tam.X - w / 2, y = o.YMin + ho;
                    t.KhungNhin.Add(new KhungNhinDat(tos[i], new Hop(0, 0, w, c), new Hop(x, y, x + w, y + c), tos[i].Ten));
                }
                t.MaHinh.Add(h.Ma);
                var tl = t.CacTyLe.ToList();
                t.TyLe = tl.Count == 1 ? "1:" + tl[0] : "NHƯ HÌNH";
                foreach (var (a, b) in kq.Vach) t.Giay.Them(new DuongThang("KT-BANG", a, b));
                if (!_dung && vung.YMin > le.Duoi + 1) t.Giay.Them(new DuongThang("KT-BANG", new Diem(vung.XMin, vung.YMin), new Diem(vung.XMax, vung.YMin)));
                else if (!_dung) t.Giay.Them(new DuongThang("KT-BANG", new Diem(vung.XMax, _khungTen.YMax), new Diem(vung.XMax, vung.YMax)));
                bo.To.Add(t);
            }
        }

        /// <summary>Tách hình quá lớn thành lưới nhiều tờ (theo ngang, nếu cần cả theo đứng); đường cắt ưu tiên tại trục;
        /// tên từng phần ghi trên giấy; đường nối ghi số tờ bên cạnh.</summary>
        private void Tach(BoHoSo bo, Hinh h)
        {
            var to = h.To;
            double W = to.RongGiay, H = to.CaoGiay;
            // Vùng: hình thấp thì dùng dải ngang trên khung tên (A), không thì dải trái khung tên (B) nếu cao hơn.
            var vung = H <= _vungA.Cao + 1e-6 || _vungA.Cao >= _vungB.Cao ? _vungA : _vungB;
            const double choTen = 16;
            List<(double A, double B)> hang;
            if (H <= vung.Cao + 1e-6) hang = new() { (0, H) };
            else hang = ChiaDoan(H, vung.Cao - choTen, to.DuongCatY);
            var cot = ChiaDoan(W, vung.Rong, to.DuongCat);
            to.ThucThe.RemoveAll(e => e.Nhom == MatBangCoSo.NhomTieuDeHinh);
            int n = hang.Count * cot.Count, k = 0;
            var luoi = new ToHoSo[hang.Count, cot.Count];
            // Hàng trên cùng trước (đọc từ trên xuống, trái sang phải).
            for (int r = hang.Count - 1, ri = 0; r >= 0; r--, ri++)
                for (int c = 0; c < cot.Count; c++)
                {
                    var (y0, y1) = hang[r]; var (x0, x1) = cot[c];
                    var cuaSo = new Hop(x0, y0, x1, y1);
                    var t = ToMoi(LoaiToHoSo.BanVe, h.Nhom);
                    k++;
                    string ten = n > 1 ? $"{to.Ten} (PHẦN {k}/{n})" : to.Ten;
                    bool motHang = hang.Count == 1;
                    double hv = y1 - y0;
                    var viTri = new Hop(vung.XMin, vung.YMax - hv, vung.XMin + (x1 - x0), vung.YMax);
                    var kn = new KhungNhinDat(to, cuaSo, viTri, ten);
                    t.KhungNhin.Add(kn); t.MaHinh.Add(h.Ma); t.Ten = ten; t.TyLe = "1:" + to.TyLeIn;
                    CanGiua(t);
                    // Tên phần hình: tại vị trí tên gốc nếu cửa sổ chứa dải tên, không thì ngay dưới khung nhìn.
                    double yTen = motHang && to.ViTriTieuDe is Diem vt ? kn.ViTri.YMin + (vt.Y - cuaSo.YMin) : kn.ViTri.YMin - 3;
                    { double hTen = ToGiay.CaoTenHinh(_c.CoChu.TenBanVe, _c.CoChu.TyLe); if (yTen - hTen < _vung.YMin) yTen = _vung.YMin + hTen; }
                    VeTenHinh(new ToGiay(t.Giay, _c), ten, "TỶ LỆ 1:" + to.TyLeIn, kn.ViTri.Tam.X, yTen);
                    bo.To.Add(t); luoi[r, c] = t;
                }
            for (int r = 0; r < hang.Count; r++)
                for (int c = 0; c < cot.Count; c++)
                {
                    var t = luoi[r, c]; var v = t.KhungNhin[0].ViTri;
                    if (c > 0) t.DuongNoi.Add((v.XMin, v.YMin, v.YMax, -1, luoi[r, c - 1], true));
                    if (c < cot.Count - 1) t.DuongNoi.Add((v.XMax, v.YMin, v.YMax, 1, luoi[r, c + 1], true));
                    if (r > 0) t.DuongNoi.Add((v.YMin, v.XMin, v.XMax, -1, luoi[r - 1, c], false));
                    if (r < hang.Count - 1) t.DuongNoi.Add((v.YMax, v.XMin, v.XMax, 1, luoi[r + 1, c], false));
                }
        }

        /// <summary>Chia bề rộng <paramref name="W"/> thành các đoạn ≤ <paramref name="R"/>, gần đều, đường cắt ưu tiên tại các hoành độ cho sẵn.</summary>
        public static List<(double A, double B)> ChiaDoan(double W, double R, IReadOnlyList<double> uuTien)
        {
            var kq = new List<(double, double)>();
            int n = Math.Max(1, (int)Math.Ceiling(W / R - 1e-9));
            double x = 0;
            int k = 1;
            while (W - x > R + 1e-6)
            {
                double dich = k < n ? x + (W - x) / (n - k + 1) : x + R * 0.95;
                double lo = Math.Max(x + 0.3 * R, dich - 0.25 * R), hi = x + R;
                var ung = uuTien.Where(d => d >= lo && d <= hi).OrderBy(d => Math.Abs(d - dich)).ToList();
                double c = ung.Count > 0 ? ung[0] : Math.Min(dich, hi);
                kq.Add((x, c)); x = c; k++;
                if (k > n) n = k;
            }
            kq.Add((x, W));
            return kq;
        }

        public void VeTenHinh(ToGiay g, string ten, string tyLe, double x, double y)
        {
            double co = _c.CoChu.TenBanVe;
            g.TenHinh(ten, tyLe, x, y, co, _c.CoChu.TyLe);
        }

        // ───────────────────────────── đánh số, hoàn thiện ─────────────────────────────

        private void DanhSo(BoHoSo bo)
        {
            var ds = bo.To.Where(t => t.Loai != LoaiToHoSo.Bia).ToList();
            string fmt = new string('0', Math.Max(2, _ch.SoChuSo));
            for (int i = 0; i < ds.Count; i++)
            {
                ds[i].So = _ch.SoBatDau + i;
                ds[i].KyHieu = KyHieu(ds[i].So);
                ds[i].SoTo = $"{(i + 1).ToString(fmt, CultureInfo.InvariantCulture)}/{ds.Count.ToString(fmt, CultureInfo.InvariantCulture)}";
            }
            var bia = bo.To.FirstOrDefault(t => t.Loai == LoaiToHoSo.Bia);
            if (bia != null) { bia.So = 0; bia.KyHieu = ""; bia.Ten = "BÌA HỒ SƠ"; }
            foreach (var t in bo.To.Where(t => t.Loai == LoaiToHoSo.DanhMuc)) t.Ten = _ch.DanhMuc.TieuDe;
            foreach (var t in bo.To.Where(t => t.Loai == LoaiToHoSo.GhiChuChung)) t.Ten = _ch.GhiChuChung.TieuDe;
        }

        /// <summary>Thay {can_cu_tinh}, {CAN_CU_TINH} (chữ hoa) bằng căn cứ tính của mô hình; {cot_thep_h} bằng câu về cột thép hình (bỏ trống khi không dùng).</summary>
        public static string ChenCanCu(string s, MoHinhDaDung m) =>
            s.Replace("{can_cu_tinh}", m.KetCau.CanCuTinh).Replace("{CAN_CU_TINH}", m.KetCau.CanCuTinh.ToUpper(CultureInfo.GetCultureInfo("vi-VN")))
             .Replace("{cot_thep_h}", m.KetCau.CotBien is { CanNong: true } ? "Cột dùng thép hình H cán nóng (JIS G 3192), không hàn bụng – cánh. Kèo, dầm chữ I: " : "");

        /// <summary>Dải cảnh báo: khung nét đậm, chữ đậm căn giữa, tự xuống dòng cho vừa ô.</summary>
        private void VeCanhBao(ToGiay g, Hop o, double co = 2.5)
        {
            g.HinhChuNhat("KT-KHUNG", o.XMin, o.YMin, o.Rong, o.Cao);
            g.HinhChuNhat("KT-KHUNGTEN", o.XMin + 0.8, o.YMin + 0.8, o.Rong - 1.6, o.Cao - 1.6);
            string chu = ChenCanCu(_ch.CanhBao, _m);
            var dong = ToGiay.NgatDong(chu, o.Rong - 6, co, dam: true);
            while (dong.Count * co * 1.5 > o.Cao - 2 && co > 2.0) { co -= 0.1; dong = ToGiay.NgatDong(chu, o.Rong - 6, co, dam: true); }
            double y = o.Tam.Y + (dong.Count - 1) * co * 1.5 / 2;
            foreach (var d in dong) { g.Chu(d, o.Tam.X, y, co, CanLe.Giua, "NX_TIEUDE", VaiTroChu.TieuDe, "KT-KHUNGTEN"); y -= co * 1.5; }
        }

        private void HoanThien(BoHoSo bo)
        {
            var dacBiet = new ToDacBiet(_m, _c, _ch, _ngay, this);
            var dm = bo.To.Where(t => t.Loai == LoaiToHoSo.DanhMuc).ToList();
            XepDanhMuc(dacBiet, dm, bo.To.Where(t => t.Loai != LoaiToHoSo.Bia).ToList(), "");
            foreach (var t in bo.To)
            {
                var g = new ToGiay(t.Giay, _c);
                t.Giay.Ten = t.Ten; t.Giay.KyHieu = t.KyHieu;
                g.VeKhung();
                switch (t.Loai)
                {
                    case LoaiToHoSo.Bia: dacBiet.VeBia(t, g); break;
                    case LoaiToHoSo.DanhMuc:
                    case LoaiToHoSo.GhiChuChung: ToDacBiet.VeKhoi(t, g); break;
                }
                foreach (var (x, y0, y1, phia, ben, doc) in t.DuongNoi)
                {
                    string chu = $"ĐƯỜNG NỐI – XEM TỜ {ben.KyHieu}";
                    double co = _c.Co(2.5);
                    if (!doc)
                    {
                        // Đường nối ngang (x là tung độ, y0..y1 là hoành độ): chữ phía trên (phia > 0) hoặc dưới.
                        g.Duong("KT-KYHIEU", y0, x, y1, x);
                        // Chữ lệch về đầu phải đường nối: giữa đường là chỗ đặt tên hình (đường nối ở mép dưới khung nhìn).
                        double rc = DoDacChu.ChieuRong(chu, co, true);
                        double xc = Math.Max((y0 + y1) / 2, Math.Max(y0, y1) - rc / 2 - 3);
                        g.Chu(chu, xc, phia > 0 ? x + 1.5 : x - 1.5, co, phia > 0 ? CanLe.GiuaDuoi : CanLe.GiuaTren, "NX_TIEUDE", VaiTroChu.Thuong, "KT-KYHIEU");
                        continue;
                    }
                    g.Duong("KT-KYHIEU", x, y0, x, y1);
                    // Chữ xoay 90°: chân chữ hướng +X, nên mốc đặt cách đường 1,5 mm (trái) hoặc 1,5 mm + cỡ chữ (phải).
                    g.Chu(chu, phia > 0 ? x + 1.5 + co : x - 1.5, (y0 + y1) / 2, co, CanLe.GiuaDuoi, "NX_TIEUDE", VaiTroChu.Thuong, "KT-KYHIEU", 90);
                }
                if (t.Loai != LoaiToHoSo.Bia || _ch.Bia.CoKhungTen)
                {
                    var nd = NoiDungKhungTen.TuMoHinh(_m.CongTrinh.ThongTin, _ch.GiaiDoan);
                    nd.TenBanVe = t.Ten; nd.KyHieu = t.KyHieu; nd.SoTo = t.SoTo; nd.Ngay = _ngay; nd.TyLe = t.TyLe;
                    if (_dung)
                    {
                        var gc = g.VeKhungTenDung(nd, _khungTenThat);
                        if (!string.IsNullOrWhiteSpace(_ch.CanhBao) && gc.Cao > _ch.CaoCanhBao * 2)
                            VeCanhBao(g, new Hop(gc.XMin, gc.YMax - _ch.CaoCanhBao * 2.2, gc.XMax, gc.YMax));
                    }
                    else
                    {
                        g.VeKhungTen(nd);
                        if (_khungTen.YMax > _khungTenThat.YMax + 0.5) VeCanhBao(g, new Hop(_khungTenThat.XMin, _khungTenThat.YMax, _khungTenThat.XMax, _khungTen.YMax));
                    }
                }
                if (t.Loai == LoaiToHoSo.Bia && !string.IsNullOrWhiteSpace(_ch.CanhBao))
                {
                    double wb = Math.Min(_vung.Rong * 0.7, 520), hb = _ch.CaoCanhBao * 1.6, xb = _vung.Tam.X - wb / 2, yb = _vung.YMin + _h * 0.14;
                    VeCanhBao(g, new Hop(xb, yb, xb + wb, yb + hb), _c.Co(5.0));
                }
            }
        }
    }

    /// <summary>Chỗ vẽ trên một tờ trống, mm: cỡ giấy, vùng trong khung và ô khung tên phải tránh.</summary>
    public sealed record VungVeTo(string KhoGiay, double Rong, double Cao, Hop Vung, Hop KhungTen);

    /// <summary>Một hình thêm vào cuối bộ: mã để dẫn chiếu và hàm vẽ nguyên tờ (gốc giấy ở góc dưới trái tờ) theo chuẩn trình bày của khổ giấy.</summary>
    public sealed record HinhThemHoSo(string Ma, Func<ChuanBanVe, VungVeTo, ToBanVe> Tao);

    /// <summary>Bảng thêm vào tờ ghi chú chung (mm giấy cho bề rộng cột).</summary>
    public sealed class BangThemHoSo
    {
        public string TieuDe { get; set; } = "";
        public string[] Cot { get; set; } = Array.Empty<string>();
        public double[] Rong { get; set; } = Array.Empty<double>();
        public List<string[]> Hang { get; set; } = new();
    }
}
