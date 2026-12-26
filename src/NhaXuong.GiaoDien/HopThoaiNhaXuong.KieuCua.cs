using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung;

namespace NhaXuong.GiaoDien
{
    /// <summary>Bấm vào cửa đi trên mặt bằng: đổi kích thước, số cánh, vật liệu, chiều mở, bên bản lề. Cửa cuốn chỉ đổi kích thước.</summary>
    public sealed partial class HopThoaiNhaXuong
    {
        private const string ChuChonCua = "Chọn kiểu cửa";
        private readonly NutBo _nutChonCua = new(ChuChonCua);
        private bool _dangChonCua;

        /// <summary>Nút ở đầu khung xem: khoanh mọi cửa đi đổi được trên mặt bằng, bấm vào cửa nào thì chọn kiểu cho cửa đó.</summary>
        private Button DungNutChonCua()
        {
            _tip.SetToolTip(_nutChonCua, "Khoanh các cửa trên mặt bằng. Bấm vào cửa để đổi rộng, cao, chọn 1 cánh hay 2 cánh, vật liệu, chiều mở, bên bản lề.");
            _nutChonCua.Click += (_, _) => DatChonCua(!_dangChonCua);
            return _nutChonCua;
        }

        private void DatChonCua(bool bat)
        {
            if (bat)
            {
                // Ô đang gõ dở phải vào phương án trước, để cửa được khoanh khớp với nhà sẽ dựng.
                ValidateChildren();
                _hen.Stop(); KiemTraVaXemTruoc();
                if (KetQuaKiemTra?.ThanhCong != true) { _xem.BaoNoi("Dữ liệu nhà còn lỗi, sửa lỗi ở bảng dưới rồi chọn kiểu cửa.", KieuDang.Nhac); return; }
                string hinh = _hinhDangXem ?? "";
                if (XemTruoc.TangMatBang(KetQuaKiemTra.MoHinh!, hinh) == 0 && XemTruoc.TangVanPhong(hinh) == 0) _chonHinh.SelectedIndex = 0; // hình đang xem không có mặt bằng
            }
            _dangChonCua = bat;
            _nutChonCua.Text = bat ? "Xong" : ChuChonCua; _nutChonCua.DangChon = bat;
            if (KetQuaKiemTra?.ThanhCong != true) return;
            GanKeoCua(_hinhDangXem ?? "");
            _xem.BaoNoi(bat ? "Bấm vào cửa khoanh cam để chọn kích thước, số cánh, vật liệu, chiều mở. Lăn chuột để phóng to." : "", KieuDang.Xanh);
        }

        private void MenuCua(MoHinhDaDung m, CuaDinhVi c, Point p)
        {
            void Doi(DoiKieuCua d) => LamVoiCua(() => DoiCuaXuong.DoiKieu(PhuongAn.CongTrinh, m, c, d));
            var menu = new List<(string, Action)>();
            if (DoiCuaXuong.DoiCoDuoc(c)) menu.Add(("Đổi kích thước…", () => NhapKichThuocCua(m, c, p)));
            if (c.LaCuaXe)
            {
                int cung = DoiCuaXuong.CungNhom(m, c).Count;
                if (cung > 1) menu.Add(($"Áp kích thước này cho {cung} cửa cuốn", () => LamVoiCua(() => DoiCuaXuong.ChepKieuCaNhom(PhuongAn.CongTrinh, m, c))));
                if (DoiCuaXuong.CoKieuRieng(PhuongAn.CongTrinh, c)) menu.Add(("Trả về kích thước chung của nhà", () => LamVoiCua(() => DoiCuaXuong.BoKieu(PhuongAn.CongTrinh, c))));
                _xem.MoBangChon(p, menu);
                _xem.BaoNoi(DoiCuaXuong.MoTaKieu(c), KieuDang.Xanh);
                return;
            }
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

        private void NhapKichThuocCua(MoHinhDaDung m, CuaDinhVi c, Point p) =>
            _xem.MoBangNhap(p, $"Kích thước cửa {c.Ma}", new[] { ("Rộng", c.Rong), ("Cao", c.Cao) }, "Đổi",
                so => LamVoiCua(() => DoiCuaXuong.DoiKichThuoc(PhuongAn.CongTrinh, m, c, so[0], so[1])));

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
