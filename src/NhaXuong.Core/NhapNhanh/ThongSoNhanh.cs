using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using NhaXuong.Core.MoHinh;

namespace NhaXuong.Core.NhapNhanh
{
    public enum ViTriVanPhong { DauHoiDau, DauHoiCuoi }

    /// <summary>
    /// Các ô nhập nhanh của một nhà xưởng (đơn vị mm, tấn, %). Ô để trống (null) nghĩa là "chưa nhập": khi dựng mô hình
    /// phần mềm lấy giá trị mặc định và ghi rõ là mặc định. Thư viện mẫu và ô mô tả bằng chữ đều điền vào lớp này,
    /// rồi <see cref="DungTuThongSo"/> dựng tệp mô hình trung tâm (<see cref="CongTrinh"/>).
    /// </summary>
    public sealed class ThongSoNhanh
    {
        public string? Ten { get; set; }
        /// <summary>Nhà văn phòng đứng riêng, không có xưởng. Trống = nhà xưởng. Số tầng, chiều cao tầng dùng chung ô <see cref="SoTangXuong"/>, <see cref="ChieuCaoTangXuong"/>.</summary>
        public bool? NhaVanPhong { get; set; }
        public string? DiaDiem { get; set; }
        public string? VungGio { get; set; }
        public DangDiaHinh? DangDiaHinh { get; set; }

        public LoaiKhung? LoaiKhung { get; set; }
        public KieuCotThep? KieuCotThep { get; set; }
        /// <summary>Khung BTCT lắp ghép hay đổ toàn khối. Trống = lắp ghép (khung thép không dùng).</summary>
        public PhuongPhapThiCong? PhuongPhapThiCong { get; set; }
        /// <summary>Tổng bề rộng nhà theo phương ngang (tổng các nhịp), mm.</summary>
        public double? BeRong { get; set; }
        /// <summary>Danh sách nhịp, mm. Nếu chỉ có bề rộng thì tự chia nhịp.</summary>
        public List<double>? Nhip { get; set; }
        /// <summary>Tổng chiều dài nhà (dọc nhà), mm.</summary>
        public double? ChieuDai { get; set; }
        public double? Buoc { get; set; }
        /// <summary>Cao độ đỉnh cột (mặt trên kèo tại trục biên), mm.</summary>
        public double? CaoDoDinhCot { get; set; }
        public double? DoDocMai { get; set; }
        public bool? CuaTroi { get; set; }
        /// <summary>Tường chắn mái bốn mặt nhà. Trống = có.</summary>
        public bool? TuongChanMai { get; set; }

        /// <summary>Sức nâng cầu trục, tấn. 0 = không có cầu trục.</summary>
        public double? SucNangCauTruc { get; set; }
        public int? SoCauTrucMoiNhip { get; set; }
        /// <summary>Các nhịp có cầu trục (đánh số từ 1). Trống = mọi nhịp.</summary>
        public List<int>? NhipCoCauTruc { get; set; }
        public CheDoLamViec? CheDoCauTruc { get; set; }

        /// <summary>Số tầng văn phòng. 0 = không có văn phòng.</summary>
        public int? SoTangVanPhong { get; set; }
        public ViTriVanPhong? ViTriVanPhong { get; set; }
        /// <summary>Chiều dài khối văn phòng dọc nhà, mm (làm tròn lên theo bước cột).</summary>
        public double? ChieuDaiVanPhong { get; set; }
        public double? ChieuCaoTangVanPhong { get; set; }

        // Xưởng nhiều tầng (sàn tầng toàn nhà) + lối lên cao
        /// <summary>Số tầng của xưởng (≥ 2: có sàn tầng toàn nhà; 1 hoặc trống: xưởng 1 tầng).</summary>
        public int? SoTangXuong { get; set; }
        /// <summary>Chiều cao tầng xưởng (mm, mặt sàn đến mặt sàn), các tầng dưới tầng trên cùng.</summary>
        public double? ChieuCaoTangXuong { get; set; }
        /// <summary>Hoạt tải sàn tầng (kN/m²).</summary>
        public double? HoatTaiSan { get; set; }
        /// <summary>Có dốc xe (cầu dẫn) lên các tầng.</summary>
        public bool? DocXe { get; set; }
        /// <summary>Cửa ở mặt tiền: cửa cuốn (mặc định) hoặc cửa kính lối vào.</summary>
        public CuaMatTien? CuaMatTien { get; set; }
        /// <summary>Số nam, nữ mỗi ca trên một tầng để tính khu vệ sinh.</summary>
        public int? SoNam { get; set; }
        public int? SoNu { get; set; }
        /// <summary>Bậc chịu lửa của nhà (I…V). Trống = theo cấu hình rà soát.</summary>
        public string? BacChiuLua { get; set; }
        /// <summary>Có chữa cháy tự động toàn nhà.</summary>
        public bool? ChuaChayTuDong { get; set; }

