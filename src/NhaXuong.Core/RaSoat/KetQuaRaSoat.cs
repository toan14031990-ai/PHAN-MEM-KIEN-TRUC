using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.Core.RaSoat
{
    /// <summary>Kết luận của một lần kiểm tra theo một quy tắc tại một vị trí.</summary>
    public enum KetLuan { Dat, KhongDat, ChuaKiemTra }

    /// <summary>Một dòng kết quả rà soát: quy tắc, đối tượng, vị trí (trục / tầng), giá trị thực tế so với giới hạn, điều khoản, mức độ.</summary>
    public sealed class MucRaSoat
    {
        public string Ma { get; set; } = "";
        public string Nhom { get; set; } = "";
        public string TenQuyTac { get; set; } = "";
        public KetLuan KetLuan { get; set; }
        /// <summary>Mức độ khi không đạt (Loi / CanhBao); dòng đạt giữ mức độ của quy tắc để thống kê.</summary>
        public MucDo MucDo { get; set; }
        /// <summary>Đối tượng được kiểm tra: "Cửa CTH1", "Thang T1 (tầng 1→2)", "Gian xưởng"…</summary>
        public string DoiTuong { get; set; } = "";
        public string MoTa { get; set; } = "";
        /// <summary>Vị trí theo trục, vd "trục A, giữa trục 3–4".</summary>
        public string ViTri { get; set; } = "";
        public string Tang { get; set; } = "";
        public string GiaTri { get; set; } = "";
        public string GioiHan { get; set; } = "";
        public string CanCu { get; set; } = "";
        public TrangThaiDoiChieu TrangThai { get; set; }
        /// <summary>Hướng xử lý gợi ý.</summary>
        public string DeXuat { get; set; } = "";
        /// <summary>Ô dữ liệu nhập liên quan (đường dẫn JSON), để sửa.</summary>
        public string DuongDan { get; set; } = "";
        /// <summary>Điểm đánh dấu trên mặt bằng (mm), nếu có.</summary>
        public Diem2? Diem { get; set; }

        public bool LaLoi => KetLuan == KetLuan.KhongDat && MucDo == MucDo.Loi;
        public bool LaCanhBao => KetLuan == KetLuan.KhongDat && MucDo == MucDo.CanhBao;
        public string NhanMucDo => KetLuan switch
        {
            KetLuan.Dat => "ĐẠT",
            KetLuan.ChuaKiemTra => "CHƯA KIỂM TRA",
            _ => MucDo == MucDo.Loi ? "LỖI" : "CẢNH BÁO",
        };
    }

    /// <summary>Lưới khoảng cách thoát nạn của một tầng (để vẽ và kiểm chứng): ô (i, j) có tâm X0 + (i + 0,5)·O, Y0 + (j + 0,5)·O.</summary>
    public sealed class LuoiThoatNan
    {
        public int Tang { get; set; } = 1;
        public double X0 { get; set; }
        public double Y0 { get; set; }
        public double O { get; set; }
        public int Nx { get; set; }
        public int Ny { get; set; }
        /// <summary>Khoảng cách tới lối ra gần nhất, m; NaN = ô bị chặn (tường) hoặc ngoài phạm vi; +∞ = không tới được lối ra.</summary>
        public double[] KhoangCach { get; set; } = System.Array.Empty<double>();
        /// <summary>Lối ra dùng làm nguồn (tâm, mô tả).</summary>
        public List<(Diem2 Tam, string Ten)> LoiRa { get; set; } = new();
        public Diem2 Tam(int i, int j) => new(X0 + (i + 0.5) * O, Y0 + (j + 0.5) * O);
        public double this[int i, int j] => KhoangCach[j * Nx + i];
    }

    /// <summary>Kết quả rà soát toàn công trình.</summary>
    public sealed class KetQuaRaSoat
    {
        public string TenCongTrinh { get; set; } = "";
        /// <summary>Thông số dùng để rà soát (hạng, bậc chịu lửa, số người…) kèm nguồn ("nhập" / "mặc định cấu hình").</summary>
        public List<(string Ten, string GiaTri, string Nguon)> ThongSo { get; set; } = new();
        public List<MucRaSoat> Muc { get; set; } = new();
        /// <summary>Quy tắc bị tắt trong cấu hình hoặc bỏ qua theo khai báo công trình (mã, lý do).</summary>
        public List<(string Ma, string LyDo)> BoQua { get; set; } = new();
        public List<LuoiThoatNan> Luoi { get; set; } = new();
        public List<QuyTacMuc> QuyTac { get; set; } = new();
        public BangKhoangCachF5? BangF5 { get; set; }

        public IEnumerable<MucRaSoat> Loi => Muc.Where(m => m.LaLoi);
        public IEnumerable<MucRaSoat> CanhBao => Muc.Where(m => m.LaCanhBao);
        public int SoLoi => Loi.Count();
        public int SoCanhBao => CanhBao.Count();
        public int SoDat => Muc.Count(m => m.KetLuan == KetLuan.Dat);
    }
}
