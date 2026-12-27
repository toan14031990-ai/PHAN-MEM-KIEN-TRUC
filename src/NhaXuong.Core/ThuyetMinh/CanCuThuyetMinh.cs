using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.KetCau;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.ThuyetMinh
{
    /// <summary>Ba tập thuyết minh. Mã ngắn dùng cho lệnh, tên tệp và cấu hình thuyet_minh.json.</summary>
    public enum PhanThuyetMinh { KienTruc, KetCau, ThiCong }

    /// <summary>Danh mục văn bản, tiêu chuẩn làm căn cứ (thuyet_minh.json). Mục chưa tra được tình trạng hiệu lực thì in rõ "Cần đối chiếu".</summary>
    public sealed class CanCuThuyetMinh
    {
        public string GhiChu { get; set; } = "";
        public string NgayTra { get; set; } = "";
        public List<VanBan> VanBan { get; set; } = new();
        public List<VanBan> TieuChuan { get; set; } = new();

        public static CanCuThuyetMinh MacDinh()
        {
            using var s = typeof(CanCuThuyetMinh).Assembly.GetManifestResourceStream("NhaXuong.Core.CauHinh.thuyet_minh.json")
                ?? throw new InvalidOperationException("Thiếu tài nguyên cấu hình thuyet_minh.json");
            using var r = new StreamReader(s);
            return JsonTuyChon.Doc<CanCuThuyetMinh>(r.ReadToEnd());
        }

        /// <summary>In hai bảng căn cứ của một tập, chỉ gồm mục hợp với công trình.</summary>
        public void In(TaiLieu t, PhanThuyetMinh phan, MoHinhDaDung m)
        {
            string ma = TmChung.Ma(phan);
            void Bang(string tieuDe, List<VanBan> ds)
            {
                var hang = ds.Where(v => v.Phan.Contains(ma) && Hop(v.ChiKhi, m)).Select((v, i) => new[]
                {
                    (i + 1).ToString(CultureInfo.InvariantCulture), v.So, v.Ten,
                    (v.DaTra ? "Đã tra " + NgayTra : "Cần đối chiếu") + (v.HieuLuc == "" ? "" : ", áp dụng " + v.HieuLuc) + (v.GhiChu == "" ? "" : "; " + v.GhiChu),
                }).ToList();
                if (hang.Count > 0) t.Bang(new[] { "STT", "Số hiệu", "Tên", "Tình trạng" }, hang, tieuDe, new double[] { 5, 24, 41, 30 });
            }
            Bang("VĂN BẢN PHÁP LUẬT", VanBan);
            Bang("QUY CHUẨN, TIÊU CHUẨN", TieuChuan);
            t.Doan($"Tình trạng hiệu lực tra trên mạng ngày {NgayTra}, chưa so với bản in. Mục ghi \"Cần đối chiếu\" phải kiểm tra trước khi nộp hồ sơ. Kỹ sư bổ sung quyết định chủ trương đầu tư, quy hoạch chi tiết, hợp đồng và nhiệm vụ thiết kế.");
        }

        private static bool Hop(string? khi, MoHinhDaDung m) => khi switch
        {
            null or "" => true,
            "coc" => TmChung.CoCoc(m),
            "cocLyTam" => TmChung.CoCoc(m) && TmChung.LaCocLyTam(m),
            "thep" => m.KetCau.VatLieuKhung == VatLieuKc.Thep || m.KetCau.ThongKeThepHinh.Count > 0,
            "xuong" => !m.CongTrinh.LaNhaVanPhong,
            "docXe" => m.KienTruc.NhieuTang?.DocXe != null,
            "veSinhTheoNguoi" => m.KienTruc.KhuVeSinh.Count > 0,
            _ => throw new FormatException($"thuyet_minh.json: không hiểu chiKhi '{khi}'."),
        };
    }

    public sealed class VanBan
    {
        public string So { get; set; } = "";
        public string Ten { get; set; } = "";
        public List<string> Phan { get; set; } = new();
        public string HieuLuc { get; set; } = "";
        public string GhiChu { get; set; } = "";
        public bool DaTra { get; set; }
        public string? ChiKhi { get; set; }
    }

    /// <summary>Chữ, số và bìa dùng chung cho các tập thuyết minh.</summary>
    public static class TmChung
    {
        public const string OTrong = "……………………";

        public static string Ma(PhanThuyetMinh p) => p switch { PhanThuyetMinh.KienTruc => "kt", PhanThuyetMinh.KetCau => "kc", _ => "tc" };
        public static string Ten(PhanThuyetMinh p) => p switch
        {
            PhanThuyetMinh.KienTruc => "Thuyết minh kiến trúc", PhanThuyetMinh.KetCau => "Thuyết minh kết cấu", _ => "Thuyết minh biện pháp thi công",
        };
        public static string DuoiTep(PhanThuyetMinh p) => p switch
        {
            PhanThuyetMinh.KienTruc => "_THUYET-MINH-KIEN-TRUC", PhanThuyetMinh.KetCau => "_THUYET-MINH-KET-CAU", _ => "_BIEN-PHAP-THI-CONG",
        };

        public static string S(double v, string f = "0.##")
        {
            var s = v.ToString(f, CultureInfo.InvariantCulture).Replace('.', ',');
            return s is "-0" ? "0" : s;
        }
        /// <summary>mm đổi ra m.</summary>
        public static string M(double mm, string f = "0.##") => S(mm / 1000, f);
        /// <summary>Cao độ ghi trên bản vẽ, vd "+7,800".</summary>
        public static string CaoDo(double mm) => (Math.Abs(mm) < 0.5 ? "±" : mm > 0 ? "+" : "-") + S(Math.Abs(mm) / 1000, "0.000");
        public static string DauHoa(string s) => s.Length == 0 ? s : char.ToUpper(s[0]) + s.Substring(1);

        public static bool CoCoc(MoHinhDaDung m) => m.KetCau.LoaiMong.Any(l => l.Loai == LoaiMongDinhVi.Coc);
        public static int SoCoc(MoHinhDaDung m) => m.KetCau.LoaiMong.Where(l => l.Loai == LoaiMongDinhVi.Coc).Sum(l => l.Coc.Count * l.SoLuong);
        /// <summary>Mô hình đang tính cọc vuông đặc hay cọc tròn ly tâm.</summary>
        public static bool LaCocLyTam(MoHinhDaDung m) => m.KetCau.CocDung.Tron;
        public static string TenCoc(MoHinhDaDung m) => m.KetCau.CocDung.Tron
            ? $"cọc tròn ly tâm PHC D{S(m.KetCau.CocDung.Canh)}, thành dày {S(CocLyTam.Chon(m.KetCau.CocDung.Canh).Day)} mm" : $"cọc bê tông cốt thép vuông {S(m.KetCau.CocDung.Canh)}×{S(m.KetCau.CocDung.Canh)}";
        /// <summary>Cạnh hoặc đường kính ngoài của cọc, mm.</summary>
        public static double CoCocMm(MoHinhDaDung m) => m.KetCau.CocDung.Canh;

        /// <summary>Kết quả dựa vào số liệu nào: địa chất đã nhập, địa chất tham khảo của khu công nghiệp có sẵn trong phần mềm, hay chỉ thông số nhập tay.</summary>
        public static string NguonTinh(MoHinhDaDung m)
        {
            if (m.KetCau.Nen is { } n) return n.LaMau
                ? $"Tính theo địa chất và thông số đã nhập. Địa chất lấy từ số liệu tham khảo có sẵn trong phần mềm ({n.Nguon}), phải thay bằng báo cáo khảo sát tại công trình trước khi thi công"
                : $"Tính theo địa chất và thông số đã nhập. Địa chất: {n.Nguon}";
            return m.CongTrinh.KetCau?.DiaChat?.SucChiuTai is double r
                ? $"Tính theo địa chất và thông số đã nhập. Sức chịu tải nền nhập tay R = {S(r, "0")} kPa, chưa có bảng lớp đất"
                : $"Tính theo thông số đã nhập, chưa nhập địa chất. Sức chịu tải nền lấy giá trị mặc định R = {S(m.KetCau.SucChiuTai, "0")} kPa";
        }

        public static TaiLieu Bia(string tieuDe, MoHinhDaDung m, string ngay, string phan, string ghiChuDau, params string[] ky)
        {
            var tt = m.CongTrinh.ThongTin;
            var t = new TaiLieu
            {
                TieuDe = tieuDe, PhuDe = $"{tt.Ten} – {tt.HangMuc}",
                ChanTrang = $"{tt.Ten} – {DauHoa(tieuDe.ToLower())} – kỹ sư có chứng chỉ kiểm tra và ký",
                CanhBaoDau = ghiChuDau,
                Bia = new List<(string, string)>
                {
                    ("CÔNG TRÌNH:", tt.Ten), ("HẠNG MỤC:", tt.HangMuc), ("ĐỊA ĐIỂM:", tt.DiaDiem.Ten), ("CHỦ ĐẦU TƯ:", tt.ChuDauTu),
                    ("PHẦN:", phan), ("GIAI ĐOẠN:", tt.GiaiDoan), ("MÃ HỒ SƠ:", tt.MaHoSo), ("NGÀY LẬP:", ngay),
                },
                KyDuyet = ky.ToList(),
            };
            t.Bia!.RemoveAll(b => string.IsNullOrWhiteSpace(b.Item2));
            t.MucLuc("MỤC LỤC", 2);
            t.NgatTrang();
            return t;
        }

        /// <summary>Bảng ô trống cho kỹ sư điền: phần mềm không có số liệu, không tự đặt ra.</summary>
        public static void OKySu(TaiLieu t, string moDau, params (string Muc, string GhiChu)[] ds)
        {
            t.Doan(moDau);
            t.Bang(new[] { "Nội dung", "Kỹ sư điền", "Ghi chú" }, ds.Select(d => new[] { d.Muc, OTrong, d.GhiChu }).ToList(), null, new double[] { 36, 28, 36 });
        }

        public static string TenKhung(MoHinhDaDung m)
        {
            bool nhieu = m.KienTruc.SoTangXuong > 1, thep = m.CongTrinh.KhoiNha.LoaiKhung == LoaiKhung.ThepTienChe;
            return thep ? (nhieu ? "khung thép nhiều tầng" : "khung thép tiền chế") : nhieu ? "khung bê tông cốt thép nhiều tầng" : "khung bê tông cốt thép";
        }
    }
}
