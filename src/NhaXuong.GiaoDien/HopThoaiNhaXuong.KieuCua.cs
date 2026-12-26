using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.GiaoDien
{
    /// <summary>Bấm vào cửa đi trên mặt bằng: đổi số cánh, vật liệu, chiều mở, bên bản lề.</summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private void MenuCua(MoHinhDaDung m, CuaDinhVi c, Point p)
        {
            void Doi(DoiKieuCua d) => LamVoiCua(() => DoiCuaXuong.DoiKieu(PhuongAn.CongTrinh, m, c, d));
            var menu = new List<(string, Action)>();
            if (c.SoCanhBlock == null)
                menu.Add(c.HaiCanh ? ("Đổi sang 1 cánh", () => Doi(new DoiKieuCua(SoCanh: SoCanhCua.MotCanh))) : ("Đổi sang 2 cánh", () => Doi(new DoiKieuCua(SoCanh: SoCanhCua.HaiCanh))));
            if (!c.PhaiChongChay) menu.Add(("Đổi vật liệu…", () => MenuVatLieuCua(c, p, Doi)));
            bool bao = c.Tuong?.Loai == LoaiTuong.BaoChe, ra = c.HuongMo == HuongMoCua.RaNgoai;
            menu.Add((!bao ? "Đổi chiều mở sang phía bên kia tường" : ra ? "Đổi chiều mở: vào trong nhà" : "Đổi chiều mở: ra ngoài nhà", () => Doi(new DoiKieuCua(HuongMo: ra ? HuongMoCua.VaoTrong : HuongMoCua.RaNgoai))));
            if (!c.HaiCanh) menu.Add(("Đổi bên bản lề", () => Doi(new DoiKieuCua(BanLe: c.BanLe == BanLeCua.Trai ? BanLeCua.Phai : BanLeCua.Trai))));
            int nhom = DoiCuaXuong.CungNhom(m, c).Count;
            if (nhom > 1) menu.Add(($"Áp kiểu này cho {nhom} cửa cùng loại", () => LamVoiCua(() => DoiCuaXuong.ChepKieuCaNhom(PhuongAn.CongTrinh, m, c))));
            if (DoiCuaXuong.CoKieuRieng(PhuongAn.CongTrinh, c)) menu.Add(("Trả về kiểu chung của nhà", () => LamVoiCua(() => DoiCuaXuong.BoKieu(PhuongAn.CongTrinh, c))));
            _xem.MoBangChon(p, menu);
            _xem.BaoNoi(DoiCuaXuong.MoTaKieu(c), KieuDang.Xanh);
        }

        private void MenuVatLieuCua(CuaDinhVi c, Point p, Action<DoiKieuCua> doi)
        {
            _xem.MoBangChon(p, Enum.GetValues(typeof(ChatLieuCua)).Cast<ChatLieuCua>()
                .Select(v => ((c.ChatLieu == v ? "✓ " : "") + PhuongAn.Nhan.NhanLuaChon(typeof(ChatLieuCua), v.ToString()), (Action)(() => doi(new DoiKieuCua(ChatLieu: v))))).ToList());
        }

        private void LamVoiCua(Func<KetQuaDoiCua> lam)
        {
            // Ô đang gõ dở phải ghi vào phương án trước, nếu không lần dựng lại sẽ theo số cũ.
            ValidateChildren();
            KetQuaDoiCua kq;
            try { Cursor = System.Windows.Forms.Cursors.WaitCursor; kq = lam(); }
            finally { Cursor = System.Windows.Forms.Cursors.Default; }
            BaoKetQua(kq);
        }
    }
}
