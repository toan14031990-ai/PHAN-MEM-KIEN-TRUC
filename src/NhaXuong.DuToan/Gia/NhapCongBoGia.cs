using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NhaXuong.DuToan.Gia
{
    /// <summary>Điểm vào: đọc tệp công bố giá → nhận diện → khớp vật tư → trả kỳ giá (chưa lưu).</summary>
    public static class NhapCongBoGia
    {
        /// <param name="ky">Kỳ người dùng gõ (10/2026, Q3/2026…); null thì lấy kỳ ghi trong tệp.</param>
        public static KyGia Nhap(string duongDan, string tinh, string? ky, DanhMucVatTu dm, Dictionary<string, string>? tuDien = null)
        {
            if (!File.Exists(duongDan)) throw new FileNotFoundException($"Không tìm thấy tệp '{duongDan}'.");
            if (string.IsNullOrWhiteSpace(tinh)) throw new ArgumentException("Thiếu tên tỉnh: --tinh <tên>.");
            var bang = DocBang.DocTep(duongDan);
            var tenTep = Path.GetFileName(duongDan);
            var nd = NhanDienCongBoGia.NhanDien(bang, tenTep);
            var kyChuan = ky != null ? KyCongBo.Doc(ky)
                : nd.KyTimThay ?? throw new ArgumentException("Không đọc được kỳ công bố trong tệp, hãy ghi rõ: --ky <tháng/năm>, ví dụ --ky 10/2026.");
            var canhBao = new List<string>(nd.CanhBao);
            if (ky != null && nd.KyTimThay != null && nd.KyTimThay != kyChuan)
                canhBao.Add($"Kỳ ghi trong tệp là {KyCongBo.TenDoc(nd.KyTimThay)}, khác kỳ đã nhập {KyCongBo.TenDoc(kyChuan)}; dùng kỳ đã nhập.");

            var khop = new KhopVatTu(dm, tuDien);
            foreach (var d in nd.Dong)
            {
                d.Tinh = tinh.Trim();
                d.Ky = kyChuan;
                khop.Khop(d);
            }
            return new KyGia
            {
                Tinh = tinh.Trim(),
                Ky = kyChuan,
                TepNguon = tenTep,
                NgayNhap = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                MoTaBang = nd.MoTaBang,
                CanhBao = canhBao,
                SoDongDoc = nd.SoDongDoc,
                SoDongNhom = nd.SoDongNhom,
                Dong = nd.Dong,
                BoQua = nd.BoQua,
            };
        }
    }

    /// <summary>Báo cáo số dòng khớp / không khớp của một kỳ giá.</summary>
    public static class BaoCao
    {
        public sealed class SoLieu
        {
            public int DongDoc, DongNhom, DongGia, ChacChan, NguoiDungChon, CanChon, KhongKhop, BoQua, VatLieu, MaVatTu;
        }

        public static SoLieu Dem(KyGia k) => new SoLieu
        {
            DongDoc = k.SoDongDoc,
            DongNhom = k.SoDongNhom,
            DongGia = k.Dong.Count,
            ChacChan = k.Dong.Count(d => d.TrangThai == TrangThaiKhop.ChacChan),
            NguoiDungChon = k.Dong.Count(d => d.TrangThai == TrangThaiKhop.NguoiDungChon),
            CanChon = k.Dong.Count(d => d.TrangThai == TrangThaiKhop.CanChon),
            KhongKhop = k.Dong.Count(d => d.TrangThai == TrangThaiKhop.KhongKhop),
            BoQua = k.BoQua.Count,
            VatLieu = k.Dong.Select(d => KhopVatTu.KhoaTuDien(d.TenGoc, d.QuyCach, d.DonVi)).Distinct().Count(),
            MaVatTu = k.Dong.Where(d => d.MaNoiBo.Length > 0).Select(d => d.MaNoiBo).Distinct().Count(),
        };

        public static string TaoVanBan(KyGia k)
        {
            var s = Dem(k);
            string pt(int n) => s.DongGia == 0 ? "0%" : $"{100.0 * n / s.DongGia:0.#}%";
            var sb = new StringBuilder();
            sb.AppendLine($"BÁO CÁO NHẬP CÔNG BỐ GIÁ – {k.Tinh.ToUpperInvariant()}, {KyCongBo.TenDoc(k.Ky).ToUpperInvariant()}");
            sb.AppendLine($"Tệp nguồn: {k.TepNguon} · nhập lúc {k.NgayNhap}");
            sb.AppendLine();
            foreach (var m in k.MoTaBang) sb.AppendLine("Bảng " + m);
            sb.AppendLine();
            sb.AppendLine($"Dòng có nội dung đã đọc        : {s.DongDoc}");
            sb.AppendLine($"  - dòng tiêu đề nhóm          : {s.DongNhom}");
            sb.AppendLine($"  - dòng bỏ qua (có lý do)     : {s.BoQua}");
            sb.AppendLine($"Dòng giá đã chuẩn hoá          : {s.DongGia} ({s.VatLieu} vật liệu × khu vực)");
            sb.AppendLine($"  - khớp chắc chắn             : {s.ChacChan} ({pt(s.ChacChan)})");
            sb.AppendLine($"  - người dùng đã chọn         : {s.NguoiDungChon} ({pt(s.NguoiDungChon)})");
            sb.AppendLine($"  - CẦN CHỌN (không chắc)      : {s.CanChon} ({pt(s.CanChon)})");
            sb.AppendLine($"  - không thuộc danh mục       : {s.KhongKhop} ({pt(s.KhongKhop)})");
            sb.AppendLine($"Mã vật tư định mức có giá      : {s.MaVatTu}");
            if (k.CanhBao.Count > 0)
            {
                sb.AppendLine();
                foreach (var c in k.CanhBao) sb.AppendLine("[CẢNH BÁO] " + c);
            }
            if (k.BoQua.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Dòng bỏ qua:");
                foreach (var b in k.BoQua.Take(200)) sb.AppendLine($"  - {b.Nguon}: {b.NoiDung} → {b.LyDo}");
                if (k.BoQua.Count > 200) sb.AppendLine($"  … và {k.BoQua.Count - 200} dòng khác.");
            }
            return sb.ToString();
        }
    }
}
