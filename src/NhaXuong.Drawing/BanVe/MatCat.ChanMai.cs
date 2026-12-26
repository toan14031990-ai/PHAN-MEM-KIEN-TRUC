using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BanVe
{
    /// <summary>Chữ ghi tường chắn mái dùng chung cho mặt cắt, mặt đứng, mặt bằng mái và tờ chi tiết (theo câu chữ của bản mẫu).</summary>
    internal static class ChuChanMai
    {
        private static string So(double v) => v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
        private static string CaoDo(double z) => (z / 1000).ToString("+0.000;-0.000;±0.000", System.Globalization.CultureInfo.InvariantCulture);
        public const string Up = "ÚP NÓC TÔN";
        public static string Tam(TuongChanMaiDinhVi c) => c.LoaiTam == LoaiTamBaoChe.Ton1Lop ? $"TÔN DÀY {So(Math.Max(0.45, c.DayTam))}" : $"{MatBangKienTruc.TenTam(c.LoaiTam).ToUpperInvariant()} {So(c.DayTam)}";
        public static string Tuong(TuongChanMaiDinhVi c) => $"TƯỜNG CHẮN MÁI: {Tam(c)}, KHUNG THÉP THEO KC";
        public static string Dinh(TuongChanMaiDinhVi c) => $"TƯỜNG CHẮN MÁI {Tam(c)}, ĐỈNH {CaoDo(c.ZDinh)}, {Up}";
        public static string Mang(MangXoiDinhVi m) => $"{m.VatLieu.ToUpperInvariant()} RỘNG {m.Rong:0}; THÀNH MÁI {m.Sau:0}, THÀNH TRONG {m.SauTuong:0}";
        public static string Ong(OngThoatNuocDinhVi o) => $"ỐNG ĐỨNG {o.VatLieu.ToUpperInvariant()} D{o.DuongKinh:0} NGOÀI NHÀ";
    }

    public sealed partial class MatCat
    {
        private TuongChanMaiDinhVi? ChanMai => Mai.ChanMai;
        private ChanMaiKc? ChanMaiThep => _m.KetCau.ChanMai;
        /// <summary>Mặt ngoài hai tường bị cắt và chiều đi vào trong nhà.</summary>
        private IEnumerable<(double S, int Vao)> MepChanMai => _tuongCat.GroupBy(w => Math.Round(w.SNgoai)).Select(g => (g.First().SNgoai, g.First().HuongTrong));

        /// <summary>Tường chắn mái: tôn úp đỉnh, xà gồ bị cắt, trụ thép nhìn thấy, đường đỉnh tường phía sau.</summary>
        private void VeChanMai()
        {
            if (ChanMai is not { } c || ChanMaiThep is not { } k) return;
            string mat = _ngang ? "DOC" : "HOI";
            var mep = MepChanMai.ToList();
            foreach (var (s0, v) in mep)
            {
                double Uc(double d) => US(s0 + v * d);
                double zMai = Mai.Zt(_ngang ? Kep(s0) : _cat);
                if (zMai >= c.ZDinh) continue; // nóc cao hơn tường chắn (người dùng nhập thấp)
                DaTuyen("KT-MAI-VIEN", c.UpDinh.Select(p => P(Uc(p.D), p.Z)).ToArray(), false);
                foreach (var z in k.XaGoDs.Where(x => x.Mat == mat && Math.Abs((_ngang ? x.Y0 : x.X0) - s0) < 1000 && (_ngang || (_cat >= x.Y0 && _cat <= x.Y1))).Select(x => x.Z0).Distinct())
                {
                    // Xà gồ chữ C đặt nằm: bụng ngang phía trên, sát mặt trong tấm.
                    double a = c.LungTam, b = c.LungTam + k.XaGo.H, t = k.XaGo.B / 2;
                    DaTuyen("KT-KETCAU", new[] { P(Uc(a), z - t), P(Uc(a), z + t), P(Uc(b), z + t), P(Uc(b), z - t) }, false);
                }
                // Trụ nhìn thấy sau mặt cắt (trên khung kế tiếp).
                var tru = k.TruDs.Where(t => t.Mat == mat && Math.Abs((_ngang ? t.Y0 : t.X0) - s0) < 2500 && PhiaSau(_ngang ? t.X0 : t.Y0)).OrderBy(t => Math.Abs((_ngang ? t.X0 : t.Y0) - _cat)).FirstOrDefault()
                          ?? k.TruDs.Where(t => _ngang && t.Mat == mat && Math.Abs(t.Y0 - s0) < 2500).OrderBy(t => Math.Abs(t.X0 - _cat)).FirstOrDefault();
                if (tru == null) continue;
                double u = US(_ngang ? tru.Y0 : tru.X0), r = c.Tru.H / 2, de = ChanMaiKc.BanDeDai(c.Tru) / 2;
                foreach (var d in new[] { -r, -r + c.Tru.Tf, r - c.Tru.Tf, r }) Duong("KT-KETCAU", P(u + d, tru.Z0), P(u + d, tru.Z1));
                Duong("KT-KETCAU", P(u - r, tru.Z1), P(u + r, tru.Z1));
                HinhChuNhat("KT-KETCAU", u - de, tru.Z0 - c.Tru.DayBanDe, u + de, tru.Z0);
                foreach (int s in new[] { -1, 1 }) DaTuyen("KT-KETCAU", new[] { P(u + s * r, tru.Z0 + 150), P(u + s * (de - 5), tru.Z0 + 20), P(u + s * (de - 5), tru.Z0) }, false);
            }
            // Mặt trong của tường chắn phía sau: đường đỉnh, ngắt ở nóc gió che phía trước.
            if (mep.Count < 2) return;
            double u0 = mep.Min(m => Math.Max(US(m.S), US(m.S + m.Vao * c.TrongTuong))), u1 = mep.Max(m => Math.Min(US(m.S), US(m.S + m.Vao * c.TrongTuong)));
            var che = Mai.CuaTroi.Where(q => q.ZDinh > c.ZDinh && (_ngang || _h * (q.YTim - _cat) > -q.Rong / 2 - q.Vuon)).Select(q => _ngang ? (US(q.YTim) - q.Rong / 2 - q.Vuon - u0, US(q.YTim) + q.Rong / 2 + q.Vuon - u0) : (Math.Min(US(q.X0), US(q.X1)) - u0, Math.Max(US(q.X0), US(q.X1)) - u0));
            foreach (var (a, b) in TuongDinhVi.CacDoanDac(u1 - u0, che)) Duong("KT-MC-THAY", P(u0 + a, c.ZDinh), P(u0 + b, c.ZDinh));
        }

        /// <summary>Hộp thu nước ngoài tường và cổ thoát xuyên tường (nét khuất).</summary>
        private void VeHopThu(OngThoatNuocDinhVi o)
        {
            if (o.HopThu is not (double z0, double z1)) return;
            double u = US(o.Y), r = TuongChanMaiDinhVi.HopRong / 2;
            HinhChuNhat("KT-ONGNUOC", u - r, z0, u + r, z1);
            int vao = o.Y < Bn / 2 ? 1 : -1;
            double a = US(o.Y), b = US(o.Mang.Y - vao * o.Mang.Rong / 2), z = o.Mang.CaoDoDay + TuongChanMaiDinhVi.CoThoatDay;
            foreach (var zz in new[] { z, z + TuongChanMaiDinhVi.CoThoatCao }) Duong("KT-CUA-KHUAT", P(a, zz), P(b, zz));
        }

        private void GhiChuChanMai()
        {
            if (ChanMai is not { } c) return;
            var mep = MepChanMai.Where(m => Mai.Zt(_ngang ? Kep(m.S) : _cat) < c.ZDinh).OrderByDescending(m => US(m.S)).ToList();
            if (mep.Count == 0) return;
            GhiChu(ChuChanMai.Up, mep.Select(m => P(US(m.S + m.Vao * c.TrongTuong / 2), c.ZDinh + 5)));
            double duoi = Mai.Zt(_ngang ? 0 : _cat);
            GhiChu(ChuChanMai.Tuong(c), mep.SelectMany(m => new[] { 0.6, 0.75, 0.45 }.Select(k => P(US(m.S + m.Vao * c.LungTam / 2), duoi + (c.ZDinh - duoi) * k))));
            if (_ngang && Mai.Ong.Where(o => o.HopThu != null).OrderByDescending(o => US(o.Y)).ToList() is { Count: > 0 } ong)
                GhiChu(ChuChanMai.Ong(ong[0]), ong.Select(o => P(US(o.Y), o.ZDauOng - 700)).Distinct());
        }
    }
}
