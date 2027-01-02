using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NhaXuong.GiaoDien
{
    /// <summary>Bảng chọn nhỏ nổi trên hình. Là khung con của hộp thoại chứ không phải ContextMenuStrip: menu bật ra dạng cửa sổ riêng
    /// không hiện khi hộp thoại chạy trong AutoCAD.</summary>
    public sealed partial class KhungXemTruoc
    {
        private TamTrang? _bangChon;

        public bool DangMoBangChon => _bangChon != null;

        private int _lucMo;
        private int? _lucDong;
        /// <summary>Bảng chọn vừa đóng: cú bấm còn lại (bấm đúp, hoặc chính lần bấm đã làm bảng đóng) không được mở bảng lên lại.</summary>
        public bool VuaDong => _lucDong is int t && unchecked(Environment.TickCount - t) < SystemInformation.DoubleClickTime;
        /// <summary>Vừa mở bảng chọn hoặc vừa vào lúc chờ bấm chỗ: lần bấm thứ hai của một cú bấm đúp rơi vào đây, không tính là đóng bảng hay chọn chỗ.</summary>
        public bool VuaMo => unchecked(Environment.TickCount - _lucMo) < SystemInformation.DoubleClickTime;

        /// <summary>Mở bảng chọn, góc trên trái ở <paramref name="cho"/> (đẩy vào trong nếu tràn khung). Mũi tên và Enter chọn được; Esc hoặc bấm chỗ khác thì đóng.</summary>
        public void MoBangChon(Point cho, IReadOnlyList<(string Chu, Action Lam)> muc)
        {
            DongBangChon();
            if (_baoNoi != null) { _baoNoi = null; Invalidate(); }
            var nut = muc.Select((m, i) =>
            {
                var n = new NutBo(m.Chu) { AutoSize = false, TabIndex = i };
                n.Click += (_, _) => { DongBangChon(); m.Lam(); };
                return n;
            }).ToList();
            _nhanEnter = null;
            var bang = new TamTrang { Padding = Padding.Empty, TabStop = false };
            const int mep = 7, khe = 4;
            var co = nut.Select(n => n.GetPreferredSize(Size.Empty)).ToList();
            // Khung thấp không đủ chỗ cho cả hàng dọc thì xếp thành hai cột trở lên.
            int rong = co.Max(c => c.Width), y = mep, x = mep, day = 0;
            for (int i = 0; i < nut.Count; i++)
            {
                if (y > mep && y + co[i].Height + mep > Height) { x += rong + khe; y = mep; }
                nut[i].SetBounds(x, y, rong, co[i].Height); y += co[i].Height + khe; day = Math.Max(day, y); bang.Controls.Add(nut[i]);
            }
            bang.Size = new Size(x + rong + mep, day - khe + mep);
            bang.Location = new Point(Math.Max(0, Math.Min(cho.X, Width - bang.Width)), Math.Max(0, Math.Min(cho.Y, Height - bang.Height)));
            _bangChon = bang; _lucMo = Environment.TickCount;
            Controls.Add(bang);
            bang.BringToFront();
            nut[0].Focus();
        }

        internal const string NhanBau = "Bậu cách sàn";

        /// <summary>Enter trong bảng nhập số: làm như bấm nút chính.</summary>
        private Action? _nhanEnter;

        /// <summary>Mở bảng nhập vài con số tại <paramref name="cho"/>. Enter hoặc nút chính thì nhận; Esc, "Thôi" hoặc bấm chỗ khác thì bỏ. Ô không phải số thì tô đỏ, bảng vẫn mở. Ô "Bậu" nhận cả số 0.</summary>
        public void MoBangNhap(Point cho, string tieuDe, IReadOnlyList<(string Nhan, double GiaTri)> o, string chuNut, Action<double[]> nhan)
        {
            DongBangChon();
            if (_baoNoi != null) { _baoNoi = null; Invalidate(); }
            const int mep = 12, khe = 8;
            var bang = new TamTrang { Padding = Padding.Empty, TabStop = false };
            var dau = new Label { Text = tieuDe, AutoSize = true, Font = KieuDang.Phong(9.5f, true), Location = new Point(mep, mep) };
            bang.Controls.Add(dau);
            var nhans = o.Select(x => new Label { Text = x.Nhan, AutoSize = true, Font = KieuDang.Phong(9.5f, false) }).ToList();
            int cot = nhans.Max(n => n.PreferredSize.Width), y = mep + dau.PreferredSize.Height + khe;
            var os = new List<TextBox>();
            for (int i = 0; i < o.Count; i++)
            {
                var t = new TextBox { Text = o[i].GiaTri.ToString("0"), Width = 90, Font = KieuDang.Phong(10f, false), TabIndex = i, BorderStyle = BorderStyle.FixedSingle };
                t.Location = new Point(mep + cot + khe, y);
                t.TextChanged += (_, _) => t.BackColor = SystemColors.Window;
                nhans[i].Location = new Point(mep, y + (t.PreferredHeight - nhans[i].PreferredSize.Height) / 2);
                var mm = new Label { Text = "mm", AutoSize = true, Font = nhans[i].Font, ForeColor = KieuDang.ChuPhu, Location = new Point(t.Right + 6, nhans[i].Top) };
                bang.Controls.Add(nhans[i]); bang.Controls.Add(t); bang.Controls.Add(mm); os.Add(t);
                y += t.PreferredHeight + khe;
            }
            var nut = new NutBo(chuNut, true) { AutoSize = false, TabIndex = o.Count }; var thoi = new NutBo("Thôi") { AutoSize = false, TabIndex = o.Count + 1 };
            var c1 = nut.GetPreferredSize(Size.Empty); var c2 = thoi.GetPreferredSize(Size.Empty);
            nut.SetBounds(mep, y, c1.Width, c1.Height); thoi.SetBounds(nut.Right + khe, y, c2.Width, c2.Height);
            bang.Controls.Add(nut); bang.Controls.Add(thoi);
            void Nhan()
            {
                var so = new double[os.Count]; TextBox? hong = null;
                for (int i = 0; i < os.Count; i++)
                    if (o[i].Nhan == NhanBau && os[i].Text.Trim() == "0") so[i] = 0;
                    else if (!DocMm(os[i].Text, out so[i])) { os[i].BackColor = Color.MistyRose; hong ??= os[i]; }
                if (hong != null) { hong.Focus(); hong.SelectAll(); return; }
                DongBangChon(); nhan(so);
            }
            nut.Click += (_, _) => Nhan(); thoi.Click += (_, _) => DongBangChon();
            int rong = Math.Max(Math.Max(thoi.Right, dau.Left + dau.PreferredSize.Width), mep + cot + khe + 90 + 6 + 30) + mep;
            bang.Size = new Size(rong, y + c1.Height + mep);
            bang.Location = new Point(Math.Max(0, Math.Min(cho.X, Width - bang.Width)), Math.Max(0, Math.Min(cho.Y, Height - bang.Height)));
            _bangChon = bang; _lucMo = Environment.TickCount; _nhanEnter = Nhan;
            Controls.Add(bang);
            bang.BringToFront();
            os[0].Focus(); os[0].SelectAll();
        }

        /// <summary>Số mm người dùng gõ: nhận "1200", "1 200", "1.200", "1,200"; gõ theo mét như "1,2" hoặc "2.4" thì đổi ra mm.</summary>
        internal static bool DocMm(string chu, out double mm)
        {
            mm = 0;
            string s = chu.Trim().Replace(" ", "").Replace(',', '.');
            if (s.EndsWith("mm", StringComparison.OrdinalIgnoreCase)) s = s.Substring(0, s.Length - 2);
            if (System.Text.RegularExpressions.Regex.IsMatch(s, @"^\d{1,3}\.\d{3}$")) s = s.Replace(".", "");
            if (!double.TryParse(s, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out mm) || mm <= 0) return false;
            if (mm < 20) mm *= 1000;
            return true;
        }

        public void DongBangChon()
        {
            if (_bangChon is not { } b) return;
            _bangChon = null; _nhanEnter = null; _lucDong = Environment.TickCount;
            if (b.ContainsFocus) Focus();
            Controls.Remove(b);
            // Nút vừa bấm còn đang chạy sự kiện Click của nó: huỷ sau khi xong.
            if (IsHandleCreated) BeginInvoke(new Action(b.Dispose)); else b.Dispose();
        }
    }
}
