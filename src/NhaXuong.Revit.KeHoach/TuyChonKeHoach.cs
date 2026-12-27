namespace NhaXuong.Revit.KeHoach
{
    /// <summary>Chọn nhóm phần tử sẽ dựng trong Revit. Mặc định dựng đủ kiến trúc + kết cấu, trừ thanh chống xà gồ (rất nhiều, ít giá trị trong mô hình Revit).</summary>
    public sealed class TuyChonKeHoach
    {
        // Kiến trúc
        public bool Tuong { get; set; } = true;
        public bool Cua { get; set; } = true;
        public bool San { get; set; } = true;
        public bool Mai { get; set; } = true;
        /// <summary>Trần treo, bộ đèn.</summary>
        public bool Tran { get; set; } = true;
        public bool CauThang { get; set; } = true;
        public bool LanCan { get; set; } = true;
        /// <summary>Thiết bị vệ sinh, vách compact, cửa buồng WC.</summary>
        public bool VeSinh { get; set; } = true;
        public bool Phong { get; set; } = true;
        /// <summary>Ghi thuộc tính của mô hình thành tham số chia sẻ NX_… trên từng phần tử.</summary>
        public bool ThuocTinh { get; set; } = true;
        // Kết cấu
        public bool Cot { get; set; } = true;
        public bool Keo { get; set; } = true;
        public bool DamCauTruc { get; set; } = true;
        public bool XaGoMai { get; set; } = true;
        public bool XaGoTuong { get; set; } = true;
        public bool GiangMai { get; set; } = true;
        /// <summary>Mặt tiền và màu như SketchUp: khung viền, lam, dải ốp, logo; tường dọc nhà hai màu xen kẽ theo bước cột; màu tôn mái, tường theo bộ phối màu.</summary>
        public bool MatTien { get; set; } = true;
        public bool GiangCot { get; set; } = true;
        public bool ThanhChong { get; set; } = true;
        public bool ThanhChongXaGo { get; set; }
        public bool Mong { get; set; } = true;
        public bool CoMong { get; set; } = true;
        public bool Coc { get; set; } = true;
        public bool GiangMong { get; set; } = true;
        public bool DamVanPhong { get; set; } = true;

        /// <summary>Phần trục kéo dài ra ngoài trục biên, mm.</summary>
        public double TrucVuotRa { get; set; } = 3000;
        /// <summary>Chiều dày nhỏ nhất của một lớp tường/mái trong Revit (tôn 0,45 mm được thể hiện bằng lớp này), mm.</summary>
        public double DayLopToiThieu { get; set; } = 1;

        public static TuyChonKeHoach ChiKienTruc() => new()
        {
            Cot = false, Keo = false, DamCauTruc = false, XaGoMai = false, XaGoTuong = false, GiangMai = false, GiangCot = false,
            ThanhChong = false, Mong = false, CoMong = false, Coc = false, GiangMong = false, DamVanPhong = false,
        };

        public static TuyChonKeHoach ChiKetCau() => new() { Tuong = false, Cua = false, San = false, Mai = false, CauThang = false, LanCan = false, VeSinh = false, Phong = false, MatTien = false, Tran = false };
    }
}
