using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    /// <summary>Kéo cửa, buồng thang trên mặt bằng ở khung xem trước.</summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private readonly Button _nutTraCua = new() { Text = "Trả về chỗ cũ", AutoSize = true, Visible = false };

        private Button DungNutTraCua()
        {
            _tip.SetToolTip(_nutTraCua, "Bỏ mọi chỗ kéo cửa, buồng thang trên khung xem, phần mềm bố trí lại như lúc đầu.");
            _nutTraCua.Click += (_, _) =>
            {
                if (PhuongAn.CongTrinh.KienTruc is not { } kt) return;
                kt.DoiCuaCuon.Clear(); kt.DoiCuaDi.Clear(); kt.DoiBuongThang.Clear();
                PhuongAn.DanhDauDaSua(); _hen.Stop();
                KiemTraVaXemTruoc();
                _xem.BaoNoi("Đã trả cửa, buồng thang về chỗ phần mềm bố trí lúc đầu.", Color.FromArgb(0, 110, 40));
            };
            return _nutTraCua;
        }

        /// <summary>Báo cho khung xem các cửa, buồng thang kéo được trên mặt bằng vừa vẽ.</summary>
        private void GanKeoCua(string hinh)
        {
            var m = KetQuaKiemTra!.MoHinh!;
            _nutTraCua.Visible = PhuongAn.CongTrinh.KienTruc is { } k && k.DoiCuaCuon.Count + k.DoiCuaDi.Count + k.DoiBuongThang.Count > 0;
            int tang = XemTruoc.TangMatBang(m, hinh);
            var vat = tang > 0 ? DoiCuaXuong.CacVat(m, tang) : new List<VatKeo>();
            static RectangleF R(Hinh4 h) => RectangleF.FromLTRB((float)h.X0, (float)h.Y0, (float)h.X1, (float)h.Y1);
            static Diem2 D(PointF p) => new(p.X, p.Y);
            _xem.DatVatKeo(vat.Select(v => R(v.Khung)).ToList());
            _xem.XemCho = (i, bam, p) => DoiCuaXuong.XemCho(m, vat[i], D(bam), D(p)) is { } c ? (c.Vung is { } g ? R(g) : null, R(c.Bong)) : null;
            _xem.DaTha = (i, bam, p) =>
            {
                if (DoiCuaXuong.XemCho(m, vat[i], D(bam), D(p)) is not { } cho)
                {
                    _xem.BaoNoi(vat[i].Vat switch
                    {
                        BuongThangDinhVi => "Buồng thang phải áp tường ngoài ở hai mặt dọc nhà. Thả sát tường của gian muốn đặt. Thang giữ ở chỗ cũ.",
                        CauThangDinhVi => "Thang phải nằm trong nhà. Thang giữ ở chỗ cũ.",
                        CuaDinhVi { LaCuaXe: false } => "Chỗ này không đủ khoảng trống cho cửa (vướng cột, cửa đi khác, buồng thang) hoặc ở xa tường. Cửa giữ ở chỗ cũ.",
                        _ => "Thả cửa sát tường bao của gian muốn đặt. Cửa giữ ở chỗ cũ.",
                    }, Color.FromArgb(180, 90, 0));
                    return;
                }
                // Ô đang gõ dở phải ghi vào phương án trước, nếu không lần dựng lại sẽ theo số cũ.
                ValidateChildren();
                KetQuaDoiCua kq;
                try { Cursor = Cursors.WaitCursor; kq = DoiCuaXuong.Doi(PhuongAn.CongTrinh, m, vat[i], cho); }
                finally { Cursor = Cursors.Default; }
                if (kq.ThanhCong && kq.ThongDiep != "") { PhuongAn.DanhDauDaSua(); _hen.Stop(); KiemTraVaXemTruoc(); }
                _xem.BaoNoi(kq.ThongDiep, !kq.ThanhCong ? Color.FromArgb(200, 0, 0) : kq.CanChuY ? Color.FromArgb(180, 90, 0) : Color.FromArgb(0, 110, 40));
            };
        }
    }
}
