using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Trang trí mặt tiền trên mặt đứng: khung cổng, lam nhôm, dải ốp, vạch màu, logo (hình tính ở <see cref="MatTien"/>).</summary>
    public sealed partial class MatDung
    {
        private Hop H(MatTien.O o) => new(Math.Min(UOf(o.S0), UOf(o.S1)), o.Z0, Math.Max(UOf(o.S0), UOf(o.S1)), o.Z1);

        /// <summary>Hai chân và xà ngang của khung cổng.</summary>
        private IEnumerable<Hop> VienKhung()
        {
            if (_mt!.Mau == MauMatTien.VachKinh)
            {
                double z = _mt.Khung.Z1 - MatTien.VienKinhCao; var c = _mt.Chan(_mt.Ben, 0);
                yield return H(_mt.Khung with { Z0 = z }); yield return H(new MatTien.O(c.S0, c.S1, _mt.Khung.Z0, z));
                foreach (var tr in _mt.Tru) yield return H(tr);
                yield break;
            }
            if (_mt.Mau == MauMatTien.ThapGoc)
            {
                var c = _mt.Chan(_mt.Ben, 0); double z = _mt.ZDaiMai - MatTien.DaiMaiCao; var k0 = _mt.Khung;
                yield return H(new MatTien.O(c.S0, c.S1, k0.Z0, k0.Z1));
                yield return H(_mt.Ben > 0 ? new MatTien.O(k0.S0, c.S0, z, _mt.ZDaiMai) : new MatTien.O(c.S1, k0.S1, z, _mt.ZDaiMai));
                foreach (var tr in _mt.Tru) yield return H(tr);
                yield break;
            }
            if (_mt.Mau == MauMatTien.MangCheo) { var c = _mt.Chan(-_mt.Ben, 0); yield return H(_mt.Khung with { S0 = c.S0, S1 = c.S1 }); yield break; }
            bool full = _mt.Mau == MauMatTien.FullKinh; double r = full ? _mt.RongChan : MatTien.VienRong;
            var k = H(_mt.Khung); double t = k.YMax - (full ? MatTien.VienFullCao : MatTien.VienRong);
            yield return new Hop(k.XMin, k.YMin, k.XMin + r, t);
            yield return new Hop(k.XMax - r, k.YMin, k.XMax, t);
            yield return new Hop(k.XMin, t, k.XMax, k.YMax);
        }

        /// <summary>Phần tường bị trang trí che: không hatch tôn, không đặt chân ghi chú tường vào đó.</summary>
        private IEnumerable<Hop> VungMatTien() => _mt == null ? Enumerable.Empty<Hop>()
            : VienKhung().Concat(_mt.CacNen.Select(H)).Concat(_mt.LamNgang.Count > 0 ? new[] { VungLamNgang() } : Array.Empty<Hop>()).Concat(_mt.DaiOp.Select(H)).Concat(_mt.Vach.Select(H)).Concat(_mt.Logo is { } g && !_mt.LogoTrongKhung ? new[] { H(g).No(150) } : Array.Empty<Hop>());

        private Hop VungLamNgang() => H(new MatTien.O(_mt!.LamNgang.Min(l => l.S0), _mt.LamNgang.Max(l => l.S1), _mt.LamNgang.Min(l => l.Z0), _mt.LamNgang.Max(l => l.Z1))).No(60);

        /// <summary>Mẫu mảng chéo: cắt vùng vật liệu tường theo mép nghiêng của chân chéo. Phía trên tường xây cả lòng khung là nền ốp.</summary>
        private IEnumerable<Vung> ChuaChanCheo(Vung v)
        {
            if (_mt?.Mau != MauMatTien.MangCheo || v.Loai == "OP") { yield return v; yield break; }
            var k = _mt.Khung; int b = _mt.Ben;
            double Ngoai(double z) { var c = _mt.Chan(b, z); return b < 0 ? c.S0 : c.S1; }
            double Trong(double z) { var c = _mt.Chan(b, z); return b < 0 ? c.S1 : c.S0; }
            List<Diem> Cat(Func<double, double> mep, int phia) // phia: −1 giữ phía S nhỏ hơn mép
            {
                double F(Diem p) => (SOf(p.X) - mep(p.Y)) * phia;
                var kq = new List<Diem>();
                for (int i = 0; i < v.Bien.Count; i++)
                {
                    var p = v.Bien[i]; var q = v.Bien[(i + 1) % v.Bien.Count]; double fp = F(p), fq = F(q);
                    if (fp >= 0) kq.Add(p);
                    if (fp * fq < 0) { double t = fp / (fp - fq); kq.Add(P(p.X + (q.X - p.X) * t, p.Y + (q.Y - p.Y) * t)); }
                }
                return kq;
            }
            var ngoai = Cat(Ngoai, b); if (ngoai.Count > 2) yield return v with { Bien = ngoai };
            var kia = _mt.Chan(-b, 0);
            var trong = v.Loai == "XAY" ? Cat(Trong, -b) : Cat(_ => b < 0 ? kia.S1 : kia.S0, -b);
            if (trong.Count > 2) yield return v with { Bien = trong };
        }

        /// <summary>Tô đặc trừ các lỗ, mang màu vật liệu; in đen trắng thì theo màu xám của lớp.</summary>
        private void ToVungMau(string lop, IReadOnlyList<Diem> vung, IEnumerable<Hop> lo, (byte R, byte G, byte B) mau)
        {
            int dau = _to.ThucThe.Count;
            ToVung(lop, vung, lo, MauToMau.Dac, 1);
            foreach (var t in _to.ThucThe.Skip(dau).OfType<ToMau>()) t.MauRieng = mau;
        }

        /// <summary>Màu viền, khung mặt tiền: người dùng ghi, không ghi thì theo từng mẫu như mô hình 3D.</summary>
        private (byte R, byte G, byte B) MauVien => MauMatNgoai.ChiTiet(_m.CongTrinh.KienTruc?.MauVienMatTien, _mt?.Mau switch { MauMatTien.VachKinh => MauMatNgoai.VienKinh, MauMatTien.FullKinh => MauMatNgoai.KhungCua, _ => MauMatNgoai.Vien });

        private void VeMatTien()
        {
            if (_mt == null) return;
            var lo = _lo.Select(l => l.Hop).Concat(_canopy).ToList();
            if (!_mt.LaKinh)
            {
                ToNen(DaGiac.TuHop(H(_mt.Nen)), MauMatNgoai.NenKhung);
                if (_mt.MepNenCheo is var (duoi, tren))
                {
                    double s = Math.Abs(duoi.S - _mt.Nen.S0) + Math.Abs(tren.S - _mt.Nen.S0) < Math.Abs(duoi.S - _mt.Nen.S1) + Math.Abs(tren.S - _mt.Nen.S1) ? _mt.Nen.S0 : _mt.Nen.S1;
                    ToNen(new[] { P(UOf(duoi.S), duoi.Z), P(UOf(tren.S), tren.Z), P(UOf(s), tren.Z), P(UOf(s), duoi.Z) }, MauMatNgoai.NenKhung);
                }
            }
            foreach (var d in _mt.DaiOp.Select(H))
            {
                ToVungMau("KT-MD-DAI", DaGiac.TuHop(d), lo, MauMatNgoai.DaiOp);
                foreach (var z in new[] { d.YMin, d.YMax }) Duong("KT-MD-CUA-CT", P(d.XMin, z), P(d.XMax, z));
                foreach (var x in new[] { d.XMin, d.XMax }) Duong("KT-MD-CUA-CT", P(x, d.YMin), P(x, d.YMax));
            }
            if (!_mt.LaKinh) foreach (var v in _mt.Vach.Select(H)) ToNen(DaGiac.TuHop(v), MauVien);
            foreach (var v in _mt.Vach.Select(H)) HinhChuNhat("KT-MD-CUA-CT", v.XMin, v.YMin, v.XMax, v.YMax);
            var k = H(_mt.Khung);
            foreach (var l in _mt.LamCheo)
            {
                const double r2 = MatTien.LamCheoRong / 2;
                foreach (var m in DaGiac.TruLo(new[] { P(UOf(l.S0) - r2, l.Z0), P(UOf(l.S0) + r2, l.Z0), P(UOf(l.S1) + r2, l.Z1), P(UOf(l.S1) - r2, l.Z1) }, _canopy)) { ToNen(m, MauMatNgoai.Lam); DaTuyen("KT-MD-LAM", m, true); }
            }
            if (_mt.LaKinh)
            {
                foreach (var v in _mt.Vach.Select(H)) ToNen(DaGiac.TuHop(v), MauMatNgoai.Trang);
                foreach (var nen in _mt.CacNen) ToVungMau("KT-MD-DAI", DaGiac.TuHop(H(nen)), lo.Concat(_mt.Tru.Select(H)).Concat(_mt.Vach.Select(H)), MauMatNgoai.KinhOp);
                foreach (var o in _mt.Do.Select(H)) foreach (var m in DaGiac.TruLo(DaGiac.TuHop(o), _canopy)) { ToNen(m, MauMatNgoai.NapDo); DaTuyen("KT-MD-CUA-CT", m, true); }
                foreach (var tr in _mt.Tru)
                    foreach (var m in DaGiac.TruLo(DaGiac.TuHop(H(tr)), _canopy))
                    {
                        ToNen(m, MauMatNgoai.DaTru); DaTuyen("KT-MD-KHUNG", m, true); var hm = Hop.BaoQuanh(m);
                        for (double z = hm.YMin + 400; z < hm.YMax - 100; z += 400) Duong("KT-MD-LAM", P(hm.XMin, z), P(hm.XMax, z));
                    }
            }
            foreach (var l in _mt.Lam.Select(H)) ToNen(DaGiac.TuHop(l), _lo.Select(o => o.Hop).Concat(_canopy), MauMatNgoai.Lam);
            foreach (var l in _mt.Lam.Select(H))
                if (!_lo.Any(o => o.Hop.Cat(l))) HinhChuNhat("KT-MD-LAM", l.XMin, l.YMin, l.XMax, l.YMax);
                else foreach (var m in DaGiac.TruLo(DaGiac.TuHop(l), _lo.Select(o => o.Hop))) DaTuyen("KT-MD-LAM", m, true);
            foreach (var l in _mt.LamNgang.Select(H)) { ToNen(DaGiac.TuHop(l), MauMatNgoai.NapDo); HinhChuNhat("KT-MD-LAM", l.XMin, l.YMin, l.XMax, l.YMax); }
            ToNen(_mt.VienKhung().Select(p => P(UOf(p.S), p.Z)), MauVien);
            VeVienKhung();
            if (_mt.Mau == MauMatTien.ThapGoc)
            {
                // Mạch chia tấm alu trên tháp và dải mái, tính từ nền lên; mép dải mái cắt qua tháp.
                var ct = _mt.Chan(_mt.Ben, 0); double u0 = Math.Min(UOf(ct.S0), UOf(ct.S1)), u1 = Math.Max(UOf(ct.S0), UOf(ct.S1)), zd = _mt.ZDaiMai - MatTien.DaiMaiCao;
                for (double z = MatTien.MachThap; z < k.YMax - 300; z += MatTien.MachThap) if (!_canopy.Any(c => c.YMin < z && c.YMax > z && c.XMax > u0 && c.XMin < u1)) Duong("KT-MD-LAM", P(u0, z), P(u1, z));
                double x0 = _mt.Ben > 0 ? UOf(_mt.Khung.S0) : UOf(_mt.Khung.S1), x1 = _mt.Ben > 0 ? UOf(ct.S0) : UOf(ct.S1); int so = Math.Max(1, (int)Math.Round(Math.Abs(x1 - x0) / (2 * MatTien.MachThap)));
                for (int i = 1; i < so; i++) { double u = x0 + (x1 - x0) * i / so; Duong("KT-MD-LAM", P(u, zd), P(u, _mt.ZDaiMai)); }
                foreach (double z in new[] { zd, _mt.ZDaiMai }) Duong("KT-MD-KHUNG", P(u0, z), P(u1, z));
            }
            if (_mt.Mau != MauMatTien.KhungCong) { VeLogo(); return; }
            // Mạch chia tấm alu, góc khung vát chéo.
            double t = k.YMax - MatTien.VienRong, r = MatTien.VienRong;
            Duong("KT-MD-LAM", P(k.XMin, k.YMax), P(k.XMin + r, t)); Duong("KT-MD-LAM", P(k.XMax, k.YMax), P(k.XMax - r, t));
            for (double z = k.YMin + 1500; z < t - 700; z += 1500) { Duong("KT-MD-LAM", P(k.XMin, z), P(k.XMin + r, z)); Duong("KT-MD-LAM", P(k.XMax - r, z), P(k.XMax, z)); }
            int n = Math.Max(1, (int)Math.Round((k.Rong - 2 * r) / 2400));
            for (int i = 1; i < n; i++) { double u = k.XMin + r + (k.Rong - 2 * r) * i / n; Duong("KT-MD-LAM", P(u, t), P(u, k.YMax)); }
            VeLogo();
        }

        /// <summary>Đường bao khung; đoạn khuất sau mái đón thì bỏ.</summary>
        private void VeVienKhung()
        {
            var v = _mt!.VienKhung().Select(p => P(UOf(p.S), p.Z)).ToList();
            var che = _canopy.Where(h => v.Select((p, i) => h.CatDoan(p, v[(i + 1) % v.Count])).Any(q => q)).ToList();
            if (che.Count == 0) { DaTuyen("KT-MD-KHUNG", v, true); return; }
            for (int i = 0; i < v.Count; i++)
            {
                var a = v[i]; var b = v[(i + 1) % v.Count]; double dz = b.Y - a.Y, dai = Math.Abs(dz);
                Diem Tai(double z) => P(a.X + (b.X - a.X) * (z - a.Y) / dz, z);
                if (dai < 1) { Duong("KT-MD-KHUNG", a, b); continue; }
                double z0 = Math.Min(a.Y, b.Y);
                foreach (var (p, q) in Core.QuyTac.TuongDinhVi.CacDoanDac(dai, che.Where(h => h.CatDoan(a, b)).Select(h => (h.YMin - z0, h.YMax - z0)))) Duong("KT-MD-KHUNG", Tai(z0 + p), Tai(z0 + q));
            }
        }

        private void VeLogo()
        {
            if (_mt is not { Logo: { } g, HinhLogo: { } chu }) return;
            var h = H(g);
            // Chữ trên nền tối trong khung màu trắng, trên tường sáng thì theo màu viền; lỗ trong chữ trả lại màu nền.
            var nen = _mt.LogoTrongKhung ? _mt.LaKinh ? MauMatNgoai.KinhOp : MauMatNgoai.NenKhung : _tuong.Count > 0 ? MauTam(_tuong[0]) : MauMatNgoai.TamSang;
            foreach (var (vien, lo) in chu.CacManh)
            {
                ToNen(vien.Select(p => P(h.XMin + p.X * h.Cao, h.YMin + p.Y * h.Cao)), _mt.LogoTrongKhung ? MauMatNgoai.Trang : MauVien);
                foreach (var trong in lo) ToNen(trong.Select(p => P(h.XMin + p.X * h.Cao, h.YMin + p.Y * h.Cao)), nen);
                DaTuyen("KT-MD-KHUNG", vien.Select(p => P(h.XMin + p.X * h.Cao, h.YMin + p.Y * h.Cao)), true);
                foreach (var trong in lo) DaTuyen("KT-MD-KHUNG", trong.Select(p => P(h.XMin + p.X * h.Cao, h.YMin + p.Y * h.Cao)), true);
            }
        }

        /// <summary>Mảng đậm của tường dọc phối hai màu, phủ lên nền sáng.</summary>
        private void ToMauXenKe()
        {
            double z0 = Math.Max(0, _tuong.Select(w => w.CaoXay).DefaultIfEmpty(0).Max());
            foreach (var (x0, x1, dam) in TuongXenKe.Mang(_m, _kh.Truc))
            {
                double a = Math.Max(_u0Nha, Math.Min(UOf(x0), UOf(x1))), b = Math.Min(_u1Nha, Math.Max(UOf(x0), UOf(x1))), z1 = ZTuong(a);
                if (dam && b > a + 1 && z1 > z0 + 1) ToNen(DaGiac.TuHop(new Hop(a, z0, b, z1)), MauMatNgoai.Mang(_m.CongTrinh.KienTruc?.MauTuongDam, MauMatNgoai.TamDam));
            }
        }

        /// <summary>Ranh giới các mảng tấm hai màu trên mặt dọc nhà.</summary>
        private void VeXenKe()
        {
            foreach (var x in TuongXenKe.Mang(_m, _kh.Truc).Skip(1).Select(q => q.X0))
            {
                double u = UOf(x), z0 = Math.Max(0, _tuong.Max(w => w.CaoXay));
                var che = _lo.Select(l => l.Hop).Concat(_ong.Select(o => o.Hop)).Concat(_canopy).Where(h => h.XMin < u + 20 && h.XMax > u - 20).Select(h => (h.YMin - z0, h.YMax - z0));
                foreach (var (a, b) in Core.QuyTac.TuongDinhVi.CacDoanDac(Math.Max(1, ZTuong(u) - z0), che)) Duong("KT-MD-LAM", P(u, z0 + a), P(u, z0 + b));
            }
        }

        private void GhiChuXenKe()
        {
            var ds = TuongXenKe.Mang(_m, _kh.Truc);
            if (ds.Count < 2) return;
            var kt = _m.CongTrinh.KienTruc; string Ten(string? t, string md) => string.IsNullOrWhiteSpace(t) ? md : t!.Trim();
            double z = ZTuong(_u0Nha) - 350;
            GhiChu($"TẤM TƯỜNG PHỐI MÀU XEN KẼ THEO BƯỚC CỘT:\n{Ten(kt?.MauTuongDam, "ghi đậm")} / {Ten(kt?.MauTuongSang, "ghi sáng")}",
                ds.Skip(1).Select(q => P(UOf(q.X0), z)).Where(p => !_lo.Any(l => l.Hop.No(150).CatDoan(p, p)) && !_ong.Any(o => o.Hop.No(100).CatDoan(p, p))).OrderByDescending(p => p.X), ViTriGhiChu.Tren);
        }

        /// <summary>Nhà hẹp: hàng ghi chú phía trên không đủ chỗ, chuyển bớt sang bên phải.</summary>
        private ViTriGhiChu GhiBenPhai => _u1Nha - _u0Nha < 22000 ? ViTriGhiChu.Phai : ViTriGhiChu.Tren;

        private void GhiChuMatTien()
        {
            if (_mt == null) return;
            if (_mt.LaKinh)
            {
                if (_mt.Mau == MauMatTien.ThapGoc)
                {
                    var ct = _mt.Chan(_mt.Ben, 0);
                    GhiChu("Tháp góc, dải mái ngang\nkhung thép ốp alu", new[] { _mt.ZDaiMai + MatTien.ThapVuot / 2, _mt.ZDaiMai * 0.8 }.Select(z => P(UOf((ct.S0 + ct.S1) / 2), z)), GhiBenPhai);
                    GhiChu("Vách kính khung nhôm,\nkính ốp màu tối nối các ô", _mt.Do.Where(o => o.Rong < 3000).Select(H).Select(h => h.Tam).OrderByDescending(p => p.X));
                    if (_mt.LamNgang.Count > 0) GhiChu($"Lam nhôm hộp ngang {MatTien.LamRong:0}x{MatTien.LamSau:0}, cách nhau {_mt.LamNgang[1].Z0 - _mt.LamNgang[0].Z0:0}", new[] { 0.5, 0.3, 0.7 }.Select(t => H(_mt.LamNgang[_mt.LamNgang.Count - 1])).Select(h => h.Tam), GhiBenPhai);
                    return;
                }
                bool full = _mt.Mau == MauMatTien.FullKinh;
                var kv = H(_mt.Khung); double zv = kv.YMax - (full ? MatTien.VienFullCao : MatTien.VienKinhCao) / 2;
                GhiChu(full ? "Viền ốp alu quanh vách kính" : "Viền ốp alu màu nhấn", new[] { 0.12, 0.88, 0.25, 0.75 }.Select(x => P(kv.XMin + kv.Rong * x, zv)), GhiBenPhai);
                GhiChu("Vách kính khung nhôm,\nkính ốp màu tối nối các ô", _mt.Do.Where(o => o.Cao > o.Rong).Select(H).Where(h => !_canopy.Any(q => q.No(150).Cat(h))).Select(h => h.Tam).OrderByDescending(p => p.X));
                return;
            }
            var k = H(_mt.Khung); double t = k.YMax - MatTien.VienRong / 2;
            if (_mt.Mau == MauMatTien.MangCheo) GhiChu("Khung, mảng chéo ốp alu" + (_mt.LamCheo.Count > 0 ? "\nvà lam nhôm chéo" : ""), new[] { 0.3, 0.7, 0.5 }.Select(x => P(k.XMin + k.Rong * x, t)), _u1Nha - _u0Nha < 30000 ? ViTriGhiChu.Phai : ViTriGhiChu.Tren);
            else GhiChu($"Khung cổng ốp alu {MatTien.VienRong:0}x{MatTien.VienNho:0}" + (_mt.Lam.Count > 0 ? $"\nlam nhôm {MatTien.LamRong:0}x{MatTien.LamSau:0}, bước {MatTien.LamBuoc:0}" : ""),
                new[] { 0.15, 0.85, 0.3, 0.7 }.Select(x => P(k.XMin + k.Rong * x, t)), GhiBenPhai);
            // Ghi ở bên phải hình: hàng phía trên đã đủ chữ.
            if (_mt.DaiOp.Count > 0) GhiChu("Dải ốp tấm phẳng màu ghi đậm", _mt.DaiOp.Select(H).SelectMany(d => new[] { 0.06, 0.94, 0.5, 0.25, 0.75 }.Select(x => P(d.XMin + d.Rong * x, d.Tam.Y))).Where(p => !_lo.Any(l => l.Hop.No(100).CatDoan(p, p))).OrderByDescending(p => p.X));
        }
    }
}
