using System.IO;
using Autodesk.AutoCAD.DatabaseServices;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.AutoCAD
{
    /// <summary>
    /// Bộ ghi DWG bằng chính AutoCAD (chạy trong AutoCAD): cùng giao diện <see cref="IBoGhiBanVe"/> với <see cref="BoGhiDxf"/>.
    /// Vẽ vào một Database mới (không mở cửa sổ) qua <see cref="BeMatAutoCad"/> rồi lưu DWG phiên bản hiện hành.
    /// </summary>
    public sealed class BoGhiAutoCad : IBoGhiBanVe
    {
        public void Ghi(ToBanVe to, ChuanBanVe chuan, string duongDan)
        {
            using var db = new Database(true, true);
            var cu = HostApplicationServices.WorkingDatabase;
            try
            {
                HostApplicationServices.WorkingDatabase = db;
                using (var tr = db.TransactionManager.StartTransaction())
                {
                    new TrinhPhatVe(new BeMatAutoCad(db, tr, false) { GiuDinhNghiaCoSan = false }).PhatTo(to, chuan);
                    tr.Commit();
                }
            }
            finally { HostApplicationServices.WorkingDatabase = cu; }
            Luu(db, duongDan);
        }

        /// <summary>Ghi cả bộ hồ sơ vào một tệp DWG nhiều layout. Trả về số layout.</summary>
        public static int GhiBoHoSo(BoHoSo bo, ChuanBanVe chuan, string duongDan)
        {
            using var db = new Database(true, true);
            var cu = HostApplicationServices.WorkingDatabase;
            int n;
            try
            {
                HostApplicationServices.WorkingDatabase = db;
                using var tr = db.TransactionManager.StartTransaction();
                n = new TrinhPhatVe(new BeMatAutoCad(db, tr, false) { GiuDinhNghiaCoSan = false }).PhatHoSo(bo, chuan);
                tr.Commit();
            }
            finally { HostApplicationServices.WorkingDatabase = cu; }
            Luu(db, duongDan);
            return n;
        }

        private static void Luu(Database db, string duongDan)
        {
            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(duongDan));
            if (!string.IsNullOrEmpty(thuMuc)) Directory.CreateDirectory(thuMuc);
            db.SaveAs(duongDan, DwgVersion.Current);
        }
    }
}
