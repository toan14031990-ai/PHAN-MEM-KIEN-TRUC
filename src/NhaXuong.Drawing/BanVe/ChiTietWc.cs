using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Khung nhìn "MẶT BẰNG BỐ TRÍ THIẾT BỊ VỆ SINH" (theo tờ mẫu A01): mỗi cụm phòng WC liền nhau một hình, tỷ lệ 1:50
    /// (không vừa thì 1:100): tường cắt, cửa, vách compact, cửa buồng, thiết bị, tên phòng, chuỗi kích thước thông thuỷ – tâm thiết bị – tổng, ghi chú.
    /// Cụm giống hệt nhau ở nhiều tầng vẽ một lần, tên ghi các tầng.</summary>
    public sealed class ChiTietWc
    {
        public const string TenBanVe = "MẶT BẰNG BỐ TRÍ THIẾT BỊ VỆ SINH";
        private readonly MoHinhDaDung _m;
        private readonly ChuanBanVe _c;
        private readonly TuyChonMatBang _tc;
        private readonly ThuVienCua _tv;

        public ChiTietWc(MoHinhDaDung m, ChuanBanVe c, TuyChonMatBang? tc = null, ThuVienCua? tv = null)
        {
            _m = m; _c = c; _tc = tc ?? new TuyChonMatBang { KhungNhin = true }; _tv = (tv ?? ThuVienCua.MacDinh()).VoiBlockCua(m);
        }

        private MoHinhKienTruc KT => _m.KienTruc;

        public sealed class CumWc
        {
            public List<PhongDinhVi> Phong { get; } = new();
            public List<int> Tang { get; } = new();
            public Hop Hop { get; set; }
            public bool TrongVanPhong { get; set; }
        }

        /// <summary>Gom phòng WC liền nhau theo tầng; cụm trùng vị trí ở tầng khác gộp làm một.</summary>
        public List<CumWc> CacCum()
        {
            var kq = new List<CumWc>();
            foreach (var g in KT.Phong.Where(p => p.LaWc && KT.ThietBiVs.Any(t => t.Tang == p.Tang && t.Phong == p.Ten)).GroupBy(p => p.Tang).OrderBy(g => g.Key))
            {
                var con = g.ToList();
                while (con.Count > 0)
                {
                    var cum = new List<PhongDinhVi> { con[0] }; con.RemoveAt(0);
                    bool them = true;
                    while (them)
                    {
                        them = false;
                        foreach (var p in con.ToList())
                            if (cum.Any(q => p.X0 <= q.X1 + 300 && p.X1 >= q.X0 - 300 && p.Y0 <= q.Y1 + 300 && p.Y1 >= q.Y0 - 300)) { cum.Add(p); con.Remove(p); them = true; }
                    }
                    var h = new Hop(cum.Min(p => p.X0) - 350, cum.Min(p => p.Y0) - 350, cum.Max(p => p.X1) + 350, cum.Max(p => p.Y1) + 350);
                    var cu = kq.FirstOrDefault(k => Math.Abs(k.Hop.XMin - h.XMin) < 1 && Math.Abs(k.Hop.YMin - h.YMin) < 1 && Math.Abs(k.Hop.XMax - h.XMax) < 1 && Math.Abs(k.Hop.YMax - h.YMax) < 1
                        && k.Phong.Count == cum.Count);
                    if (cu != null) { cu.Tang.Add(g.Key); continue; }
                    var c = new CumWc { Hop = h };
                    c.Phong.AddRange(cum); c.Tang.Add(g.Key);
                    c.TrongVanPhong = KT.VanPhong is { } vp && cum.All(p => p.Tam.X > vp.X0 && p.Tam.X < vp.X1 && p.Tam.Y > vp.Y0 && p.Tam.Y < vp.Y1);
                    kq.Add(c);
                }
            }
            return kq;
        }

        public string TenHinh(CumWc c, int stt)
        {
            string noi = c.TrongVanPhong ? "KHỐI VĂN PHÒNG" : _m.CongTrinh.ChuTheoNha("KHU VỆ SINH XƯỞNG");
            string tang = c.Tang.Count == 1 ? $"TẦNG {c.Tang[0]}" : "TẦNG " + string.Join(", ", c.Tang);
            return $"{TenBanVe} {stt:00} – {noi}, {tang}";
        }

        private const double LeKt = 30, DayTen = 22;
        /// <summary>Khoảng (mm giấy) dưới hình cho ba lớp kích thước và tên hình.</summary>
        private const double DuoiHinh = 38;

        public List<ToBanVe> TaoTatCa()
        {
            var ds = new List<ToBanVe>();
            var cum = CacCum();
            for (int i = 0; i < cum.Count; i++) ds.Add(Tao(cum[i], i + 1));
            return ds;
        }

        public ToBanVe Tao(CumWc cum, int stt)
        {
            var vua = _tc.VuaKhungNhin ?? ((_, _) => true);
            var h = cum.Hop;
            int tang = cum.Tang[0];
            bool Trong(Diem2 p) => p.X >= h.XMin - 1 && p.X <= h.XMax + 1 && p.Y >= h.YMin - 1 && p.Y <= h.YMax + 1;
            bool motDay = cum.Phong.Any(p => p.ThietBiWc is { Mau: MauVeSinh.MotDay });
            var ghiChu = new[]
            {
                "GHI CHÚ:",
                "- Vách ngăn buồng vệ sinh compact HPL dày 12 mm, cao 2000 mm, chân inox cách sàn 150 mm.",
                "- Xí bệt có két, tiểu nam treo tường van xả nhấn, lavabo bầu dục 660 × 330 trên bàn đá sâu 600, dày 20 mm" + (KT.ThietBiVs.Any(t => t.Loai == LoaiThietBiVs.ChauGiat && t.Tang == tang && Trong(t.Goc)) ? ", chậu giặt (lau sàn)." : "."),
                KT.VachVs.Any(v => v.Tang == tang && v.ChanTieu && Trong(v.Dau)) ? $"- {(motDay ? "Giữa hai tiểu nam có vách chắn compact" : "Mỗi tiểu nam có vách chắn compact hai bên")}, nhô {BoTriKienTruc.SauChanTieu:0} mm, cao 1200 mm, đáy cách sàn 400 mm." : "",
                "- Sàn WC thấp hơn sàn chung 50 mm, dốc 1% về phễu thu; chống thấm sàn và chân tường cao 300 mm.",
                cum.Phong.Select(p => p.ThietBiWc).FirstOrDefault(w => w != null)?.Mau switch
                {
                    MauVeSinh.VachChe => "- Lavabo đặt cạnh cửa ra vào. Vách che bằng tấm compact cao 2000 mm, đứng ngoài không nhìn thấy khu tiểu.",
                    MauVeSinh.RuaTayChung => $"- Khoang rửa tay dùng chung, lối vào rộng {BoTriKienTruc.RongLoiVaoWc:0} mm không lắp cửa; phòng nam, nữ có cửa riêng.",
                    MauVeSinh.TieuVachGiua => "- Lavabo đặt cạnh cửa ra vào, tiểu nam áp vách chung với WC nữ.",
                    MauVeSinh.MotDay => "- Lavabo đặt cạnh cửa ra vào; xí và tiểu nam cùng một dãy áp tường ngoài.",
                    MauVeSinh.KhoangDem => $"- Khoảng đệm {BoTriKienTruc.RongKhoangDem:0} × {BoTriKienTruc.SauKhoangDem:0} mm dùng chung; cửa hai cánh bật hai chiều quay mặt vào nhau, đứng ngoài không nhìn vào trong phòng.",
                    _ => "",
                },
                KT.TuongTang(tang).Any(w => w.LaHopKyThuat && Trong(w.Dau)) ? $"- Hộp kỹ thuật cấp thoát nước lòng rộng {BoTriKienTruc.RongHopKt:0} mm cạnh vách chung, có cửa thăm." : "",
                cum.Phong.Any(p => p.ThietBiWc != null) ? $"- Tim lavabo cách nhau {cum.Phong.Where(p => p.ThietBiWc != null).SelectMany(p => KT.ThietBiVs.Where(t => t.Loai == LoaiThietBiVs.Lavabo && t.Phong == p.Ten && t.Tang == p.Tang)).First().Dai:0} mm." : "",
                KT.Cua.FirstOrDefault(c => c.Nguon.EndsWith("(ô thoáng)", StringComparison.Ordinal) && c.Tang == tang && Trong(c.Tam)) is { } ot ? $"- {(ot.Loai == LoaiCua.CuaSo ? "Cửa sổ" : "Ô thoáng")} {ot.Ma} trên tường ngoài: {(ot.Loai == LoaiCua.CuaSo ? "kính dán film mờ" : "chớp")} {ot.Rong:0} × {ot.Cao:0} mm, bậu cao {ot.CaoDoBau:0} mm." : "",
                "- Ốp gạch tường WC cao 2700 mm; kích thước thiết bị lấy theo catalogue nhà cung cấp được duyệt.",
            };
            // Song ngữ: bản dịch nằm ngay dưới từng ghi chú, phần chân tờ cao thêm bấy nhiêu.
            var dongGhiChu = new List<string>();
            double rongGhiChu = ghiChu.Max(d => DoDacChu.ChieuRong(d, _c.CoChu.GhiChu));
            foreach (var d in ghiChu.Where(d => d != "")) dongGhiChu.AddRange(ToGiay.KemDich(d, new List<string> { d }, rongGhiChu, _c.CoChu.GhiChu));
            double dayTen = DayTen + (dongGhiChu.Count - ghiChu.Count(d => d != "")) * _c.CoChu.GhiChu * DoDacChu.BuocDongBang;
            int s = _c.Quy(100);
            foreach (var t in new[] { _c.Quy(50), _c.Quy(100) })
                if (vua(h.Rong / t + 2 * LeKt, h.Cao / t + 2 * LeKt + dayTen + DuoiHinh)) { s = t; break; }
            double rong = h.Rong / s + 2 * LeKt, cao = h.Cao / s + 2 * LeKt + dayTen + DuoiHinh;
            string ten = TenHinh(cum, stt);
            var to = new ToBanVe
            {
                Ten = ten, KhoGiay = _tc.KhoGiay, TyLe = s, RongGiay = rong, CaoGiay = cao, HeSoGiay = _c.HeSoGiay,
                GocGiay = new Diem(h.XMin - LeKt * s, h.YMin - (LeKt + dayTen + DuoiHinh) * s),
            };
            var g = new ToGiay(to, _c);
            to.LaMatBang(tang);

            var maCua = VeTuongCua(to, h, tang);
            HinhThietBiVs.Ve(to, KT, tang, Trong);
            VeOngKyThuat(to, KT.TuongTang(tang).Where(w => w.LaHopKyThuat && w.Ngang && Trong(w.Dau)), h);
            VeTenPhong(to, cum, s, maCua);
            VeKichThuoc(to, cum, tang, s);

            // Tên hình + ghi chú
            double co = _c.CoChu.TenBanVe, xm = rong / 2, yt = dayTen + 28;
            g.TenHinh(ten, "TỶ LỆ 1:" + to.TyLeIn, xm, yt, co, _c.CoChu.TyLe, MatBangCoSo.NhomTieuDeHinh);
            to.ViTriTieuDe = new Diem(xm, yt);
            double yg = dayTen - 2;
            foreach (var d in dongGhiChu) { g.Chu(d, 2, yg, _c.CoChu.GhiChu, CanLe.TraiTren, d.StartsWith("GHI") ? "NX_TIEUDE" : "NX_CHU", VaiTroChu.Thuong, "KT-CHU"); yg -= _c.CoChu.GhiChu * DoDacChu.BuocDongBang; }
            PhamViNoiDung.ThuGon(to);
            return to;
        }

        private static (MauToMau Mau, double Kc, string Lop) KieuTo(VatLieuCat v, double s) => v switch
        {
            VatLieuCat.GachDac => (MauToMau.GachCheo, 0.7 * s, "KT-TUONG-HATCH"),
            VatLieuCat.GachRong => (MauToMau.GachCheo, 1.4 * s, "KT-TUONG-HATCH"),
            VatLieuCat.Block => (MauToMau.LuoiCheo, 1.2 * s, "KT-TUONG-HATCH"),
            VatLieuCat.ThachCao => (MauToMau.GachCheo, 2.5 * s, "KT-TUONG-HATCH"),
            _ => (MauToMau.Dac, 1, "KT-TUONG-PANEL"),
        };

        private static Diem D(Diem2 p) => new(p.X, p.Y);

        /// <summary>Hộp thiết bị vệ sinh và phễu thu của tầng, để chữ tránh ra.</summary>
        private List<Hop> HopTranh(int tang) => HinhThietBiVs.CacHop(KT, tang)
            .Concat(KT.ThietBiVs.Where(t => t.Tang == tang && t.Loai == LoaiThietBiVs.PheuThu).Select(t => new Hop(t.Goc.X - 150, t.Goc.Y - 150, t.Goc.X + 150, t.Goc.Y + 150))).ToList();

        /// <summary>Vẽ tường, cửa kèm mã cửa (<paramref name="coMa"/>) trong hộp h; trả về hộp các mã cửa đã ghi.</summary>
        internal List<Hop> VeTuongCua(ToBanVe to, Hop h, int tang, bool coMa = true)
        {
            double s = to.TyLe;
            var tranh = HopTranh(tang); var daGhi = new List<Hop>();
            foreach (var w in KT.TuongTang(tang))
            {
                // Đoạn tường nằm trong hộp cụm (cắt ở mép hộp).
                var tam = w.Dau;
                if (w.Ngang ? (tam.Y < h.YMin - 1 || tam.Y > h.YMax + 1) : (tam.X < h.XMin - 1 || tam.X > h.XMax + 1)) continue;
                double s0 = w.Ngang ? h.XMin : h.YMin, s1 = w.Ngang ? h.XMax : h.YMax;
                double a1 = w.ThamSo(w.Ngang ? new Diem2(s0, tam.Y) : new Diem2(tam.X, s0)), b1 = w.ThamSo(w.Ngang ? new Diem2(s1, tam.Y) : new Diem2(tam.X, s1));
                double ta = Math.Max(0, Math.Min(a1, b1)), tb = Math.Min(w.ChieuDai, Math.Max(a1, b1));
                var (dauVao, cuoiRa) = MatBangKienTruc.GiaoTuong(w, KT.TuongTang(tang));
                ta = Math.Max(ta, dauVao); tb = Math.Min(tb, cuoiRa);
                if (tb <= ta + 1) continue;
                var cua = KT.Cua.Where(c => c.Tuong == w && c.Tang == tang && c.CatTuong(KT.CaoMatPhangCat)).ToList();
                var n = w.PhapTuyenTrong;
                foreach (var (a0, b0) in TuongDinhVi.CacDoanDac(w.ChieuDai, cua.Select(c => c.KhoangMo)))
                {
                    double a = Math.Max(a0, ta), b = Math.Min(b0, tb);
                    if (b <= a + 1) continue;
                    if (w.VatLieu == VatLieuCat.Ton) { to.Them(new DuongThang("KT-TUONG-TON", D(w.DiemTai(a)), D(w.DiemTai(b)))); continue; }
                    var bien = new[] { w.DiemTai(a) - n * (w.Day / 2), w.DiemTai(b) - n * (w.Day / 2), w.DiemTai(b) + n * (w.Day / 2), w.DiemTai(a) + n * (w.Day / 2) }.Select(D).ToList();
                    var (mau, kc, lop) = KieuTo(w.VatLieu, s);
                    to.Them(new ToMau(lop, bien, mau) { TyLeMau = kc });
                    to.Them(new DaTuyen("KT-TUONG", bien, true));
                }
                foreach (var c in cua.Where(c => c.T > ta && c.T < tb))
                {
                    if (!coMa && c.LaCuaDi)
                    {
                        // Mặt bằng trần nhìn lên: không thấy cánh cửa đi, chỉ có mép lanh tô.
                        foreach (int ben in new[] { -1, 1 }) to.Them(new DuongThang("KT-THANG-KHUAT", D(w.DiemTai(c.KhoangMo.A) + n * (ben * w.Day / 2)), D(w.DiemTai(c.KhoangMo.B) + n * (ben * w.Day / 2))));
                        continue;
                    }
                    var nhom = KT.ThongKeCua.FirstOrDefault(k => k.Ma == c.Ma);
                    if (nhom == null) continue;
                    string tk = ThuVienCua.TenKhoi(c.Ma);
                    if (!to.Khoi.ContainsKey(tk)) to.Khoi[tk] = _tv.TaoKhoi(nhom, KT.CaoMatPhangCat);
                    var y = c.Huong.Xoay90;
                    bool latY = y.Nhan(c.PhapTuyenTrong) < 0;
                    if (c.HuongMo == HuongMoCua.RaNgoai) latY = !latY;
                    to.Them(new ChenKhoi { Lop = "KT-CUA", TenKhoi = tk, ViTri = D(c.Tam), Goc = Math.Atan2(c.Huong.Y, c.Huong.X) * 180 / Math.PI, LatX = c.BanLe == BanLeCua.Phai, LatY = latY });
                    if (!coMa) continue;
                    // Mã cửa ghi trong phòng, qua khỏi cánh mở: phía ngoài là các chuỗi kích thước. Vướng thiết bị thì lùi dần, sau cùng mới ghi phía ngoài.
                    var phiaCanh = latY ? y * -1 : y;
                    double xa = c.Loai is LoaiCua.CuaSo or LoaiCua.Louver ? c.Day / 2 + 3.5 * s : c.Day / 2 + c.Rong + 3 * s;
                    double nuaW = DoDacChu.ChieuRong(c.Ma, _c.CoChu.MaCua, true) * s / 2, nuaH = _c.CoChu.MaCua * s * 0.8;
                    Hop HopMa(Diem2 q) => Math.Abs(c.Huong.Y) > 0.5 ? new Hop(q.X - nuaH, q.Y - nuaW, q.X + nuaH, q.Y + nuaW) : new Hop(q.X - nuaW, q.Y - nuaH, q.X + nuaW, q.Y + nuaH);
                    var thu = new[] { 0.0, 0.25, -0.25, 0.5, -0.5 }.Select(k => c.Tam + phiaCanh * xa + c.Huong * (k * c.Rong)).Append(c.Tam - phiaCanh * (c.Day / 2 + 3.5 * s));
                    var p = thu.Where(q => !tranh.Any(o => o.Cat(HopMa(q).No(0.5 * s)))).DefaultIfEmpty(c.Tam - phiaCanh * (c.Day / 2 + 3.5 * s)).First();
                    daGhi.Add(HopMa(p).No(0.8 * s));
                    bool dung = Math.Abs(c.Huong.Y) > 0.5;
                    to.Them(new Chu { Lop = MatBangKienTruc.LopMaCua, NoiDung = c.Ma, ViTri = D(p), ChieuCao = _c.CoChu.MaCua * s, CanLe = CanLe.Giua, KieuChu = "NX_TIEUDE", Goc = dung ? 90 : 0 });
                }
            }
            return daGhi;
        }

        /// <summary>Ống đứng trong hộp kỹ thuật (thoát xí, thoát sàn, cấp nước), vị trí như bản vẽ mẫu.</summary>
        private static void VeOngKyThuat(ToBanVe to, IEnumerable<TuongDinhVi> vachTruoc, Hop h)
        {
            foreach (var w in vachTruoc)
            {
                double x = (w.Dau.X + w.Cuoi.X) / 2, vao = w.Dau.Y > (h.YMin + h.YMax) / 2 ? 1 : -1;
                foreach (var (cach, r) in new[] { (480.0, 125.0), (730, 80), (1170, 85) }) to.Them(new DuongTron(HinhThietBiVs.LopTb, new Diem(x, w.Dau.Y + vao * cach), r));
            }
        }

        /// <summary>Khoảng đệm lõm vào giữa hai phòng (mẫu 5), kể cả vách và cánh cửa mở; tên phòng không ghi vào đây.</summary>
        internal static IEnumerable<Hop> HopKhoangDem(IEnumerable<PhongDinhVi> phong, IReadOnlyList<TuongDinhVi> tuong)
        {
            foreach (var r in phong.Where(p => p.ThietBiWc is { Mau: MauVeSinh.KhoangDem }))
            {
                var (_, y0, _, y1) = BoTriKienTruc.LongThongThuy(r, tuong); double x = r.ThietBiWc!.XUot, nua = BoTriKienTruc.RongKhoangDem / 2 + BoTriKienTruc.DayVachDem, sau = BoTriKienTruc.SauKhoangDem + BoTriKienTruc.DayVachDem;
                bool tren = PhiaKhoangDem(r, tuong);
                yield return new Hop(x - nua - 500, tren ? y1 - sau : y0, x + nua + 500, tren ? y1 : y0 + sau);
            }
        }

        /// <summary>true: lối vào khoảng đệm ở phía Y lớn của phòng.</summary>
        private static bool PhiaKhoangDem(PhongDinhVi r, IReadOnlyList<TuongDinhVi> tuong)
        {
            var lung = tuong.First(w => w.CoTang(r.Tang) && w.Ngang && w.Day == BoTriKienTruc.DayVachDem && Math.Abs((w.Dau.X + w.Cuoi.X) / 2 - r.ThietBiWc!.XUot) < 1 && w.Dau.Y > r.Y0 && w.Dau.Y < r.Y1);
            return r.Y1 - lung.Dau.Y < lung.Dau.Y - r.Y0;
        }

        private void VeTenPhong(ToBanVe to, CumWc cum, double s, List<Hop> maCua)
        {
            var tranh = HopTranh(cum.Tang[0]).Concat(maCua).Concat(HopKhoangDem(cum.Phong, KT.Tuong)).ToList();
            foreach (var r in cum.Phong)
            {
                var (x0, y0, x1, y1) = BoTriKienTruc.LongThongThuy(r, KT.Tuong);
                string ten = r.Ten.ToUpperInvariant();
                string dt = "S = " + r.DienTich.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',') + " m²";
                double c1 = _c.CoChu.TenPhong * s, c2 = _c.Co(_c.CoChu.TenPhong * 0.8) * s, ho = ToGiay.HoHaiDong(c1 / s, c2 / s) * s;
                double wChu = Math.Max(DoDacChu.ChieuRong(ten, _c.CoChu.TenPhong, true), DoDacChu.ChieuRong(dt, c2 / s)) * s;
                // Chọn chỗ trống trong lòng phòng: lưới ứng viên, ít va chạm thiết bị nhất, gần tâm nhất.
                Diem2 tot = new((x0 + x1) / 2, (y0 + y1) / 2); double diem = double.MaxValue;
                for (int i = 1; i < 10; i++)
                    for (int j = 1; j < 10; j++)
                    {
                        var p = new Diem2(x0 + (x1 - x0) * i / 10, y0 + (y1 - y0) * j / 10);
                        var hb = new Hop(p.X - wChu / 2 - 100, p.Y - c2 - ho - 0.2 * s - 100, p.X + wChu / 2 + 100, p.Y + c1 + ho + 0.2 * s + 100);
                        if (hb.XMin < x0 || hb.XMax > x1 || hb.YMin < y0 || hb.YMax > y1) continue;
                        double d = 1e6 * tranh.Count(o => o.Cat(hb)) + (p - new Diem2((x0 + x1) / 2, (y0 + y1) / 2)).DoDai;
                        if (d < diem) { diem = d; tot = p; }
                    }
                to.Them(new Chu { Lop = "KT-PHONG", NoiDung = ten, ViTri = new Diem(tot.X, tot.Y + ho), ChieuCao = c1, CanLe = CanLe.GiuaDuoi, KieuChu = "NX_TIEUDE" });
                to.Them(new Chu { Lop = "KT-PHONG", NoiDung = dt, ViTri = new Diem(tot.X, tot.Y - ho), ChieuCao = c2, CanLe = CanLe.GiuaTren });
            }
        }

        /// <summary>Chuỗi kích thước: trong cùng – thông thuỷ, vách compact và tâm thiết bị; ngoài – mặt tường; ngoài cùng – tổng.</summary>
        private void VeKichThuoc(ToBanVe to, CumWc cum, int tang, double s)
        {
            var h = cum.Hop;
            var tb = KT.ThietBiVs.Where(t => t.Tang == tang && cum.Phong.Any(p => p.Ten == t.Phong && p.Tang == tang) && t.Goc.X > h.XMin && t.Goc.X < h.XMax && t.Goc.Y > h.YMin && t.Goc.Y < h.YMax).ToList();
            var vach = KT.VachVs.Where(v => v.Tang == tang && !v.ChanTieu && v.Dau.X >= h.XMin && v.Dau.X <= h.XMax && v.Dau.Y >= h.YMin && v.Dau.Y <= h.YMax).ToList();
            var trongX = new List<double>(); var trongY = new List<double>();
            foreach (var r in cum.Phong)
            {
                var (x0, y0, x1, y1) = BoTriKienTruc.LongThongThuy(r, KT.Tuong);
                trongX.Add(x0); trongX.Add(x1); trongY.Add(y0); trongY.Add(y1);
            }
            var ngoaiX = new List<double>(trongX); var ngoaiY = new List<double>(trongY);
            double xMin = trongX.Min(), xMax = trongX.Max(), yMin = trongY.Min(), yMax = trongY.Max();
            // Mặt ngoài tường bao cụm.
            double Day(bool doc, double c) => KT.TuongTang(tang).Where(w => w.Ngang != doc && Math.Abs((doc ? w.Dau.X : w.Dau.Y) - c) < w.Day / 2 + 5).Select(w => w.Day).DefaultIfEmpty(0).Max();
            double ox0 = xMin - Day(true, xMin - 100), ox1 = xMax + Day(true, xMax + 100), oy0 = yMin - Day(false, yMin - 100), oy1 = yMax + Day(false, yMax + 100);
            ngoaiX.Add(ox0); ngoaiX.Add(ox1); ngoaiY.Add(oy0); ngoaiY.Add(oy1);
            double kc = _c.KichThuoc.KhoangCachLop * s, d0 = 10 * s;
            // Chuỗi chi tiết mỗi cạnh: chỉ các phòng sát cạnh đó (thông thuỷ, vách compact, tâm thiết bị áp tường vuông góc).
            List<double> ChiTiet(bool ngang, Func<(double X0, double Y0, double X1, double Y1), bool> satCanh, bool ben = false)
            {
                var kq = new List<double>();
                foreach (var r in cum.Phong)
                {
                    var lt = BoTriKienTruc.LongThongThuy(r, KT.Tuong);
                    if (!satCanh(lt)) continue;
                    kq.AddRange(ngang ? new[] { lt.X0, lt.X1 } : new[] { lt.Y0, lt.Y1 });
                    // Mép lối vào không cửa của khoang rửa tay.
                    if (ngang && r.ThietBiWc is { LaKhoangRuaTay: true } kr) kq.AddRange(new[] { kr.XUot - BoTriKienTruc.RongLoiVaoWc / 2, kr.XUot + BoTriKienTruc.RongLoiVaoWc / 2 });
                    // Mép khoảng đệm, chỉ ghi ở cạnh có lối vào.
                    if (r.ThietBiWc is { Mau: MauVeSinh.KhoangDem } kd)
                    {
                        const double nua = BoTriKienTruc.RongKhoangDem / 2, day = BoTriKienTruc.DayVachDem;
                        if (ngang && PhiaKhoangDem(r, KT.Tuong) == ben) kq.AddRange(new[] { kd.XUot - nua - day, kd.XUot - nua, kd.XUot + nua, kd.XUot + nua + day });
                        if (ngang && PhiaKhoangDem(r, KT.Tuong) == ben) { kq.Remove(kd.XUot > (lt.X0 + lt.X1) / 2 ? lt.X1 : lt.X0); }
                    }
                    bool Trong(Diem2 p) => p.X >= lt.X0 - 1 && p.X <= lt.X1 + 1 && p.Y >= lt.Y0 - 1 && p.Y <= lt.Y1 + 1;
                    // Phòng có hai dãy đối diện (lavabo cạnh cửa, buồng xí tường ngoài): chuỗi mỗi cạnh chỉ ghi dãy áp cạnh đó.
                    bool KhacCanh(double y) => r.ThietBiWc != null && ngang && (y > (lt.Y0 + lt.Y1) / 2) != ben;
                    // Vách hộp kỹ thuật áp cạnh này.
                    if (ngang) kq.AddRange(KT.TuongTang(tang).Where(w => w.LaHopKyThuat && !w.Ngang && Trong(w.Dau) && !KhacCanh((w.Dau.Y + w.Cuoi.Y) / 2)).SelectMany(w => new[] { w.Dau.X - w.Day / 2, w.Dau.X + w.Day / 2 }));
                    foreach (var v in vach.Where(v => Trong((v.Dau + v.Cuoi) * 0.5) && !KhacCanh((v.Dau.Y + v.Cuoi.Y) / 2)))
                    {
                        if (ngang && Math.Abs(v.Dau.X - v.Cuoi.X) < 1) kq.Add(v.Dau.X);
                        if (!ngang && Math.Abs(v.Dau.Y - v.Cuoi.Y) < 1) kq.Add(v.Dau.Y);
                    }
                    foreach (var t in tb.Where(t => t.Phong == r.Ten && t.Loai != LoaiThietBiVs.PheuThu))
                    {
                        // Hai vách đối diện có hai loại thiết bị so le: mỗi chuỗi chỉ ghi loại áp vách phía mình.
                        if (r.ThietBiWc != null && t.Loai != LoaiThietBiVs.TieuNam && !ngang && Math.Abs(t.Huong.X) > 0.5 && (t.Goc.X > (lt.X0 + lt.X1) / 2) != ben) continue;
                        if (KhacCanh(t.Goc.Y)) continue;
                        if (ngang && Math.Abs(t.Huong.Y) > 0.5) kq.Add(t.Goc.X);
                        if (!ngang && Math.Abs(t.Huong.X) > 0.5) kq.Add(t.Goc.Y);
                    }
                }
                return kq;
            }
            var duoi = ChiTiet(true, l => Math.Abs(l.Y0 - yMin) < 300);
            var tren = ChiTiet(true, l => Math.Abs(l.Y1 - yMax) < 300, ben: true);
            var trai = ChiTiet(false, l => Math.Abs(l.X0 - xMin) < 300);
            var phai = ChiTiet(false, l => Math.Abs(l.X1 - xMax) < 300, ben: true);
            Chuoi(to, duoi, true, oy0 - d0, oy0, s);
            // Khoang rửa tay ở phía dưới: vách chung nằm giữa lối vào, bề rộng hai phòng đã có ở chuỗi trên.
            if (cum.Phong.Any(r => r.ThietBiWc is { LaKhoangRuaTay: true } && Math.Abs(BoTriKienTruc.LongThongThuy(r, KT.Tuong).Y0 - yMin) < 300)) ngoaiX = new List<double> { ox0, xMin, xMax, ox1 };
            if (cum.Phong.Any(r => r.ThietBiWc is { Mau: MauVeSinh.KhoangDem } && !PhiaKhoangDem(r, KT.Tuong))) ngoaiX = new List<double> { ox0, xMin, xMax, ox1 };
            Chuoi(to, ngoaiX, true, oy0 - d0 - kc, oy0, s);
            Chuoi(to, new List<double> { ox0, ox1 }, true, oy0 - d0 - 2 * kc, oy0, s);
            Chuoi(to, trai, false, ox0 - d0, ox0, s);
            Chuoi(to, ngoaiY, false, ox0 - d0 - kc, ox0, s);
            Chuoi(to, new List<double> { oy0, oy1 }, false, ox0 - d0 - 2 * kc, ox0, s);
            if (KhacNhau(tren, duoi)) Chuoi(to, tren, true, oy1 + d0, oy1, s);
            if (KhacNhau(phai, trai)) Chuoi(to, phai, false, ox1 + d0, ox1, s);
        }

        private static bool KhacNhau(List<double> a, List<double> b)
        {
            var x = a.Select(v => Math.Round(v)).Distinct().OrderBy(v => v).ToList();
            var y = b.Select(v => Math.Round(v)).Distinct().OrderBy(v => v).ToList();
            return x.Count >= 2 && !x.SequenceEqual(y);
        }

        internal void Chuoi(ToBanVe to, List<double> moc, bool ngang, double viTri, double chan, double s)
        {
            var ds = moc.Select(v => Math.Round(v)).Distinct().OrderBy(v => v).ToList();
            // Gộp mốc quá sát (< 40 mm, vd hai mặt vách compact).
            var gon = new List<double>();
            foreach (var v in ds) if (gon.Count == 0 || v - gon[gon.Count - 1] >= 40) gon.Add(v);
            if (gon.Count < 2) return;
            double ch = _c.CoChu.KichThuoc * s, lech = (_c.KichThuoc.KhoangCachChu + _c.CoChu.KichThuoc / 2) * s;
            for (int i = 0; i + 1 < gon.Count; i++)
            {
                double a = gon[i], b = gon[i + 1], m = (a + b) / 2;
                var k = new KichThuocThang { Lop = "KT-KICHTHUOC", KieuKichThuoc = _c.KichThuoc.Ten, Goc = ngang ? 0 : 90 };
                if (ngang)
                {
                    k.Diem1 = new Diem(a, chan); k.Diem2 = new Diem(b, chan); k.DiemDuongKichThuoc = new Diem(m, viTri);
                    k.ViTriChu = new Diem(m, viTri + lech);
                }
                else
                {
                    k.Diem1 = new Diem(chan, a); k.Diem2 = new Diem(chan, b); k.DiemDuongKichThuoc = new Diem(viTri, m);
                    k.ViTriChu = new Diem(viTri - lech, m);
                }
                // Đoạn ngắn: chữ so le ra ngoài.
                double wc = DoDacChu.ChieuRong(k.ChuHienThi, _c.CoChu.KichThuoc) * s;
                if (b - a < wc + 0.5 * s)
                {
                    double l2 = (i % 2 == 0 ? 1 : -1) * (wc / 2 + (b - a) / 2 + 0.5 * s);
                    k.ViTriChu = ngang ? new Diem(m + (i == 0 ? -Math.Abs(l2) : i == gon.Count - 2 ? Math.Abs(l2) : 0), viTri + lech + (i == 0 || i == gon.Count - 2 ? 0 : ch * 1.1))
                                       : new Diem(viTri - lech - (i == 0 || i == gon.Count - 2 ? 0 : ch * 1.1), m + (i == 0 ? -Math.Abs(l2) : i == gon.Count - 2 ? Math.Abs(l2) : 0));
                }
                to.Them(k);
            }
        }
    }
}
