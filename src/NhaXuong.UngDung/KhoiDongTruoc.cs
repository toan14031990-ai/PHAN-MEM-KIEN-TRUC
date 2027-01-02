using System;
using System.Threading.Tasks;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Drawing.CauHinh;

namespace NhaXuong.UngDung
{
    /// <summary>Chạy thử một lượt dựng mô hình và hình xem trước ở luồng nền lúc nạp phần mềm. .NET dịch mã ở lần chạy đầu tiên nên
    /// lần đầu chậm hơn các lần sau nhiều lần; làm trước thì hộp thoại mở lần đầu đã nhanh. Kết quả bỏ đi, không đụng phương án của người dùng.</summary>
    public static class KhoiDongTruoc
    {
        public static Task ChayNen() => Task.Run(() =>
        {
            try { Chay(); }
            catch (Exception) { /* chỉ để làm nóng: có lỗi thì lệnh thật sẽ báo đúng chỗ */ }
        });

        /// <summary>Số hình đã dựng.</summary>
        public static int Chay()
        {
            var m = new PhuongAnNhap().KiemTra().MoHinh;
            return m == null ? 0 : XemTruoc.TaoTongHop(m, ChuanBanVe.MacDinh(), XemTruoc.TongHop).Count;
        }
    }
}
