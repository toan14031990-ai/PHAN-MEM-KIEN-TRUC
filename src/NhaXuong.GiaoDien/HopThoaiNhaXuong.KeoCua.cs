using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    /// <summary>Kéo cửa xưởng trên mặt bằng tầng 1 ở khung xem trước.</summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private readonly Button _nutTraCua = new() { Text = "Trả cửa về chỗ cũ", AutoSize = true, Visible = false };

        private Button DungNutTraCua()
        {
            _tip.SetToolTip(_nutTraCua, "Bỏ mọi chỗ kéo cửa trên khung xem, phần mềm bố trí lại cửa cuốn như lúc đầu.");
            _nutTraCua.Click += (_, _) =>
            {
                if (PhuongAn.CongTrinh.KienTruc is not { } kt) return;
                kt.DoiCuaCuon.Clear();
                PhuongAn.DanhDauDaSua(); _hen.Stop();
                KiemTraVaXemTruoc();
                _xem.BaoNoi("Đã trả cửa cuốn về chỗ phần mềm bố trí lúc đầu.", Color.FromArgb(0, 110, 40));
            };
            return _nutTraCua;
        }

        /// <summary>Báo cho khung xem các cửa kéo được trên hình vừa vẽ (chỉ mặt bằng kiến trúc tầng 1).</summary>
        private void GanKeoCua(string hinh)
        {
            var m = KetQuaKiemTra!.MoHinh!;
            _nutTraCua.Visible = PhuongAn.CongTrinh.KienTruc?.DoiCuaCuon.Count > 0;
            var cua = XemTruoc.CoMatBangTang1(m, hinh) ? m.KienTruc.Cua.Where(DoiCuaXuong.KeoDuoc).ToList() : new List<CuaDinhVi>();
            const float SauBat = 1500; // bấm trúng cả phần mái hiên, ram dốc trước cửa
            RectangleF Hop(bool ngang, double tamX, double tamY, double dai, double sau) =>
                ngang ? new RectangleF((float)(tamX - dai / 2), (float)(tamY - sau), (float)dai, (float)(2 * sau)) : new RectangleF((float)(tamX - sau), (float)(tamY - dai / 2), (float)(2 * sau), (float)dai);
            _xem.DatCuaKeo(cua.Select(c => Hop(c.Tuong!.Ngang, c.Tam.X, c.Tam.Y, c.Rong, SauBat)).ToList());
            // Con trỏ cách tường không quá một phần tư bề rộng nhà thì bắt vào gian gần nhất.
            double xa = Math.Max(3000, m.LuoiTruc.ChieuRong / 4);
            OTuongBao? Tim(PointF p) => DoiCuaXuong.TimO(m, new Diem2(p.X, p.Y), xa);
            _xem.TimGian = p => Tim(p) is { } o ? Hop(o.TheoX, o.Diem((o.A + o.B) / 2).X, o.Diem((o.A + o.B) / 2).Y, o.B - o.A, SauBat / 2) : null;
            _xem.DaThaCua = (i, p) =>
            {
                if (Tim(p) is not { } o) { _xem.BaoNoi("Thả cửa sát tường bao của gian muốn đặt. Cửa giữ ở chỗ cũ.", Color.FromArgb(180, 90, 0)); return; }
                // Ô đang gõ dở phải ghi vào phương án trước, nếu không lần dựng lại sẽ theo số cũ.
                ValidateChildren();
                KetQuaDoiCua kq;
                try { Cursor = Cursors.WaitCursor; kq = DoiCuaXuong.Doi(PhuongAn.CongTrinh, m, cua[i], o); }
                finally { Cursor = Cursors.Default; }
                if (kq.ThanhCong && kq.ThongDiep != "") { PhuongAn.DanhDauDaSua(); _hen.Stop(); KiemTraVaXemTruoc(); }
                _xem.BaoNoi(kq.ThongDiep, !kq.ThanhCong ? Color.FromArgb(200, 0, 0) : kq.CanChuY ? Color.FromArgb(180, 90, 0) : Color.FromArgb(0, 110, 40));
            };
        }
    }
}
