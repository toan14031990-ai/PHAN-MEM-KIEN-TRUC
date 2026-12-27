using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.Gia;
using NhaXuong.DuToan.MoHinh.BocKhoiLuong;
using NhaXuong.DuToan.MoHinh.CauHinh;
using NhaXuong.DuToan.MoHinh.LapDuToan;

namespace NhaXuong.DuToan.MoHinh.Xuat
{
    /// <summary>Lựa chọn khi xuất khối lượng + dự toán từ mô hình (dùng chung cho lệnh <c>dutoan</c> và nút "Xuất khối lượng" trên hộp thoại).</summary>
    public sealed class TuyChonXuatDuToan
    {
        /// <summary>kientruc | ketcau | toanbo.</summary>
        public string Phan { get; set; } = "toanbo";
        /// <summary>Bảng giá chung (.csv). Trống hoặc không có tệp: mọi vật tư THIẾU GIÁ, khối lượng vẫn đủ.</summary>
        public string? TepBangGia { get; set; }
        public string? Tinh { get; set; }
        public string? KhuVuc { get; set; }
        public string? KyGoc { get; set; }
        public string? TepBangGiaGoc { get; set; }
        public string? TepGiaBoSung { get; set; }
        /// <summary>Lấp vật tư còn thiếu giá bằng giá mẫu nhúng sẵn (ghi rõ GIÁ MẪU, sửa được). Tắt thì vật tư thiếu giá để trống.</summary>
        public bool DungGiaMau { get; set; } = true;
        public string? TepDonGiaNcMay { get; set; }
        public string? TepCauHinh { get; set; }
        /// <summary>Thư mục dữ liệu định mức (từ điển lựa chọn mã); bảng tra đã sửa nằm ở &lt;thư mục&gt;/bang_tra nếu có.</summary>
        public string? ThuMucDuLieu { get; set; }
        public string? ThuMucBangTra { get; set; }
        /// <summary>Khối lượng tính ở lớp vẽ (trang trí mặt tiền: khung cổng, lam, dải ốp, logo), thêm vào phần kiến trúc.</summary>
        public List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> MatTien { get; } = new();
        /// <summary>Sân đường, hàng rào, cây xanh trong khu đất, cùng cách ghi như <see cref="MatTien"/>.</summary>
        public List<(string MoTa, string DonVi, string DienGiai, double GiaTri)> SanDuong { get; } = new();
        /// <summary>Ghi chú phạm vi (ví dụ trang trí mặt tiền chưa tính) đưa vào báo cáo và sheet Thong so.</summary>
        public List<string> GhiChu { get; } = new();
    }

    public sealed class KetQuaXuatDuToan
    {
        public KetQuaDuToan DuToan { get; set; } = null!;
        public List<string> Tep { get; } = new();
        public List<string> CanhBao { get; } = new();
        public string BaoCao { get; set; } = "";
        /// <summary>Phần kết cấu lấy theo tiết diện sơ bộ (mô hình chưa có ketCau.daThietKe).</summary>
        public bool KetCauSoBo { get; set; }
    }

