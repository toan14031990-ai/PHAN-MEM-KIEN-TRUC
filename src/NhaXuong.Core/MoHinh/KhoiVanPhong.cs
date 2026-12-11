using System.Collections.Generic;

namespace NhaXuong.Core.MoHinh
{
    /// <summary>Khối văn phòng đặt trong lưới trục của xưởng, giới hạn bởi bốn trục.</summary>
    public sealed class KhoiVanPhong
    {
        public string TuTrucNgang { get; set; } = "";
        public string DenTrucNgang { get; set; } = "";
        public string TuTrucDoc { get; set; } = "";
        public string DenTrucDoc { get; set; } = "";
        public int SoTang { get; set; } = 2;
        /// <summary>Chiều cao từng tầng, mm. Một phần tử thì dùng chung cho mọi tầng.</summary>
        public List<double> ChieuCaoTang { get; set; } = new() { 3600 };
    }
}
