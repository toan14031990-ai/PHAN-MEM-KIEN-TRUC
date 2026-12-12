using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.QuyTac
{
    /// <summary>Tính bậc thang: số bậc, chia bậc đều, bề rộng mặt bậc theo 2h + b, độ dốc. Các hàm thuần, có test đơn vị.</summary>
    public static class TinhBacThang
    {
        /// <summary>Chọn số cổ bậc n để h = H / n nằm trong [hMin, hMax] và gần h mục tiêu nhất.
        /// Không có n nào thoả thì lấy n gần nhất (h vượt giới hạn sẽ bị cảnh báo ở bước kiểm tra).</summary>
        public static int ChonSoBac(double chieuCao, GioiHanThang g, double? hMuon = null, bool uuTienChan = false)
        {
            if (chieuCao <= 0) return 0;
            double muc = hMuon ?? g.HMucTieu;
            int nMin = Math.Max(1, (int)Math.Ceiling(chieuCao / g.HMax - 1e-9));
            int nMax = Math.Max(nMin, (int)Math.Floor(chieuCao / g.HMin + 1e-9));
            // Thang 2 vế: ưu tiên số bậc chẵn để hai vế bằng nhau (nếu trong khoảng cho phép có số chẵn).
            bool chiChan = uuTienChan && Enumerable.Range(nMin, nMax - nMin + 1).Any(n => n % 2 == 0 && chieuCao / n >= g.HMin - 1e-9 && chieuCao / n <= g.HMax + 1e-9);
            int tot = nMin; double sai = double.MaxValue;
            for (int n = nMin; n <= nMax; n++)
            {
                if (chiChan && n % 2 == 1) continue;
                double d = Math.Abs(chieuCao / n - muc);
                if (d < sai - 1e-9) { sai = d; tot = n; }
            }
            if (hMuon is double hm) tot = Math.Max(1, (int)Math.Round(chieuCao / hm));
            return tot;
        }

        /// <summary>Chia đều: chiều cao mỗi bậc = H / n (không làm tròn, để tổng khớp đúng chiều cao tầng).</summary>
        public static double ChieuCaoBac(double chieuCao, int soBac) => soBac <= 0 ? 0 : chieuCao / soBac;

        /// <summary>Cao độ mặt bậc thứ i (i = 1…n) khi chia đều chiều cao từ z0 đến z0 + H. Bậc n trùng mặt sàn đến.</summary>
        public static List<double> CaoDoBac(double z0, double chieuCao, int soBac) =>
            Enumerable.Range(1, soBac).Select(i => i == soBac ? z0 + chieuCao : z0 + chieuCao * i / soBac).ToList();

        /// <summary>Bề rộng mặt bậc theo 2h + b = mục tiêu, làm tròn 10 mm, kẹp trong [bMin, bMax].
        /// Thang dốc đứng (không kiểm tra 2h + b): b theo góc dốc giữa khoảng cho phép.</summary>
        public static double ChonRongMatBac(double h, GioiHanThang g)
        {
            double b;
            if (g.TongMax > 0) b = (g.TongMucTieu > 0 ? g.TongMucTieu : (g.TongMin + g.TongMax) / 2) - 2 * h;
            else b = h / Math.Tan((g.GocMin + g.GocMax) / 2 * Math.PI / 180);
            b = Math.Round(b / 10) * 10;
            return Math.Max(g.BMin, Math.Min(g.BMax, b));
        }

        public static double Tong2hb(double h, double b) => 2 * h + b;

        public static bool Dat2hb(double h, double b, GioiHanThang g) => g.TongMax <= 0 || (Tong2hb(h, b) >= g.TongMin - 1e-6 && Tong2hb(h, b) <= g.TongMax + 1e-6);

        /// <summary>Góc dốc vế thang, độ.</summary>
        public static double GocDoc(double h, double b) => Math.Atan2(h, b) * 180 / Math.PI;

        /// <summary>Chia n cổ bậc cho k vế gần đều nhau, vế đầu nhận phần dư.</summary>
        public static List<int> ChiaVe(int n, int k)
        {
            var ds = new List<int>();
            if (k <= 0) return ds;
            int co = n / k, du = n % k;
            for (int i = 0; i < k; i++) ds.Add(co + (i < du ? 1 : 0));
            return ds;
        }

        /// <summary>Số vế ít nhất của thang thẳng để mỗi vế không quá <paramref name="soBacMax"/> bậc và không cao quá <paramref name="caoMax"/>.</summary>
        public static int SoVeToiThieu(int n, double h, int soBacMax, double caoMax)
        {
            int max = soBacMax;
            if (caoMax > 0 && h > 0) max = Math.Min(max, Math.Max(1, (int)Math.Floor(caoMax / h + 1e-9)));
            return Math.Max(1, (int)Math.Ceiling(n / (double)Math.Max(1, max)));
        }
    }

    /// <summary>Một vế thang đã định vị. Thẳng: theo hệ cục bộ của thang (s dọc, t ngang). Xoắn: các bậc hình quạt.</summary>
    public sealed class VeThangDinhVi
    {
        public int SoBac { get; set; }
        /// <summary>Cao độ chân vế.</summary>
        public double Z0 { get; set; }
        /// <summary>Cổ bậc i (0…SoBac−1) trên mặt bằng: đường thẳng qua mép bậc. Cổ cuối cùng nằm ở mép chiếu nghỉ / sàn đến.</summary>
        public List<(Diem2 A, Diem2 B)> CoBac { get; set; } = new();
        /// <summary>Cao độ mặt bậc ngay sau cổ bậc i (i = 0…SoBac−1).</summary>
        public List<double> ZBac { get; set; } = new();
        public List<Diem2> Bien { get; set; } = new();
        /// <summary>Hướng đi lên (thẳng) và phạm vi cục bộ: s từ S0 (cổ đầu) đến S1 (cổ cuối), t từ T0 đến T1; Doc = vế chạy theo s (ngược lại theo t).</summary>
        public Diem2 HuongLen { get; set; }
        public bool TheoS { get; set; } = true;
        public double S0 { get; set; }
        public double S1 { get; set; }
        public double T0 { get; set; }
        public double T1 { get; set; }
        public bool Xoan { get; set; }
        public double Z1 => ZBac.Count > 0 ? ZBac[ZBac.Count - 1] : Z0;
        /// <summary>Chiều dài mặt bằng của vế (tổng bề rộng mặt bậc).</summary>
        public double ChieuDaiMatBang { get; set; }
    }

    public sealed class ChieuNghiDinhVi
    {
        public List<Diem2> Bien { get; set; } = new();
        public double Z { get; set; }
        /// <summary>Sàn đến ở đầu trên thang (chiếu tới) hoặc sàn tầng.</summary>
        public bool LaChieuToi { get; set; }
        /// <summary>Phạm vi cục bộ (s, t) khi là hình chữ nhật.</summary>
        public double S0 { get; set; }
        public double S1 { get; set; }
        public double T0 { get; set; }
        public double T1 { get; set; }
        public double Day { get; set; }
    }

    /// <summary>Một đường lan can trên mặt bằng. ChiTangTren: chỉ có ở sàn trên (lan can mép lỗ sàn), không vẽ trên mặt bằng tầng chân thang.</summary>
    public sealed class LanCanDuong
    {
        public List<Diem2> Diem { get; set; } = new();
        public bool ChiTangTren { get; set; }
    }

    /// <summary>Kết quả một mục kiểm tra, in trong bảng kiểm tra của tờ chi tiết.</summary>
    public sealed record KiemTraThang(string Ten, string GiaTri, string GioiHan, bool Dat);

    /// <summary>Một cầu thang (một đợt từ sàn dưới lên sàn trên) đã định vị, chia bậc và kiểm tra. Mặt bằng các tầng, tờ chi tiết,
    /// mặt cắt và khối lượng sau này đều đọc từ đây.</summary>
    public sealed class CauThangDinhVi
    {
        public string Ma { get; set; } = "";
        public LoaiCauThang Loai { get; set; }
        public VatLieuCauThang VatLieu { get; set; }
        public string MoTa { get; set; } = "";
        public string NhomGioiHan { get; set; } = "";
        /// <summary>Đường dẫn ô khai báo (kienTruc.cauThang[i]) hoặc "khoiVanPhong (tự bố trí)".</summary>
        public string Nguon { get; set; } = "";
        public bool TrongVanPhong { get; set; }
        /// <summary>Tầng chân thang (văn phòng) hoặc 1 với thang trong xưởng.</summary>
        public int TangChan { get; set; } = 1;
        /// <summary>Chỉ số ô thang văn phòng (trong MoHinhKienTruc.OThang) khi TrongVanPhong.</summary>
        public int OThang { get; set; }
        public int TangDinh { get; set; } = 2;
        public double ZChan { get; set; }
        public double ZDinh { get; set; }
        public double ChieuCao => ZDinh - ZChan;
        public int SoBac { get; set; }
        public double H { get; set; }
        public double B { get; set; }
        public double RongVe { get; set; }
        public double Gieng { get; set; }
        public double SauChieuNghi { get; set; }
        public double DoDoc => TinhBacThang.GocDoc(H, B);
        public double Tong2hb => TinhBacThang.Tong2hb(H, B);

        /// <summary>Hệ cục bộ: P(s, t) = Goc + U·s + V·t. U: hướng đi lên vế đầu; V: phía các vế sau.</summary>
        public Diem2 Goc { get; set; }
        public Diem2 U { get; set; } = new(1, 0);
        public Diem2 V { get; set; } = new(0, 1);
        public Diem2 P(double s, double t) => Goc + U * s + V * t;
        /// <summary>Thang xoắn: tâm, bán kính trong/ngoài, góc đầu (độ), chiều quay (+1 ngược kim đồng hồ).</summary>
        public Diem2 Tam { get; set; }
        public double R0 { get; set; }
        public double R1 { get; set; }
        public double GocDau { get; set; }
        public int ChieuXoan { get; set; } = 1;
        public double GocMoiBac { get; set; }

        public List<VeThangDinhVi> Ve { get; set; } = new();
        public List<ChieuNghiDinhVi> ChieuNghi { get; set; } = new();
        /// <summary>Sàn dưới (vùng đứng trước bậc đầu) và sàn trên (vùng đến) theo hệ cục bộ, cho mặt cắt.</summary>
        public double SDauVao { get; set; }
        /// <summary>Đường lan can trên mặt bằng (mỗi đường là một polyline), toạ độ mô hình.</summary>
        public List<LanCanDuong> LanCan { get; set; } = new();
        public KieuLanCan KieuLanCan { get; set; }
        public double CaoLanCan { get; set; }
        public double KhoangCachThanh { get; set; }
        public double CoThanh { get; set; }
        public double KheHoLanCan => KhoangCachThanh - CoThanh;
        public string VatLieuLanCan { get; set; } = "";
        public string TayVin { get; set; } = "";

        // Kết cấu (sơ bộ hoặc người dùng nhập)
        public double DayBanThang { get; set; }
        public TietDien DamChieuNghi { get; set; } = new();
        public TietDien Limong { get; set; } = new();
        public TietDien CotChong { get; set; } = new();
        public double DaySan { get; set; }
        public double DayBacThep { get; set; }
        public string NguonTietDien { get; set; } = "";

        public double ThongThuyNhoNhat { get; set; } = double.PositiveInfinity;
        public List<KiemTraThang> KiemTra { get; set; } = new();
        public bool DatTatCa => KiemTra.All(k => k.Dat);

        /// <summary>Hộp bao mặt bằng (mm).</summary>
        public (double X0, double Y0, double X1, double Y1) HopBao
        {
            get
            {
                var ds = Ve.SelectMany(v => v.Bien).Concat(ChieuNghi.SelectMany(c => c.Bien)).ToList();
                if (ds.Count == 0) return (Goc.X, Goc.Y, Goc.X, Goc.Y);
                return (ds.Min(p => p.X), ds.Min(p => p.Y), ds.Max(p => p.X), ds.Max(p => p.Y));
            }
        }

        /// <summary>Danh sách mọi bậc (cổ bậc, cao độ mặt bậc), đánh số liên tục 1…n từ chân thang.</summary>
        public IEnumerable<(int So, VeThangDinhVi Ve, int ChiSo, double Z)> CacBac()
        {
            int so = 0;
            foreach (var v in Ve)
                for (int i = 0; i < v.SoBac; i++) yield return (++so, v, i, v.ZBac[i]);
        }
    }
}
