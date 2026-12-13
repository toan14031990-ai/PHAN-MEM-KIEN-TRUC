using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.GiaoDien;

namespace NhaXuong.GiaoDien
{
    /// <summary>
    /// Dựng ô nhập từ cây <see cref="NutTruong"/>: mỗi đối tượng một khung nhóm (ô có thể trống có ô đánh dấu "Có khai báo"),
    /// mỗi ô đơn một dòng (nhãn – hộp nhập – đơn vị), mỗi danh sách một hộp danh sách + nút Thêm / Sao chép / Xoá + chi tiết mục chọn.
    /// Không viết tay từng ô: thêm thuộc tính vào mô hình là hộp thoại có ô mới (nhãn lấy từ nhan_truong.json).
    /// </summary>
    internal sealed class TrinhDungO
    {
        private readonly PhuongAnNhap _pa;
        private readonly ToolTip _tip;
        private readonly ErrorProvider _loi;
        /// <summary>Ô nhập theo đường dẫn JSON, để tô lỗi và nhảy tới ô khi nhấp đúp thông báo.</summary>
        public Dictionary<string, Control> OTheoDuongDan { get; } = new();
        /// <summary>Gọi khi cấu trúc thay đổi (thêm / xoá mục, bật / tắt khai báo) để dựng lại trang.</summary>
        public event Action? CanDungLai;

        private const int RongNhan = 230, RongO = 210;
        private readonly HashSet<string> _noiBat = new();
        private string? _coKhaiBao;

        public TrinhDungO(PhuongAnNhap pa, ToolTip tip, ErrorProvider loi) { _pa = pa; _tip = tip; _loi = loi; }