    /// <summary>Bóc khối lượng, lập dự toán và ghi bộ Excel kiểu G8 (dự toán + diễn giải khối lượng), tệp nhập G8, danh sách cần chọn mã, báo cáo.</summary>
    public static class XuatDuToanMoHinh
    {
        public static KetQuaXuatDuToan Xuat(MoHinhDaDung m, string tepXlsx, TuyChonXuatDuToan? tc = null)
        {
            tc ??= new TuyChonXuatDuToan();
            var kqx = new KetQuaXuatDuToan();
            var phan = (tc.Phan ?? "toanbo").ToLowerInvariant();
            if (phan is not ("kientruc" or "ketcau" or "toanbo")) throw new ArgumentException($"Phần '{tc.Phan}' không hợp lệ: kientruc | ketcau | toanbo.");

            // Bảng tra, giá, cấu hình.
            var duLieu = tc.ThuMucDuLieu ?? Path.Combine("du_lieu", "dinh_muc");
            var thuMucBt = tc.ThuMucBangTra ?? Path.Combine(duLieu, "bang_tra");
            var bang = Directory.Exists(thuMucBt) ? BangTraDinhMuc.DocThuMuc(thuMucBt)
                : tc.ThuMucBangTra != null ? throw new ArgumentException($"Không có thư mục bảng tra '{thuMucBt}'.") : BangTraDinhMuc.MacDinh();
            var gan = new GanMaDinhMuc(bang, GanMaDinhMuc.DocTuDien(duLieu));
            BangGiaVatTu gia;
            if (!string.IsNullOrWhiteSpace(tc.TepBangGia) && File.Exists(tc.TepBangGia)) gia = BangGiaVatTu.Doc(tc.TepBangGia!, tc.Tinh, tc.KhuVuc);
            else
            {
                gia = BangGiaVatTu.Rong();
                var sau = tc.DungGiaMau ? "đơn giá vật liệu lấy GIÁ MẪU nhúng sẵn (không phải công bố giá, sửa được ở sheet Tong hop vat tu)." : "đơn giá vật liệu để trống (THIẾU GIÁ), khối lượng vẫn đủ.";
                kqx.CanhBao.Add(string.IsNullOrWhiteSpace(tc.TepBangGia) ? "Chưa chọn bảng giá: " + sau : $"Không thấy bảng giá {tc.TepBangGia}: " + sau);
            }
            BangGiaVatTu? giaHienHanh = null;
            if (!string.IsNullOrWhiteSpace(tc.KyGoc))
            {
                var bgGoc = tc.TepBangGiaGoc ?? tc.TepBangGia;
                if (bgGoc == null || !File.Exists(bgGoc)) throw new ArgumentException($"Không tìm thấy bảng giá kỳ gốc '{bgGoc}'.");
                var giaGoc = BangGiaVatTu.Doc(bgGoc, tc.Tinh, tc.KhuVuc, tc.KyGoc);
                if (giaGoc.Gia.Count == 0) throw new ArgumentException($"Bảng giá '{bgGoc}' không có dòng nào của kỳ '{tc.KyGoc}'.");
                giaHienHanh = gia;
                gia = giaGoc;
            }
            var boSung = new List<string>();
            if (!string.IsNullOrWhiteSpace(tc.TepGiaBoSung))
            {
                if (!File.Exists(tc.TepGiaBoSung)) throw new ArgumentException($"Không tìm thấy báo giá bổ sung '{tc.TepGiaBoSung}'.");
                boSung = BaoGiaBoSung.Gop(gia, tc.TepGiaBoSung!);
                if (giaHienHanh != null) BaoGiaBoSung.Gop(giaHienHanh, tc.TepGiaBoSung!);
            }
            var giaMau = new List<string>();
            if (tc.DungGiaMau)
            {
                bool chuaCoBangGia = gia.Gia.Count == 0;
                giaMau = BaoGiaBoSung.GopGiaMau(gia);
                if (chuaCoBangGia && giaMau.Count > 0) gia.Nguon = $"GIÁ MẪU nhúng sẵn ({CauHinhDuToanKt.TenTepGiaMau}, ước định, không phải công bố giá)";
                if (giaHienHanh != null) BaoGiaBoSung.GopGiaMau(giaHienHanh);
            }
            var ncMay = tc.TepDonGiaNcMay != null ? DonGiaNcMay.DocTep(tc.TepDonGiaNcMay) : DonGiaNcMay.MacDinh();
            var ch = tc.TepCauHinh != null ? CauHinhDuToanKt.DocTep(tc.TepCauHinh) : CauHinhDuToanKt.MacDinh();

            // Bóc khối lượng, lập dự toán.
            bool toanBo = phan == "toanbo";
            BangKhoiLuong kl;
            if (phan == "kientruc") kl = BocKhoiLuongKienTruc.Boc(m, ch);
            else
            {
                if (m.KetCau.DaThietKe == null)
                {
                    kqx.KetCauSoBo = true;
                    kqx.CanhBao.Add("Kết cấu chưa thiết kế tiết diện: khối lượng kết cấu tính theo tiết diện SƠ BỘ (đủ để ước khối lượng; chạy thiết kế tiết diện để có khối lượng theo tiết diện tính toán).");
                }
                kl = BocKhoiLuongKetCau.Boc(m, ch);
                if (toanBo) { kl.Gop(BocKhoiLuongKienTruc.Boc(m, ch)); kl.ThuTu = PhanDuToan.ThuTuHangMuc; }
            }
            if (phan != "ketcau")
            {
                foreach (var (mt, dv, dg, v) in tc.MatTien) kl.Them(HangMucKt.NgoaiThat(mt), mt, dv, dg, v, "matTien");
                foreach (var (mt, dv, dg, v) in tc.SanDuong) kl.Them(HangMucKt.SanDuong, mt, dv, dg, v, "sanDuong");
            }
            kl.ThongBao.AddRange(tc.GhiChu);
            if (phan != "kientruc") kl.GanPhan();
            var kq = LapDuToanKienTruc.Lap(kl, gan, gia, ncMay, ch, giaHienHanh, tc.KyGoc ?? "", toanBo || phan == "ketcau");
            if (phan == "ketcau") { kq.TenPhan = PhanDuToan.KetCau; kq.ThongBao.Add("Chỉ lập phần kết cấu."); }
            var tt = m.CongTrinh.ThongTin;
            kq.TenCongTrinh = tt.Ten; kq.HangMuc = tt.HangMuc; kq.ChuDauTu = tt.ChuDauTu; kq.DiaDiem = tt.DiaDiem.Ten;
            kq.BoSungGia.AddRange(boSung);
            var maDung = new HashSet<string>(kq.Dong.SelectMany(d => d.HaoPhi).Where(h => h.DonGia != null).Select(h => h.HaoPhi.Ma), StringComparer.OrdinalIgnoreCase);
            kq.GiaMau.AddRange(giaMau.Where(maDung.Contains));
            if (kq.GiaMau.Count > 0 && !kq.NguonGia.StartsWith(BaoGiaBoSung.NhanGiaMau, StringComparison.Ordinal))
                kqx.CanhBao.Add($"{kq.GiaMau.Count} vật tư không có trong bảng giá đã chọn: lấy GIÁ MẪU nhúng sẵn ({string.Join(", ", kq.GiaMau)}). Kiểm tra lại trước khi dùng.");
            kqx.DuToan = kq;

            // Ghi tệp.
            var thuMuc = Path.GetDirectoryName(Path.GetFullPath(tepXlsx))!;
            Directory.CreateDirectory(thuMuc);
            var goc = Path.Combine(thuMuc, Path.GetFileNameWithoutExtension(tepXlsx));
            XuatExcelG8.Xuat(kq, goc + ".xlsx");
            XuatNhapG8.Xuat(kq, goc + "_nhap_G8.xlsx");
            KhoGia.GhiUtf8Bom(goc + "_can_chon.csv", XuLyDanhSach.CsvCanChon(kq.Dong.Select(d => d.Gan)));
            kqx.BaoCao = LapDuToanKienTruc.BaoCao(kq);
            KhoGia.GhiUtf8Bom(goc + "_bao_cao.txt", kqx.BaoCao);
            kqx.Tep.AddRange(new[] { goc + ".xlsx", goc + "_nhap_G8.xlsx", goc + "_can_chon.csv", goc + "_bao_cao.txt" });
            return kqx;
        }
    }
}
