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

        private Button DungNutThemMatCat()
        {
            _tip.SetToolTip(_nutThemMatCat, "Chọn cắt ngang hay cắt dọc nhà, rồi bấm vào chỗ cần cắt trên mặt bằng.");
            var chon = new ContextMenuStrip { Font = KieuDang.Phong(9.5f, false), ShowImageMargin = false };
            chon.Items.Add("Cắt ngang nhà", null, (_, _) => ChoBamMatCat(true));
            chon.Items.Add("Cắt dọc nhà", null, (_, _) => ChoBamMatCat(false));
            _nutThemMatCat.Click += (_, _) =>
            {
                if (_xem.DangDatMoi) _xem.ThoiDatMoi();
                else if (KetQuaKiemTra?.ThanhCong == true) chon.Show(_nutThemMatCat, new Point(0, _nutThemMatCat.Height));
                else _xem.BaoNoi("Dữ liệu nhà còn lỗi, sửa lỗi ở bảng dưới rồi thêm mặt cắt.", KieuDang.Nhac);
            };
            _xem.DoiDatMoi += (_, _) => { _nutThemMatCat.Text = _xem.DangDatMoi ? "Thôi" : ChuThemMatCat; _nutThemMatCat.DangChon = _xem.DangDatMoi; };
            Disposed += (_, _) => chon.Dispose();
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

        private ContextMenuStrip? _menuMatCat;

        /// <summary>Bấm vào ký hiệu mặt cắt: xem riêng, đổi hướng nhìn, xoá hoặc trả về chỗ tự chọn.</summary>
        private void MenuMatCat(MatCatKyHieu c, Point p)
        {
            _menuMatCat?.Dispose();
            var menu = _menuMatCat = new ContextMenuStrip { Font = KieuDang.Phong(9.5f, false), ShowImageMargin = false };
            menu.Items.Add($"Xem riêng mặt cắt {c.Ten}", null, (_, _) => ChonHinhXemTruoc($"Mặt cắt {c.Ten}"));
            menu.Items.Add("Đổi hướng nhìn", null, (_, _) => BaoKetQua(DoiCuaXuong.DoiHuongNhin(PhuongAn.CongTrinh, c)));
            if (DoiCuaXuong.LaMatCatThem(c.Ten)) menu.Items.Add($"Xoá mặt cắt {c.Ten}", null, (_, _) => BaoKetQua(DoiCuaXuong.BoMatCat(PhuongAn.CongTrinh, c.Ten)));
            else if (DoiCuaXuong.DaDatMatCat(PhuongAn.CongTrinh, c.Ten)) menu.Items.Add("Để phần mềm tự chọn chỗ", null, (_, _) => BaoKetQua(DoiCuaXuong.BoMatCat(PhuongAn.CongTrinh, c.Ten)));
            menu.Show(_xem, p);
        }
    }
}
