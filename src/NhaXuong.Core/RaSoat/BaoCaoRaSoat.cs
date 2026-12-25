using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.ThuyetMinh;

namespace NhaXuong.Core.RaSoat
{
    /// <summary>Lập báo cáo rà soát từ kết quả: tài liệu trung lập (Word qua GhiDocx, PDF qua GhiPdfThuyetMinh), Markdown và CSV.</summary>
    public static class BaoCaoRaSoat
    {
        private static string TT(TrangThaiDoiChieu t) => t == TrangThaiDoiChieu.DaDoiChieu ? "đã đối chiếu" : "CẦN ĐỐI CHIẾU";
        private static string MD(MucDo m) => m == MucDo.Loi ? "Lỗi" : m == MucDo.CanhBao ? "Cảnh báo" : "Thông tin";

        private static readonly string[] CotLoi = { "STT", "Mã", "Đối tượng", "Vị trí", "Tầng", "Nội dung", "Thực tế", "Giới hạn", "Căn cứ", "Đề xuất" };
        private static readonly double[] RongLoi = { 0.4, 0.55, 1.1, 1.2, 0.7, 2.6, 0.8, 1.0, 1.4, 1.6 };

        private static string[] Dong(int i, MucRaSoat m) => new[]
        {
            (i + 1).ToString(), m.Ma, m.DoiTuong, m.ViTri, m.Tang, m.MoTa, m.GiaTri, m.GioiHan,
            m.CanCu + (m.TrangThai == TrangThaiDoiChieu.CanDoiChieu ? " (cần đối chiếu)" : ""), m.DeXuat + (string.IsNullOrEmpty(m.DuongDan) ? "" : $" [ô {m.DuongDan}]"),
        };

        public static string KetLuanChung(KetQuaRaSoat kq) =>
            kq.SoLoi == 0 && kq.SoCanhBao == 0 ? "Không phát hiện lỗi hay cảnh báo theo bảng quy tắc."
            : $"Phát hiện {kq.SoLoi} lỗi và {kq.SoCanhBao} cảnh báo; {kq.SoDat} mục đạt.";

