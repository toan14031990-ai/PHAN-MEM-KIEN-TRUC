using System.Collections.Generic;

namespace NhaXuong.Core.ThuyetMinh
{
    public enum LoaiKhoi { Muc, Doan, CongThuc, Bang, CanhBao, NgatTrang, MucLuc, Hinh }

    /// <summary>Một khối của thuyết minh. Muc: tiêu đề cấp 1–3; Doan: đoạn văn; CongThuc: một dòng công thức có thay số;
    /// Bang: bảng (Cot = tiêu đề cột, Hang = các dòng); CanhBao: khung nổi bật; NgatTrang: sang trang;
    /// Hinh: hình vẽ nét, Chu là tên hình in dưới hình.</summary>
    public sealed class KhoiTaiLieu
    {
        public LoaiKhoi Loai { get; set; }
        public int CapDo { get; set; } = 1;
        public string Chu { get; set; } = "";
        public string[] Cot { get; set; } = System.Array.Empty<string>();
        public List<string[]> Hang { get; set; } = new();
        /// <summary>Tỷ lệ bề rộng cột (tuỳ chọn, cùng số phần tử với Cot).</summary>
        public double[]? DoRong { get; set; }
        /// <summary>Dòng (chỉ số) được tô nổi – vd dòng KHÔNG ĐẠT.</summary>
        public HashSet<int> HangNoi { get; set; } = new();
        public HinhVe? Hinh { get; set; }
    }

    /// <summary>Tài liệu thuyết minh trung lập (không phụ thuộc định dạng), dùng chung cho thuyết minh thép (luồng A) và BTCT/móng (luồng B).
    /// Ghi ra Word bằng <see cref="GhiDocx"/> (Core) và PDF bằng NhaXuong.Drawing.ThuyetMinh.GhiPdfThuyetMinh.</summary>
    public sealed class TaiLieu
    {
        public const string CanhBaoMacDinh =
            "KẾT QUẢ LÀ CÔNG CỤ HỖ TRỢ THIẾT KẾ. Kỹ sư có chứng chỉ hành nghề phải kiểm tra số liệu đầu vào, sơ đồ tính, nội lực và toàn bộ kết quả, chịu trách nhiệm và ký trước khi phát hành.";

        public string TieuDe { get; set; } = "";
        public string PhuDe { get; set; } = "";
        /// <summary>Dòng chân trang (in mọi trang); mặc định là cảnh báo công cụ hỗ trợ.</summary>
        public string ChanTrang { get; set; } = "Công cụ hỗ trợ thiết kế – kỹ sư có chứng chỉ kiểm tra và ký.";
        /// <summary>Cảnh báo in nổi bật ngay dưới tiêu đề trang đầu.</summary>
        public string CanhBaoDau { get; set; } = CanhBaoMacDinh;
        public List<KhoiTaiLieu> Khoi { get; } = new();
        /// <summary>Trang bìa (tuỳ chọn): các dòng (nhãn, giá trị) in giữa trang bìa; null = không có bìa, tiêu đề in đầu trang 1.</summary>
        public List<(string Nhan, string GiaTri)>? Bia { get; set; }
        /// <summary>Dòng ký duyệt ở chân trang bìa (vd "CHỦ TRÌ THIẾT KẾ", "KIỂM TRA").</summary>
        public List<string> KyDuyet { get; set; } = new();

