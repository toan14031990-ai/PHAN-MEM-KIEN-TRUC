using System;
using System.Collections.Generic;
using System.Linq;
using NhaXuong.Core.QuyTac;
using NhaXuong.Structural.CauHinh;
using NhaXuong.Structural.Etabs;
using NhaXuong.Structural.NoiLuc;
using NhaXuong.Structural.TaiTrong;
using NhaXuong.Structural.ThietKeThep;

namespace NhaXuong.Structural.HoSo
{
    /// <summary>Mô hình tính của công trình đã thiết kế xong: mô hình không gian (chính mô hình ghi ra .e2k cho ETABS) và lời giải từng khung ngang.
    /// Hình, bảng của thuyết minh lấy từ đây nên trùng với tệp mở bằng ETABS.</summary>
    public sealed class MoHinhTinhCuoi
    {
        public MoHinhDaDung M { get; }
        public KetQuaTaiTrong Tai { get; }
        public MoHinhEtabs KhongGian { get; }
        public List<(string Ten, PhanTichNoiLuc Pt)> Khung { get; } = new();
        /// <summary>Khung giữa nhà, bề rộng nhận tải lớn nhất.</summary>
        public string DienHinh { get; }
        /// <summary>Khung đầu hồi; null khi không có khung nào khác khung điển hình.</summary>
        public string? DauHoi { get; }

        public MoHinhTinhCuoi(MoHinhDaDung m, KhaiBaoTaiTrong kbTai, KhaiBaoNoiLuc kbNl, KetQuaThietKeThep? thep)
        {
            M = m;
            var lap = new LapTaiTrong(m, CauHinhTaiTrong.MacDinh(), kbTai);
            Tai = lap.Lap();
            var dsd = new DungSoDoTinh(lap, CauHinhNoiLuc.MacDinh(), kbNl);
            var dung = new DungMoHinhEtabs(lap, dsd, Tai);
            KhongGian = dung.Dung(PhamViEtabs.KhongGian);
            foreach (var (ten, _, sd) in dung.Khung) Khung.Add((ten, new PhanTichNoiLuc(sd)));
            DienHinh = DaKiemTra(dsd.KhungDienHinh(), thep);
            var hoi = Khung.FirstOrDefault(k => k.Pt.Khung.Khung.KhungDau && k.Ten != DienHinh).Ten;
            DauHoi = hoi == null ? null : DaKiemTra(hoi, thep);
        }

        public PhanTichNoiLuc Lay(string ten) => Khung.First(k => k.Ten == ten).Pt;

        /// <summary>Phần thép chỉ kiểm tra một trong các khung giống nhau: lấy đúng khung đó để hệ số sử dụng ghi được lên hình.</summary>
        private string DaKiemTra(string ten, KetQuaThietKeThep? thep)
        {
            if (thep == null || thep.Khung.Any(k => k.So.Khung.Ten == ten)) return ten;
            var a = Lay(ten).Khung.Khung;
            var giong = thep.Khung.FirstOrDefault(k => k.So.Khung.KhungDau == a.KhungDau && k.So.Khung.PhanTu.Count == a.PhanTu.Count && Math.Abs(k.So.Khung.BeRongTai - a.BeRongTai) < 0.01).So?.Khung.Ten;
            return giong != null && Khung.Any(k => k.Ten == giong) ? giong : ten;
        }
    }
}