        public static TaiLieu TaoTaiLieu(KetQuaRaSoat kq, string ngay)
        {
            var t = new TaiLieu
            {
                TieuDe = "BÁO CÁO RÀ SOÁT THEO TIÊU CHUẨN",
                PhuDe = $"{kq.TenCongTrinh} – thoát nạn, cửa thoát nạn, cầu thang, lan can, PCCC cơ bản (QCVN 06:2022/BXD), tĩnh không cầu trục. Lập ngày {ngay}.",
                CanhBaoDau = "KẾT QUẢ RÀ SOÁT TỰ ĐỘNG LÀ CÔNG CỤ HỖ TRỢ. Các giá trị đánh dấu \"cần đối chiếu\" là tham khảo; kỹ sư thiết kế và kỹ sư PCCC phải đối chiếu toàn văn QCVN 06:2022/BXD + Sửa đổi 1:2023 và tiêu chuẩn hiện hành, chịu trách nhiệm và ký trước khi trình thẩm duyệt.",
            };
            t.Muc(1, "1. Kết luận");
            t.Doan(KetLuanChung(kq));
            var nhom = kq.Muc.GroupBy(m => m.Nhom).Select(g => new[]
            {
                g.Key, g.Count(m => m.LaLoi).ToString(), g.Count(m => m.LaCanhBao).ToString(), g.Count(m => m.KetLuan == KetLuan.Dat && m.MucDo != MucDo.ThongTin).ToString(),
                g.Count(m => m.KetLuan == KetLuan.ChuaKiemTra).ToString(),
            }).ToList();
            t.Bang(new[] { "Nhóm", "Lỗi", "Cảnh báo", "Đạt", "Chưa kiểm tra" }, nhom, "Bảng 1. Tổng hợp theo nhóm", new[] { 2.5, 0.8, 0.8, 0.8, 1.0 });

            t.Muc(1, "2. Thông số dùng để rà soát");
            t.Bang(new[] { "Thông số", "Giá trị", "Nguồn" }, kq.ThongSo.Select(x => new[] { x.Ten, x.GiaTri, x.Nguon }).ToList(), "Bảng 2. Thông số công trình", new[] { 2.2, 1.6, 2.6 });

            var loi = kq.Loi.ToList();
            t.Muc(1, $"3. Lỗi ({loi.Count})");
            if (loi.Count == 0) t.Doan("Không có lỗi.");
            else t.Bang(CotLoi, loi.Select((m, i) => Dong(i, m)).ToList(), "Bảng 3. Danh sách lỗi (vi phạm yêu cầu bắt buộc)", RongLoi, Enumerable.Range(0, loi.Count));

            var cb = kq.CanhBao.Concat(kq.Muc.Where(m => m.KetLuan == KetLuan.ChuaKiemTra)).ToList();
            t.Muc(1, $"4. Cảnh báo ({cb.Count})");
            if (cb.Count == 0) t.Doan("Không có cảnh báo.");
            else t.Bang(CotLoi, cb.Select((m, i) => Dong(i, m)).ToList(), "Bảng 4. Danh sách cảnh báo / mục chưa kiểm tra được", RongLoi);

            var dat = kq.Muc.Where(m => m.KetLuan == KetLuan.Dat).ToList();
            t.Muc(1, $"5. Các mục đạt ({dat.Count})");
            t.Bang(new[] { "STT", "Mã", "Đối tượng", "Vị trí", "Tầng", "Nội dung", "Thực tế", "Giới hạn" },
                dat.Select((m, i) => new[] { (i + 1).ToString(), m.Ma, m.DoiTuong, m.ViTri, m.Tang, m.MoTa, m.GiaTri, m.GioiHan }).ToList(),
                "Bảng 5. Các mục đã kiểm tra và đạt", new[] { 0.4, 0.55, 1.1, 1.2, 0.8, 3.2, 0.9, 1.4 });

            t.Muc(1, "6. Bảng quy tắc áp dụng");
            t.Doan("Bảng quy tắc nằm trong tệp cấu hình ra_soat_tieu_chuan.json (thay bằng --quy-tac-ra-soat). \"Đã đối chiếu\": số liệu khớp lời văn QCVN 06:2022/BXD hợp nhất với Sửa đổi 1:2023; \"cần đối chiếu\": giá trị tham khảo.");
            t.Bang(new[] { "Mã", "Quy tắc", "Căn cứ", "Mức độ", "Số liệu", "Bật" },
                kq.QuyTac.Select(q => new[] { q.Ma, q.Ten, q.CanCu, MD(q.MucDo), TT(q.TrangThai), q.Bat ? "có" : "tắt" }).ToList(), "Bảng 6. Quy tắc", new[] { 0.6, 2.4, 2.4, 0.8, 1.0, 0.5 });
            if (kq.BangF5 != null)
            {
                t.Doan("Giới hạn khoảng cách thoát nạn gian xưởng (TN-06), m – " + kq.BangF5.Nguon);
                t.Bang(new[] { "Hạng", "Bậc chịu lửa", "Cấp kết cấu", "Khối tích (nghìn m³)", "≤ 1 ng/m²", "1–3 ng/m²", "3–5 ng/m²" },
                    kq.BangF5.Bang.Select(d => new[] { string.Join(", ", d.Hang), string.Join(", ", d.BacChiuLua), string.Join(", ", d.CapKetCau),
                        d.KhoiTich is double v ? v.ToString("0") : "mọi", d.KhongHanChe ? "không hạn chế" : Gh(d.MatDo1), d.KhongHanChe ? "" : Gh(d.MatDo3), d.KhongHanChe ? "" : Gh(d.MatDo5) }).ToList(),
                    "Bảng 7. Khoảng cách thoát nạn nhà sản xuất – Bảng G.3 QCVN 06:2022", new[] { 1.0, 1.2, 0.9, 1.0, 0.8, 0.8, 0.8 });
            }
            if (kq.BoQua.Count > 0)
            {
                t.Muc(1, "7. Quy tắc không áp dụng");
                t.Bang(new[] { "Mã", "Lý do" }, kq.BoQua.Select(b => new[] { b.Ma, b.LyDo }).ToList(), null, new[] { 0.8, 4.0 });
            }
            t.Muc(1, kq.BoQua.Count > 0 ? "8. Phạm vi và hạn chế" : "7. Phạm vi và hạn chế");
            foreach (var s in HanChe) t.Doan("– " + s);
            return t;
        }

        private static string Gh(double? v) => v is double d ? RaSoatTieuChuan.S(d, "0.#") : "không hạn chế";

        public static readonly string[] HanChe =
        {
            "Khoảng cách thoát nạn đo theo đường đi ngắn nhất trên lưới ô vuông (mặc định 250 mm), vòng qua tường, vách, khối văn phòng; chưa xét máy móc, kệ hàng, cột.",
            "Số người khi không nhập (raSoat.soNguoiXuong) là giả định theo định mức m²/người trong cấu hình; kết quả TN-01, TN-03, TN-05, TN-07 phụ thuộc số này.",
            "Chưa rà soát: khoảng cách phòng cháy giữa các nhà, tường ngăn cháy chia khoang (PC-01 coi cả tầng là một khoang cháy), giới hạn chịu lửa từng cấu kiện, hệ thống báo cháy / chữa cháy, đường cho xe chữa cháy, buồng thang không nhiễm khói.",
            "Kích thước cửa được coi là thông thuỷ (khấu trừ khuôn theo cấu hình khauTruKhuonCua).",
        };