        /// <summary>Mục lục: liệt kê các mục cấp ≤ <paramref name="capToiDa"/> kèm số trang (PDF tính đúng; Word cập nhật khi mở).</summary>
        public TaiLieu MucLuc(string tieuDe = "MỤC LỤC", int capToiDa = 2) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.MucLuc, Chu = tieuDe, CapDo = capToiDa }); return this; }

        /// <summary>Mọi câu chữ của tài liệu (kể cả bảng, chữ trong hình), để soát từ điển khi xuất song ngữ.</summary>
        public IEnumerable<string> MoiChu()
        {
            yield return TieuDe; yield return PhuDe; yield return CanhBaoDau; yield return ChanTrang;
            if (Bia != null) foreach (var (nhan, gt) in Bia) { yield return nhan; yield return gt; }
            foreach (var k in KyDuyet) yield return k;
            foreach (var k in Khoi)
            {
                yield return k.Chu;
                foreach (var c in k.Cot) yield return c;
                foreach (var h in k.Hang) foreach (var o in h) yield return o;
                if (k.Hinh != null) foreach (var p in k.Hinh.PhanTu) if (p.Chu != null) yield return p.Chu;
            }
        }

        /// <summary>Song ngữ: dịch các chữ ghi trong hình thành một dòng chú giải để đặt dưới tên hình (trong hình không còn chỗ); null khi không có gì để dịch.</summary>
        public static string? ChuGiaiHinh(HinhVe hinh, SongNgu.NgonNguDich n)
        {
            var ds = new List<string>();
            foreach (var p in hinh.PhanTu)
                if (SongNgu.TuDienDich.MacDinh.Dich(p.Chu, n) is { } d && $"{p.Chu!.Trim()} = {d}" is var s && !ds.Contains(s)) ds.Add(s);
            return ds.Count == 0 ? null : string.Join("; ", ds);
        }

        /// <summary>Các mục được liệt kê trong mục lục (theo thứ tự), cấp ≤ cấp của khối mục lục đầu tiên.</summary>
        public List<KhoiTaiLieu> MucTrongMucLuc()
        {
            var ml = Khoi.Find(k => k.Loai == LoaiKhoi.MucLuc);
            return ml == null ? new List<KhoiTaiLieu>() : Khoi.FindAll(k => k.Loai == LoaiKhoi.Muc && k.CapDo <= ml.CapDo);
        }

        /// <summary>Gộp nhiều thuyết minh thành một tập: mỗi tài liệu thành một PHẦN (mục cấp 1 "PHẦN n. …"), mục cấp 1/2/3 của nó lùi
        /// thành cấp 2/3/3 và số mục đánh lại có tiền tố số phần ("2. Bảng…" → "n.2. Bảng…"). Cảnh báo đầu từng tài liệu giữ lại dạng khối cảnh báo.</summary>
        public void ThemPhan(int so, string tenPhan, TaiLieu t, bool ngatTrang = true)
        {
            if (ngatTrang) NgatTrang();
            Muc(1, $"PHẦN {so}. {tenPhan}");
            if (!string.IsNullOrWhiteSpace(t.PhuDe)) Doan(t.PhuDe);
            foreach (var k in t.Khoi)
            {
                if (k.Loai == LoaiKhoi.MucLuc) continue;
                if (k.Loai != LoaiKhoi.Muc) { Khoi.Add(k); continue; }
                string chu = k.CapDo > 2 ? k.Chu : System.Text.RegularExpressions.Regex.Replace(k.Chu, @"^(\d+(?:\.\d+)*)\.?\s+", m => $"{so}.{m.Groups[1].Value}. ");
                Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.Muc, CapDo = System.Math.Min(3, k.CapDo + 1), Chu = chu });
            }
        }

        public TaiLieu Muc(int capDo, string chu) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.Muc, CapDo = capDo, Chu = chu }); return this; }
        public TaiLieu Doan(string chu) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.Doan, Chu = chu }); return this; }
        public TaiLieu CongThuc(string chu) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.CongThuc, Chu = chu }); return this; }
        public TaiLieu CanhBao(string chu) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.CanhBao, Chu = chu }); return this; }
        public TaiLieu Hinh(HinhVe hinh, string ten) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.Hinh, Hinh = hinh, Chu = ten }); return this; }
        public TaiLieu NgatTrang() { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.NgatTrang }); return this; }

        public TaiLieu Bang(string[] cot, List<string[]> hang, string? tieuDe = null, double[]? doRong = null, IEnumerable<int>? hangNoi = null)
        {
            if (!string.IsNullOrEmpty(tieuDe)) Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.Doan, Chu = tieuDe! , CapDo = 9 });
            var k = new KhoiTaiLieu { Loai = LoaiKhoi.Bang, Cot = cot, Hang = hang, DoRong = doRong };
            if (hangNoi != null) foreach (var i in hangNoi) k.HangNoi.Add(i);
            Khoi.Add(k);
            return this;
        }
    }
}
