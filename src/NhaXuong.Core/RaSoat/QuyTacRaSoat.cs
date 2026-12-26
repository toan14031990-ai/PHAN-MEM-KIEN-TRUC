using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;

namespace NhaXuong.Core.RaSoat
{
    /// <summary>Trạng thái đối chiếu số liệu của một quy tắc với văn bản tiêu chuẩn.</summary>
    public enum TrangThaiDoiChieu { DaDoiChieu, CanDoiChieu }

    /// <summary>Một dòng của bảng quy tắc rà soát (cấu hình): mã, nhóm, căn cứ, mức độ, tham số.</summary>
    public sealed class QuyTacMuc
    {
        public string Ma { get; set; } = "";
        public string Nhom { get; set; } = "";
        public string Ten { get; set; } = "";
        public string VanBan { get; set; } = "";
        public string DieuKhoan { get; set; } = "";
        public MucDo MucDo { get; set; } = MucDo.Loi;
        public TrangThaiDoiChieu TrangThai { get; set; } = TrangThaiDoiChieu.CanDoiChieu;
        public bool Bat { get; set; } = true;
        public Dictionary<string, double> ThamSo { get; set; } = new();
        public string MoTa { get; set; } = "";

        public string CanCu => string.IsNullOrWhiteSpace(DieuKhoan) ? VanBan : $"{VanBan}, {DieuKhoan}";

        /// <summary>Tham số theo tên; thiếu thì báo rõ quy tắc và tên tham số.</summary>
        public double So(string ten) => ThamSo.TryGetValue(ten, out var v) ? v
            : throw new InvalidOperationException($"Quy tắc {Ma} thiếu tham số '{ten}' trong tệp cấu hình rà soát.");
    }

    public sealed class MacDinhCongTrinhRaSoat
    {
        public string GhiChu { get; set; } = "";
        public string HangNguyHiemChayNo { get; set; } = "C";
        public string BacChiuLuaThep { get; set; } = "IV";
        public string BacChiuLuaBtct { get; set; } = "II";
        public string CapNguyHiemKetCau { get; set; } = "S0";
        public double DienTichMoiNguoiXuong { get; set; } = 20;
        public double DienTichMoiNguoiVanPhong { get; set; } = 6;
        public string NhomVanPhong { get; set; } = "F4.3";
        public bool CoSprinkler { get; set; }
        public string Nguon { get; set; } = "";
    }

    public sealed class BangKhoangCachF5
    {
        public TrangThaiDoiChieu TrangThai { get; set; } = TrangThaiDoiChieu.CanDoiChieu;
        public string Nguon { get; set; } = "";
        public List<DongKhoangCachF5> Bang { get; set; } = new();
        /// <summary>Hệ số tăng theo chiều cao gian phòng (G.1.3.3): [cao tới (m), hệ số]; vượt mốc cuối lấy hệ số cuối.</summary>
        public List<double[]> TangTheoChieuCao { get; set; } = new() { new[] { 6.0, 1.0 }, new[] { 12.0, 1.2 }, new[] { 18.0, 1.3 }, new[] { 24.0, 1.4 } };
        /// <summary>Trần sau khi tăng theo chiều cao (G.1.3.3): hạng A, B ≤ 140 m; hạng C ≤ 240 m.</summary>
        public double TranHangAB { get; set; } = 140;
        public double TranHangC { get; set; } = 240;

        static bool Khop(List<string> ds, string v) => ds.Any(x => string.Equals(x, v, StringComparison.OrdinalIgnoreCase));

