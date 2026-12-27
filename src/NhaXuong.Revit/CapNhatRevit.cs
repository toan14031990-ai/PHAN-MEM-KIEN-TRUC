using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using NhaXuong.UngDung.CapNhat;

namespace NhaXuong.Revit
{
    /// <summary>Tự cập nhật khi chỉ mở Revit: tải ngầm lúc mở, thay bản lúc Revit đóng. Dùng chung gói và chỗ chờ với plugin AutoCAD.</summary>
    internal static class CapNhatRevit
    {
        private static readonly CancellationTokenSource _huy = new();
        private static GoiCai? _goi;

        public static void BatDau()
        {
            // …\NhaXuong.bundle\Contents\<phiên bản>\Revit2026\NhaXuong.Revit.dll. Bản tự build nằm chỗ khác thì không tự cập nhật.
            var dll = typeof(CapNhatRevit).Assembly;
            var goc = new FileInfo(dll.Location).Directory?.Parent?.Parent?.Parent;
            if (goc == null || goc.Name != GoiCai.TenGoi) return;
            _goi = new GoiCai(goc.FullName);
            var v = dll.GetName().Version!;
            var cn = new TuCapNhat(_goi, new Version(v.Major, v.Minor, v.Build));
            ThayBan(); // lần trước tắt đột ngột nên chưa kịp thay
            Task.Run(() => cn.ChayNenAsync(_huy.Token));
        }

        public static void KetThuc()
        {
            _huy.Cancel();
            ThayBan();
        }

        private static void ThayBan()
        {
            if (_goi == null) return;
            try { _goi.ApDung(); AddinRevit.DongBo(_goi); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Xml.XmlException) { /* bản cũ còn nguyên, lần sau thử lại */ }
        }
    }
}
