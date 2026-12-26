using System.Collections.Generic;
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
        public static int GhiBoHoSo(BoHoSo bo, ChuanBanVe chuan, string duongDan, bool inDenTrang = false, NhaXuong.TrichChiTiet.SoTrich? so = null)
        {
            using var db = new Database(true, true);
            var cu = HostApplicationServices.WorkingDatabase;
            int n;
            try
            {
                HostApplicationServices.WorkingDatabase = db;
                using var tr = db.TransactionManager.StartTransaction();
                var be = new BeMatAutoCad(db, tr, false) { GiuDinhNghiaCoSan = false, InDenTrang = inDenTrang };
                n = new TrinhPhatVe(be) { DaPhatHinh = (to, doi) => so?.Ghi(to, doi, be.LayMoc()) }.PhatHoSo(bo, chuan);
                if (so is { Hinh.Count: > 0 }) KhoSoTrich.Them(db, tr, so);
                tr.Commit();
            }
            finally { HostApplicationServices.WorkingDatabase = cu; }
            Luu(db, duongDan);
            return n;
        }

        /// <summary>Ghi nhiều bộ hồ sơ (kiến trúc, kết cấu…) vào MỘT tệp DWG: bộ sau đặt dưới bộ trước trong model space,
        /// mỗi tờ một layout, bìa từng bộ tên BIA-&lt;bộ&gt;. Trả về tổng số layout.</summary>
        public static int GhiCacBo(IList<(BoHoSo Bo, string Ten)> cacBo, ChuanBanVe chuan, string duongDan)
        {
            using var db = new Database(true, true);
            var cu = HostApplicationServices.WorkingDatabase;
            int n = 0;
            try
            {
                HostApplicationServices.WorkingDatabase = db;
                using var tr = db.TransactionManager.StartTransaction();
                var be = new BeMatAutoCad(db, tr, false) { GiuDinhNghiaCoSan = false };
                be.BatDau(chuan, 1);
                double y = 0;
                foreach (var (bo, ten) in cacBo)
                {
                    var p = new TrinhPhatVe(be) { GocModel = new Diem(0, y), TenBia = cacBo.Count > 1 ? "BIA-" + ten : "BIA" };
                    n += p.PhatHoSo(bo, chuan, khoiTao: false);
                    y -= TrinhPhatVe.CaoModel(bo) + 40000;
                }
                be.KetThuc();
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
