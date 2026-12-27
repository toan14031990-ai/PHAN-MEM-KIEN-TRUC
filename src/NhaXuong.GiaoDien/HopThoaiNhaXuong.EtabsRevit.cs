using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core;
using NhaXuong.Core.LuuTru;
using NhaXuong.UngDung;
using NhaXuong.UngDung.CapNhat;

namespace NhaXuong.GiaoDien
{
    public sealed partial class HopThoaiNhaXuong
    {
        private Button DungNutEtabs()
        {
            var b = new NutBo("Xuất ETABS…");
            _tip.SetToolTip(b, "Tính tiết diện rồi ghi mô hình khung không gian ra tệp .e2k: lưới trục, tầng, tiết diện, vật liệu, gối, tải trọng, tổ hợp.\nMở trong ETABS bằng File > Import > ETABS .e2k Text File.\nPhần mềm tính lại kết cấu trước khi ghi, nhà nhiều tầng có thể mất vài phút.");
            b.Click += (_, _) => HoiXuatEtabs();
            return b;
        }

        private Button DungNutRevit()
        {
            var b = new NutBo("Xuất Revit…");
            _tip.SetToolTip(b, $"Tính tiết diện rồi ghi mô hình kiến trúc và kết cấu cho Revit.\nRevit 2026: tab {TenPhanMem.Ten} > Dựng mô hình, chọn tệp .json. Bản Revit khác: mở tệp .ifc.");
            b.Click += (_, _) => HoiXuatRevit();
            return b;
        }

        private void HoiXuatEtabs()
        {
            if (!SanSangXuat()) return;
            using var d = new SaveFileDialog { Filter = "Mô hình ETABS (*.e2k)|*.e2k", FileName = TenGoiY() + "_ETABS.e2k", Title = "Lưu mô hình ETABS" };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            if (ChayXuat("ETABS", () => XuatEtabsRa(d.FileName)) is not { } kq) return;
            BaoDaXuat(kq, "Mở trong ETABS: File > Import > ETABS .e2k Text File, chọn tệp này.");
        }

        private void HoiXuatRevit()
        {
            if (!SanSangXuat()) return;
            using var d = new SaveFileDialog { Filter = "Mô hình cho Revit (*.json)|*.json", FileName = TenGoiY() + "_REVIT.json", OverwritePrompt = false, Title = "Lưu mô hình cho Revit" };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            string goc = Path.Combine(Path.GetDirectoryName(d.FileName)!, Path.GetFileNameWithoutExtension(d.FileName));
            var tep = XuatMoHinhTinh.TenTepRevit(goc);
            // Tệp này mang tiết diện đã tính, ghi đè lên phương án đang soạn thì mất bản gốc.
            if (PhuongAn.DuongDanTep is { } dang && string.Equals(Path.GetFullPath(dang), Path.GetFullPath(tep[0]), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Đây là tệp phương án đang soạn. Hãy đặt tên khác cho tệp xuất sang Revit.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var daCo = tep.Where(File.Exists).Select(Path.GetFileName).ToList();
            if (daCo.Count > 0 && MessageBox.Show(this, "Đã có các tệp sau, ghi đè?\n" + string.Join("\n", daCo), Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (ChayXuat("Revit", () => XuatRevitRa(goc)) is not { } kq) return;
            TepRevitGanNhat.Ghi(tep[0]);
            string ifc = $"Mở tệp {Path.GetFileName(tep[1])} bằng File > Open > IFC.";
            BaoDaXuat(kq, AddinRevit.CoRevit()
                ? $"Trong Revit 2026: mở một dự án, vào tab {TenPhanMem.Ten} > Dựng mô hình. Tệp {Path.GetFileName(tep[0])} được chọn sẵn.\nBản Revit khác: {ifc}"
                : "Không thấy Revit 2026 trên máy này. " + ifc);
        }

        /// <summary>Ghi tệp ETABS của phương án đang nhập (đã kiểm tra không lỗi).</summary>
        public KetQuaXuatMoHinh XuatEtabsRa(string tepE2k) => XuatMoHinhTinh.Etabs(PhuongAn.CongTrinh, tepE2k, NgayHomNay());

        /// <summary>Ghi các tệp cho Revit của phương án đang nhập (đã kiểm tra không lỗi).</summary>
        public KetQuaXuatMoHinh XuatRevitRa(string goc) => XuatMoHinhTinh.Revit(PhuongAn.CongTrinh, goc, NgayHomNay());

        private static string NgayHomNay() => DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

        private string TenGoiY() => PhuongAn.DuongDanTep != null ? Path.GetFileNameWithoutExtension(PhuongAn.DuongDanTep) : PhuongAn.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "nha_xuong";

        private bool SanSangXuat()
        {
            ValidateChildren();
            KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong == true) return true;
            MessageBox.Show(this, "Dữ liệu còn lỗi, hãy sửa trước khi xuất.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private KetQuaXuatMoHinh? ChayXuat(string ten, Func<KetQuaXuatMoHinh> lam)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _trangThai.Text = $"Đang tính kết cấu để xuất {ten}. Nhà nhiều tầng có thể mất vài phút, xin chờ…";
                Update();
                return lam();
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or FormatException or InvalidOperationException or System.Text.Json.JsonException)
            {
                MessageBox.Show(this, $"Không xuất được {ten}: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            finally { Cursor = Cursors.Default; CapNhatTrangThai(); }
        }

        private void BaoDaXuat(KetQuaXuatMoHinh kq, string cachMo)
        {
            var tb = $"Đã ghi:\n{string.Join("\n", kq.Tep.Select(Path.GetFileName))}\n\nThư mục: {Path.GetDirectoryName(Path.GetFullPath(kq.Tep[0]))}\n\n{cachMo}";
            if (!kq.Dat) tb += "\n\nCòn cấu kiện KHÔNG ĐẠT, mô hình vẫn được xuất để kiểm tra.";
            if (kq.CanhBao.Count > 0) tb += "\n\n" + string.Join("\n", kq.CanhBao.Take(8).Select(c => "• " + c)) + (kq.CanhBao.Count > 8 ? $"\n• … và {kq.CanhBao.Count - 8} ghi chú khác." : "");
            try { TrinhDuyet.MoThuMucChua(kq.Tep[0]); } catch (Exception) { /* không mở được thì đã có đường dẫn ở trên */ }
            MessageBox.Show(this, tb, Text, MessageBoxButtons.OK, kq.Dat ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }
    }
}
