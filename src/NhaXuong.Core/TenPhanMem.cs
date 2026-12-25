namespace NhaXuong.Core
{
    /// <summary>
    /// Tên phần mềm hiện cho người dùng (anh Toản chốt 25/12/2026). Đổi tên chỉ sửa ở đây và ở các tệp XML không đọc được hằng số này:
    /// Directory.Build.props, PackageContents.xml, NhaXuong.addin, NhaXuong.CaiDat.csproj.
    /// Lệnh NHAXUONG, tên tệp / thư mục NhaXuong, khoá registry và mã nhận dạng trong Revit, IFC giữ nguyên để máy đã cài tự cập nhật được
    /// và phần tử đã dựng vẫn nhận ra.
    /// </summary>
    public static class TenPhanMem
    {
        public const string Ten = "ARCHITECTURAL DESIGN - NT";

        /// <summary>Số liên hệ của anh Toản, hiện ở các cửa sổ và bộ cài. Số in trong khung tên bản vẽ khai ở chuan_ban_ve.json (khungTen.congTy.dienThoai).</summary>
        public const string LienHe = "Liên hệ: " + DienThoai;
        public const string DienThoai = "0968 914 390";
    }
}
