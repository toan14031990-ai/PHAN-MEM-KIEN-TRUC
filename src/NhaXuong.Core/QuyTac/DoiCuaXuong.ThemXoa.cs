using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.RaSoat;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Chỗ đặt được cửa trên một đoạn tường: tim cửa ở toạ độ <see cref="S"/> dọc tường, đã thu rộng, cao cho lọt.</summary>
    public sealed record ChoDatCua(TuongDinhVi Tuong, double S, double Rong, double Cao, double Bau)
    {
        public Diem2 Tam => Tuong.Ngang ? new Diem2(S, Tuong.Dau.Y) : new Diem2(Tuong.Dau.X, S);
        public Hinh4 Khung => Hinh4.QuanhTuong(Tuong.Ngang, Tam, Rong, 400);
    }

    /// <summary>Thêm, xóa, lấy lại cửa và đổi loại cửa ngay trên mặt bằng.</summary>
    public static partial class DoiCuaXuong
    {
        /// <summary>Các loại cửa đặt được trên tường, theo thứ tự hiện trong bảng chọn.</summary>
        public static readonly LoaiCua[] CacLoaiCua = { LoaiCua.CuaDi1Canh, LoaiCua.CuaDi2Canh, LoaiCua.CuaThoatHiem, LoaiCua.CuaSo, LoaiCua.CuaCuon, LoaiCua.CuaTruot, LoaiCua.Louver };

        public static string TenLoaiCua(LoaiCua l) => l switch
        {
            LoaiCua.CuaDi1Canh => "Cửa đi 1 cánh", LoaiCua.CuaDi2Canh => "Cửa đi 2 cánh", LoaiCua.CuaThoatHiem => "Cửa thoát hiểm", LoaiCua.CuaSo => "Cửa sổ",
            LoaiCua.CuaCuon => "Cửa cuốn", LoaiCua.CuaTruot => "Cửa trượt", LoaiCua.Louver => "Cửa chớp (louver)", _ => "Cửa trời",
        };

        private static bool LaCuaSoChop(LoaiCua l) => l is LoaiCua.CuaSo or LoaiCua.Louver;
        private static string Thuong(string s) => char.ToLowerInvariant(s[0]) + s.Substring(1);

        /// <summary>Cửa có chỗ ghi riêng trong phương án nên xóa, đổi loại được: mọi cửa trên tường, trừ cửa trời.</summary>
        public static bool XoaDuoc(CuaDinhVi c) => c.Tuong != null && c.Loai != LoaiCua.CuaTroi && (c.KhoaRieng != "" || ChiSoKhaiBao(c) != null || ChiSoSuaTay(c) != null || ChiSoThem(c) != null);
        public static bool DoiLoaiDuoc(CuaDinhVi c) => XoaDuoc(c) && !c.LaLoiVao;
        public static bool ChonSoODuoc(CuaDinhVi c) => c.Loai == LoaiCua.CuaSo && !c.LaLoiVao && !LoiVaoTrenCao.LaVachKinh(c.VatLieu);
        /// <summary>Cửa kéo tới tường nào cũng được: cửa người dùng thêm và cửa sổ, louver.</summary>
        public static bool KeoTuDo(CuaDinhVi c) => DoiLoaiDuoc(c) && (ChiSoThem(c) != null || LaCuaSoChop(c.Loai) && ChiSoKhaiBao(c) == null);
        public static bool LaCuaThem(CuaDinhVi c) => ChiSoThem(c) != null;

        /// <summary>Cửa sổ, louver, cửa thêm và mọi cửa còn lại của một tầng, ngoài các vật ở <see cref="CacVat"/> và <see cref="CacCuaChiBam"/>. Cửa đi đứng trước cửa sổ.</summary>
        public static List<VatKeo> CacCuaConLai(MoHinhDaDung m, int tang)
        {
            var daCo = new HashSet<object>(CacVat(m, tang).Concat(CacCuaChiBam(m, tang)).Select(v => v.Vat));
            return m.KienTruc.Cua.Where(c => c.Tang == tang && XoaDuoc(c) && !daCo.Contains(c)).OrderBy(c => c.LaCuaDi ? 0 : 1).ThenBy(c => c.Rong).Select(KhungCua).ToList();
        }

        /// <summary>Mọi cửa trên mặt bằng riêng của khối văn phòng.</summary>
        public static List<VatKeo> CacCuaConLaiVanPhong(MoHinhDaDung m, int tang) => m.KienTruc.VanPhong is not { } vp ? new List<VatKeo>()
            : m.KienTruc.Cua.Where(c => c.Tang == tang && XoaDuoc(c) && !DoiKieuDuoc(c) && c.Tam.X >= vp.X0 - 500 && c.Tam.X <= vp.X1 + 500 && c.Tam.Y >= vp.Y0 - 500 && c.Tam.Y <= vp.Y1 + 500)
                .OrderBy(c => c.LaCuaDi ? 0 : 1).ThenBy(c => c.Rong).Select(KhungCua).ToList();

        /// <summary>Các cửa đã xóa của một tầng, để khoanh đỏ và lấy lại.</summary>
        public static List<VatKeo> CacCuaDaXoa(MoHinhDaDung m, int tang) => m.KienTruc.CuaDaXoa.Where(c => c.Tang == tang && c.Tuong != null).Select(KhungCua).ToList();

        private static VatKeo KhungCua(CuaDinhVi c) => new(c, Hinh4.QuanhTuong(c.Tuong!.Ngang, c.Tam, c.Rong, 400));

        /// <summary>Các cửa nằm chồng lên nhau trên mặt bằng ở đúng chỗ cửa này (cửa sổ dưới, louver, cửa sổ trên cao), từ thấp lên cao, kể cả cửa này.</summary>
        public static List<CuaDinhVi> CungCho(MoHinhDaDung m, CuaDinhVi c) => c.LaLoiVao ? new List<CuaDinhVi> { c }
            : m.KienTruc.Cua.Where(x => x.Tuong == c.Tuong && x.Tang == c.Tang && !x.LaLoiVao && XoaDuoc(x) && Math.Abs(x.T - c.T) < Math.Min(x.Rong, c.Rong) / 2).OrderBy(x => x.CaoDoBau).ToList();

        /// <summary>Các cửa đã xóa nằm đúng chỗ cửa này trên mặt bằng, ở độ cao khác.</summary>
        public static List<CuaDinhVi> DaXoaCungCho(MoHinhDaDung m, CuaDinhVi c) => m.KienTruc.CuaDaXoa.Where(x => x.Tuong == c.Tuong && x.Tang == c.Tang && Math.Abs(x.T - c.T) < Math.Max(x.Rong, c.Rong) / 2).OrderBy(x => x.CaoDoBau).ToList();

        // ───────────────────────────── tìm chỗ ─────────────────────────────

        private static (double Rong, double Cao, double Bau) CoMacDinh(MoHinhDaDung m, LoaiCua loai, TuongDinhVi w)
        {
            var mau = m.CongTrinh.KienTruc?.MauCua ?? new MauCuaKhaiBao(); var q = m.QuyTacKienTruc; bool bao = w.Loai == LoaiTuong.BaoChe;
            switch (loai)
            {
                case LoaiCua.CuaCuon: return bao ? (mau.CuaCuon.Rong ?? 4000, mau.CuaCuon.Cao ?? 4500, 0) : (3000, 3000, 0);
                case LoaiCua.CuaTruot: return bao ? (4000, 4500, 0) : (3000, 3000, 0);
                case LoaiCua.CuaDi1Canh: return (900, 2200, 0);
                case LoaiCua.CuaDi2Canh: return (1600, 2200, 0);
                case LoaiCua.CuaThoatHiem: return (mau.CuaDi.Rong ?? q.BoTriCuaTuDong.CuaThoatHiem.Rong, mau.CuaDi.Cao ?? q.BoTriCuaTuDong.CuaThoatHiem.Cao, 0);
                case LoaiCua.CuaSo: return (mau.CuaSo.Rong ?? 2000, mau.CuaSo.Cao ?? 1500, bao && w.CaoXay is >= 600 and <= 1500 ? w.CaoXay : 900);
                default: return (2000, 800, 2400);
            }
        }

        private static double RongNhoNhat(LoaiCua l) => l is LoaiCua.CuaCuon or LoaiCua.CuaTruot ? 2000 : l == LoaiCua.CuaThoatHiem ? 900 : l == LoaiCua.CuaDi2Canh ? 1200 : l == LoaiCua.CuaDi1Canh ? 700 : 400;

        /// <summary>Bấm louver trúng chỗ có cửa: louver nằm phía trên cửa đó, thẳng tim cửa. Trên hết chỗ thì xuống khoảng trống cao nhất còn lại; không khoảng nào vừa thì giữ độ cao mặc định.</summary>
        private static (double Bau, Diem2 P) LouverTranhCua(MoHinhKienTruc kt, TuongDinhVi w, int tang, Diem2 p, double cao, double bau, double dinh)
        {
            const double ho = 100, hoDep = 300;
            double s = Doc(w, p);
            var trung = kt.Cua.Where(x => x.Tuong == w && x.Tang == tang && Math.Abs(Doc(w, x.Tam) - s) < x.Rong / 2 + HoCua).OrderBy(x => x.CaoDoBau).ToList();
            if (!trung.Any(x => x.CaoDoBau < bau + cao + ho && bau < x.CaoDoBau + x.Cao + ho)) return (bau, p);
            var tim = trung.OrderBy(x => Math.Abs(Doc(w, x.Tam) - s)).First();
            double st = tim.Rong <= 4000 ? Doc(w, tim.Tam) : s;
            var pt = w.Ngang ? new Diem2(st, w.Dau.Y) : new Diem2(w.Dau.X, st);
            var trong = TuongDinhVi.CacDoanDac(dinh, trung.Select(x => (x.CaoDoBau - ho, x.CaoDoBau + x.Cao + ho))).Where(k => k.B - k.A >= cao).ToList();
            if (trong.Count == 0) return (bau, p);
            var tren = trong.Where(k => k.A >= trung[0].CaoDoBau).ToList();
            var chon = tren.Count > 0 ? tren[0] : trong[trong.Count - 1];
            bool duoi = tren.Count == 0; double du = chon.B - chon.A - cao, lui = Math.Min(hoDep - ho, du / 2);
            return (Math.Ceiling((duoi ? chon.B - cao - lui : chon.A + lui) / 50 - 1e-6) * 50 is var b && b + cao <= chon.B + 1 ? b : chon.A, pt);
        }

        /// <summary>Tìm chỗ đặt cửa gần điểm <paramref name="p"/>: bắt vào tường gần nhất, tránh cột, tường ngang, cửa khác, thang, khu vệ sinh. Không được thì <paramref name="lyDo"/> nêu vì sao.
        /// Cửa sổ tự bố trí nhường chỗ cho cửa đi nên không tính là vướng.</summary>
        /// <param name="bo">Cửa đang được dời, đổi loại: không tính là vật cản.</param>
        /// <param name="giuCo">Không thu nhỏ cửa.</param>
        /// <param name="giuTim">Tim cửa đứng yên, chỉ thu cửa cho lọt.</param>
        private static ChoDatCua? TimCho(MoHinhDaDung m, int tang, LoaiCua loai, (double Rong, double Cao, double Bau)? co, Diem2 p, double xa, CuaDinhVi? bo, bool giuCo, bool giuTim, out string lyDo)
        {
            var kt = m.KienTruc; bool di = !LaCuaSoChop(loai), xe = loai is LoaiCua.CuaCuon or LoaiCua.CuaTruot;
            double Xa(TuongDinhVi q) { double t = q.ThamSo(p), ngoai = Math.Max(0, Math.Max(-t, t - q.ChieuDai)), vg = q.KhoangCachPhapTuyen(p); return Math.Sqrt(ngoai * ngoai + vg * vg); }
            var w = giuTim && bo?.Tuong != null ? bo.Tuong
                : kt.Tuong.Where(q => q.CoTang(tang) && !q.LaHopKyThuat && !(q.Loai == LoaiTuong.VachNgan && q.Kieu is LoaiVach.LanCan or LoaiVach.TuongThap)).Select(q => (W: q, D: Xa(q))).Where(q => q.D <= xa).OrderBy(q => q.D).FirstOrDefault().W;
            if (w == null) { lyDo = "chỗ này xa tường, bấm sát vào tường muốn đặt cửa"; return null; }
            var (rong, cao, bau) = co ?? CoMacDinh(m, loai, w);

            // Chiều cao còn lọt dưới dầm, dưới đỉnh tường.
            double dinh = w.Loai == LoaiTuong.VanPhong && m.CongTrinh.KhoiVanPhong is { } vp ? vp.CaoTang(tang) - 300 : BoTriKienTruc.DinhCuaToiDa(m.CongTrinh, kt, tang, w.Ngang);
            if (w.Loai == LoaiTuong.VachNgan && !w.ToiMai && w.TangTu == w.TangDen) dinh = Math.Min(dinh, w.CaoXay);
            if (loai == LoaiCua.Louver && co == null && bo == null) (bau, p) = LouverTranhCua(kt, w, tang, p, cao, bau, dinh);
            double caoMin = di ? 1800 : 300;
            if (!di && bau + Math.Min(cao, 600) > dinh) bau = Math.Max(0, dinh - Math.Min(cao, 600));
            if (dinh - bau < caoMin || giuCo && bau + cao > dinh + 1 && w != bo?.Tuong) { lyDo = $"{Thuong(w.TenLoai)} ở đây chỉ còn cao {Math.Max(0, dinh):0} mm"; return null; }
            if (!giuCo) cao = Math.Min(cao, dinh - bau);

            bool ngang = w.Ngang; double ngangTuong = ngang ? w.Dau.Y : w.Dau.X, d0 = Doc(w, w.Dau), d1 = Doc(w, w.Cuoi), dau = Math.Min(d0, d1), cuoi = Math.Max(d0, d1);
            var chan = new List<(double A, double B, string Ten)>();
            double ho = m.QuyTacKienTruc.GioiHanCua.KhoangHoMepCot;
            foreach (var c in m.Cot)
            {
                double nuaN = (ngang ? c.KichThuocY : c.KichThuocX) / 2, nuaS = (ngang ? c.KichThuocX : c.KichThuocY) / 2, cs = ngang ? c.X : c.Y;
                if (Math.Abs(w.KhoangCachPhapTuyen(new Diem2(c.X, c.Y))) - nuaN <= w.Day / 2 + 1000) chan.Add((cs - nuaS - ho, cs + nuaS + ho, $"cột {c.ViTri}"));
            }
            foreach (var v in kt.Tuong.Where(v => v != w && v.CoTang(tang) && v.Ngang != ngang))
            {
                double q = Doc(v, v.Dau) == Doc(v, v.Cuoi) ? 0 : v.Ngang ? v.Dau.Y : v.Dau.X, q0 = v.Ngang ? v.Dau.X : v.Dau.Y, q1 = v.Ngang ? v.Cuoi.X : v.Cuoi.Y;
                if (Math.Min(q0, q1) <= ngangTuong + w.Day / 2 + 50 && Math.Max(q0, q1) >= ngangTuong - w.Day / 2 - 50) chan.Add((q - v.Day / 2 - 50, q + v.Day / 2 + 50, Thuong(v.TenLoai) + " vuông góc"));
            }
            foreach (var x in kt.Cua.Where(x => x != bo && x.Tuong == w && x.Tang == tang && !(di && x.TuDong && !x.LaLoiVao && LaCuaSoChop(x.Loai)) && x.CaoDoBau < bau + cao + 50 && bau < x.CaoDoBau + x.Cao + 50))
                chan.Add((Doc(w, x.Tam) - x.Rong / 2 - HoCua, Doc(w, x.Tam) + x.Rong / 2 + HoCua, $"cửa {x.Ma}"));
            if (di && w.Loai == LoaiTuong.BaoChe)
            {
                void Khoi(double x0, double y0, double x1, double y1, double sat, string ten) { if (ngangTuong > (ngang ? y0 : x0) - sat && ngangTuong < (ngang ? y1 : x1) + sat) chan.Add(ngang ? (x0, x1, ten) : (y0, y1, ten)); }
                foreach (var b in kt.NhieuTang?.Buong ?? new List<BuongThangDinhVi>()) Khoi(b.X0, b.Y0, b.X1, b.Y1, 2000, $"buồng thang {b.Ma}");
                foreach (var k in kt.KhuVeSinh) Khoi(k.X0, k.Y0, k.X1, k.Y1, 1000, $"khu vệ sinh WC{k.Thu}");
                if (kt.NhieuTang?.DocXe is { } dx && dx.Truc == w.Truc && ngang) chan.Add((dx.XDau - 1000, dx.XCuoi + 1000, "dốc xe lên tầng"));
            }
            if (giuTim && bo != null) // chỗ cửa đang chiếm luôn dùng được
            {
                double a0 = Doc(w, bo.Tam) - bo.Rong / 2 + 1, b0 = Doc(w, bo.Tam) + bo.Rong / 2 - 1, tim0 = Doc(w, bo.Tam);
                chan = chan.Select(k => k.A < b0 && k.B > a0 ? (k.A + k.B) / 2 < tim0 ? (Math.Min(k.A, a0), a0, k.Ten) : (b0, Math.Max(k.B, b0), k.Ten) : k).ToList();
            }

            double s = Math.Max(dau, Math.Min(cuoi, Doc(w, p))), min = giuCo ? rong : Math.Min(rong, RongNhoNhat(loai));
            var trong = TuongDinhVi.CacDoanDac(cuoi - dau, chan.Select(k => (k.A - dau, k.B - dau))).Select(k => (A: k.A + dau, B: k.B + dau)).ToList();
            lyDo = "";
            if (giuTim)
            {
                var k = trong.FirstOrDefault(k => k.A <= s && k.B >= s);
                double r = Math.Min(rong, Math.Floor(2 * Math.Min(s - k.A, k.B - s) / 50 + 1e-6) * 50);
                if (k.B > k.A && r >= min) return new ChoDatCua(w, s, r, cao, bau);
            }
            else
            {
                // Đoạn trống chứa con trỏ trước, rồi đoạn gần nhất trong vòng 1,5 m.
                foreach (var k in trong.Where(k => k.B - k.A >= min - 1).Select(k => (k.A, k.B, D: Math.Max(0, Math.Max(k.A - s, s - k.B)))).Where(k => k.D <= Math.Max(1500, rong / 2)).OrderBy(k => k.D))
                {
                    double r = giuCo || k.B - k.A >= rong ? rong : Math.Floor((k.B - k.A) / 100 + 1e-6) * 100; if (r < min) continue;
                    double Kep(double v) => Math.Max(k.A + r / 2, Math.Min(k.B - r / 2, v));
                    double muon = Kep(Math.Round(s / 50) * 50);
                    if (w.Loai == LoaiTuong.BaoChe) // thả gần giữa gian thì vào đúng giữa hai trục
                    {
                        var truc = TrucGian(m, ngang).Select(t => t.ToaDo).ToList(); int i = truc.FindLastIndex(t => t <= s);
                        if (i >= 0 && i + 1 < truc.Count && Math.Round((truc[i] + truc[i + 1]) / 2) is var giua && Math.Abs(giua - s) <= BatGiua && Math.Abs(Kep(giua) - giua) < 1) muon = giua;
                    }
                    return new ChoDatCua(w, muon, r, cao, bau);
                }
            }
            var gan = chan.Where(k => k.B > s - rong / 2 && k.A < s + rong / 2).OrderBy(k => Math.Max(0, Math.Max(k.A - s, s - k.B))).Select(k => k.Ten).FirstOrDefault();
            lyDo = gan != null ? $"vướng {gan}, không còn đủ rộng {min:0} mm" : $"đoạn tường này chỉ dài {cuoi - dau:0} mm";
            return null;
        }

        /// <summary>Chỗ cửa mới sẽ nằm nếu bấm ở <paramref name="p"/>; null thì <paramref name="lyDo"/> nêu vì sao không đặt được.</summary>
        public static ChoDatCua? ChoThemCua(MoHinhDaDung m, int tang, LoaiCua loai, Diem2 p, double xa, out string lyDo) => TimCho(m, tang, loai, null, p, xa, null, false, false, out lyDo);

        // ───────────────────────────── ghi vào phương án ─────────────────────────────

        private static ICuaGhiRieng? MucCua(KienTruc kt, CuaDinhVi c) => ChiSoThem(c) is int t ? kt.ThemCua.ElementAtOrDefault(t) : ChiSoSuaTay(c) is int s ? kt.SuaTay?.Cua.ElementAtOrDefault(s)?.Moi : ChiSoKhaiBao(c) is int k ? kt.Cua.ElementAtOrDefault(k) : null;

        /// <summary>Ghi lại mọi số của một mục cửa, trả về việc phải làm để trả lại như cũ.</summary>
        private static Action Chup(ICuaGhiRieng k)
        {
            var (l, r, c, b, h, bl, sc, cl, so, v, x) = (k.Loai, k.Rong, k.Cao, k.BauCua, k.HuongMo, k.BanLe, k.SoCanh, k.ChatLieu, k.SoO, k.VatLieu, k.Xoa);
            var them = k as CuaThemKhaiBao; var viTri = them?.Chep(); var tay = k as CuaSuaTay; var (tx, ty, tt) = (tay?.X ?? 0, tay?.Y ?? 0, tay?.Tang ?? 0);
            return () =>
            {
                (k.Loai, k.Rong, k.Cao, k.BauCua, k.HuongMo, k.BanLe, k.SoCanh, k.ChatLieu, k.SoO, k.VatLieu, k.Xoa) = (l, r, c, b, h, bl, sc, cl, so, v, x);
                if (them != null) (them.Mat, them.Ngang, them.TrucX, them.CachX, them.TrucY, them.CachY) = (viTri!.Mat, viTri.Ngang, viTri.TrucX, viTri.CachX, viTri.TrucY, viTri.CachY);
                if (tay != null) (tay.X, tay.Y, tay.Tang) = (tx, ty, tt);
            };
        }

        private static void ApVaoMuc(ICuaGhiRieng k, DoiKieuCua d)
        {
            if (d.Loai is { } l && l != k.Loai)
            {
                bool mo = CuaDinhVi.LaMoQuay(l);
                if (!mo || !CuaDinhVi.LaMoQuay(k.Loai)) k.ChatLieu = null;
                if (l != LoaiCua.CuaSo) k.SoO = null;
                (k.Loai, k.VatLieu) = (l, null);
                k.SoCanh = l == LoaiCua.CuaDi2Canh ? SoCanhCua.HaiCanh : l == LoaiCua.CuaDi1Canh ? SoCanhCua.MotCanh : null;
                if (l == LoaiCua.CuaThoatHiem) k.HuongMo = HuongMoCua.RaNgoai;
            }
            (k.Rong, k.Cao, k.HuongMo, k.BanLe, k.SoCanh, k.ChatLieu, k.SoO) = (d.Rong ?? k.Rong, d.Cao ?? k.Cao, d.HuongMo ?? k.HuongMo, d.BanLe ?? k.BanLe, d.SoCanh ?? k.SoCanh, d.ChatLieu ?? k.ChatLieu, d.SoO ?? k.SoO);
            if (d.Bau is double b) k.BauCua = b;
            if (k.VatLieu != null && LoiVaoTrenCao.LaVatLieu(k.VatLieu) && !LoiVaoTrenCao.DatKichThuoc(k.BauCua ?? 0, k.Rong, k.Cao, LoiVaoTrenCao.LaVachKinh(k.VatLieu))) k.VatLieu = null; // cỡ mới không làm lối vào từ trên cao được nữa
        }

        private static void DatViTri(MoHinhDaDung m, ICuaGhiRieng k, TuongDinhVi w, double s)
        {
            var tam = w.Ngang ? new Diem2(s, w.Dau.Y) : new Diem2(w.Dau.X, s);
            if (k is CuaSuaTay tay) { (tay.X, tay.Y) = (tam.X, tam.Y); return; }
            if (k is not CuaThemKhaiBao t) return;
            var tn = TrucGian(m, true); var td = TrucGian(m, false);
            (string, double) Moc(List<Truc> ds, double v, bool doc) { var q = (doc ? ds.LastOrDefault(x => x.ToaDo <= v + 0.5) : ds.OrderBy(x => Math.Abs(x.ToaDo - v)).First()) ?? ds[0]; return (q.Ten, Math.Round(v - q.ToaDo, 1)); }
            t.Ngang = w.Ngang;
            (t.TrucX, t.CachX) = Moc(tn, tam.X, w.Ngang); (t.TrucY, t.CachY) = Moc(td, tam.Y, !w.Ngang);
            t.Mat = w.Loai != LoaiTuong.BaoChe ? null : w.Ngang ? w.Truc == td[0].Ten ? MatNha.DocDau : w.Truc == td[td.Count - 1].Ten ? MatNha.DocCuoi : null
                : w.Truc == tn[0].Ten ? MatNha.HoiDau : w.Truc == tn[tn.Count - 1].Ten ? MatNha.HoiCuoi : null;
        }

        /// <summary>Chép một cửa tự bố trí thành cửa ghi riêng ở đúng chỗ đó.</summary>
        private static CuaThemKhaiBao TachRieng(MoHinhDaDung m, CuaDinhVi c)
        {
            var t = new CuaThemKhaiBao
            {
                Loai = c.Loai, Tang = c.Tang, Rong = c.Rong, Cao = c.Cao, Bau = c.CaoDoBau, HuongMo = c.HuongMo, BanLe = c.BanLe, SoCanh = c.SoCanh ?? (c.Loai == LoaiCua.CuaDi2Canh ? SoCanhCua.HaiCanh : null),
                ChatLieu = c.ChatLieu, SoO = m.CongTrinh.KienTruc?.KieuCua.FirstOrDefault(k => k.Cua == c.KhoaRieng)?.SoO, VatLieu = c.VatLieu, ThayCho = c.KhoaRieng,
            };
            DatViTri(m, t, c.Tuong!, Doc(c.Tuong!, c.Tam));
            return t;
        }

        // ───────────────────────────── lối thoát nạn ─────────────────────────────

        private static readonly HashSet<string> MaThoatNan = new() { "TN-01", "TN-02", "TN-06", "TN-07", "TN-08", "TN-09", "TN-10" };

        /// <summary>Các yêu cầu về số lối ra, phân tán, khoảng cách, tổng bề rộng thoát nạn mà nhà đang không đạt.</summary>
        public static List<(string Khoa, string NoiDung)> LoiThoatNan(MoHinhDaDung m) =>
            RaSoatTieuChuan.Chay(m).Muc.Where(k => k.KetLuan == KetLuan.KhongDat && MaThoatNan.Contains(k.Ma) && k.GiaTri != "—")
                .Select(k => (k.Ma + "|" + k.DoiTuong, $"{k.DoiTuong}: {(k.GiaTri.StartsWith("không", StringComparison.Ordinal) ? "" : NganThoatNan(k.Ma) + " ")}{k.GiaTri}, yêu cầu {k.GioiHan}{(k.CanCu != "" ? $" ({k.CanCu.TrimEnd('.')})" : "")}")).Distinct().ToList();

        private static string NganThoatNan(string ma) => ma switch
        {
            "TN-01" => "số lối ra thoát nạn còn", "TN-02" => "hai lối ra xa nhau nhất cách", "TN-07" => "tổng bề rộng lối ra (bỏ lối lớn nhất)", "TN-09" => "số thang thoát nạn", "TN-08" => "lối ra của khối văn phòng", _ => "điểm xa nhất tới lối ra",
        };

        private static List<string> ThoatNanHongThem(MoHinhDaDung cu, MoHinhDaDung moi)
        {
            var truoc = new HashSet<string>(LoiThoatNan(cu).Select(k => k.Khoa));
            return LoiThoatNan(moi).Where(k => !truoc.Contains(k.Khoa)).Select(k => "Thoát nạn không còn đạt. " + k.NoiDung + ".").ToList();
        }

        // ───────────────────────────── các việc trên khung xem ─────────────────────────────

        private static KetQuaDoiCua LamThu(CongTrinh ct, Action<KienTruc, List<Action>> sua, string hong, Func<KetQuaDung, KetQuaDung, KetQuaDoiCua> xong)
        {
            var cu = DungMoHinh.Dung(ct); var ktCu = ct.KienTruc; var kt = ct.KienTruc ??= new KienTruc();
            var (x, t, kc) = (kt.XoaCua, kt.ThemCua, kt.KieuCua);
            var traLai = new List<Action> { () => (kt.XoaCua, kt.ThemCua, kt.KieuCua) = (x, t, kc), () => ct.KienTruc = ktCu };
            sua(kt, traLai);
            var moi = DungMoHinh.Dung(ct);
            var kq = moi.ThanhCong ? xong(cu, moi) : new KetQuaDoiCua(false, $"{hong}: {moi.ThongBao.First(q => q.MucDo == MucDo.Loi).NoiDung.TrimEnd('.')}. Mọi thứ giữ như cũ.");
            if (!kq.ThanhCong) traLai.ForEach(a => a());
            return kq;
        }

        private static List<string> CanhBaoMoi(KetQuaDung cu, KetQuaDung moi, Func<ThongBao, bool> loc)
        {
            var truoc = new HashSet<string>(cu.ThongBao.Select(LoaiBao));
            return moi.ThongBao.Where(t => t.MucDo == MucDo.CanhBao && loc(t) && !truoc.Contains(LoaiBao(t))).Select(t => t.NoiDung).Distinct().ToList();
        }

        private static KetQuaDoiCua KemChuY(string cau, List<string> chuY) => new(true, cau + (chuY.Count > 0 ? " Lưu ý: " + string.Join(" ", chuY.Take(3)) + (chuY.Count > 3 ? $" Còn {chuY.Count - 3} cảnh báo khác ở bảng dưới." : "") : ""), chuY.Count > 0);

        public static KetQuaDoiCua ThemCua(CongTrinh ct, MoHinhDaDung m, int tang, LoaiCua loai, Diem2 p, double xa)
        {
            string ten = Thuong(TenLoaiCua(loai));
            if (ChoThemCua(m, tang, loai, p, xa, out string lyDo) is not { } cho) return new KetQuaDoiCua(false, $"Không thêm được {ten} ở đây: {lyDo}.");
            var co = CoMacDinh(m, loai, cho.Tuong);
            var t = new CuaThemKhaiBao
            {
                Loai = loai, Tang = tang, Rong = cho.Rong, Cao = cho.Cao, Bau = cho.Bau, HuongMo = loai == LoaiCua.CuaThoatHiem ? HuongMoCua.RaNgoai : HuongMoCua.VaoTrong,
                SoCanh = loai == LoaiCua.CuaDi2Canh ? SoCanhCua.HaiCanh : loai == LoaiCua.CuaDi1Canh ? SoCanhCua.MotCanh : null,
            };
            DatViTri(m, t, cho.Tuong, cho.S);
            return LamThu(ct, (kt, _) => kt.ThemCua = kt.ThemCua.Append(t).ToList(), $"Không thêm được {ten}", (cu, moi) =>
            {
                string o = $"{BoTriKienTruc.NguonThemCua}[{ct.KienTruc!.ThemCua.Count - 1}]"; var c = moi.MoHinh!.KienTruc.Cua.FirstOrDefault(x => x.Nguon == o);
                if (c == null) return new KetQuaDoiCua(false, $"Không thêm được {ten} ở đây: không tìm thấy tường.");
                var chuY = CanhBaoMoi(cu, moi, q => q.DuongDan == o);
                if (cho.Rong < co.Rong - 1 || cho.Cao < co.Cao - 1) chuY.Insert(0, $"Chỗ này chỉ lọt nên cửa thu còn {cho.Rong:0}×{cho.Cao:0}.");
                // Cửa đi đặt vào chỗ cửa sổ, ô chớp tự bố trí thì các ô đó nhường chỗ: phải nói ra, trang gọn không hiện dòng thông tin.
                static int Dem(KetQuaDung k, LoaiCua l) => k.MoHinh?.KienTruc.Cua.Count(x => x.TuDong && x.Loai == l) ?? 0;
                int boSo = Dem(cu, LoaiCua.CuaSo) - Dem(moi, LoaiCua.CuaSo), boChop = Dem(cu, LoaiCua.Louver) - Dem(moi, LoaiCua.Louver);
                var bo = new[] { boSo > 0 ? $"{boSo} cửa sổ" : "", boChop > 0 ? $"{boChop} ô chớp" : "" }.Where(s => s != "").ToList();
                if (bo.Count > 0) chuY.Insert(0, $"Đã bỏ {string.Join(" và ", bo)} nằm đúng chỗ này, Ctrl+Z để quay lại.");
                return KemChuY($"Đã thêm {ten} {c.Ma}, rộng {c.Rong:0} cao {c.Cao:0}, {c.ViTri}. Bấm vào cửa để đổi loại, kích thước; kéo để dời.", chuY);
            });
        }

        /// <summary>Đổi một cửa sang loại khác, đặt đúng chỗ cũ, cỡ thu lại nếu không lọt.</summary>
        public static KetQuaDoiCua DoiLoai(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c, LoaiCua loai)
        {
            if (c.Loai == loai) return new KetQuaDoiCua(true, "");
            if (c.LaLoiVao) return new KetQuaDoiCua(false, "Cửa kính lối vào nằm trong cụm vách kính mặt tiền nên không đổi loại riêng được. Xóa cụm này rồi thêm cửa khác vào chỗ đó.");
            if (!DoiLoaiDuoc(c) || !CacLoaiCua.Contains(loai)) return new KetQuaDoiCua(false, "Cửa này không đổi loại được.");
            static bool Di(LoaiCua l) => l is LoaiCua.CuaDi1Canh or LoaiCua.CuaDi2Canh;
            if (Di(c.Loai) && Di(loai) && c.SoCanhBlock == null) return DoiKieu(ct, m, c, new DoiKieuCua(SoCanh: loai == LoaiCua.CuaDi2Canh ? SoCanhCua.HaiCanh : SoCanhCua.MotCanh));
            var co = CuaDinhVi.LaMoQuay(c.Loai) && CuaDinhVi.LaMoQuay(loai) ? (Math.Max(c.Rong, RongNhoNhat(loai)), Math.Max(c.Cao, loai == LoaiCua.CuaThoatHiem ? 2000 : 0), 0)
                : LaCuaSoChop(c.Loai) && LaCuaSoChop(loai) || c.LaCuaXe && loai is LoaiCua.CuaCuon or LoaiCua.CuaTruot ? (c.Rong, c.Cao, c.CaoDoBau) : CoMacDinh(m, loai, c.Tuong!);
            var cho = TimCho(m, c.Tang, loai, co, c.Tam, 0, c, false, true, out string lyDo);
            if (cho == null && ChiSoKhaiBao(c) == null) cho = TimCho(m, c.Tang, loai, co, c.Tam, 1500, c, false, false, out _);
            if (cho == null) return new KetQuaDoiCua(false, $"Không đổi được cửa {c.Ma} sang {Thuong(TenLoaiCua(loai))}: {lyDo}. Cửa giữ như cũ.");
            var thu = cho.Rong < co.Item1 - 1 || cho.Cao < co.Item2 - 1;
            var kq = GhiKieu(ct, new List<CuaDinhVi> { c }, new DoiKieuCua(Rong: cho.Rong, Cao: cho.Cao, Bau: cho.Bau, Loai: loai), $"Đã đổi sang {Thuong(TenLoaiCua(loai))}. ", m, cho);
            if (!kq.ThanhCong) return kq;
            string them = (thu ? $" Chỗ này chỉ lọt rộng {cho.Rong:0} cao {cho.Cao:0}." : "") + (c.PhaiChongChay && !CuaDinhVi.LaMoQuay(loai) ? " Buồng thang thoát nạn cần cửa ngăn cháy mở quay (QCVN 06:2022/BXD)." : "");
            return new KetQuaDoiCua(true, kq.ThongDiep + them, kq.CanChuY || them != "");
        }

        /// <summary>Đổi rộng, cao, bậu của cửa sổ, louver.</summary>
        public static KetQuaDoiCua DoiCoCuaSo(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c, double rong, double cao, double bau)
        {
            if (!DoiLoaiDuoc(c) || !LaCuaSoChop(c.Loai)) return new KetQuaDoiCua(false, "Cửa này không đổi kích thước riêng được.");
            if (!(rong >= 300 && rong <= 12000 && cao >= 300 && cao <= 12000 && bau >= 0 && bau <= 20000)) return new KetQuaDoiCua(false, "Cửa sổ nhập rộng, cao từ 300 đến 12000 mm, bậu từ 0 mm.");
            if (Math.Abs(rong - c.Rong) < 1 && Math.Abs(cao - c.Cao) < 1 && Math.Abs(bau - c.CaoDoBau) < 1) return new KetQuaDoiCua(true, "");
            var cho = TimCho(m, c.Tang, c.Loai, (rong, cao, bau), c.Tam, 0, c, false, true, out string lyDo);
            if (cho == null || cho.Rong < rong - 1 || cho.Cao < cao - 1 || cho.Bau < bau - 1)
                return new KetQuaDoiCua(false, $"Không đổi được kích thước cửa {c.Ma}: {(cho == null ? lyDo : $"chỗ này chỉ lọt rộng {cho.Rong:0} cao {cho.Cao:0} với bậu {cho.Bau:0}")}. Cửa giữ như cũ.");
            return GhiKieu(ct, new List<CuaDinhVi> { c }, new DoiKieuCua(Rong: Math.Round(rong), Cao: Math.Round(cao), Bau: Math.Round(bau)), "", m, cho);
        }

        /// <summary>Đổi một cỡ cho nhiều cửa sổ, ô chớp; mỗi cửa giữ tim. Một cửa không lọt thì không đổi cửa nào.</summary>
        public static KetQuaDoiCua DoiCoCuaSo(CongTrinh ct, MoHinhDaDung m, IReadOnlyCollection<CuaDinhVi> ds, double rong, double cao, double bau)
        {
            if (!(rong >= 300 && rong <= 12000 && cao >= 300 && cao <= 12000 && bau >= 0 && bau <= 20000)) return new KetQuaDoiCua(false, "Nhập rộng, cao từ 300 đến 12000 mm, bậu từ 0 mm.");
            foreach (var c in ds)
            {
                if (!DoiLoaiDuoc(c) || !LaCuaSoChop(c.Loai)) return new KetQuaDoiCua(false, $"Cửa {c.Ma} không đổi kích thước riêng được.");
                var cho = TimCho(m, c.Tang, c.Loai, (rong, cao, bau), c.Tam, 0, c, false, true, out string lyDo);
                if (cho == null || cho.Rong < rong - 1 || cho.Cao < cao - 1 || cho.Bau < bau - 1)
                    return new KetQuaDoiCua(false, $"Không đổi được cả {ds.Count} cửa: ở {c.ViTri} {(cho == null ? lyDo : $"chỉ lọt rộng {cho.Rong:0} cao {cho.Cao:0} với bậu {cho.Bau:0}")}. Các cửa giữ như cũ.");
            }
            return GhiKieu(ct, ds.ToList(), new DoiKieuCua(Rong: Math.Round(rong), Cao: Math.Round(cao), Bau: Math.Round(bau)), $"Đã đổi {ds.Count} cửa. ", m);
        }

        public static KetQuaDoiCua DoiSoO(CongTrinh ct, CuaDinhVi c, SoOKinh so)
        {
            if (!ChonSoODuoc(c)) return new KetQuaDoiCua(false, "Cửa này không chọn số ô được.");
            return c.SoO == so ? new KetQuaDoiCua(true, "") : GhiKieu(ct, new List<CuaDinhVi> { c }, new DoiKieuCua(SoO: so), "");
        }

        /// <summary>Đặt số ô kính cho mọi cửa sổ của nhà, kể cả cửa sẽ có thêm khi nhà dài ra. Null: phần mềm tự chia ô như ban đầu.</summary>
        public static KetQuaDoiCua DoiSoOCaNha(CongTrinh ct, SoOKinh? so) => LamThu(ct, (kt, traLai) =>
        {
            var cu = kt.MauCua.CuaSo.SoO; traLai.Insert(0, () => kt.MauCua.CuaSo.SoO = cu); kt.MauCua.CuaSo.SoO = so;
            kt.KieuCua = kt.KieuCua.Where(k => k.SoO == null).ToList();
            foreach (var k in kt.Cua.Cast<ICuaGhiRieng>().Concat(kt.ThemCua).Concat(kt.SuaTay?.Cua.Where(s => s.Moi != null).Select(s => (ICuaGhiRieng)s.Moi!) ?? Enumerable.Empty<ICuaGhiRieng>()).Where(k => k.SoO != null).ToList()) { traLai.Insert(0, Chup(k)); k.SoO = null; }
        }, "Không đổi được số ô", (cu, moi) => KemChuY(so is { } n ? $"Mọi cửa sổ trong nhà chia {(int)n} ô kính ({moi.MoHinh!.KienTruc.Cua.Count(c => c.SoO == n)} cửa)." : "Cửa sổ về cách chia ô ban đầu.", CanhBaoMoi(cu, moi, t => t.DuongDan == "kienTruc.mauCua.cuaSo")));

        /// <summary>Xóa các cửa. Cửa tự bố trí ghi theo khoá riêng nên đổi kích thước nhà cũng không hiện lại; chỗ cửa thành tường đặc.</summary>
        public static KetQuaDoiCua Xoa(CongTrinh ct, MoHinhDaDung m, IReadOnlyCollection<CuaDinhVi> ds)
        {
            var bo = ds.Where(XoaDuoc).ToList(); if (bo.Count == 0) return new KetQuaDoiCua(false, "Cửa này không xóa trên mặt bằng được.");
            bool loiVao = bo.Any(c => c.LaLoiVao);
            return LamThu(ct, (kt, traLai) =>
            {
                kt.XoaCua = kt.XoaCua.Concat(bo.Where(c => c.KhoaRieng != "").Select(c => c.KhoaRieng)).Distinct().ToList();
                foreach (var k in bo.Where(c => c.KhoaRieng == "").Select(c => MucCua(kt, c)).OfType<ICuaGhiRieng>()) { traLai.Insert(0, Chup(k)); k.Xoa = true; }
            }, "Không xóa được cửa", (cu, moi) =>
            {
                var chuY = bo.Any(c => c.LaCuaDi) && cu.MoHinh != null ? ThoatNanHongThem(cu.MoHinh, moi.MoHinh!) : new List<string>();
                chuY.AddRange(CanhBaoMoi(cu, moi, t => t.DuongDan == "kienTruc.xoaCua"));
                var c = bo[0];
                string ten = loiVao ? "cả cụm cửa kính lối vào" : bo.Count > 1 ? $"{bo.Count} cửa {string.Join(", ", bo.Select(x => x.Ma).Distinct())}" : $"cửa {c.Ma} ({c.ViTri})";
                return KemChuY($"Đã xóa {ten}. Bấm Ctrl+Z để quay lại, hoặc nút Sửa cửa rồi bấm khung đỏ để lấy lại.", chuY);
            });
        }

        /// <summary>Mọi cửa cùng mã với cửa này.</summary>
        public static List<CuaDinhVi> CungMa(MoHinhDaDung m, CuaDinhVi c) => m.KienTruc.Cua.Where(x => x.Ma == c.Ma && XoaDuoc(x) && !x.LaLoiVao).ToList();

        /// <summary>Đặt lại cửa đã xóa. <paramref name="ds"/> lấy từ <c>MoHinhKienTruc.CuaDaXoa</c>.</summary>
        public static KetQuaDoiCua LayLai(CongTrinh ct, IReadOnlyCollection<CuaDinhVi> ds)
        {
            var khoa = new HashSet<string>(ds.Select(c => c.KhoaRieng).Where(k => k != ""));
            return LamThu(ct, (kt, traLai) =>
            {
                kt.XoaCua = kt.XoaCua.Where(k => !khoa.Contains(k)).ToList();
                foreach (var k in ds.Where(c => c.KhoaRieng == "").Select(c => MucCua(kt, c)).OfType<ICuaGhiRieng>()) { traLai.Insert(0, Chup(k)); k.Xoa = false; }
            }, "Không lấy lại được cửa", (cu, moi) => KemChuY(ds.Count == 1 ? $"Đã lấy lại {Thuong(TenLoaiCua(ds.First().Loai))} ở {ds.First().ViTri}." : $"Đã lấy lại {ds.Count} cửa.", CanhBaoMoi(cu, moi, t => t.NoiDung.Contains("chồng lên"))));
        }

        /// <summary>Cửa này đang thay chỗ một cửa tự bố trí.</summary>
        public static bool DangThayCua(CongTrinh ct, CuaDinhVi c) => ChiSoThem(c) is int i && ct.KienTruc?.ThemCua.ElementAtOrDefault(i)?.ThayCho != null;

        /// <summary>Bỏ cửa ghi riêng, trả lại cửa phần mềm bố trí ban đầu ở chỗ đó.</summary>
        public static KetQuaDoiCua TraVeCuaGoc(CongTrinh ct, CuaDinhVi c) => ChiSoThem(c) is not int i || ct.KienTruc?.ThemCua.ElementAtOrDefault(i)?.ThayCho is not { } khoa ? new KetQuaDoiCua(true, "")
            : LamThu(ct, (kt, _) => { kt.ThemCua = kt.ThemCua.Where((_, k) => k != i).ToList(); kt.XoaCua = kt.XoaCua.Where(k => k != khoa).ToList(); }, "Không trả lại được cửa",
                (cu, moi) => KemChuY("Đã trả lại cửa phần mềm bố trí ban đầu.", CanhBaoMoi(cu, moi, t => t.NoiDung.Contains("chồng lên"))));

        // ───────────────────────────── kéo cửa ─────────────────────────────

        private static ChoTha? ChoKeoTuDo(MoHinhDaDung m, CuaDinhVi c, Diem2 bam, Diem2 tha, double xa)
        {
            var p = tha - (bam - c.Tam);
            if (TimCho(m, c.Tang, c.Loai, (c.Rong, c.Cao, c.CaoDoBau), (tha - bam).DoDai < 1 ? c.Tam : p, xa, c, true, false, out _) is not { } cho) return null;
            return new ChoTha(null, cho.Khung, null, cho.S) { Tuong = cho.Tuong };
        }

        private static KetQuaDoiCua DoiTuDo(CongTrinh ct, MoHinhDaDung m, CuaDinhVi c, ChoTha cho)
        {
            if (cho.Tuong == c.Tuong && Math.Abs(Doc(c.Tuong!, c.Tam) - cho.S) < 1) return new KetQuaDoiCua(true, "");
            return GhiKieu(ct, new List<CuaDinhVi> { c }, new DoiKieuCua(), "Đã dời cửa. ", m, new ChoDatCua(cho.Tuong!, cho.S, c.Rong, c.Cao, c.CaoDoBau));
        }
    }
}