        public Control DungTrang(TrangHopThoai trang)
        {
            var luong = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(6),
            };
            var goc = _pa.Goc();
            _noiBat.Clear();
            var oChinh = trang.NoiBat.Select(d => goc.Tim(d)).Where(n => n != null && n.LaODon).ToList();
            // Ô đánh dấu "CÓ …" cho đối tượng tuỳ chọn (vd khối văn phòng): đặt to ở đầu trang.
            _coKhaiBao = trang.CoKhaiBao;
            var cha = trang.CoKhaiBao != null ? goc.Tim(trang.CoKhaiBao) : null;
            if (cha != null && cha.CoTheTrong)
            {
                var co = new CheckBox { Text = "CÓ " + cha.Nhan.ToUpperInvariant(), Checked = !cha.DangTrong, AutoSize = true, Margin = new Padding(3, 6, 3, 6),
                    Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.FromArgb(0, 70, 160) };
                co.CheckedChanged += (_, _) =>
                {
                    if (co.Checked) cha.TaoMoi(); else cha.BoTrong();
                    _pa.DanhDauDaSua();
                    CanDungLai?.Invoke();
                };
                luong.Controls.Add(co);
            }
            if (oChinh.Count > 0)
            {
                // Ô chính: đầu trang, gần nhau, chữ và ô to, màu xanh đậm nổi bật.
                var mau = Color.FromArgb(0, 70, 160);
                var khung = new GroupBox { Text = "KÍCH THƯỚC NHÀ", AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(8, 6, 8, 8),
                    Margin = new Padding(0, 4, 4, 10), Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = mau, BackColor = Color.FromArgb(232, 241, 255) };
                var bang = new TableLayoutPanel { ColumnCount = 3, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Location = new Point(8, 26), Margin = new Padding(0) };
                int h = 0;
                foreach (var con in oChinh)
                {
                    var nhan = new Label { Text = con!.Nhan, AutoSize = false, Width = 250, Height = 34, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 3, 3, 3),
                        Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = mau };
                    var o = DungO(con);
                    o.Font = new Font("Segoe UI", 13f, FontStyle.Bold); o.ForeColor = mau; o.Width = 380; o.Margin = new Padding(3, 3, 3, 3);
                    var dv = new Label { Text = con.DonVi, AutoSize = true, Font = new Font("Segoe UI", 11f, FontStyle.Regular), ForeColor = mau, Margin = new Padding(3, 10, 3, 3) };
                    string tip = (con.GoiY == "" ? "" : con.GoiY + "\n") + "Ô JSON: " + con.DuongDan;
                    _tip.SetToolTip(nhan, tip); _tip.SetToolTip(o, tip);
                    bang.Controls.Add(nhan, 0, h); bang.Controls.Add(o, 1, h); bang.Controls.Add(dv, 2, h);
                    OTheoDuongDan[con.DuongDan] = o;
                    _noiBat.Add(con.DuongDan);
                    h++;
                }
                khung.Controls.Add(bang);
                luong.Controls.Add(khung);
            }
            foreach (var nhom in trang.Nhom)
            {
                var nut = goc.Tim(nhom.DuongDan);
                if (nut == null) continue;
                luong.Controls.Add(DungNut(nut, nhom.ChiGom, nhom.BoQua, 0));
            }
            return luong;
        }

        private Control DungNut(NutTruong nut, List<string>? chiGom, List<string>? boQua, int sau)
        {
            if (nut.Kieu == KieuTruong.DanhSach) return DungDanhSach(nut, sau);
            return DungDoiTuong(nut, chiGom, boQua, sau);
        }

        private GroupBox KhungNhom(string tieuDe, int sau) => new()
        {
            Text = tieuDe, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Padding = new Padding(6, 4, 6, 6),
            Margin = new Padding(sau == 0 ? 0 : 4, 4, 4, 6), Font = new Font("Segoe UI", 9f, sau == 0 ? FontStyle.Bold : FontStyle.Regular),
        };

        private static TableLayoutPanel Bang() => new()
        {
            ColumnCount = 3, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Font = new Font("Segoe UI", 9f, FontStyle.Regular), Margin = new Padding(0),
        };

        /// <summary>Cột dọc trong khung nhóm: ô đánh dấu khai báo, bảng ô đơn, rồi các nhóm con / danh sách (không dùng ô gộp cột
        /// của TableLayoutPanel để bố cục ổn định cả trên Windows lẫn Mono).</summary>
        private static FlowLayoutPanel Cot() => new()
        {
            FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Location = new Point(6, 20), Margin = new Padding(0), Font = new Font("Segoe UI", 9f, FontStyle.Regular),
        };

        private Control DungDoiTuong(NutTruong nut, List<string>? chiGom, List<string>? boQua, int sau)
        {
            var khung = KhungNhom(nut.Nhan, sau);
            var cot = Cot();
            khung.Controls.Add(cot);
            var bang = Bang();
            if (!string.IsNullOrEmpty(nut.GoiY)) _tip.SetToolTip(khung, nut.GoiY);
            int hang = 0;
            var nhomCon = new List<Control>();
            if (nut.CoTheTrong && nut.DuongDan == _coKhaiBao && nut.DangTrong) return khung; // ô "CÓ …" đã ở đầu trang
            if (nut.CoTheTrong && nut.DuongDan != _coKhaiBao)
            {
                var cb = new CheckBox { Text = "Có khai báo" + (nut.GoiY != "" ? $"  ({nut.GoiY})" : ""), Checked = !nut.DangTrong, AutoSize = true, Margin = new Padding(3, 3, 3, 6) };
                cb.CheckedChanged += (_, _) =>
                {
                    if (cb.Checked) nut.TaoMoi(); else nut.BoTrong();
                    _pa.DanhDauDaSua();
                    CanDungLai?.Invoke();
                };
                cot.Controls.Add(cb);
                if (nut.DangTrong) return khung;
            }
            foreach (var con in nut.Con)
            {
                if (chiGom != null && !chiGom.Contains(con.Khoa)) continue;
                if (boQua != null && boQua.Contains(con.Khoa)) continue;
                if (con.LaODon && _noiBat.Contains(con.DuongDan)) continue; // đã đặt ở khung kích thước nhà đầu trang
                if (con.LaODon)
                {
                    var nhan = new Label { Text = con.Nhan, AutoSize = false, Width = RongNhan - sau * 12, Height = 23, TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 2, 3, 2) };
                    var o = DungO(con);
                    var dv = new Label { Text = con.DonVi, AutoSize = true, ForeColor = Color.DimGray, Margin = new Padding(3, 6, 3, 2) };
                    string tip = (con.GoiY == "" ? "" : con.GoiY + "\n") + "Ô JSON: " + con.DuongDan + (con.CoTheTrong ? "\nĐể trống = phần mềm tự chọn theo cấu hình." : "");
                    _tip.SetToolTip(nhan, tip); _tip.SetToolTip(o, tip);
                    bang.Controls.Add(nhan, 0, hang); bang.Controls.Add(o, 1, hang); bang.Controls.Add(dv, 2, hang);
                    OTheoDuongDan[con.DuongDan] = o;
                    hang++;
                }
                else if (con.Kieu is KieuTruong.DoiTuong or KieuTruong.DanhSach)
                {
                    var c = DungNut(con, null, null, sau + 1);
                    nhomCon.Add(c);
                    OTheoDuongDan[con.DuongDan] = c;
                }
            }
            if (hang > 0) cot.Controls.Add(bang);
            foreach (var c in nhomCon) cot.Controls.Add(c);
            return khung;
        }

        private Control DungO(NutTruong o)
        {
            if (o.Kieu == KieuTruong.LuaChon || (o.Kieu == KieuTruong.CoKhong && o.CoTheTrong))
            {
                var cb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = RongO, Margin = new Padding(3, 2, 3, 2) };
                var ma = new List<string>();
                if (o.CoTheTrong) { cb.Items.Add("(tự động)"); ma.Add(""); }
                if (o.Kieu == KieuTruong.CoKhong) { cb.Items.Add("Có"); ma.Add("có"); cb.Items.Add("Không"); ma.Add("không"); }
                else foreach (var (m, n) in o.CacLuaChon) { cb.Items.Add(n); ma.Add(m); }
                string ht = o.Chuoi;
                cb.SelectedIndex = Math.Max(0, ma.FindIndex(x => string.Equals(x, ht, StringComparison.OrdinalIgnoreCase)));
                cb.SelectedIndexChanged += (_, _) =>
                {
                    var l = o.DatChuoi(ma[cb.SelectedIndex]);
                    _loi.SetError(cb, l ?? "");
                    if (l == null) _pa.DanhDauDaSua();
                };
                return cb;
            }
            if (o.Kieu == KieuTruong.CoKhong)
            {
                var ck = new CheckBox { Checked = o.GiaTri is true, AutoSize = true, Margin = new Padding(3, 5, 3, 2) };
                ck.CheckedChanged += (_, _) => { o.GiaTri = ck.Checked; _pa.DanhDauDaSua(); };
                return ck;
            }
            var tb = new TextBox { Text = o.Chuoi, Width = o.Kieu is KieuTruong.DanhSachSo or KieuTruong.DanhSachChu or KieuTruong.Chu ? RongO + 90 : RongO, Margin = new Padding(3, 2, 3, 2) };
            if (o.CoTheTrong && o.Chuoi == "") tb.BackColor = Color.FromArgb(250, 250, 240);
            tb.Validating += (_, _) =>
            {
                if (tb.Text == o.Chuoi) { _loi.SetError(tb, ""); return; }
                var l = o.DatChuoi(tb.Text);
                _loi.SetError(tb, l ?? "");
                if (l == null) { tb.Text = o.Chuoi; _pa.DanhDauDaSua(); }
            };
            tb.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; tb.Parent?.SelectNextControl(tb, true, true, true, true); } };
            return tb;
        }

        private Control DungDanhSach(NutTruong ds, int sau)
        {
            var khung = KhungNhom(ds.Nhan + (ds.GoiY != "" ? $"  –  {ds.GoiY}" : ""), sau);
            var cot = Cot();
            khung.Controls.Add(cot);
            var lb = new ListBox { Width = RongNhan + RongO + 60, Height = Math.Min(Math.Max(ds.Con.Count, 2), 6) * 17 + 6, IntegralHeight = false, Margin = new Padding(3) };
            foreach (var c in ds.Con) lb.Items.Add($"{int.Parse(c.Khoa.Trim('[', ']')) + 1}. {c.TomTat()}");
            var nut = new FlowLayoutPanel { FlowDirection = FlowDirection.LeftToRight, AutoSize = true, WrapContents = false, Margin = new Padding(0) };
            var them = new Button { Text = "Thêm mục", Width = 100 };
            var saoChep = new Button { Text = "Sao chép mục", Width = 110 };
            var xoa = new Button { Text = "Xoá mục", Width = 100 };
            nut.Controls.AddRange(new Control[] { them, saoChep, xoa });
            var chiTiet = new Panel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = new Padding(0) };
            cot.Controls.Add(nut); cot.Controls.Add(lb); cot.Controls.Add(chiTiet);

            int chon = ChonNho.TryGetValue(ds.DuongDan, out var cn) ? Math.Min(cn, ds.Con.Count - 1) : ds.Con.Count > 0 ? 0 : -1;
            void HienChiTiet()
            {
                chiTiet.Controls.Clear();
                if (lb.SelectedIndex < 0 || lb.SelectedIndex >= ds.Con.Count) return;
                ChonNho[ds.DuongDan] = lb.SelectedIndex;
                var mucNut = ds.Con[lb.SelectedIndex];
                chiTiet.Controls.Add(mucNut.Kieu == KieuTruong.DoiTuong ? DungDoiTuong(mucNut, null, null, sau + 1) : DungO(mucNut));
            }
            lb.SelectedIndexChanged += (_, _) => HienChiTiet();
            them.Click += (_, _) => { ds.ThemPhanTu(false); ChonNho[ds.DuongDan] = ds.Con.Count - 1; _pa.DanhDauDaSua(); CanDungLai?.Invoke(); };
            saoChep.Click += (_, _) => { if (ds.Con.Count == 0) return; ds.ThemPhanTu(true); ChonNho[ds.DuongDan] = ds.Con.Count - 1; _pa.DanhDauDaSua(); CanDungLai?.Invoke(); };
            xoa.Click += (_, _) =>
            {
                if (lb.SelectedIndex < 0) return;
                ds.XoaPhanTu(lb.SelectedIndex);
                ChonNho[ds.DuongDan] = Math.Max(0, lb.SelectedIndex - 1);
                _pa.DanhDauDaSua(); CanDungLai?.Invoke();
            };
            if (chon >= 0) lb.SelectedIndex = chon;
            return khung;
        }

        /// <summary>Mục đang chọn của từng danh sách, giữ qua các lần dựng lại trang.</summary>
        public static Dictionary<string, int> ChonNho { get; } = new();
    }
}
