using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.QuyTac;

namespace NhaXuong.GiaoDien
{
    /// <summary>Phần "thêm khu vệ sinh" của trang gọn: mỗi khu thêm có số người, mẫu, nút Xóa; cuối khung có nút thêm khu.</summary>
    internal sealed partial class TrinhDungO
    {
        private const string DuongWcThem = "kienTruc.veSinhTheoNguoi.them";
        private TableLayoutPanel? _bangWcThem;
        private readonly List<Label> _moTaWcThem = new();
        private MoHinhDaDung? _moHinhWc;

        private void ThemOKhuWc(TableLayoutPanel bang, int h, Color mau)
        {
            var b = _bangWcThem = new TableLayoutPanel { ColumnCount = 3, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = new Padding(0) };
            bang.Controls.Add(b, 0, h); bang.SetColumnSpan(b, 3);
            DungKhuWcThem(b, mau);
        }

        /// <summary>Dựng lại riêng phần này khi thêm hoặc xóa khu, để trang không bị cuộn về đầu.</summary>
        private void DungKhuWcThem(TableLayoutPanel b, Color mau)
        {
            var ct = _pa.CongTrinh;
            b.SuspendLayout();
            foreach (var c in b.Controls.Cast<Control>().ToList()) c.Dispose();
            b.Controls.Clear();
            _moTaWcThem.Clear();
            foreach (var d in OTheoDuongDan.Keys.Where(k => k.StartsWith(DuongWcThem, StringComparison.Ordinal)).ToList()) OTheoDuongDan.Remove(d);
            var goc = _pa.Goc();
            int h = 0, n = ct.KienTruc?.VeSinhTheoNguoi.Them.Count ?? 0;
            for (int i = 0; i < n; i++)
            {
                int khu = i; string dd = $"{DuongWcThem}[{i}]";
                var ten = new Label { Text = $"Khu thêm {i + 1}", AutoSize = false, Width = 200, Height = 30, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 6, 3, 1), Font = KieuDang.Phong(10f, true), ForeColor = mau };
                var xoa = new NutBo("Xóa khu này") { Margin = new Padding(3, 6, 3, 1) };
                _tip.SetToolTip(xoa, "Bỏ khu vệ sinh này khỏi mọi tầng.");
                xoa.Click += (_, _) => DoiKhuWc(b, mau, () => KhuVeSinhThem.Xoa(ct, khu));
                b.Controls.Add(ten, 0, h); b.Controls.Add(xoa, 1, h); b.SetColumnSpan(xoa, 2); h++;
                h = ThemDongGon(b, h, new DongGon { Nhan = "Số nam / nữ dùng khu này", Ngan = "/", O = { dd + ".soNam", dd + ".soNu" } }, goc, false, mau);
                h = ThemDongGon(b, h, new DongGon { O = { dd + ".mau" } }, goc, false, mau);
                var moTa = new Label { AutoSize = true, Margin = new Padding(3, 3, 3, 0), Font = KieuDang.Phong(9.5f), ForeColor = KieuDang.ChuPhu };
                b.Controls.Add(moTa, 0, h); b.SetColumnSpan(moTa, 3); h++;
                _moTaWcThem.Add(moTa);
            }
            var them = new NutBo("+ Thêm khu WC") { Margin = new Padding(3, 8, 3, 3) };
            _tip.SetToolTip(them, "Đặt thêm một khu vệ sinh ngoài khu phần mềm tự chia theo số người. Khu mới có ở mọi tầng, kéo trên mặt bằng để đổi chỗ.");
            them.Click += (_, _) => DoiKhuWc(b, mau, () => KhuVeSinhThem.Them(ct, _moHinhWc));
            b.Controls.Add(them, 0, h); b.SetColumnSpan(them, 3);
            b.ResumeLayout(true);
        }

        private void DoiKhuWc(TableLayoutPanel b, Color mau, Action doi)
        {
            // Nút vừa bấm sẽ bị dựng lại: xong lượt bấm chuột mới làm, và trả trang về đúng chỗ đang cuộn.
            b.BeginInvoke(new Action(() =>
            {
                if (b.IsDisposed) return;
                doi();
                Control? cuon = b.Parent;
                while (cuon != null && cuon is not FlowLayoutPanel { AutoScroll: true }) cuon = cuon.Parent;
                var trang = cuon as FlowLayoutPanel; var cho = trang?.AutoScrollPosition ?? Point.Empty;
                DungKhuWcThem(b, mau);
                if (trang != null) trang.AutoScrollPosition = new Point(-cho.X, -cho.Y);
                _pa.DanhDauDaSua();
            }));
        }

        private void CapNhatKhuWc(MoHinhDaDung? m)
        {
            _moHinhWc = m;
            if (_bangWcThem is not { IsDisposed: false }) return;
            for (int i = 0; i < _moTaWcThem.Count; i++)
            {
                var (chu, thieu) = m == null ? ("", false) : KhuVeSinhThem.MoTa(m, i);
                _moTaWcThem[i].Text = chu == "" ? "" : "→ " + chu;
                _moTaWcThem[i].ForeColor = thieu ? KieuDang.Nhac : KieuDang.ChuPhu;
            }
        }
    }
}