        public static string Markdown(KetQuaRaSoat kq, string ngay)
        {
            var sb = new StringBuilder();
            static string E(string s) => (s ?? "").Replace("|", "\\|").Replace("\n", " ");
            void Bang(string[] cot, IEnumerable<string[]> hang)
            {
                sb.AppendLine("| " + string.Join(" | ", cot) + " |");
                sb.AppendLine("|" + string.Concat(cot.Select(_ => "---|")));
                foreach (var h in hang) sb.AppendLine("| " + string.Join(" | ", h.Select(E)) + " |");
                sb.AppendLine();
            }
            sb.AppendLine($"# BÁO CÁO RÀ SOÁT THEO TIÊU CHUẨN – {kq.TenCongTrinh}");
            sb.AppendLine();
            sb.AppendLine($"Lập ngày {ngay}. **Công cụ hỗ trợ**: giá trị \"cần đối chiếu\" là tham khảo; kỹ sư thiết kế và kỹ sư PCCC đối chiếu QCVN 06:2022/BXD + SĐ1:2023 và ký.");
            sb.AppendLine();
            sb.AppendLine($"**Kết luận:** {KetLuanChung(kq)}");
            sb.AppendLine();
            sb.AppendLine("## Thông số rà soát");
            Bang(new[] { "Thông số", "Giá trị", "Nguồn" }, kq.ThongSo.Select(x => new[] { x.Ten, x.GiaTri, x.Nguon }));
            sb.AppendLine($"## Lỗi ({kq.SoLoi})");
            if (kq.SoLoi == 0) sb.AppendLine("Không có lỗi.\n"); else Bang(CotLoi, kq.Loi.Select((m, i) => Dong(i, m)));
            var cb = kq.CanhBao.Concat(kq.Muc.Where(m => m.KetLuan == KetLuan.ChuaKiemTra)).ToList();
            sb.AppendLine($"## Cảnh báo ({cb.Count})");
            if (cb.Count == 0) sb.AppendLine("Không có cảnh báo.\n"); else Bang(CotLoi, cb.Select((m, i) => Dong(i, m)));
            var dat = kq.Muc.Where(m => m.KetLuan == KetLuan.Dat).ToList();
            sb.AppendLine($"## Các mục đạt ({dat.Count})");
            Bang(new[] { "Mã", "Đối tượng", "Vị trí", "Tầng", "Nội dung", "Thực tế", "Giới hạn" }, dat.Select(m => new[] { m.Ma, m.DoiTuong, m.ViTri, m.Tang, m.MoTa, m.GiaTri, m.GioiHan }));
            sb.AppendLine("## Quy tắc áp dụng");
            Bang(new[] { "Mã", "Quy tắc", "Căn cứ", "Mức độ", "Số liệu", "Bật" }, kq.QuyTac.Select(q => new[] { q.Ma, q.Ten, q.CanCu, MD(q.MucDo), TT(q.TrangThai), q.Bat ? "có" : "tắt" }));
            if (kq.BoQua.Count > 0) { sb.AppendLine("## Không áp dụng"); Bang(new[] { "Mã", "Lý do" }, kq.BoQua.Select(b => new[] { b.Ma, b.LyDo })); }
            sb.AppendLine("## Phạm vi và hạn chế");
            foreach (var s in HanChe) sb.AppendLine("- " + s);
            return sb.ToString();
        }

        /// <summary>Mọi mục (kể cả đạt) dạng CSV UTF-8, phân cách dấu chấm phẩy (mở thẳng bằng Excel tiếng Việt).</summary>
        public static string Csv(KetQuaRaSoat kq)
        {
            var sb = new StringBuilder();
            static string Q(string s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";
            sb.AppendLine(string.Join(";", new[] { "Ma", "Nhom", "QuyTac", "KetLuan", "MucDo", "DoiTuong", "ViTri", "Tang", "NoiDung", "ThucTe", "GioiHan", "CanCu", "SoLieu", "DeXuat", "ODuLieu", "X_mm", "Y_mm" }.Select(Q)));
            foreach (var m in kq.Muc)
                sb.AppendLine(string.Join(";", new[]
                {
                    m.Ma, m.Nhom, m.TenQuyTac, m.NhanMucDo, MD(m.MucDo), m.DoiTuong, m.ViTri, m.Tang, m.MoTa, m.GiaTri, m.GioiHan, m.CanCu, TT(m.TrangThai), m.DeXuat, m.DuongDan,
                    m.Diem is { } d ? d.X.ToString("0") : "", m.Diem is { } e ? e.Y.ToString("0") : "",
                }.Select(Q)));
            return sb.ToString();
        }
    }
}
