using System.Collections.Generic;

namespace NhaXuong.Core.ThuyetMinh
{
    public enum LoaiKhoi { Muc, Doan, CongThuc, Bang, CanhBao, NgatTrang }

    /// <summary>Một khối của thuyết minh. Muc: tiêu đề cấp 1–3; Doan: đoạn văn; CongThuc: một dòng công thức có thay số;
    /// Bang: bảng (Cot = tiêu đề cột, Hang = các dòng); CanhBao: khung nổi bật; NgatTrang: sang trang.</summary>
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

        public TaiLieu Muc(int capDo, string chu) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.Muc, CapDo = capDo, Chu = chu }); return this; }
        public TaiLieu Doan(string chu) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.Doan, Chu = chu }); return this; }
        public TaiLieu CongThuc(string chu) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.CongThuc, Chu = chu }); return this; }
        public TaiLieu CanhBao(string chu) { Khoi.Add(new KhoiTaiLieu { Loai = LoaiKhoi.CanhBao, Chu = chu }); return this; }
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
