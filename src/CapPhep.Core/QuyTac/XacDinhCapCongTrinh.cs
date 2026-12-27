using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using CapPhep.Core.CauHinh;
using CapPhep.Core.MoHinh;

namespace CapPhep.Core.QuyTac
{
    /// <summary>Cấp công trình theo TT 34/2026/TT-BXD: cấp cao nhất giữa Phụ lục I (công suất, mức độ quan trọng) và Phụ lục II (quy mô kết cấu) – Điều 2 khoản 2.</summary>
    public sealed class XacDinhCapCongTrinh
    {
        private readonly CauHinhCapPhep _ch;
        public XacDinhCapCongTrinh(CauHinhCapPhep ch) { _ch = ch; }

        public static CapCongTrinh DocCap(string s) => s switch
        {
            "DacBiet" => CapCongTrinh.DacBiet,
            "I" => CapCongTrinh.I,
            "II" => CapCongTrinh.II,
            "III" => CapCongTrinh.III,
            _ => CapCongTrinh.IV,
        };

        /// <summary>Xếp một giá trị vào bậc. Trả null khi không có bậc nào khớp (ví dụ số tầng ngầm = 0).</summary>
        public static string? XepBac(IReadOnlyList<BacNguong> bac, double giaTri, double hSao = 200)
        {
            foreach (var b in bac)
            {
                if (b.Tu.ValueKind == JsonValueKind.Null || b.Tu.ValueKind == JsonValueKind.Undefined) return b.Cap;
                double nguong = b.Tu.ValueKind == JsonValueKind.String ? hSao : b.Tu.GetDouble();
                if (b.BaoGom ? giaTri >= nguong : giaTri > nguong) return b.Cap;
            }
            return null;
        }

        public (CapCongTrinh cap, List<string> dienGiai) Tinh(CongTrinh ct)
        {
            var dg = new List<string>();
            CapCongTrinh? cap = null;
            var loai = _ch.Loai(ct.Loai);
            var muc = _ch.CapCongTrinh.PhuLucII.FirstOrDefault(m => m.Ma == loai.KetCau) ?? _ch.CapCongTrinh.PhuLucII[0];
            double hSao = (ct.ChieuCaoPCCC150 ?? LaNhomF150(loai.NhomF)) ? 150 : 200;

            foreach (var tc in muc.TieuChi)
            {
                double? v = LayTruong(ct, tc.Truong);
                if (v == null || v <= 0) continue;
                var c = XepBac(tc.Bac, v.Value, hSao);
                if (c == null) continue;
                var capTc = DocCap(c);
                dg.Add($"{tc.Ten} = {DinhDang(v.Value)} → {capTc.Ten()} (Phụ lục II, Bảng 2, mục {muc.Ma})");
                cap = cap == null ? capTc : cap.Value.CaoHon(capTc);
            }

            if (!string.IsNullOrWhiteSpace(ct.MaPhuLucI))
            {
                var p1 = _ch.CapCongTrinh.PhuLucI.FirstOrDefault(m => m.Ma == ct.MaPhuLucI);
                if (p1 == null) dg.Add($"Không tìm thấy mục {ct.MaPhuLucI} trong cấu hình Phụ lục I – bỏ qua tiêu chí công suất.");
                else if (p1.CapCoDinh != null)
                {
                    var c1 = DocCap(p1.CapCoDinh);
                    dg.Add($"{p1.Ten}: {c1.Ten()} với mọi quy mô ({p1.CanCu})");
                    cap = cap == null ? c1 : cap.Value.CaoHon(c1);
                }
                else if (ct.CongSuat is double cs)
                {
                    var s = XepBac(p1.Bac, cs);
                    if (s != null)
                    {
                        var c1 = DocCap(s);
                        dg.Add($"{p1.Ten}: {DinhDang(cs)} {p1.DonVi} → {c1.Ten()} ({p1.CanCu})");
                        cap = cap == null ? c1 : cap.Value.CaoHon(c1);
                    }
                }
                else dg.Add($"Mục {p1.Ma} cần nhập quy mô công suất ({p1.DonVi}).");
            }

            if (cap == null)
            {
                dg.Add("Chưa đủ số liệu (chiều cao, số tầng, diện tích sàn, nhịp) – tạm lấy cấp IV.");
                cap = CapCongTrinh.IV;
            }
            else dg.Add($"Cấp công trình = cấp cao nhất xác định được: {cap.Value.Ten()} (TT 34/2026 Điều 2 khoản 2).");
            return (cap.Value, dg);
        }

        private static bool LaNhomF150(string? f) => f == "F1.2" || f == "F1.3" || f == "F4.2" || f == "F4.3";

        private static double? LayTruong(CongTrinh ct, string truong) => truong switch
        {
            "ChieuCao" => ct.ChieuCao,
            "SoTang" => ct.SoTang,
            "TongDienTichSan" => ct.TongDienTichSan,
            "NhipLonNhat" => ct.NhipLonNhat,
            "DoSauNgam" => ct.DoSauNgam,
            "SoTangHam" => ct.SoTangHam,
            _ => null,
        };

        public static string DinhDang(double v) => v.ToString("#,##0.##", CultureInfo.GetCultureInfo("vi-VN"));
    }
}
