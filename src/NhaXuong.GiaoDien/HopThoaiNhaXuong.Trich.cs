using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.TrichChiTiet;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    /// <summary>Trích chi tiết ngay trên khung xem trước: khoanh một chỗ, bộ bản vẽ có thêm tờ chi tiết của chỗ đó.</summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private const string ChuTrich = "Trích chi tiết";
        private readonly NutBo _nutTrich = new(ChuTrich);

        private Button DungNutTrich()
        {
            _tip.SetToolTip(_nutTrich, "Khoanh khung vuông hoặc vòng tròn trên mặt bằng, mặt đứng, mặt cắt: phần mềm vẽ chi tiết chỗ đó gồm mặt bằng, mặt đứng, mặt cắt đủ kích thước.");
            _nutTrich.Click += (_, _) =>
            {
                if (_xem.VuaMo && (_xem.DangKhoanh || _xem.DangMoBangChon)) return; // lần bấm thứ hai của cú bấm đúp
                if (_xem.DangKhoanh) _xem.ThoiKhoanh();
                else if (_xem.DangMoBangChon) _xem.DongBangChon();
                else if (_xem.VuaDong) { }
                else if (KetQuaKiemTra?.ThanhCong != true) _xem.BaoNoi("Dữ liệu nhà còn lỗi, sửa lỗi ở bảng dưới rồi trích chi tiết.", KieuDang.Nhac);
                else
                {
                    var muc = new List<(string, Action)> { ("Khoanh khung vuông, chữ nhật", () => ChoKhoanh(false)), ("Khoanh vòng tròn", () => ChoKhoanh(true)) };
                    int n = PhuongAn.CongTrinh.KienTruc?.TrichChiTiet.Count ?? 0;
                    for (int i = 1; i <= n; i++)
                    {
                        int so = i; string ten = XemTruoc.ChiTiet + so;
                        if (ten == _hinhDangXem) muc.Add(($"Xoá chi tiết {so}", () => XoaChiTiet(so))); else muc.Add(($"Xem chi tiết {so}", () => ChonHinhXemTruoc(ten)));
                    }
                    _xem.MoBangChon(new Point(_xem.PointToClient(_nutTrich.PointToScreen(Point.Empty)).X, 0), muc);
                }
            };
            _xem.DoiKhoanh += (_, _) => { _nutTrich.Text = _xem.DangKhoanh ? "Thôi" : ChuTrich; _nutTrich.DangChon = _xem.DangKhoanh; };
            return _nutTrich;
        }

        private void ChoKhoanh(bool tron)
        {
            // Ô đang gõ dở phải vào phương án trước, để chỗ khoanh khớp với nhà sẽ dựng.
            ValidateChildren();
            _hen.Stop(); KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) return;
            if ((_hinhDangXem ?? "").StartsWith(XemTruoc.ChiTiet, StringComparison.Ordinal)) _chonHinh.SelectedItem = XemTruoc.HinhKienTruc;
            _xem.BatDauKhoanh(tron, (tron ? "Kéo chuột từ tâm ra để khoanh vòng tròn" : "Kéo chuột từ góc này sang góc kia để khoanh khung") + " quanh chỗ cần chi tiết. Lăn chuột để phóng to. Chuột phải hoặc Esc để thôi.", (to, a, b) => DaKhoanh(tron, to, a, b));
        }

        private void DaKhoanh(bool tron, ToBanVe to, Diem a, Diem b)
        {
            if (SoTrich.CacHinh(to).FirstOrDefault()?.Hinh is not { } h) { _xem.BaoNoi("Hình này không gắn với chỗ thật của nhà. Khoanh trên mặt bằng, mặt đứng hoặc mặt cắt.", KieuDang.Nhac); return; }
            var v = (tron ? VungTrich.HinhTron(h, a, (b - a).DoDai) : VungTrich.ChuNhat(h, a, b)) with { TenHinh = to.Ten };
            var ds = (PhuongAn.CongTrinh.KienTruc ??= new KienTruc()).TrichChiTiet; int so = ds.Count + 1;
            // Trích thử trước: chỗ không trích được thì không ghi vào phương án.
            string ten;
            try { Cursor = Cursors.WaitCursor; ten = XemTruoc.TaoChiTiet(KetQuaKiemTra!.MoHinh!, _chuan, v, so, TuyChon.KhoGiay).Ten; }
            catch (InvalidOperationException ex) { _xem.BaoNoi("Chưa trích chi tiết: " + ex.Message, KieuDang.Loi); return; }
            finally { Cursor = Cursors.Default; }
            ds.Add(v.KhaiBao());
            PhuongAn.DanhDauDaSua(); _hen.Stop(); KiemTraVaXemTruoc();
            ChonHinhXemTruoc(XemTruoc.ChiTiet + so);
            _xem.BaoNoi($"{ten}. Bộ bản vẽ xuất ra có thêm tờ này, chỗ khoanh có ký hiệu số {so}. Muốn bỏ: bấm Trích chi tiết, chọn Xoá chi tiết {so}.", KieuDang.Tot);
        }

        private void XoaChiTiet(int so)
        {
            var ds = PhuongAn.CongTrinh.KienTruc!.TrichChiTiet;
            if (so > ds.Count) return;
            ds.RemoveAt(so - 1);
            _chonHinh.SelectedItem = XemTruoc.HinhKienTruc;
            BaoKetQua(new KetQuaDoiCua(true, $"Đã xoá chi tiết {so}." + (so <= ds.Count ? " Các chi tiết sau đánh số lại." : "")));
        }
    }
}
