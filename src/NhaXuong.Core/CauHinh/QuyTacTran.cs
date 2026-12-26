using System;
using System.Collections.Generic;
using System.Linq;

namespace NhaXuong.Core.CauHinh
{
    /// <summary>Quy tắc trần treo và chiếu sáng phòng (mục "tran" trong kien_truc.json).</summary>
    public sealed class QuyTacTran
    {
        public double CaoMacDinh { get; set; } = 2800;
        public double CaoWc { get; set; } = 2600;
        /// <summary>Thấp hơn thì cảnh báo.</summary>
        public double CaoToiThieu { get; set; } = 2400;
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
        public double LuxWc { get; set; } = 200;
        public double LuxHanhLang { get; set; } = 100;
        public double LuxMacDinh { get; set; } = 500;
        public string TenMacDinh { get; set; } = "";
        public string NguonDoRoi { get; set; } = "";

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
        /// <summary>W.</summary>
        public double CongSuat { get; set; }
        /// <summary>lm.</summary>
        public double QuangThong { get; set; }
    }

    public sealed class DoRoiPhong
    {
        /// <summary>Từ không dấu, chữ thường.</summary>
        public List<string> TuKhoa { get; set; } = new();
        public double Lux { get; set; }
        public string Ten { get; set; } = "";
        /// <summary>Độ rọi tính trên mặt sàn thay vì mặt làm việc.</summary>
        public bool San { get; set; }
    }
}
