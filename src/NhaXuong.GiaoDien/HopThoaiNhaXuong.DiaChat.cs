using System.Windows.Forms;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.CauHinh;

namespace NhaXuong.GiaoDien
{
    public sealed partial class HopThoaiNhaXuong
    {
        private Button DungNutDiaChat()
        {
            var b = new NutBo("Địa chất…");
            _tip.SetToolTip(b, "Nhập báo cáo khảo sát địa chất (PDF, Word), hoặc lấy nền đất mẫu Bắc Ninh, Hải Phòng để thiết kế sơ bộ.\nXem và sửa số trước khi áp dụng; phần mềm tính sức chịu tải nền, chọn móng nông hay cọc.");
            b.Click += (_, _) => NhapDiaChat();
            return b;
        }

        /// <summary>Mở hộp thoại khảo sát địa chất cho phương án đang mở (chưa hiện, để nơi gọi nạp sẵn tệp).</summary>
        public HopThoaiDiaChat DungHopThoaiDiaChat()
        {
            var kc = PhuongAn.CongTrinh.KetCau;
            var mong = QuyTacKetCau.MacDinh().Mong;
            return new HopThoaiDiaChat(kc?.DiaChat, kc?.DiaChat?.SucChiuTai != null || kc?.Coc != null, mong.ChieuSauChonMongMacDinh, kc?.Coc?.Canh ?? mong.CocCanh, kc?.LoaiMong ?? LoaiMong.TuDong);
        }

        private void NhapDiaChat()
        {
            ValidateChildren();
            using var f = DungHopThoaiDiaChat();
            if (f.ShowDialog(this) != DialogResult.OK) return;
            (PhuongAn.CongTrinh.KetCau ??= new KetCauKhaiBao()).NhanDiaChat(f.DiaChat, f.TuTinh);
            PhuongAn.DanhDauDaSua();
            DungLaiTatCa();
            KiemTraVaXemTruoc();
        }
    }
}
