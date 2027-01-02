using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;
using NhaXuong.DuToan.MoHinh.LapDuToan;

namespace NhaXuong.DuToan.MoHinh.TienDo
{
    public sealed class TuyChonXuatTienDo
    {
        /// <summary>Trống: thứ Hai tuần sau.</summary>
        public DateTime? KhoiCong { get; set; }
        public CauHinhTienDo? CauHinh { get; set; }
        /// <summary>Song ngữ: ghi thêm bản dịch dưới chữ Việt trong tệp Excel và Project.</summary>
        public Core.SongNgu.NgonNguDich SongNgu { get; set; }
        /// <summary>Khối lượng trang trí mặt tiền tính ở lớp vẽ, như khi xuất dự toán.</summary>
        public List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> MatTien { get; } = new();
        /// <summary>Sân đường, hàng rào, cây xanh trong khu đất, cùng cách ghi như <see cref="MatTien"/>.</summary>
        public List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> SanDuong { get; } = new();
    }

    public sealed class KetQuaXuatTienDo
    {
        public KetQuaTienDo TienDo { get; set; } = null!;
        public string TepExcel { get; set; } = "";
        public string TepProject { get; set; } = "";
        public string[] Tep => new[] { TepExcel, TepProject };
        public string TomTat => $"{TienDo.CongViec.Count} công việc, {TienDo.KhoiCong:dd/MM/yyyy} đến {TienDo.HoanThanh:dd/MM/yyyy}: {TienDo.SoNgayLich} ngày lịch, {TienDo.SoNgayLamViec} ngày làm việc; cao nhất {TienDo.NhanLucCaoNhat} người mỗi ngày.";
    }

    /// <summary>Lập tiến độ thi công từ mô hình rồi ghi Excel (.xlsx) và tệp trao đổi của Microsoft Project (.xml).</summary>
    public static class XuatTienDo
    {
        public static DateTime KhoiCongMacDinh(DateTime homNay) => homNay.Date.AddDays(7 - ((int)homNay.DayOfWeek + 6) % 7);

        public static KetQuaTienDo Lap(MoHinhDaDung m, TuyChonXuatTienDo? tc = null)
        {
            tc ??= new TuyChonXuatTienDo();
            // Tiến độ chỉ cần khối lượng và hao phí định mức, không cần bảng giá.
            var ch = CauHinhDuToanKt.MacDinh();
            var kl = BocKhoiLuongKetCau.Boc(m, ch);
            kl.Gop(BocKhoiLuongKienTruc.Boc(m, ch));
            foreach (var (mt, dv, dg, v) in tc.MatTien) kl.Them(HangMucKt.NgoaiThat(mt), mt, dv, dg, v, "matTien");
            foreach (var (mt, dv, dg, v) in tc.SanDuong) kl.Them(HangMucKt.SanDuong, mt, dv, dg, v, "sanDuong");
            kl.ThuTu = PhanDuToan.ThuTuHangMuc;
            kl.GanPhan();
            var dt = LapDuToanKienTruc.Lap(kl, new GanMaDinhMuc(BangTraDinhMuc.MacDinh()), BangGiaVatTu.Rong(), DonGiaNcMay.MacDinh(), ch, toanBo: true);
            dt.TenCongTrinh = m.CongTrinh.ThongTin.Ten;
            dt.DiaDiem = m.CongTrinh.ThongTin.DiaDiem.Ten;
            var kq = LapTienDo.Lap(m, dt, tc.KhoiCong ?? KhoiCongMacDinh(DateTime.Today), tc.CauHinh);
            if (m.KetCau.DaThietKe == null) kq.CanhBao.Add("Kết cấu chưa tính tiết diện: khối lượng thép, móng và số ngày lấy theo tiết diện đang nhập, tính kết cấu xong thì lập lại.");
            return kq;
        }

        public static KetQuaXuatTienDo Xuat(MoHinhDaDung m, string tepXlsx, TuyChonXuatTienDo? tc = null)
        {
            var kq = Lap(m, tc);
            var goc = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(tepXlsx))!, Path.GetFileNameWithoutExtension(tepXlsx));
            Directory.CreateDirectory(Path.GetDirectoryName(goc)!);
            var r = new KetQuaXuatTienDo { TienDo = kq, TepExcel = goc + ".xlsx", TepProject = goc + ".xml" };
            using (Core.SongNgu.NgonNgu.Dung((tc ?? new TuyChonXuatTienDo()).SongNgu))
            {
                XuatTienDoExcel.Xuat(kq, r.TepExcel);
                XuatTienDoProject.Xuat(kq, r.TepProject);
            }
            if (kq.ThieuDich.Count > 0)
                kq.CanhBao.Add($"Song ngữ: {kq.ThieuDich.Count} câu chưa có trong từ điển, chỉ ghi tiếng Việt, vd \"{string.Join("\", \"", kq.ThieuDich.Take(3))}\". Thêm vào tệp {Core.SongNgu.TuDienDich.TenTepRieng}.");
            return r;
        }
    }
}
