using System.Collections.Generic;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Drawing.BoGhi
{
    /// <summary>
    /// "Mặt vẽ": đích nhận các lệnh vẽ nguyên thuỷ (layer, kiểu chữ, kiểu kích thước, block, đường, chữ, kích thước, hatch,
    /// layout, viewport). <see cref="TrinhPhatVe"/> đi qua tờ bản vẽ trung gian (<see cref="ToBanVe"/>) hoặc bộ hồ sơ
    /// (<see cref="HoSo.BoHoSo"/>) và gọi giao diện này. Mỗi đích chỉ việc dịch lệnh sang thư viện của mình:
    /// netDxf (<see cref="BeMatDxf"/>), AutoCAD .NET API (NhaXuong.AutoCAD), GDI+ (khung xem trước của hộp thoại),
    /// bộ ghi lại để kiểm thử (<see cref="BeMatGhiLai"/>). Mọi toạ độ đã cộng sẵn độ dời; đơn vị mm.
    /// </summary>
    public interface IBeMatVe
    {
        /// <summary>Khởi tạo: kiểu nét, layer, kiểu chữ theo chuẩn trình bày của công ty. <paramref name="ltScale"/>: LTSCALE.</summary>
        void BatDau(ChuanBanVe chuan, double ltScale);

        /// <summary>1 mm nét đứt trên giấy ứng với bao nhiêu mm ở nơi đang vẽ (mẫu số tỷ lệ của hình; 1 cho phần khung tên). Áp dụng cho các lệnh vẽ sau đó:
        /// mỗi đối tượng mang tỷ lệ nét riêng nên nét trục, nét khuất đứt đúng cả ở tab Model lẫn trên layout, không phụ thuộc LTSCALE.</summary>
        void TyLeNet(double tyLe);

        /// <summary>Kiểu kích thước cho tỷ lệ 1:<paramref name="tyLe"/> (DIMSCALE = mẫu số); trả về tên kiểu (NX_KT, NX_KT_200…).</summary>
        string KieuKichThuoc(int tyLe, double? coChu = null);

        /// <summary>Đã có định nghĩa block này chưa (block trùng tên giữ bản đầu tiên, hoặc bản có sẵn trong bản vẽ mẫu công ty).</summary>
        bool CoKhoi(string ten);
        /// <summary>Bắt đầu định nghĩa block: các lệnh vẽ sau đó (tới <see cref="KetThucKhoi"/>) vào block, toạ độ cục bộ.</summary>
        void BatDauKhoi(string ten);
        /// <summary>Nội dung block lấy từ tệp ngoài (thư viện block công ty), chèn lồng và phóng theo hai phương.</summary>
        void ChenKhoiNgoai(NguonKhoiNgoai nguon);
        void KetThucKhoi();

        /// <summary>Tạo layout khổ giấy thật (mm) và chuyển các lệnh vẽ sau đó vào layout này.</summary>
        void BatDauLayout(string ten, string khoGiay, double rong, double cao);
        /// <summary>Viewport trên layout đang vẽ: tâm và kích thước trên giấy, nhìn vào vùng model có tâm và chiều cao cho trước.</summary>
        void KhungNhin(Diem tamGiay, double rongGiay, double caoGiay, Diem tamModel, double caoModel, string lop);
        /// <summary>Trở về model space.</summary>
        void VeModel();

        void Duong(string lop, Diem dau, Diem cuoi);
        void DaTuyen(string lop, IReadOnlyList<Diem> dinh, bool kin);
        void Tron(string lop, Diem tam, double banKinh);
        void Cung(string lop, Diem tam, double banKinh, double gocDau, double gocCuoi);
        void Chu(string lop, string noiDung, Diem viTri, double chieuCao, double goc, CanLe canLe, string kieuChu);
        /// <summary>Kích thước thẳng (góc 0: đo theo X; 90: theo Y). <paramref name="viTriChu"/>: tâm chữ do bộ bố cục tính (null = để mặc định).</summary>
        void KichThuoc(string lop, Diem diem1, Diem diem2, Diem diemDuong, double goc, string? noiDung, Diem? viTriChu, string kieuKichThuoc);
        void To(string lop, IReadOnlyList<Diem> bien, MauToMau mau, double tyLeMau);
        /// <summary>Mảng tô đặc mang màu vật liệu riêng. Bản in đen trắng: tô theo layer, riêng các lớp nền (<see cref="MauMatNgoai.LaLopNen"/>) thì bỏ.</summary>
        void ToMauRieng(string lop, IReadOnlyList<Diem> bien, (byte R, byte G, byte B) mau);
        void Chen(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY);

        /// <summary>Định nghĩa thuộc tính (attribute) trong block đang dựng.</summary>
        void DinhNghiaThuocTinh(Chu dn);
        /// <summary>Chèn block có thuộc tính; <paramref name="chu"/> là giá trị và vị trí chữ (toạ độ đã cộng độ dời).</summary>
        void ChenThuocTinh(string lop, string tenKhoi, Diem viTri, double goc, double tyLeX, double tyLeY, Chu chu);

        void KetThuc();
    }
}
