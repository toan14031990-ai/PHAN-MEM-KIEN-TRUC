using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Vẽ cầu thang trên mặt bằng (dùng chung cho mặt bằng kiến trúc, mặt bằng tầng văn phòng và mặt bằng thang phóng to
    /// trên tờ chi tiết): vế, cổ bậc, đường cắt bậc, phần trên mặt phẳng cắt nét đứt, chiếu nghỉ, lan can, mũi tên LÊN/XUỐNG,
    /// số bậc, cao độ chiếu nghỉ và sàn đến.</summary>
    public sealed partial class HinhThang
    {
        public const string Lop = "KT-THANG", LopKhuat = "KT-THANG-KHUAT", LopLanCan = "KT-THANG-LANCAN", LopMuiTen = "KT-THANG-MUITEN", LopChu = "KT-THANG-CHU";

        private readonly ToBanVe _to;
        private readonly Func<Diem2, Diem> _m;
        private readonly double _s;
        private readonly List<Hop> _daDat;
        /// <summary>Số mm giấy ứng với 1 mm thật.</summary>
        private readonly double _giayMoiMm;

        /// <param name="map">Đổi toạ độ mặt bằng (mm thật) sang toạ độ mô hình của tờ.</param>
        /// <param name="s">Mẫu số tỷ lệ của tờ (đổi mm giấy sang đơn vị mô hình cho cỡ chữ).</param>
        /// <param name="daDat">Hộp chữ đã đặt trên tờ, để chữ của thang tránh và được thêm vào.</param>
        public HinhThang(ToBanVe to, Func<Diem2, Diem> map, double s, List<Hop> daDat, Func<double, double>? co = null)
        {
            _to = to; _m = map; _s = s; _daDat = daDat; _co = co ?? (mm => mm);
            _giayMoiMm = (map(new Diem2(1000, 0)) - map(new Diem2(0, 0))).DoDai / 1000 / s;
        }

        private readonly Func<double, double> _co;

        private static string CaoDo(double mm) => Math.Abs(mm) < 0.5 ? "±0.000" : (mm / 1000).ToString("+0.000;-0.000", CultureInfo.InvariantCulture);
        private void Duong(string lop, Diem2 a, Diem2 b) => _to.Them(new DuongThang(lop, _m(a), _m(b)));
        private void DaTuyen(string lop, IEnumerable<Diem2> d, bool kin) => _to.Them(new DaTuyen(lop, d.Select(_m), kin));

        /// <summary>Đặt chữ: thử các vị trí lần lượt, chọn chỗ đầu tiên không đè chữ đã đặt. Trả về false nếu không đặt được.</summary>
        public bool DatChu(string nd, IEnumerable<Diem2> thu, double caoGiay, double goc = 0, string kieu = "NX_CHU", CanLe canLe = CanLe.Giua, bool batBuoc = false, IReadOnlyList<Hop>? trong = null)
        {
            Chu? dau = null;
            foreach (var p in thu)
            {
                var c = new Chu { Lop = LopChu, NoiDung = nd, ViTri = _m(p), ChieuCao = _co(caoGiay) * _s, CanLe = canLe, Goc = goc, KieuChu = kieu };
                dau ??= c;
                var h = DoDacChu.HopBao(c);
                if (trong != null && !trong.Any(o => h.XMin >= o.XMin && h.XMax <= o.XMax && h.YMin >= o.YMin && h.YMax <= o.YMax)) continue;
                if (_daDat.Any(o => o.Cat(h.No(0.4 * _s))) || _netTranh.Any(d => h.No(0.4 * _s).CatDoan(d.A, d.B))) continue;
                _to.Them(c); _daDat.Add(h); return true;
            }
            if (batBuoc && dau != null) { _to.Them(dau); _daDat.Add(DoDacChu.HopBao(dau)); return true; }
            return false;
        }

        /// <summary>Đường đi và lan can trên hình phóng to: chữ mã thang, cao độ không đè lên.</summary>
        private readonly List<(Diem A, Diem B)> _netTranh = new();
        private void Tranh(IReadOnlyList<Diem2> d) { for (int i = 0; i + 1 < d.Count; i++) _netTranh.Add((_m(d[i]), _m(d[i + 1]))); }

        /// <summary>Góc chữ đọc được (0 hoặc 90°) theo hướng véc tơ.</summary>
        private static double GocDoc(Diem2 huong) => Math.Abs(huong.X) >= Math.Abs(huong.Y) ? 0 : 90;

        /// <param name="tangChan">true: mặt bằng tầng chân thang (cắt ở <paramref name="caoCat"/> trên chân thang, phần trên nét đứt, mũi tên LÊN).
        /// false: mặt bằng sàn trên (thấy toàn bộ thang từ trên xuống, mũi tên XUỐNG).</param>
        public void MatBang(CauThangDinhVi ct, bool tangChan, double caoCat, bool soBac = true, bool ghiCaoDo = true, string? ghiChuMa = null)
        {
            double zCat = ct.ZChan + caoCat;
            bool daCat = false;
            int dem = 0;
            bool chuSo = soBac && ct.B * _giayMoiMm >= 3.0;
            // Bậc trên giấy hẹp hơn chữ: ghi cách bậc, luôn có số của bậc đầu.
            int cachSo = Math.Max(1, (int)Math.Ceiling((Math.Max(_co(1.8), Math.Min(2.0, ct.B * _giayMoiMm * 0.45)) + 1.0) / Math.Max(0.1, ct.B * _giayMoiMm)));
            double chSo = Math.Max(_co(1.8), Math.Min(2.0, ct.B * _giayMoiMm * 0.45));

            // Thang gấp khúc nhiều đợt: các vế chồng nhau trên mặt bằng. Tầng chân chỉ vẽ vế thấp nhất ở mỗi chỗ; sàn trên chỉ vẽ vế cao nhất.
            static (double X0, double Y0, double X1, double Y1) HopVe(VeThangDinhVi v) => (v.Bien.Min(p => p.X), v.Bien.Min(p => p.Y), v.Bien.Max(p => p.X), v.Bien.Max(p => p.Y));
            bool Chong(VeThangDinhVi a, VeThangDinhVi b2) { var x = HopVe(a); var y = HopVe(b2); return Math.Min(x.X1, y.X1) - Math.Max(x.X0, y.X0) > 50 && Math.Min(x.Y1, y.Y1) - Math.Max(x.Y0, y.Y0) > 50; }
            var biChe = ct.Ve.Select((v, j) => !v.Xoan && (tangChan ? ct.Ve.Take(j).Any(u => !u.Xoan && Chong(u, v)) : ct.Ve.Skip(j + 1).Any(u => !u.Xoan && Chong(u, v)))).ToList();
            int jv = -1;
            foreach (var v in ct.Ve)
            {
                jv++;
                if (biChe[jv]) { dem += v.SoBac; continue; }
                // Bậc thấy (dưới mặt phẳng cắt) vẽ nét liền; trên mặt cắt nét đứt (mặt bằng tầng chân).
                for (int i = 0; i < v.SoBac; i++)
                {
                    dem++;
                    double zDuoi = v.Z0 + i * ct.H;
                    bool khuat = tangChan && zDuoi + ct.H > zCat + 1e-6;
                    var (a, b) = v.CoBac[i];
                    Duong(khuat ? LopKhuat : Lop, a, b);
                    // Đường cắt bậc: giữa mặt bậc cuối cùng còn thấy, vạch chéo gãy khúc.
                    if (tangChan && !daCat && khuat && i > 0)
                    {
                        daCat = true;
                        var (pa, pb) = v.CoBac[i - 1];
                        VeDuongCat(pa, pb, a, b);
                    }
                    if (chuSo && i < v.SoBac - 1 && (cachSo == 1 || (dem - 1) % cachSo == 0))
                    {
                        var (c, d) = v.CoBac[i + 1];
                        var tam = (a * 0.2 + b * 0.8 + c * 0.2 + d * 0.8) * 0.5;
                        _to.Them(new Chu { Lop = LopChu, NoiDung = dem.ToString(), ViTri = _m(tam), ChieuCao = chSo * _s, CanLe = CanLe.Giua, Goc = v.Xoan ? 0 : GocDoc((b - a).DonVi) });
                        _daDat.Add(DoDacChu.HopBao((Chu)_to.ThucThe[_to.ThucThe.Count - 1]));
                    }
                }
                bool veKhuat = tangChan && v.ZBac[v.SoBac - 1] - ct.H > zCat;
                if (v.Xoan) DaTuyen(veKhuat ? LopKhuat : Lop, v.Bien, true);
                else
                {
                    // Hai mép vế (limông / mép bản thang).
                    string lop = tangChan && v.Z0 + ct.H > zCat ? LopKhuat : Lop;
                    Duong(lop, v.Bien[0], v.Bien[1]);
                    Duong(lop, v.Bien[3], v.Bien[2]);
                    if (tangChan && v.Z0 + ct.H <= zCat && v.Z1 > zCat)
                    {
                        // Vế bị cắt: mép vế liền đến đường cắt, phần còn lại nét đứt (đã vẽ bằng cổ bậc khuất).
                    }
                }
            }
            if (tangChan && !daCat && ct.Ve.Count > 0 && ct.Ve[0].Z1 > zCat)
            {
                var v = ct.Ve[0];
                var (a, b) = v.CoBac[0];
                VeDuongCat(a, b, a + (v.HuongLen * ct.B), b + (v.HuongLen * ct.B));
            }

            // Chiếu nghỉ, sàn đến.
            foreach (var c in ct.ChieuNghi)
            {
                bool khuat = tangChan && c.Z > zCat;
                if (c.LaChieuToi && ct.TrongVanPhong) continue; // sàn tầng trên là sàn văn phòng
                DaTuyen(khuat ? LopKhuat : Lop, c.Bien, true);
            }

            bool rongRai = ct.RongVe * _giayMoiMm > 13 && !ct.Ve.Any(v => v.Xoan); // hình phóng to đủ chỗ để chữ né nét
            // Lan can.
            foreach (var lc in ct.LanCan)
            {
                if (lc.ChiTangTren && tangChan) continue;
                string lop = tangChan ? LopKhuat : LopLanCan;
                DaTuyen(lop, lc.Diem, false);
            }

            // Cánh cửa buồng thang quét vào chiếu tới: chữ né cung quét.
            if (rongRai) foreach (var q in _to.ThucThe.OfType<CungTron>())
            {
                double g0 = q.GocDau * Math.PI / 180, dg = ((q.GocCuoi - q.GocDau + 360) % 360) * Math.PI / 180;
                Diem Tai(int i) => new Diem(q.Tam.X + q.BanKinh * Math.Cos(g0 + dg * i / 8), q.Tam.Y + q.BanKinh * Math.Sin(g0 + dg * i / 8));
                for (int i = 0; i < 8; i++) _netTranh.Add((Tai(i), Tai(i + 1)));
                foreach (int i in new[] { 0, 8 }) _netTranh.Add((q.Tam, Tai(i))); // cánh cửa
            }
            // Mũi tên đường đi.
            var duong = DuongDi(ct);
            if (duong.Count >= 2)
            {
                if (!tangChan) duong.Reverse();
                DaTuyen(LopMuiTen, duong, false);
                if (rongRai) Tranh(duong);
                var cuoi = duong[duong.Count - 1]; var truoc = duong[duong.Count - 2];
                var u = (cuoi - truoc).DonVi; var n = u.Xoay90;
                double r = 1.0 / _giayMoiMm;
                double dai = 3.0 / _giayMoiMm;
                _to.Them(new ToMau(LopMuiTen, new[] { _m(cuoi), _m(cuoi - u * dai + n * r), _m(cuoi - u * dai - n * r) }, MauToMau.Dac));
                var dau = duong[0];
                _to.Them(new DuongTron(LopMuiTen, _m(dau), 0.8 * _s));
                // Giữ chỗ đầu mũi tên và vòng tròn chân thang để chữ không đè lên.
                _daDat.Add(Hop.BaoQuanh(new[] { _m(cuoi), _m(cuoi - u * dai + n * r), _m(cuoi - u * dai - n * r) }));
                var md = _m(dau);
                _daDat.Add(new Hop(md.X - 0.8 * _s, md.Y - 0.8 * _s, md.X + 0.8 * _s, md.Y + 0.8 * _s));
                // Chữ LÊN / XUỐNG cạnh điểm đầu, lệch về phía trước chân thang.
                var u0 = (duong[1] - duong[0]).DonVi;
                double kc = 3.2 / _giayMoiMm;
                string nhan = tangChan ? "LÊN" : "XUỐNG";
                double goc = GocDoc(u0);
                if (rongRai)
                {
                    // Hình phóng to: chữ đứng hẳn trước cổ bậc đầu, không đè nét bậc.
                    double xa = (DoDacChu.ChieuRong(nhan, _co(2.2), dam: true) / 2 + 1.8) / _giayMoiMm, ngangV = 3.0 / _giayMoiMm;
                    if (DatChu(nhan, new[] { dau - u0 * xa, dau - u0 * xa + u0.Xoay90 * ngangV, dau - u0 * xa - u0.Xoay90 * ngangV, dau - u0 * xa + u0.Xoay90 * ngangV * 2, dau - u0 * xa - u0.Xoay90 * ngangV * 2, dau - u0 * xa + u0.Xoay90 * ngangV * 3.7, dau - u0 * xa - u0.Xoay90 * ngangV * 3.7 }, 2.2, goc, "NX_TIEUDE")) nhan = "";
                }
                if (nhan.Length > 0) DatChu(nhan, new[] { dau - u0 * kc, dau - u0 * kc * 1.6, dau + u0.Xoay90 * kc, dau - u0.Xoay90 * kc, dau + u0 * kc, dau - u0 * kc * 1.8 + u0.Xoay90 * kc, dau - u0 * kc * 1.8 - u0.Xoay90 * kc, dau - u0 * kc * 1.2 + u0.Xoay90 * kc * 1.8, dau - u0 * kc * 1.2 - u0.Xoay90 * kc * 1.8, dau + u0 * kc + u0.Xoay90 * kc * 1.2 }, 2.2, goc, "NX_TIEUDE", batBuoc: _co(2.0) == 2.0 || _s <= 180); // khổ nhỏ, hình thu quá 1:300: chật thì để ở tờ chi tiết thang
            }

            if (rongRai) foreach (var v in ct.Ve) foreach (var (a, b) in v.CoBac) _netTranh.Add((_m(a), _m(b)));
            // Mã thang, số bậc, cao độ.
            var hop = ct.HopBao;
            var tamThang = new Diem2((hop.X0 + hop.X1) / 2, (hop.Y0 + hop.Y1) / 2);
            bool nho = ct.B * _giayMoiMm < 2.0; // tỷ lệ nhỏ (1:200): chỉ ghi mã thang, không ghi cao độ
            string ma = ghiChuMa ?? (nho ? ct.Ma : $"THANG {ct.Ma} ({ct.SoBac} BẬC)");
            if (nho) ghiCaoDo = false;
            var cnGiua = ct.ChieuNghi.FirstOrDefault(c => !c.LaChieuToi);
            var thuMa = new List<Diem2>();
            // Hình phóng to: mã thang ở chiếu tới hoặc chiếu nghỉ, phía ngoài đường đi.
            if (rongRai) foreach (var ctoi in ct.ChieuNghi.OrderBy(c => c.LaChieuToi ? 0 : 1))
            {
                double cx = ctoi.Bien.Average(p => p.X), cy = ctoi.Bien.Average(p => p.Y), hy = (ctoi.Bien.Max(p => p.Y) - ctoi.Bien.Min(p => p.Y)) / 2, hx = (ctoi.Bien.Max(p => p.X) - ctoi.Bien.Min(p => p.X)) / 2;
                var tai = new List<Diem2>();
                foreach (var k in new[] { 0.8, -0.8, 0.75, -0.75, 0.7, -0.7, 0.65, -0.65 }) tai.Add(new Diem2(cx, cy + k * hy));
                foreach (var k in new[] { 0.5, -0.5 }) tai.Add(new Diem2(cx + k * hx, cy));
                thuMa.AddRange(tai);
            }
            if (ct.SDauVao > 2.5 / _giayMoiMm && ct.Ve.Count > 0 && !ct.Ve[0].Xoan)
            {
                var v0 = ct.Ve[0];
                thuMa.Add(ct.P(ct.SDauVao / 2, (v0.T0 + v0.T1) / 2));
                thuMa.Add(ct.P(ct.SDauVao / 2, v0.T1 + ct.Gieng / 2));
            }
            if (cnGiua != null) thuMa.Add(new Diem2(cnGiua.Bien.Average(p => p.X), cnGiua.Bien.Average(p => p.Y)));
            double ra = 4.5 / _giayMoiMm;
            thuMa.AddRange(new[] { tamThang, new Diem2(hop.X0 - ra, tamThang.Y), new Diem2(hop.X1 + ra, tamThang.Y), new Diem2(tamThang.X, hop.Y0 - ra), new Diem2(tamThang.X, hop.Y1 + ra) });
            for (int k = 2; k <= 4; k++) thuMa.AddRange(new[] { new Diem2(tamThang.X, hop.Y1 + k * ra), new Diem2(tamThang.X, hop.Y0 - k * ra) });
            var oCn = ct.ChieuNghi.Where(c => !(c.LaChieuToi && ct.TrongVanPhong)).ToDictionary(c => c, c => Hop.BaoQuanh(c.Bien.Select(_m)).No(-0.6 * _s));
            // Lưới chỗ đặt trong một chiếu nghỉ, gần tâm trước.
            IEnumerable<Diem2> Luoi(IEnumerable<Diem2> bien)
            {
                var l = bien.ToList(); double x0 = l.Min(p => p.X), x1 = l.Max(p => p.X), y0 = l.Min(p => p.Y), y1 = l.Max(p => p.Y);
                return from i in Enumerable.Range(1, 19) from j in Enumerable.Range(1, 19)
                       orderby Math.Abs(j - 10) + 0.5 * Math.Abs(i - 10)
                       select new Diem2(x0 + (x1 - x0) * i / 20, y0 + (y1 - y0) * j / 20);
            }
            bool daGhiMa = rongRai && oCn.Any(k => DatChu(ma, Luoi(k.Key.Bien), 2.0, 0, "NX_TIEUDE", trong: new[] { k.Value }));
            if (!daGhiMa) DatChu(ma, thuMa, 2.0, 0, "NX_TIEUDE", batBuoc: true);
            if (ghiCaoDo)
            {
                foreach (var c in ct.ChieuNghi)
                {
                    if (c.LaChieuToi && ct.TrongVanPhong) continue;
                    var tam = new Diem2(c.Bien.Average(p => p.X), c.Bien.Average(p => p.Y));
                    string nd = (c.LaChieuToi ? "SÀN " : "CN ") + CaoDo(c.Z);
                    if (rongRai && DatChu(nd, Luoi(c.Bien), 1.8, trong: new[] { oCn[c] })) continue;
                    if (rongRai && DatChu(CaoDo(c.Z), Luoi(c.Bien), 1.8, trong: new[] { oCn[c] })) continue; // chật: chỉ ghi số
                    double d = 2.8 / _giayMoiMm;
                    var cho = new[] { tam + new Diem2(0, -d), tam + new Diem2(0, d), tam, tam + new Diem2(0, -2 * d), tam + new Diem2(0, 2 * d) }.ToList();
                    // Chiếu nghỉ hẹp trên giấy: chữ nằm phía ngoài đường đi, không tràn qua tường.
                    double nuaX = (c.Bien.Max(p => p.X) - c.Bien.Min(p => p.X)) / 2 * _giayMoiMm, nuaY = (c.Bien.Max(p => p.Y) - c.Bien.Min(p => p.Y)) / 2;
                    if (rongRai && nuaX < 16) foreach (var k in new[] { 0.7, -0.7, 0.82, -0.82, 0.62, -0.62 }) cho.Add(tam + new Diem2(0, k * nuaY));
                    if (rongRai) foreach (var x in new[] { 8.0, -8.0, 11.0, -11.0 }) foreach (var y in new[] { 0.0, d, -d, 2 * d, -2 * d }) cho.Add(tam + new Diem2(x / _giayMoiMm, y));
                    DatChu(nd, cho, 1.8, batBuoc: rongRai);
                }
            }
        }

        private void VeDuongCat(Diem2 pa, Diem2 pb, Diem2 qa, Diem2 qb)
        {
            // Đường gãy khúc chéo qua mặt bậc giữa hai cổ bậc.
            var a = pa * 0.75 + qa * 0.25; var b = pb * 0.25 + qb * 0.75;
            var m = (a + b) * 0.5;
            var u = (b - a).DonVi; var n = u.Xoay90;
            double z = 1.2 / _giayMoiMm;
            var p1 = m - u * z * 0.6 + n * z; var p2 = m + u * z * 0.6 - n * z;
            double vuot = 1.5 / _giayMoiMm;
            DaTuyen("KT-THANG-CAT", new[] { a - u * vuot, m - u * z * 0.6, p1, p2, m + u * z * 0.6, b + u * vuot }, false);
        }

        /// <summary>Đường đi giữa vế: từ cổ bậc đầu qua các chiếu nghỉ đến cổ bậc cuối.</summary>
        public static List<Diem2> DuongDi(CauThangDinhVi ct)
        {
            var kq = new List<Diem2>();
            if (ct.Ve.Count == 0) return kq;
            if (ct.Ve[0].Xoan)
            {
                var v = ct.Ve[0];
                foreach (var (a, b) in v.CoBac) kq.Add((a + b) * 0.5);
                return kq;
            }
            for (int i = 0; i < ct.Ve.Count; i++)
            {
                var v = ct.Ve[i];
                var dau = (v.CoBac[0].A + v.CoBac[0].B) * 0.5;
                var cuoi = (v.CoBac[v.SoBac - 1].A + v.CoBac[v.SoBac - 1].B) * 0.5;
                if (i > 0)
                {
                    var tr = ct.Ve[i - 1];
                    var trCuoi = (tr.CoBac[tr.SoBac - 1].A + tr.CoBac[tr.SoBac - 1].B) * 0.5;
                    // Góc chiếu nghỉ: giao đường đi vế trước (kéo dài) với đường đi vế sau (kéo dài ngược).
                    var cn = ct.ChieuNghi.Where(c => !c.LaChieuToi).OrderBy(c => (new Diem2(c.Bien.Average(p => p.X), c.Bien.Average(p => p.Y)) - trCuoi).DoDai).FirstOrDefault();
                    if (cn != null)
                    {
                        var tam = new Diem2(cn.Bien.Average(p => p.X), cn.Bien.Average(p => p.Y));
                        var p1 = trCuoi + tr.HuongLen * (tam - trCuoi).Nhan(tr.HuongLen);
                        var p2 = dau - v.HuongLen * (dau - tam).Nhan(v.HuongLen);
                        if ((p1 - trCuoi).DoDai > 1) kq.Add(p1);
                        if ((p2 - p1).DoDai > 1) kq.Add(p2);
                    }
                }
                kq.Add(dau);
                kq.Add(cuoi);
            }
            // Bỏ điểm trùng / thẳng hàng.
            var gon = new List<Diem2>();
            foreach (var p in kq)
            {
                if (gon.Count > 0 && (p - gon[gon.Count - 1]).DoDai < 1) continue;
                if (gon.Count >= 2)
                {
                    var a = gon[gon.Count - 2]; var b = gon[gon.Count - 1];
                    var x = (b - a).DonVi; var y = (p - b).DonVi;
                    if (Math.Abs(x.X * y.Y - x.Y * y.X) < 1e-6 && x.Nhan(y) > 0) { gon[gon.Count - 1] = p; continue; }
                }
                gon.Add(p);
            }
            return gon;
        }
    }
}
