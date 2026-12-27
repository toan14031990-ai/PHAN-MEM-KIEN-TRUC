using System;
using System.Collections.Generic;
using NhaXuong.Core.KetCau;

namespace NhaXuong.Drawing.BanVe.KetCau
{
    /// <summary>Mép trái, mép phải và tim của cột theo cao độ (Y ngang nhà), dùng chung cho mọi tờ vẽ cột.
    /// Cột vát: tiết diện chân đặt tại mặt bản đế (z0), tăng đều tới <see cref="CotKc.ZHetVat"/>; cột thường: hai mép thẳng đứng.</summary>
    public sealed class BienCotKc
    {
        private readonly double _y, _lech;
        private readonly TietDienKc _dau, _chan;
        public double Z0 { get; }
        public double ZHetVat { get; }
        public bool Vat { get; }

        public BienCotKc(CotKc c, double z0) : this(c.Cot.Y, c.TietDien, c, z0) { }

        public BienCotKc(double y, TietDienKc dau, CotKc? c, double z0)
        {
            Vat = c?.TietDienChan != null;
            (_y, _dau, _chan, _lech, Z0) = (y, dau, c?.TietDienChan ?? dau, Vat ? c!.LechChan : 0, z0);
            ZHetVat = Vat ? c!.ZHetVat : z0;
        }

        private double T(double z) => !Vat || z >= ZHetVat ? 1 : Math.Max(0, (z - Z0) / (ZHetVat - Z0));
        public double H(double z) => _chan.H + (_dau.H - _chan.H) * T(z);
        public double Tim(double z) => _y + _lech * (1 - T(z));
        public double Trai(double z) => Tim(z) - H(z) / 2;
        public double Phai(double z) => Tim(z) + H(z) / 2;

        /// <summary>Mép trái (phia = -1) hoặc phải (+1), lùi vào trong <paramref name="lui"/>, từ mặt bản đế tới z1; cột vát có thêm điểm gãy.</summary>
        public List<(double U, double V)> Mep(int phia, double z1, double lui = 0)
        {
            double U(double z) => (phia < 0 ? Trai(z) : Phai(z)) - phia * lui;
            var ds = new List<(double, double)> { (U(Z0), Z0) };
            if (Vat && ZHetVat < z1 - 1) ds.Add((U(ZHetVat), ZHetVat));
            ds.Add((U(z1), z1));
            return ds;
        }

        /// <summary>Đường bao kín từ mặt bản đế tới cao độ zTrai / zPhai ở hai mép.</summary>
        public List<(double U, double V)> Bao(double zTrai, double zPhai)
        {
            var ds = Mep(-1, zTrai);
            var phai = Mep(1, zPhai); phai.Reverse();
            ds.AddRange(phai);
            return ds;
        }
    }
}