        /// <summary>Ghép: ô nào của <paramref name="tren"/> có giá trị thì đè lên ô tương ứng của bản này.</summary>
        public ThongSoNhanh GhepVoi(ThongSoNhanh tren) => new()
        {
            Ten = tren.Ten ?? Ten,
            NhaVanPhong = tren.NhaVanPhong ?? NhaVanPhong,
            DiaDiem = tren.DiaDiem ?? DiaDiem,
            VungGio = tren.VungGio ?? VungGio,
            DangDiaHinh = tren.DangDiaHinh ?? DangDiaHinh,
            LoaiKhung = tren.LoaiKhung ?? LoaiKhung, KieuCotThep = tren.KieuCotThep ?? KieuCotThep,
            PhuongPhapThiCong = tren.PhuongPhapThiCong ?? PhuongPhapThiCong,
            // Nhập bề rộng mới mà không nhập nhịp thì bỏ nhịp của mẫu để chia lại.
            BeRong = tren.BeRong ?? (tren.Nhip != null ? null : BeRong),
            Nhip = tren.Nhip ?? (tren.BeRong != null && Nhip != null && System.Math.Abs(Nhip.Sum() - tren.BeRong.Value) > 1 ? null : Nhip),
            ChieuDai = tren.ChieuDai ?? ChieuDai,
            Buoc = tren.Buoc ?? Buoc,
            // Đổi số tầng hoặc chiều cao tầng mà không nhập đỉnh cột thì bỏ đỉnh cột của mẫu để tự chọn lại.
            CaoDoDinhCot = tren.CaoDoDinhCot ?? (System.Math.Max(1, tren.SoTangXuong ?? SoTangXuong ?? 1) != System.Math.Max(1, SoTangXuong ?? 1)
                || (tren.SoTangXuong ?? SoTangXuong) > 1 && tren.ChieuCaoTangXuong != null && tren.ChieuCaoTangXuong != ChieuCaoTangXuong ? null : CaoDoDinhCot),
            DoDocMai = tren.DoDocMai ?? DoDocMai,
            CuaTroi = tren.CuaTroi ?? CuaTroi,
            TuongChanMai = tren.TuongChanMai ?? TuongChanMai,
            SucNangCauTruc = tren.SucNangCauTruc ?? SucNangCauTruc,
            SoCauTrucMoiNhip = tren.SoCauTrucMoiNhip ?? SoCauTrucMoiNhip,
            NhipCoCauTruc = tren.NhipCoCauTruc ?? NhipCoCauTruc,
            CheDoCauTruc = tren.CheDoCauTruc ?? CheDoCauTruc,
            SoTangVanPhong = tren.SoTangVanPhong ?? SoTangVanPhong,
            ViTriVanPhong = tren.ViTriVanPhong ?? ViTriVanPhong,
            ChieuDaiVanPhong = tren.ChieuDaiVanPhong ?? ChieuDaiVanPhong,
            ChieuCaoTangVanPhong = tren.ChieuCaoTangVanPhong ?? ChieuCaoTangVanPhong,
            SoTangXuong = tren.SoTangXuong ?? SoTangXuong,
            ChieuCaoTangXuong = tren.ChieuCaoTangXuong ?? ChieuCaoTangXuong,
            HoatTaiSan = tren.HoatTaiSan ?? HoatTaiSan,
            DocXe = tren.DocXe ?? DocXe,
            CuaMatTien = tren.CuaMatTien ?? CuaMatTien,
            SoNam = tren.SoNam ?? SoNam,
            SoNu = tren.SoNu ?? SoNu,
            BacChiuLua = tren.BacChiuLua ?? BacChiuLua,
            ChuaChayTuDong = tren.ChuaChayTuDong ?? ChuaChayTuDong,
        };

