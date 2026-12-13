using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Khối văn phòng đặt trong lưới trục của xưởng, giới hạn bởi bốn trục.</summary>
    /// <summary>Khối văn phòng nằm trong nhà xưởng (giữa các trục xưởng) hay là khối riêng ghép ngoài một mặt nhà.</summary>
    public enum ViTriKhoiVanPhong { TrongXuong, NgoaiXuong }

    /// <summary>Mặt nhà xưởng mà khối văn phòng ngoài xưởng ghép vào.</summary>
    public enum MatGhepVanPhong { MatTruoc, MatSau, HoiDau, HoiCuoi }

    public sealed class KhoiVanPhong
    {
        /// <summary>Trong xưởng (mặc định) hay ngoài xưởng (khối riêng có lưới cột, móng, mái riêng; tách xưởng bằng khe lún).</summary>
        public ViTriKhoiVanPhong ViTri { get; set; } = ViTriKhoiVanPhong.TrongXuong;
        /// <summary>Văn phòng ngoài xưởng: ghép vào mặt nào của xưởng. Mặt trước = phía trục dọc đầu (A), mặt sau = trục dọc cuối, hồi đầu = trục 1, hồi cuối = trục ngang cuối.</summary>
        public MatGhepVanPhong MatGhep { get; set; } = MatGhepVanPhong.MatTruoc;
        /// <summary>Văn phòng ngoài xưởng: khe lún giữa mép ngoài bao che xưởng và mép cột văn phòng, mm.</summary>
        public double KheLun { get; set; } = 100;
        public string TuTrucNgang { get; set; } = "";
        public string DenTrucNgang { get; set; } = "";
        public string TuTrucDoc { get; set; } = "";
        public string DenTrucDoc { get; set; } = "";
        public int SoTang { get; set; } = 2;
        /// <summary>Vách kính mặt tiền (mặt dựng khung nhôm kính) cho các mặt phòng giáp ngoài nhà, thay cửa sổ. Mặc định bật.</summary>
        public bool VachKinhMatTien { get; set; } = true;
        public bool LaNgoaiXuong() => ViTri == ViTriKhoiVanPhong.NgoaiXuong;
        /// <summary>Chiều dài văn phòng theo chiều dài nhà, mm. Có nhập thì phần mềm tự tìm trục kết thúc (DenTrucNgang) gần nhất tính từ TuTrucNgang.</summary>
        public double? Dai { get; set; }
        /// <summary>Chiều rộng văn phòng theo chiều rộng nhà, mm. Có nhập thì phần mềm tự tìm trục kết thúc (DenTrucDoc) gần nhất tính từ TuTrucDoc.</summary>
        public double? Rong { get; set; }
        /// <summary>Chiều cao từng tầng, mm. Một phần tử thì dùng chung cho mọi tầng.</summary>
        public List<double> ChieuCaoTang { get; set; } = new() { 3600 };

        /// <summary>Danh sách phòng theo tầng (tên, diện tích mong muốn). Bỏ trống thì dùng danh sách phòng mặc định trong cấu hình.</summary>
        public List<PhongKhaiBao> Phong { get; set; } = new();
        /// <summary>Bề rộng hành lang giữa (tim tường – tim tường), mm. Bỏ trống thì lấy theo cấu hình.</summary>
        public double? RongHanhLang { get; set; }
        /// <summary>Kích thước ô thang bộ để trống (thang chi tiết làm ở mốc 4). Bỏ trống thì lấy theo cấu hình.</summary>
        public ThangKhaiBao? Thang { get; set; }
        /// <summary>Số ô thang (1 hoặc 2). Bỏ trống: 1 thang, tự thêm thang thứ hai ở đầu hành lang đối diện khi tầng trên cần hai lối ra
        /// hoặc khoảng cách thoát nạn tới một thang vượt giới hạn QCVN 06:2022.</summary>
        public int? SoThang { get; set; }
        public TuongXayKhaiBao? TuongNgoai { get; set; }
        public TuongXayKhaiBao? TuongTrong { get; set; }
        /// <summary>Cốt nền tầng 1 văn phòng so với ±0.000 nền xưởng, mm.</summary>
        public double CotNenTang1 { get; set; }

        public double CaoTang(int tang) => ChieuCaoTang.Count == 0 ? 3600 : ChieuCaoTang.Count == 1 ? ChieuCaoTang[0] : ChieuCaoTang[System.Math.Min(tang - 1, ChieuCaoTang.Count - 1)];
        public double TongChieuCao { get { double t = 0; for (int i = 1; i <= SoTang; i++) t += CaoTang(i); return t; } }
    }

    public sealed class PhongKhaiBao
    {
        public string Ten { get; set; } = "";
        public int Tang { get; set; } = 1;
        /// <summary>Diện tích mong muốn, m².</summary>
        public double DienTich { get; set; }
        /// <summary>Phòng vệ sinh: xếp cạnh ô thang, cửa nhỏ hơn.</summary>
        public bool LaWc { get; set; }
    }

    public sealed class ThangKhaiBao
    {
        /// <summary>Bề rộng ô thang (hai vế + giếng), mm.</summary>
        public double Rong { get; set; } = 2700;
        /// <summary>Chiều dài ô thang (vế thang + chiếu nghỉ + chiếu tới), mm.</summary>
        public double Dai { get; set; } = 5400;
        /// <summary>Đặt ở đầu hành lang phía trục bắt đầu ("Dau") hay phía trục kết thúc ("Cuoi").</summary>
        public string ViTri { get; set; } = "Cuoi";
    }
}
