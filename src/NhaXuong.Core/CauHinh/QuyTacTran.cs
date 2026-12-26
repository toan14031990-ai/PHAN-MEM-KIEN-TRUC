using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.CauHinh
{
    /// <summary>Quy tắc trần treo và chiếu sáng phòng (mục "tran" trong kien_truc.json).</summary>
    public sealed class QuyTacTran
    {
        public double CaoMacDinh { get; set; } = 2800;
        public double CaoWc { get; set; } = 2600;
        /// <summary>Thấp hơn thì cảnh báo.</summary>
        public double CaoToiThieu { get; set; } = 2400;
        /// <summary>Thấp hơn thì không đi lại được: số nhập là lỗi, chỗ trống dưới dầm ít hơn thì không làm trần.</summary>
        public double CaoDiLaiMin { get; set; } = 2000;
        /// <summary>Khoảng tối thiểu từ đáy dầm, đáy kèo tới mặt trần để đi khung xương, đèn âm, mm.</summary>
        public double KheDuoiDam { get; set; } = 150;
        /// <summary>Nhịp dầm lớn nhất của khối văn phòng khi chưa có tiết diện dầm, mm.</summary>
        public double NhipDamVanPhong { get; set; } = 7500;
        /// <summary>Mặt trần cao hơn đỉnh cửa ít nhất chừng này khi tự chọn cao trần, mm.</summary>
        public double CaoTrenDinhCua { get; set; } = 100;
        /// <summary>Cao mặt phẳng làm việc để tính độ rọi, mm.</summary>
        public double MatLamViec { get; set; } = 750;
        public double HeSoSuyGiam { get; set; } = 0.8;
        /// <summary>Khoảng cách đèn lớn nhất so với chiều cao treo đèn trên mặt làm việc.</summary>
        public double TyLeKhoangCachDen { get; set; } = 1.5;
        public double RongTamPanel { get; set; } = 1150;
        /// <summary>Hệ số sử dụng quang thông theo chỉ số phòng K.</summary>
        public List<HeSoSuDungDen> HeSoSuDung { get; set; } = new();
        public string NguonHeSo { get; set; } = "";
        public List<MauDen> Den { get; set; } = new();
        /// <summary>Độ rọi theo từ có trong tên phòng, dòng trên xét trước.</summary>
        public List<DoRoiPhong> DoRoi { get; set; } = new();
        /// <summary>Độ rọi thiết kế; mức tối thiểu của tiêu chuẩn ghi riêng vì có khu lấy sáng hơn tiêu chuẩn.</summary>
        public double LuxWc { get; set; } = 300;
        public double LuxWcTieuChuan { get; set; } = 200;
        public double LuxHanhLang { get; set; } = 300;
        public double LuxHanhLangTieuChuan { get; set; } = 100;
        public double LuxMacDinh { get; set; } = 500;
        public string TenMacDinh { get; set; } = "";
        public string NguonDoRoi { get; set; } = "";
        /// <summary>Độ rọi khu sản xuất theo công việc.</summary>
        public List<DoRoiCongViec> DoRoiXuong { get; set; } = new();
        /// <summary>Đèn nhà xưởng theo chiều cao treo trên mặt sàn, dòng đầu tiên đủ cao thì dùng.</summary>
        public List<DenTheoCaoTreo> DenXuong { get; set; } = new();
        /// <summary>Độ rọi mặt bậc, chiếu nghỉ.</summary>
        public double LuxThang { get; set; } = 150;
        /// <summary>Mã các mẫu đèn dùng cho buồng thang.</summary>
        public List<string> DenThang { get; set; } = new();
        /// <summary>Chiếu thang không có bản phía trên: đèn gắn tường cao chừng này trên mặt chiếu, mm.</summary>
        public double CaoDenTuongThang { get; set; } = 2800;

        /// <summary>Hệ số sử dụng tại chỉ số phòng k, nội suy trong bảng; ngoài bảng lấy đầu mút.</summary>
        public double U(double k)
        {
            var b = HeSoSuDung.OrderBy(x => x.K).ToList();
            if (b.Count == 0) return 0.6;
            if (k <= b[0].K) return b[0].U;
            for (int i = 1; i < b.Count; i++)
                if (k <= b[i].K) return b[i - 1].U + (b[i].U - b[i - 1].U) * (k - b[i - 1].K) / (b[i].K - b[i - 1].K);
            return b[b.Count - 1].U;
        }

        public MauDen LayDen(string ma) => Den.FirstOrDefault(d => d.Ma == ma) ?? throw new InvalidOperationException($"Thiếu mẫu đèn {ma} trong mục \"tran\" của quy tắc kiến trúc.");
    }

    public sealed class HeSoSuDungDen
    {
        public double K { get; set; }
        public double U { get; set; }
    }

    public sealed class MauDen
    {
        public string Ma { get; set; } = "";
        public string Ten { get; set; } = "";
        public double Rong { get; set; }
        public double Dai { get; set; }
        public bool Tron { get; set; }
        public bool OpNoi { get; set; }
        /// <summary>Chiều cao thân đèn dưới mặt gắn, mm.</summary>
        public double Cao { get; set; }
        /// <summary>W.</summary>
        public double CongSuat { get; set; }
        /// <summary>lm.</summary>
        public double QuangThong { get; set; }
        /// <summary>Tên kèm công suất, quang thông, ghi trên bản vẽ.</summary>
        public string MoTa()
        {
            static string So(double v) => v.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',');
            string w = So(CongSuat) + " W";
            return (Ten.EndsWith(w, StringComparison.Ordinal) ? Ten : $"{Ten}, {w}") + $", {So(QuangThong)} lm";
        }
    }

    public sealed class DoRoiCongViec
    {
        public CongViecXuong CongViec { get; set; }
        /// <summary>Độ rọi thiết kế.</summary>
        public double Lux { get; set; }
        /// <summary>Mức tối thiểu của tiêu chuẩn; trống = bằng <see cref="Lux"/>.</summary>
        public double? LuxTieuChuan { get; set; }
        public string Ten { get; set; } = "";
    }

    public sealed class DenTheoCaoTreo
    {
        public string Ma { get; set; } = "";
        /// <summary>Dùng khi treo không cao hơn chừng này, mm; 0 = không giới hạn.</summary>
        public double CaoDen { get; set; }
    }

    public sealed class DoRoiPhong
    {
        /// <summary>Từ không dấu, chữ thường.</summary>
        public List<string> TuKhoa { get; set; } = new();
        /// <summary>Độ rọi thiết kế.</summary>
        public double Lux { get; set; }
        /// <summary>Mức tối thiểu của tiêu chuẩn; trống = bằng <see cref="Lux"/>.</summary>
        public double? LuxTieuChuan { get; set; }
        public string Ten { get; set; } = "";
        /// <summary>Độ rọi tính trên mặt sàn thay vì mặt làm việc.</summary>
        public bool San { get; set; }
    }
}
