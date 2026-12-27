using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    /// <summary>Thêm mặt cắt và sửa mặt cắt ngay trên mặt bằng ở khung xem trước.</summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private const string ChuThemMatCat = "Thêm mặt cắt";
        private readonly NutBo _nutThemMatCat = new(ChuThemMatCat);

        /// <summary>Nút đã mở lần chờ bấm chọn chỗ đang chạy: đổi chữ thành "Thôi".</summary>
        private NutBo? _nutDangDat;

        private Button DungNutThemMatCat()
        {
            _tip.SetToolTip(_nutThemMatCat, "Chọn cắt ngang hay cắt dọc nhà, rồi bấm vào chỗ cần cắt trên mặt bằng.");
            _nutThemMatCat.Click += (_, _) =>
            {
                _nutDangDat = _nutThemMatCat;
                if (_xem.VuaMo && (_xem.DangDatMoi || _xem.DangMoBangChon)) return; // lần bấm thứ hai của cú bấm đúp
                if (_xem.DangDatMoi) _xem.ThoiDatMoi();
                else if (_xem.DangMoBangChon) _xem.DongBangChon();
                else if (_xem.VuaDong) { }
                else if (KetQuaKiemTra?.ThanhCong == true) _xem.MoBangChon(new Point(_xem.PointToClient(_nutThemMatCat.PointToScreen(Point.Empty)).X, 0), new (string, Action)[]
                {
                    ("Cắt ngang nhà", () => ChoBamMatCat(true)), ("Cắt dọc nhà", () => ChoBamMatCat(false)),
                });
                else _xem.BaoNoi("Dữ liệu nhà còn lỗi, sửa lỗi ở bảng dưới rồi thêm mặt cắt.", KieuDang.Nhac);
            };
            _xem.DoiDatMoi += (_, _) =>
            {
                foreach (var (nut, chu) in new[] { (_nutThemMatCat, ChuThemMatCat), (_nutThemCua, ChuThemCua) })
                {
                    nut.DangChon = _xem.DangDatMoi && nut == _nutDangDat; nut.Text = nut.DangChon ? "Thôi" : chu;
                }
            };
            return _nutThemMatCat;
        }

        private void ChoBamMatCat(bool ngang)
        {
            // Ô đang gõ dở phải vào phương án trước, để chỗ bấm khớp với nhà sẽ dựng.
            ValidateChildren();
            _hen.Stop(); KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) return;
            if (XemTruoc.TangMatBang(KetQuaKiemTra.MoHinh!, _hinhDangXem ?? "") == 0) _chonHinh.SelectedIndex = 0; // hình đang xem không có mặt bằng
            var m = KetQuaKiemTra.MoHinh!;
            static Diem2 D(PointF p) => new(p.X, p.Y);
            _xem.BatDauDatMoi($"Bấm vào chỗ cần cắt {(ngang ? "ngang" : "dọc")} nhà trên mặt bằng. Chuột phải hoặc Esc để thôi.",
                p => DoiCuaXuong.ChoMatCatMoi(m, ngang, D(p)) is { } c ? RectangleF.FromLTRB((float)c.Bong.X0, (float)c.Bong.Y0, (float)c.Bong.X1, (float)c.Bong.Y1) : null,
                p => BaoKetQua(DoiCuaXuong.ThemMatCat(PhuongAn.CongTrinh, m, ngang, D(p))));
        }

        /// <summary>Bấm vào ký hiệu mặt cắt: xem riêng, đổi hướng nhìn, xoá hoặc trả về chỗ tự chọn.</summary>
        private void MenuMatCat(MatCatKyHieu c, Point p)
        {
            var menu = new List<(string, Action)>
            {
                ($"Xem riêng mặt cắt {c.Ten}", () => ChonHinhXemTruoc($"Mặt cắt {c.Ten}")),
                ("Đổi hướng nhìn", () => BaoKetQua(DoiCuaXuong.DoiHuongNhin(PhuongAn.CongTrinh, c))),
            };
            if (DoiCuaXuong.LaMatCatThem(c.Ten)) menu.Add(($"Xoá mặt cắt {c.Ten}", () => BaoKetQua(DoiCuaXuong.BoMatCat(PhuongAn.CongTrinh, c.Ten))));
            else if (DoiCuaXuong.DaDatMatCat(PhuongAn.CongTrinh, c.Ten)) menu.Add(("Để phần mềm tự chọn chỗ", () => BaoKetQua(DoiCuaXuong.BoMatCat(PhuongAn.CongTrinh, c.Ten))));
            _xem.MoBangChon(p, menu);
        }
    }
}
