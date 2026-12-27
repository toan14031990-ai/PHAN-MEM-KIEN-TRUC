using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace NhaXuong.UngDung.CapNhat
{
    /// <summary>
    /// Thư mục NhaXuong.bundle trong ApplicationPlugins. Mỗi phiên bản nằm riêng ở <c>Contents\&lt;phiên bản&gt;</c>, PackageContents.xml chỉ
    /// vào bản đang dùng. AutoCAD đang mở khoá tệp DLL của bản cũ nhưng không cản đặt bản mới cạnh đó; đổi bản = thay một tệp XML,
    /// nên mất điện hay lỗi giữa chừng thì bản cũ vẫn nguyên. Dùng chung cho plugin và bộ cài (chỉ dùng thư viện có sẵn của .NET Framework 4.8).
    /// </summary>
    public sealed class GoiCai
    {
        public const string TenGoi = "NhaXuong.bundle";
        private readonly string _xml, _xmlCho, _noiDung;

        public string ThuMuc { get; }

        public GoiCai(string thuMuc)
        {
            ThuMuc = Path.GetFullPath(thuMuc);
            _xml = Path.Combine(ThuMuc, "PackageContents.xml");
            _xmlCho = Path.Combine(ThuMuc, "PackageContents.cho.xml");
            _noiDung = Path.Combine(ThuMuc, "Contents");
        }

        /// <summary>Bản AutoCAD sẽ nạp ở lần mở sau; null khi chưa cài hoặc tệp hỏng.</summary>
        public Version? DangDung => DocPhienBan(_xml);
        /// <summary>Bản đã tải xong, đang chờ AutoCAD đóng để thay.</summary>
        public Version? DangCho => DocPhienBan(_xmlCho);

        /// <summary>Giải nén gói vào cạnh bản đang dùng rồi để ở trạng thái chờ. Gói thiếu tệp hoặc sai phiên bản thì báo lỗi, không đụng bản cũ.</summary>
        public Version DatCho(Stream zip, Version? canBan = null)
        {
            Directory.CreateDirectory(_noiDung);
            var tam = Path.Combine(_noiDung, "_tam_" + Guid.NewGuid().ToString("N"));
            try
            {
                using (var z = new ZipArchive(zip, ZipArchiveMode.Read, true)) z.ExtractToDirectory(tam);
                var xml = Path.Combine(tam, "PackageContents.xml");
                var ban = DocPhienBan(xml) ?? throw new InvalidDataException("Gói cài thiếu PackageContents.xml.");
                if (canBan != null && ban != canBan) throw new InvalidDataException($"Gói cài là bản {ban}, không phải {canBan}.");
                var ten = ban.ToString();
                var modun = ModuleTrong(xml);
                if (modun.Count == 0 || modun.Any(m => !m.StartsWith("./Contents/" + ten + "/", StringComparison.Ordinal) || !File.Exists(Path.Combine(tam, m.Substring(2)))))
                    throw new InvalidDataException("Gói cài thiếu tệp.");

                var dich = Path.Combine(_noiDung, ten);
                // Cài lại đúng bản đang có: AutoCAD đang mở thì tệp bị khoá, giữ nguyên; không thì thay bằng tệp mới.
                if (Directory.Exists(dich)) XoaNeuRanh(dich);
                if (!Directory.Exists(dich)) Directory.Move(Path.Combine(tam, "Contents", ten), dich);
                ChepDe(xml, _xmlCho);
                return ban;
            }
            finally { XoaThu(tam); }
        }

        /// <summary>Chuyển sang bản đang chờ. Trả về false khi không có bản chờ hoặc bản chờ thiếu tệp.</summary>
        public bool ApDung()
        {
            if (DangCho == null) return false;
            if (ModuleTrong(_xmlCho).Any(m => !File.Exists(Path.Combine(ThuMuc, m)))) { BoCho(); return false; }
            ChepDe(_xmlCho, _xml);
            return true;
        }

        public void BoCho() => File.Delete(_xmlCho);

        /// <summary>Xoá các bản không còn dùng. Bản mà một cửa sổ AutoCAD khác còn đang chạy thì để lại lần sau.</summary>
        public void DonDep()
        {
            if (!Directory.Exists(_noiDung) || DangDung == null) return;
            var giu = new HashSet<string>(new[] { DangDung, DangCho }.Where(v => v != null).Select(v => v!.ToString()));
            foreach (var d in Directory.GetDirectories(_noiDung))
            {
                var ten = Path.GetFileName(d);
                if (giu.Contains(ten)) continue;
                // Thư mục tạm còn mới: có thể một cửa sổ AutoCAD khác đang giải nén.
                if (ten.StartsWith("_tam_", StringComparison.Ordinal) && DateTime.UtcNow - Directory.GetCreationTimeUtc(d) < TimeSpan.FromHours(1)) continue;
                XoaNeuRanh(d);
            }
        }

        private static void ChepDe(string nguon, string dich)
        {
            if (File.Exists(dich)) File.Replace(nguon, dich, null);
            else File.Move(nguon, dich);
        }

        /// <summary>Thử mở ghi từng DLL trước: chỉ một tệp đang nạp là để yên cả thư mục, tránh xoá dở bản đang chạy.</summary>
        private static void XoaNeuRanh(string d)
        {
            try
            {
                foreach (var f in Directory.GetFiles(d, "*.dll", SearchOption.AllDirectories))
                    using (File.Open(f, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
                var bo = Path.Combine(Path.GetDirectoryName(d)!, "_xoa_" + Guid.NewGuid().ToString("N"));
                Directory.Move(d, bo);
                XoaThu(bo);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }

        private static void XoaThu(string d)
        {
            try { if (Directory.Exists(d)) Directory.Delete(d, true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }

        private static List<string> ModuleTrong(string xml) =>
            XDocument.Load(xml).Descendants("ComponentEntry").Select(x => (string?)x.Attribute("ModuleName") ?? "").ToList();

        private static Version? DocPhienBan(string xml)
        {
            try { return File.Exists(xml) && Version.TryParse((string?)XDocument.Load(xml).Root?.Attribute("AppVersion"), out var v) ? v : null; }
            catch (Exception e) when (e is XmlException or IOException or UnauthorizedAccessException) { return null; }
        }
    }
}
