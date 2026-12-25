using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Drawing.BoCuc;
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
            var k = H(_mt!.Khung); double t = k.YMax - MatTien.VienRong;
            yield return new Hop(k.XMin, k.YMin, k.XMin + MatTien.VienRong, t);
            yield return new Hop(k.XMax - MatTien.VienRong, k.YMin, k.XMax, t);
            yield return new Hop(k.XMin, t, k.XMax, k.YMax);
        }

        /// <summary>Phần tường bị trang trí che: không hatch tôn, không đặt chân ghi chú tường vào đó.</summary>
        private IEnumerable<Hop> VungMatTien() => _mt == null ? Enumerable.Empty<Hop>()
            : VienKhung().Append(H(_mt.Nen)).Concat(_mt.DaiOp.Select(H)).Concat(_mt.Vach.Select(H)).Concat(_mt.Logo is { } g && !_mt.LogoTrongKhung ? new[] { H(g).No(150) } : Array.Empty<Hop>());

        private void VeMatTien()
        {
            if (_mt == null) return;
            var lo = _lo.Select(l => l.Hop).Concat(_canopy).ToList();
            foreach (var d in _mt.DaiOp.Select(H))
            {
                ToVung("KT-MD-DAI", DaGiac.TuHop(d), lo, MauToMau.Dac, 1);
                foreach (var z in new[] { d.YMin, d.YMax }) Duong("KT-MD-CUA-CT", P(d.XMin, z), P(d.XMax, z));
                foreach (var x in new[] { d.XMin, d.XMax }) Duong("KT-MD-CUA-CT", P(x, d.YMin), P(x, d.YMax));
            }
            foreach (var v in _mt.Vach.Select(H)) HinhChuNhat("KT-MD-CUA-CT", v.XMin, v.YMin, v.XMax, v.YMax);
            foreach (var l in _mt.Lam.Select(H))
                if (!_lo.Any(o => o.Hop.Cat(l))) HinhChuNhat("KT-MD-LAM", l.XMin, l.YMin, l.XMax, l.YMax);
                else foreach (var m in DaGiac.TruLo(DaGiac.TuHop(l), _lo.Select(o => o.Hop))) DaTuyen("KT-MD-LAM", m, true);
            var k = H(_mt.Khung);
            DaTuyen("KT-MD-KHUNG", _mt.VienKhung().Select(p => P(UOf(p.S), p.Z)), true);
            // Mạch chia tấm alu, góc khung vát chéo.
            double t = k.YMax - MatTien.VienRong, r = MatTien.VienRong;
            Duong("KT-MD-LAM", P(k.XMin, k.YMax), P(k.XMin + r, t)); Duong("KT-MD-LAM", P(k.XMax, k.YMax), P(k.XMax - r, t));
            for (double z = k.YMin + 1500; z < t - 700; z += 1500) { Duong("KT-MD-LAM", P(k.XMin, z), P(k.XMin + r, z)); Duong("KT-MD-LAM", P(k.XMax - r, z), P(k.XMax, z)); }
            int n = Math.Max(1, (int)Math.Round((k.Rong - 2 * r) / 2400));
            for (int i = 1; i < n; i++) { double u = k.XMin + r + (k.Rong - 2 * r) * i / n; Duong("KT-MD-LAM", P(u, t), P(u, k.YMax)); }
            if (_mt.Logo is not { } g) return;
            var h = H(g);
            foreach (var (vien, trong) in ChuLogo.Manh())
            {
                DaTuyen("KT-MD-KHUNG", vien.Select(p => P(h.XMin + p.X * h.Cao, h.YMin + p.Y * h.Cao)), true);
                if (trong != null) DaTuyen("KT-MD-KHUNG", trong.Select(p => P(h.XMin + p.X * h.Cao, h.YMin + p.Y * h.Cao)), true);
            }
        }

        /// <summary>Nhà hẹp: hàng ghi chú phía trên không đủ chỗ, chuyển bớt sang bên phải.</summary>
        private ViTriGhiChu GhiBenPhai => _u1Nha - _u0Nha < 22000 ? ViTriGhiChu.Phai : ViTriGhiChu.Tren;

        private void GhiChuMatTien()
        {
            if (_mt == null) return;
            var k = H(_mt.Khung); double t = k.YMax - MatTien.VienRong / 2;
            GhiChu($"Khung cổng ốp alu {MatTien.VienRong:0}x{MatTien.VienNho:0}" + (_mt.Lam.Count > 0 ? $"\nlam nhôm {MatTien.LamRong:0}x{MatTien.LamSau:0}, bước {MatTien.LamBuoc:0}" : ""),
                new[] { 0.15, 0.85, 0.3, 0.7 }.Select(x => P(k.XMin + k.Rong * x, t)), GhiBenPhai);
            // Ghi ở bên phải hình: hàng phía trên đã đủ chữ.
            if (_mt.DaiOp.Count > 0) GhiChu("Dải ốp tấm phẳng màu ghi đậm", _mt.DaiOp.Select(H).SelectMany(d => new[] { 0.06, 0.94, 0.5, 0.25, 0.75 }.Select(x => P(d.XMin + d.Rong * x, d.Tam.Y))).Where(p => !_lo.Any(l => l.Hop.No(100).CatDoan(p, p))).OrderByDescending(p => p.X));
        }
    }
}