        /// <summary>
        /// Tra Bảng G.3 QCVN 06:2022 (khoảng cách từ chỗ làm việc xa nhất tới lối ra thoát nạn gần nhất, nhà sản xuất), m.
        /// khoiTich: khối tích gian phòng, m³ (nội suy tuyến tính giữa các mốc, G.1.3.2); matDo: mật độ dòng người, người/m²;
        /// caoPhong: chiều cao gian phòng, m (tăng theo G.1.3.3). Trả về (tìm thấy, giá trị; null = không hạn chế, mô tả cách tra).
        /// </summary>
        public (bool TimThay, double? GiaTri, string MoTa) Tra(string hang, string bac, string cap, double khoiTich, double matDo = 1, double caoPhong = 6)
        {
            var ds = Bang.Where(x => Khop(x.Hang, hang) && Khop(x.BacChiuLua, bac) && Khop(x.CapKetCau, cap)).ToList();
            if (ds.Count == 0 || matDo > 5) return (false, null, "");
            int cot = matDo <= 1 ? 0 : matDo <= 3 ? 1 : 2;
            string cotMoTa = cot == 0 ? "mật độ ≤ 1 người/m²" : cot == 1 ? "mật độ 1–3 người/m²" : "mật độ 3–5 người/m²";
            double? Gt(DongKhoangCachF5 d) => d.KhongHanChe ? null : cot == 0 ? d.MatDo1 : cot == 1 ? d.MatDo3 : d.MatDo5;
            if (ds.Any(d => d.KhongHanChe)) return (true, null, $"hạng {hang}, bậc {bac}, {cap}: không hạn chế");
            double v = khoiTich / 1000;
            var coKt = ds.Where(d => d.KhoiTich != null).OrderBy(d => d.KhoiTich).ToList();
            double gt; string ktMoTa;
            if (coKt.Count == 0) { gt = Gt(ds[0]) ?? 0; ktMoTa = "không phụ thuộc khối tích"; }
            else if (v <= coKt[0].KhoiTich!.Value) { gt = Gt(coKt[0]) ?? 0; ktMoTa = $"khối tích {v:0.#} nghìn m³ (≤ {coKt[0].KhoiTich:0})"; }
            else if (v >= coKt[coKt.Count - 1].KhoiTich!.Value) { gt = Gt(coKt[coKt.Count - 1]) ?? 0; ktMoTa = $"khối tích {v:0.#} nghìn m³ (≥ {coKt[coKt.Count - 1].KhoiTich:0})"; }
            else
            {
                int i = coKt.FindLastIndex(d => d.KhoiTich!.Value <= v);
                var d0 = coKt[i]; var d1 = coKt[i + 1];
                double g0 = Gt(d0) ?? 0, g1 = Gt(d1) ?? 0, t = (v - d0.KhoiTich!.Value) / (d1.KhoiTich!.Value - d0.KhoiTich.Value);
                gt = g0 + (g1 - g0) * t;
                ktMoTa = $"khối tích {v:0.#} nghìn m³ (nội suy {d0.KhoiTich:0}–{d1.KhoiTich:0})";
            }
            if (gt <= 0) return (false, null, "");
            double heSo = 1;
            foreach (var m in TangTheoChieuCao) { heSo = m[1]; if (caoPhong <= m[0] + 1e-9) break; }
            string caoMoTa = "";
            if (heSo > 1)
            {
                double tran = hang.StartsWith("A", StringComparison.OrdinalIgnoreCase) || hang.StartsWith("B", StringComparison.OrdinalIgnoreCase) ? TranHangAB : TranHangC;
                double g2 = gt * heSo;
                if (g2 > tran) g2 = Math.Max(gt, tran);
                caoMoTa = $", phòng cao {caoPhong:0.#} m tăng {heSo * 100 - 100:0} % (G.1.3.3)";
                gt = g2;
            }
            return (true, Math.Round(gt, 1), $"hạng {hang}, bậc {bac}, {cap}, {ktMoTa}, {cotMoTa}{caoMoTa}");
        }
    }

    /// <summary>Một dòng Bảng G.3 QCVN 06:2022 (m). KhoiTich: mốc khối tích gian phòng, nghìn m³ (null = không phụ thuộc).</summary>
    public sealed class DongKhoangCachF5
    {
        public List<string> Hang { get; set; } = new();
        public List<string> BacChiuLua { get; set; } = new();
        public List<string> CapKetCau { get; set; } = new();
        public double? KhoiTich { get; set; }
        public bool KhongHanChe { get; set; }
        public double? MatDo1 { get; set; }
        public double? MatDo3 { get; set; }
        public double? MatDo5 { get; set; }
    }

    /// <summary>Bảng quy tắc rà soát theo tiêu chuẩn (mốc 12), đọc từ ra_soat_tieu_chuan.json nhúng sẵn hoặc tệp riêng (--quy-tac-ra-soat).</summary>
    public sealed class QuyTacRaSoat
    {
        public string GhiChu { get; set; } = "";
        public MacDinhCongTrinhRaSoat MacDinhCongTrinh { get; set; } = new();
        /// <summary>Loại cửa được tính là lối ra thoát nạn.</summary>
        public List<string> LoaiCuaThoatNan { get; set; } = new();
        /// <summary>Loại cửa không được tính là lối ra thoát nạn (cửa cuốn, cửa trượt…).</summary>
        public List<string> LoaiCuaKhongTinhThoatNan { get; set; } = new();
        /// <summary>Khấu trừ khuôn cửa để ra bề rộng / chiều cao thông thuỷ, mm (0 = kích thước khai báo đã là thông thuỷ).</summary>
        public double KhauTruKhuonCua { get; set; }
        /// <summary>Kích thước ô lưới tính đường thoát nạn, mm.</summary>
        public double OLuoi { get; set; } = 250;
        public List<QuyTacMuc> QuyTac { get; set; } = new();
        public BangKhoangCachF5 KhoangCachThoatNanF5 { get; set; } = new();
        public BangKhoangChay KhoangChayF5 { get; set; } = new();
        /// <summary>Nhóm giới hạn thang mốc 4 (VanPhong / CongNghiep / DocDung) → loại thang thoát nạn (ThoatNan / ChoLamViecDonLe / DocDung).</summary>
        public Dictionary<string, string> NhomThang { get; set; } = new();

        public static QuyTacRaSoat MacDinh()
        {
            var asm = typeof(QuyTacRaSoat).Assembly;
            using var s = asm.GetManifestResourceStream("NhaXuong.Core.CauHinh.ra_soat_tieu_chuan.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình ra_soat_tieu_chuan.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<QuyTacRaSoat>(r.ReadToEnd());
        }

        public static QuyTacRaSoat DocTep(string duongDan) => JsonTuyChon.Doc<QuyTacRaSoat>(File.ReadAllText(duongDan));

        public QuyTacMuc? Tim(string ma) => QuyTac.FirstOrDefault(q => q.Ma == ma);
    }
}
