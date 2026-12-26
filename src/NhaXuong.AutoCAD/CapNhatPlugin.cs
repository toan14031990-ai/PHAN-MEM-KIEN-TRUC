using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Autodesk.AutoCAD.EditorInput;
using NhaXuong.UngDung.CapNhat;
using NhaXuong.Core;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace NhaXuong.AutoCAD
{
    /// <summary>Nối phần tự cập nhật vào vòng đời AutoCAD: tải ngầm khi mở, thay bản khi AutoCAD đóng, lần mở sau chạy bản mới.</summary>
    internal static class CapNhatPlugin
    {
        private static readonly CancellationTokenSource _huy = new();
        private static GoiCai? _goi;
        private static TuCapNhat? _tuCapNhat;
        private static Version? _daBao;

        public static Version PhienBan
        {
            get { var v = typeof(CapNhatPlugin).Assembly.GetName().Version!; return new Version(v.Major, v.Minor, v.Build); }
        }

        public static void BatDau()
        {
            // …\ApplicationPlugins\NhaXuong.bundle\Contents\<phiên bản>\R21\NhaXuong.AutoCAD.dll. Nạp bằng NETLOAD từ chỗ khác (bản đang phát triển) thì không tự cập nhật.
            var goc = new FileInfo(typeof(CapNhatPlugin).Assembly.Location).Directory?.Parent?.Parent?.Parent;
            if (goc == null || goc.Name != GoiCai.TenGoi || goc.Parent?.Name != "ApplicationPlugins") return;
            _goi = new GoiCai(goc.FullName);
            // Lần trước AutoCAD tắt đột ngột nên chưa kịp thay bản.
            ThayBan();
            Task.Run(() =>
            {
                try { _goi.DonDep(); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            });
            TinCay(goc.FullName);
            AcApp.QuitWillStart += (_, _) => ThayBan();
            _tuCapNhat = new TuCapNhat(_goi, PhienBan);
            Task.Run(() => _tuCapNhat.ChayNenAsync(_huy.Token));
        }

        public static void KetThuc()
        {
            _huy.Cancel();
            ThayBan();
        }

        /// <summary>Nhắc một lần cho mỗi bản, in ở đầu lệnh vì luồng tải ngầm không được ghi vào dòng lệnh của AutoCAD.</summary>
        public static void NhacBanMoi(Editor? ed)
        {
            if (_tuCapNhat?.KetQua is not { BanMoi: { } moi } || moi == _daBao) return;
            _daBao = moi;
            ed?.WriteMessage($"\n{TenPhanMem.Ten} đã tải bản {moi}. Đóng rồi mở lại AutoCAD là dùng bản mới.\n");
        }

        public static string KiemTraNgay()
        {
            if (_tuCapNhat == null) return $"Đang dùng bản {PhienBan}. Bản này không cài bằng bộ cài nên không tự cập nhật.";
            var k = Task.Run(() => _tuCapNhat.KiemTraAsync()).GetAwaiter().GetResult();
            _daBao = k.BanMoi ?? _daBao;
            var s = $"Đang dùng bản {PhienBan}.";
            if (k.BanMoi != null) return $"{s} Đã tải bản {k.BanMoi}, đóng rồi mở lại AutoCAD là dùng.{(k.GhiChu == "" ? "" : "\nCó gì mới: " + k.GhiChu)}";
            return k.Loi == null ? s + " Đây là bản mới nhất." : $"{s} {k.Loi}";
        }

        private static void ThayBan()
        {
            if (_goi == null) return;
            try { _goi.ApDung(); AddinRevit.DongBo(_goi); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Xml.XmlException) { /* bản cũ còn nguyên, lần sau thử lại */ }
        }

        /// <summary>Thêm riêng thư mục của plugin vào danh sách tin cậy; thiếu thì AutoCAD hỏi "Always load" lại sau mỗi lần cập nhật.</summary>
        private static void TinCay(string goi)
        {
            try
            {
                var cu = AcApp.GetSystemVariable("TRUSTEDPATHS") as string ?? "";
                var muc = goi + @"\...";
                if (cu.Split(';').Any(x => string.Equals(x.Trim(), muc, StringComparison.OrdinalIgnoreCase))) return;
                AcApp.SetSystemVariable("TRUSTEDPATHS", cu.Trim() == "" ? muc : cu.TrimEnd(';') + ";" + muc);
            }
            catch (Autodesk.AutoCAD.Runtime.Exception) { /* công ty khoá biến này: AutoCAD hỏi như thường */ }
        }
    }
}
