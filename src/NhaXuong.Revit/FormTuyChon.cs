using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using NhaXuong.Revit.KeHoach;
using NhaXuong.Core;

namespace NhaXuong.Revit
{
    /// <summary>Hộp thoại chọn nhóm phần tử sẽ dựng (WinForms, không cần designer).</summary>
    internal sealed class FormTuyChon : Form
    {
        private readonly List<(CheckBox Hop, Action<bool> Dat)> _hop = new();
        private readonly CheckBox _xoaCu;
        public TuyChonKeHoach TuyChon { get; } = new();
        public bool XoaCu => _xoaCu.Checked;

        public FormTuyChon(string tenTep, bool laKeHoach)
        {
            Text = TenPhanMem.Ten + " – dựng mô hình Revit – " + TenPhanMem.LienHe;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = MinimizeBox = false;
            AutoSize = true; AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Font = new Font("Segoe UI", 9f);
            var bang = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Padding = new Padding(12), WrapContents = false };
            bang.Controls.Add(new Label { Text = "Tệp: " + tenTep, AutoSize = true, MaximumSize = new Size(520, 0) });
            var t = TuyChon;
            if (laKeHoach)
                bang.Controls.Add(new Label { Text = "Tệp kế hoạch đã lập sẵn: dựng đúng các phần tử trong kế hoạch.", AutoSize = true, ForeColor = Color.DimGray });
            else
            {
                var kt = Nhom(bang, "Kiến trúc");
                Them(kt, "Tường (phần xây + tấm bao che)", t.Tuong, v => t.Tuong = v);
                Them(kt, "Cửa đi, cửa sổ, louver (trên tường)", t.Cua, v => t.Cua = v);
                Them(kt, "Nền, sàn văn phòng", t.San, v => t.San = v);
                Them(kt, "Mái tôn (cả mái nóc gió)", t.Mai, v => t.Mai = v);
                Them(kt, "Cầu thang (Stairs)", t.CauThang, v => t.CauThang = v);
                Them(kt, "Lan can thang, lan can mép sàn", t.LanCan, v => t.LanCan = v);
                Them(kt, "Trần, đèn", t.Tran, v => t.Tran = v);
                Them(kt, "Thiết bị vệ sinh, vách compact, cửa buồng WC", t.VeSinh, v => t.VeSinh = v);
                Them(kt, "Phòng (Room: tên, số phòng)", t.Phong, v => t.Phong = v);
                Them(kt, "Mặt tiền và màu như SketchUp (khung viền, lam, logo, tường hai màu, mái sáng)", t.MatTien, v => t.MatTien = v);
                var kc = Nhom(bang, "Kết cấu");
                Them(kc, "Cột", t.Cot, v => t.Cot = v);
                Them(kc, "Kèo / dầm mái, khung nóc gió", t.Keo, v => t.Keo = v);
                Them(kc, "Dầm cầu trục", t.DamCauTruc, v => t.DamCauTruc = v);
                Them(kc, "Xà gồ mái", t.XaGoMai, v => t.XaGoMai = v);
                Them(kc, "Xà gồ tường", t.XaGoTuong, v => t.XaGoTuong = v);
                Them(kc, "Giằng mái", t.GiangMai, v => t.GiangMai = v);
                Them(kc, "Giằng cột", t.GiangCot, v => t.GiangCot = v);
                Them(kc, "Thanh chống đỉnh cột / nóc", t.ThanhChong, v => t.ThanhChong = v);
                Them(kc, "Thanh chống xà gồ", t.ThanhChongXaGo, v => t.ThanhChongXaGo = v);
                Them(kc, "Móng (đế / đài)", t.Mong, v => t.Mong = v);
                Them(kc, "Cổ móng", t.CoMong, v => t.CoMong = v);
                Them(kc, "Cọc", t.Coc, v => t.Coc = v);
                Them(kc, "Giằng móng", t.GiangMong, v => t.GiangMong = v);
                Them(kc, "Dầm văn phòng, dầm sàn tầng", t.DamVanPhong, v => t.DamVanPhong = v);
                var tt = Nhom(bang, "Thuộc tính");
                Them(tt, "Ghi thuộc tính mô hình thành tham số NX_… (mã, tên, ký hiệu, tầng, vật liệu, tiết diện, liên kết…)", t.ThuocTinh, v => t.ThuocTinh = v);
            }
            _xoaCu = new CheckBox { Text = "Xoá phần tử NX đã dựng trước đó (dựng lại từ đầu)", Checked = true, AutoSize = true, Margin = new Padding(3, 10, 3, 3) };
            bang.Controls.Add(_xoaCu);
            var nut = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, AutoSize = true, Dock = DockStyle.Fill };
            var huy = new Button { Text = "Huỷ", DialogResult = DialogResult.Cancel, AutoSize = true };
            var ok = new Button { Text = "Dựng mô hình", DialogResult = DialogResult.OK, AutoSize = true };
            ok.Click += (_, _) => { foreach (var (h, d) in _hop) d(h.Checked); };
            nut.Controls.Add(huy); nut.Controls.Add(ok);
            bang.Controls.Add(nut);
            Controls.Add(bang);
            AcceptButton = ok; CancelButton = huy;
        }

        private static FlowLayoutPanel Nhom(FlowLayoutPanel cha, string ten)
        {
            var g = new GroupBox { Text = ten, AutoSize = true, Padding = new Padding(8), Margin = new Padding(3, 8, 3, 3) };
            var p = new FlowLayoutPanel { FlowDirection = FlowDirection.TopDown, AutoSize = true, Dock = DockStyle.Fill, WrapContents = false };
            g.Controls.Add(p);
            cha.Controls.Add(g);
            return p;
        }

        private void Them(FlowLayoutPanel p, string nhan, bool giaTri, Action<bool> dat)
        {
            var h = new CheckBox { Text = nhan, Checked = giaTri, AutoSize = true };
            p.Controls.Add(h);
            _hop.Add((h, dat));
        }
    }
}