        /// <summary>Danh sách ô để hiển thị trên form / dòng lệnh: (khoá, nhãn, giá trị đã định dạng hoặc null nếu trống).</summary>
        public IReadOnlyList<(string Khoa, string Nhan, string? GiaTri)> DanhSachO() => new List<(string, string, string?)>
        {
            ("ten", "Tên công trình", Ten),
            ("nhaVanPhong", "Loại nhà", NhaVanPhong == true ? "nhà văn phòng" : null),
            ("diaDiem", "Địa điểm", DiaDiem),
            ("vungGio", "Vùng gió", VungGio),
            ("dangDiaHinh", "Dạng địa hình", DangDiaHinh?.ToString()),
            ("loaiKhung", "Loại khung", LoaiKhung switch { MoHinh.LoaiKhung.Btct => "BTCT", MoHinh.LoaiKhung.ThepTienChe => "Thép tiền chế", _ => null }),
            ("kieuCotThep", "Kiểu cột thép", KieuCotThep switch { MoHinh.KieuCotThep.HCanNong => "thép hình H", MoHinh.KieuCotThep.Vat => "cột biên vát", MoHinh.KieuCotThep.ToHop => "chữ I tổ hợp", _ => null }),
            ("phuongPhapThiCong", "Thi công khung BTCT", PhuongPhapThiCong switch { MoHinh.PhuongPhapThiCong.ToanKhoi => "đổ toàn khối", MoHinh.PhuongPhapThiCong.LapGhep => "lắp ghép", _ => null }),
            ("beRong", "Bề rộng nhà (m)", M(BeRong)),
            ("nhip", "Nhịp (m)", Nhip == null ? null : string.Join(" + ", Nhip.Select(n => M(n)))),
            ("chieuDai", "Chiều dài nhà (m)", M(ChieuDai)),
            ("buoc", "Bước cột (m)", M(Buoc)),
            ("caoDoDinhCot", "Cao độ đỉnh cột (m)", M(CaoDoDinhCot)),
            ("doDocMai", "Độ dốc mái (%)", So(DoDocMai)),
            ("cuaTroi", "Nóc gió", CuaTroi == null ? null : CuaTroi.Value ? "có" : "không"),
            ("tuongChanMai", "Tường chắn mái", TuongChanMai == null ? null : TuongChanMai.Value ? "có" : "không"),
            ("sucNangCauTruc", "Cầu trục (T)", SucNangCauTruc == null ? null : SucNangCauTruc.Value <= 0 ? "không" : So(SucNangCauTruc)),
            ("soCauTrucMoiNhip", "Số cầu trục mỗi nhịp", SoCauTrucMoiNhip?.ToString()),
            ("nhipCoCauTruc", "Nhịp có cầu trục", NhipCoCauTruc == null ? null : string.Join(", ", NhipCoCauTruc)),
            ("cheDoCauTruc", "Chế độ làm việc cầu trục", CheDoCauTruc?.ToString()),
            ("soTangVanPhong", "Văn phòng (số tầng)", SoTangVanPhong == null ? null : SoTangVanPhong.Value <= 0 ? "không" : SoTangVanPhong.ToString()),
            ("viTriVanPhong", "Vị trí văn phòng", ViTriVanPhong switch { NhapNhanh.ViTriVanPhong.DauHoiDau => "đầu hồi trục 1", NhapNhanh.ViTriVanPhong.DauHoiCuoi => "đầu hồi trục cuối", _ => null }),
            ("chieuDaiVanPhong", "Chiều dài văn phòng (m)", M(ChieuDaiVanPhong)),
            ("chieuCaoTangVanPhong", "Chiều cao tầng văn phòng (m)", M(ChieuCaoTangVanPhong)),
            ("soTangXuong", NhaVanPhong == true ? "Số tầng" : "Xưởng nhiều tầng (số tầng)", SoTangXuong == null ? null : SoTangXuong.Value <= 1 ? "1 tầng" : SoTangXuong.ToString()),
            ("chieuCaoTangXuong", NhaVanPhong == true ? "Chiều cao tầng (m)" : "Chiều cao tầng xưởng (m)", M(ChieuCaoTangXuong)),
            ("hoatTaiSan", "Hoạt tải sàn tầng (kN/m²)", So(HoatTaiSan)),
            ("docXe", "Dốc xe lên tầng", DocXe == null ? null : DocXe.Value ? "có" : "không"),
            ("cuaMatTien", "Cửa mặt tiền", CuaMatTien switch { MoHinh.CuaMatTien.CuaKinh => "cửa kính lối vào", MoHinh.CuaMatTien.CuaCuon => "cửa cuốn", _ => null }),
            ("soNam", "Số nam mỗi ca (tính vệ sinh)", SoNam?.ToString()),
            ("soNu", "Số nữ mỗi ca (tính vệ sinh)", SoNu?.ToString()),
            ("bacChiuLua", "Bậc chịu lửa", BacChiuLua),
            ("chuaChayTuDong", "Chữa cháy tự động toàn nhà", ChuaChayTuDong == null ? null : ChuaChayTuDong.Value ? "có" : "không"),
        };

        internal static string? M(double? mm) => mm == null ? null : So(mm.Value / 1000.0);
        internal static string? So(double? v) => v?.ToString("0.###", CultureInfo.InvariantCulture).Replace('.', ',');
    }
}
