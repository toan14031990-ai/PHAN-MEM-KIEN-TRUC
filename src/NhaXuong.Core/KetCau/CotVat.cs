using System;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.KetCau
{
    /// <summary>Cột biên vát của khung thép một tầng: chữ I hàn, chân hẹp, đầu cao bằng tiết diện <c>ketCau.cotBien</c>.
    /// Cánh ngoài thẳng đứng; cánh trong nghiêng từ chân tới dưới nách kèo rồi thẳng đứng qua vùng liên kết kèo.</summary>
    public static class CotVat
    {
        /// <summary>Chiều cao tiết diện chân cột: tỷ lệ sơ bộ với đầu cột và trị nhỏ nhất, mm.</summary>
        public const double TyLeSoBo = 0.5, ChanNhoNhat = 200;

        /// <summary>Lý do không làm được cột vát, null nếu làm được.</summary>
        public static string? LyDoKhongDung(CongTrinh ct) =>
            ct.CauTruc.Count > 0 ? "nhà có cầu trục (vai cột cần cột không đổi tiết diện)" : ct.KhoiNha.LaNhieuTang ? "nhà nhiều tầng (dầm sàn nối vào cột)" : null;

        public static bool Chon(KhoiNha k) => k.LoaiKhung == LoaiKhung.ThepTienChe && k.KieuCotThep == KieuCotThep.Vat;
        public static bool Dung(CongTrinh ct) => Chon(ct.KhoiNha) && LyDoKhongDung(ct) == null;

        /// <summary>Câu hiện cạnh ô "Loại cột" khi đang chọn cột vát mà nhà này không dùng được; rỗng nếu dùng được.</summary>
        public static string GhiChuKhongDung(CongTrinh ct) =>
            Chon(ct.KhoiNha) && LyDoKhongDung(ct) is { } lyDo ? $"Chưa dùng được cột vát: {lyDo}. Đang vẽ và tính bằng cột THÉP I." : "";

        /// <summary>Chiều cao tiết diện chân cột (mm): số khai báo, không thì nửa đầu cột, làm tròn 50.</summary>
        public static double HChan(double hDau, double? khaiBao) =>
            Math.Min(hDau, Math.Max(ChanNhoNhat, khaiBao is > 0 ? khaiBao.Value : Math.Round(hDau * TyLeSoBo / 50) * 50));

        /// <summary>Tiết diện tính độ mảnh và độ cứng tương đương của cột vát: giữa chân và đầu cột (thiên về an toàn).</summary>
        public static TietDienKc TuongDuong(TietDienKc chan, TietDienKc dau) => TheoTyLe(chan, dau, 0.5);

        public static TietDienKc TheoTyLe(TietDienKc chan, TietDienKc dau, double t)
        {
            if (t >= 1 - 1e-9) return dau;
            var k = TietDienKc.NoiSuyI(chan, dau, Math.Max(0, t));
            k.E = dau.E; k.NguonGoc = dau.NguonGoc;
            return k;
        }

        /// <summary>"I300~600x250x6x10".</summary>
        public static string Ten(TietDienKc chan, TietDienKc dau) => $"I{chan.H:0}~{dau.Ten.TrimStart('I')}";
    }
}
