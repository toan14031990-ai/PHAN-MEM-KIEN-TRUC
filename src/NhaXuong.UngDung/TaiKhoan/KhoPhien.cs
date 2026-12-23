using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;

namespace NhaXuong.UngDung.TaiKhoan
{
    /// <summary>Phiên đăng nhập giữ trên máy.</summary>
    public sealed class PhienLuu
    {
        public string MaMay { get; set; } = Guid.NewGuid().ToString("N");
        public string Phien { get; set; } = "";
        public string Email { get; set; } = "";
        /// <summary>Lần cuối máy chủ xác nhận còn được dùng; null khi chưa có hoặc đã bị từ chối.</summary>
        public DateTimeOffset? LanCuoiDuoc { get; set; }
        /// <summary>Hạn dùng ở lần xác nhận đó; null = vĩnh viễn.</summary>
        public DateTimeOffset? HetHan { get; set; }
    }

    /// <summary>Lưu phiên ở %APPDATA%\NhaXuong\tai_khoan.dat, mã hoá theo tài khoản Windows (DPAPI): chép tệp sang máy khác không dùng được.</summary>
    public sealed class KhoPhien
    {
        private readonly string _tep;
        private readonly Func<byte[], byte[]> _maHoa, _giaiMa;

        public KhoPhien() : this(
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NhaXuong", "tai_khoan.dat"),
#pragma warning disable CA1416 // phần mềm chỉ phát hành cho Windows
            b => ProtectedData.Protect(b, null, DataProtectionScope.CurrentUser),
            b => ProtectedData.Unprotect(b, null, DataProtectionScope.CurrentUser)) { }
#pragma warning restore CA1416

        public KhoPhien(string tep, Func<byte[], byte[]> maHoa, Func<byte[], byte[]> giaiMa) => (_tep, _maHoa, _giaiMa) = (tep, maHoa, giaiMa);

        public PhienLuu Doc()
        {
            try { return JsonSerializer.Deserialize<PhienLuu>(_giaiMa(File.ReadAllBytes(_tep))) ?? new PhienLuu(); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or CryptographicException or JsonException) { return new PhienLuu(); }
        }

        /// <summary>Không ghi được thì vẫn dùng tiếp trong lần mở này, lần sau phải đăng nhập lại.</summary>
        public void Ghi(PhienLuu p)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_tep)!);
                File.WriteAllBytes(_tep, _maHoa(JsonSerializer.SerializeToUtf8Bytes(p)));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or CryptographicException) { }
        }
    }
}
