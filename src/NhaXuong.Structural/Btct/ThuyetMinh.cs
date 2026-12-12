using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace NhaXuong.Structural.Btct
{
    public enum KieuDong { TieuDe, VanBan, CongThuc, Bang, CanhBao }

    /// <summary>Một dòng của thuyết minh tính toán.</summary>
    public sealed class DongTm
    {
        public KieuDong Kieu { get; set; }
        public string Text { get; set; } = "";
        public List<string[]> Bang { get; set; } = new();
    }

    /// <summary>Một điều kiện kiểm tra: giá trị tác dụng so với giới hạn. HeSo = tác dụng / khả năng (≤ 1 là đạt).</summary>
    public sealed class MucKiemTra
    {
        public string Ten { get; set; } = "";
        public string BieuThuc { get; set; } = "";
        public double TacDung { get; set; }
        public double KhaNang { get; set; }
        public string DonVi { get; set; } = "";
        public string CanCu { get; set; } = "";
        /// <summary>true: điều kiện dạng tác dụng ≥ giới hạn (ví dụ pmin ≥ 0, khoảng hở ≥ min).</summary>
        public bool NguocChieu { get; set; }
        public double HeSo => NguocChieu ? (TacDung >= KhaNang ? 0 : 99) : KhaNang > 0 ? TacDung / KhaNang : TacDung > 0 ? 99 : 0;
        public bool Dat => NguocChieu ? TacDung >= KhaNang - 1e-9 : TacDung <= KhaNang * (1 + 1e-9);
    }

    /// <summary>Thuyết minh tính toán một cấu kiện (hoặc một nhóm cấu kiện cùng loại).</summary>
    public sealed class ThuyetMinhCk
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public string Nhom { get; set; } = "";
        public string ViTri { get; set; } = "";
        public string TietDien { get; set; } = "";
        public string CotThep { get; set; } = "";
        public string NoiLucChiPhoi { get; set; } = "";
        public List<DongTm> Dong { get; } = new();
        public List<MucKiemTra> KiemTra { get; } = new();
        public List<string> CanhBao { get; } = new();
        public double HeSoMax => KiemTra.Where(k => !k.NguocChieu).Select(k => k.HeSo).DefaultIfEmpty(0).Max();
        public bool Dat => KiemTra.All(k => k.Dat);
        public string KetLuan => Dat ? "ĐẠT" : "KHÔNG ĐẠT";

        public void TieuDe(string s) => Dong.Add(new DongTm { Kieu = KieuDong.TieuDe, Text = s });
        public void Viet(string s) => Dong.Add(new DongTm { Kieu = KieuDong.VanBan, Text = s });
        public void CT(string s) => Dong.Add(new DongTm { Kieu = KieuDong.CongThuc, Text = s });
        public void Bang(params string[][] hang) => Dong.Add(new DongTm { Kieu = KieuDong.Bang, Bang = hang.ToList() });
        public void Bang(List<string[]> hang) => Dong.Add(new DongTm { Kieu = KieuDong.Bang, Bang = hang });
        public void CB(string s) { CanhBao.Add(s); Dong.Add(new DongTm { Kieu = KieuDong.CanhBao, Text = s }); }

        public MucKiemTra Kiem(string ten, string bieuThuc, double tacDung, double khaNang, string donVi, string canCu, bool nguoc = false)
        {
            var k = new MucKiemTra { Ten = ten, BieuThuc = bieuThuc, TacDung = tacDung, KhaNang = khaNang, DonVi = donVi, CanCu = canCu, NguocChieu = nguoc };
            KiemTra.Add(k);
            return k;
        }
    }

    internal static class Dd
    {
        private static readonly CultureInfo Iv = CultureInfo.InvariantCulture;
        /// <summary>Số kiểu Việt Nam (dấu phẩy thập phân).</summary>
        public static string S(double v, string f = "0.##") => double.IsInfinity(v) ? "∞" : (Math.Round(v, 6) + 0.0).ToString(f, Iv).Replace('.', ',');
        public static string Kn(double newton, string f = "0.##") => S(newton / 1000, f);
        public static string Knm(double nmm, string f = "0.##") => S(nmm / 1e6, f);
        public static string Dat(bool d) => d ? "đạt" : "KHÔNG ĐẠT";
    }
}
