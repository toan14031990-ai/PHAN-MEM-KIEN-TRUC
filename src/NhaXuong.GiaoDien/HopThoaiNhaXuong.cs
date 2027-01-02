using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using NhaXuong.Core.GiaoDien;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.UngDung;
using NhaXuong.Core;

namespace NhaXuong.GiaoDien
{
    /// <summary>
    /// Hộp thoại NHAXUONG: nhập mọi thông số công trình (tiếng Việt), chọn mẫu, ô mô tả bằng chữ, lưu / mở phương án .json,
    /// xem trước bản vẽ, danh sách kiểm tra (nhấp đúp để tới ô lỗi) và tuỳ chọn vẽ. Đóng bằng nút vẽ thì
    /// <see cref="Form.DialogResult"/> = OK; đọc <see cref="PhuongAn"/>, <see cref="TuyChon"/>.
    /// </summary>
    public sealed partial class HopThoaiNhaXuong : Form
    {
        public PhuongAnNhap PhuongAn { get; }
        public TuyChonVe TuyChon { get; }
        /// <summary>Kết quả dựng mô hình lần kiểm tra gần nhất.</summary>
        public KetQuaDung? KetQuaKiemTra { get; private set; }

        private readonly TabControl _tab = new() { Dock = DockStyle.Fill };
        private readonly GoiYNoi _tip = new() { AutoPopDelay = 15000, InitialDelay = 400 };
        private readonly ErrorProvider _loi = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        private readonly TrinhDungO _dung;
        private readonly HashSet<TabPage> _canDung = new();
        private readonly Dictionary<TabPage, TrangHopThoai> _trang = new();
        private readonly KhungXemTruoc _xem = new() { Dock = DockStyle.Fill };
        private readonly ComboBox _chonHinh = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 240 };
        private readonly ListView _thongBao = new() { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, HeaderStyle = ColumnHeaderStyle.Nonclickable };
        private readonly Label _tomTat = new() { Dock = DockStyle.Top, Height = 46, ForeColor = KieuDang.Chu, Padding = new Padding(2, 6, 4, 0) };
        private readonly ToolStripStatusLabel _trangThai = new() { Spring = true, TextAlign = ContentAlignment.MiddleLeft };
        /// <summary>Hẹn vẽ lại xem trước sau lần sửa cuối; khoảng chờ đặt ở <see cref="HenVeLai"/>.</summary>
        private readonly Timer _hen = new();
        /// <summary>Lần tính và dựng hình gần nhất mất bao lâu (ms).</summary>
        private long _tinhMat;
        private readonly Button _nutVe = new NutBo("Vẽ vào bản vẽ", chinh: true);
        private readonly TextBox _moTa = new() { Multiline = true, ScrollBars = ScrollBars.Vertical, Height = 70, Dock = DockStyle.Top, Font = KieuDang.Phong(10f) };
        private readonly TextBox _ketQuaMoTa = new() { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false, Dock = DockStyle.Fill, Font = new Font("Consolas", 9f), BackColor = KieuDang.NenPhu };
        private readonly ListView _dsMau = new() { View = View.Details, FullRowSelect = true, HideSelection = false, MultiSelect = false, Dock = DockStyle.Fill };
        private readonly CheckBox _tuMau = new ODau { Text = "Bắt đầu từ mẫu đang chọn (mô tả chỉ ghi đè các ô được nhắc tới)", AutoSize = true };
        private ChuanBanVe _chuan = ChuanBanVe.MacDinh();

        /// <summary>Chữ trên nút vẽ: "Vẽ vào bản vẽ" (AutoCAD) hoặc "Xuất bộ DXF…" (chương trình độc lập).</summary>
        public string ChuNutVe { get => _nutVe.Text; set => _nutVe.Text = value; }
        /// <summary>Có hiện ô "Giữ định nghĩa có sẵn" / "Ghi đè layout" (chỉ có nghĩa khi vẽ vào AutoCAD).</summary>
        public bool CheDoAutoCad { get; }

        private SplitContainer _tach = null!, _tachPhai = null!;

        /// <param name="cheDoAutoCad">true: hộp thoại của lệnh NHAXUONG (có ô giữ định nghĩa / ghi đè layout); false: chương trình độc lập.</param>
        public HopThoaiNhaXuong(PhuongAnNhap? pa = null, bool cheDoAutoCad = true, TuyChonVe? tuyChon = null)
        {
            NhaXuong.UngDung.DongBo.DocDwg.CaiDat();
            TuyChon = tuyChon ?? new TuyChonVe();
            CheDoAutoCad = cheDoAutoCad;
            PhuongAn = pa ?? new PhuongAnNhap();
            _dung = new TrinhDungO(PhuongAn, _tip, _loi);
            _dung.CanDungLai += () => BeginInvoke(new Action(DungLaiTatCa));
            Text = TenPhanMem.Ten + " – Thông số công trình – " + TenPhanMem.LienHe;
            Font = KieuDang.Phong(9.5f);
            BackColor = KieuDang.Nen;
            ForeColor = KieuDang.Chu;
            Size = new Size(1360, 880);
            MinimumSize = new Size(1000, 640);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            DungGiaoDien();
            PhuongAn.KhoaGop = OGoChu;
            PhuongAn.DaThayDoi += () => { CapNhatOTen(); CapNhatTrangThai(); HenVeLai(); };
            _hen.Tick += (_, _) => { _hen.Stop(); KiemTraVaXemTruoc(); };
            Shown += (_, _) =>
            {
                // Đặt tỷ lệ chia sau khi form đã có kích thước thật; mở lên luôn là giao diện gọn.
                if (_trangChinh != null) _tab.SelectedTab = _trangChinh;
                DatCheDoGon(true); KiemTraVaXemTruoc();
            };
        }

        /// <summary>Hẹn vẽ lại xem trước. Đang gõ số thì chờ một nhịp ngắn cho gõ xong, nhà nặng (tính lâu) thì chờ thêm để không khựng giữa các phím;
        /// bấm chọn, đánh dấu, tăng giảm thì vẽ ngay.</summary>
        private void HenVeLai()
        {
            _hen.Stop();
            _hen.Interval = DangGoChu() ? (int)Math.Max(300, Math.Min(700, _tinhMat)) : 30;
            _hen.Start();
        }

        private bool DangGoChu() => OGoChu() != null;

        /// <summary>Ô chữ đang có con trỏ gõ; null: không gõ ở ô nào.</summary>
        private TextBoxBase? OGoChu()
        {
            Control? c = ActiveControl;
            while (c is ContainerControl { ActiveControl: { } trong }) c = trong;
            return c as TextBoxBase;
        }

        // ---------------- Bố cục ----------------

        private void DungGiaoDien()
        {
            // Không còn thanh công cụ (Mới/Mở/Lưu/Kiểm tra) cho gọn: dữ liệu tự kiểm tra sau mỗi lần sửa,
            // vẫn mở/lưu được bằng Ctrl+O / Ctrl+S và F5 để kiểm tra lại.

            // Trái: các trang nhập; phải: xem trước + kiểm tra
            var tach = _tach = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterWidth = 8, BackColor = KieuDang.Nen };
            Padding = new Padding(8, 8, 8, 0);
            DungHangThe();
            tach.Panel1.Controls.Add(_khungDayDu);
            tach.Panel1.Controls.Add(_khungGon);

            var tachPhai = _tachPhai = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterWidth = 8, BackColor = KieuDang.Nen };
            var dauXem = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, Padding = new Padding(0), WrapContents = false };
            _tip.SetToolTip(_xem, "Lăn chuột: phóng to, thu nhỏ. Kéo chỗ trống: dời hình. Nhấp đúp: vừa khung. Trên mặt bằng, kéo cửa cuốn, cửa đi, thang bộ, thang lên mái hoặc ký hiệu mặt cắt: đổi chỗ (phóng to cho dễ bấm). Bấm vào cửa đi, cửa sổ, ô chớp trên mặt bằng hoặc mặt đứng: đổi kích thước, loại cửa, số cánh, số ô kính, vật liệu, chiều mở hoặc xóa. Ctrl+Z quay lại, Ctrl+Y làm lại. Bấm vào ký hiệu mặt cắt: đổi hướng nhìn, xoá. Nút Trích chi tiết: khoanh một chỗ trên hình để có bản vẽ chi tiết của chỗ đó.");
            var nhanXem = new Label { Text = "Xem trước:", AutoSize = true, Margin = new Padding(3, 9, 3, 0), Font = KieuDang.Phong(9.5f, true) };
            dauXem.Controls.Add(nhanXem);
            _chonHinh.Margin = new Padding(3, 5, 5, 3);
            var oHinh = KieuDang.Boc(_chonHinh); int rongHinh = oHinh.Width;
            dauXem.Controls.Add(oHinh);
            var vua = new NutBo("Vừa khung");
            vua.Click += (_, _) => _xem.VuaKhung();
            dauXem.Controls.Add(vua);
            foreach (var n in DungNutQuayLai()) dauXem.Controls.Add(n);
            dauXem.Controls.Add(DungNutChonCua());
            dauXem.Controls.Add(DungNutThemCua());
            dauXem.Controls.Add(DungNutThemMatCat());
            dauXem.Controls.Add(DungNutTrich());
            dauXem.Controls.Add(DungNutTraCua());
            var goiY = new Label { Text = "Kéo cửa, thang, khu vệ sinh, mặt cắt để đổi chỗ", AutoSize = true, ForeColor = KieuDang.ChuPhu, Margin = new Padding(6, 10, 0, 0) };
            dauXem.Controls.Add(goiY);
            // Khung hẹp thì bỏ dòng gợi ý, không để chữ bị cắt giữa chừng (nội dung vẫn có khi rê chuột lên hình).
            void XepGoiY()
            {
                int can = goiY.PreferredSize.Width + goiY.Margin.Horizontal;
                var ds = dauXem.Controls.Cast<Control>().Where(c => c != goiY && (c != _nutTraCua || _coDoiCho)).ToList();
                foreach (var c in ds) can += (c == oHinh ? rongHinh : c.Width) + c.Margin.Horizontal;
                goiY.Visible = can <= dauXem.ClientSize.Width;
                // Vẫn chật thì bỏ nốt chữ "Xem trước:", để nút cuối hàng không bị cắt.
                can -= goiY.PreferredSize.Width + goiY.Margin.Horizontal;
                nhanXem.Visible = can <= dauXem.ClientSize.Width;
                // Còn chật nữa thì thu ô chọn hình, rồi mới xuống hàng thứ hai.
                can -= nhanXem.Visible ? 0 : nhanXem.Width + nhanXem.Margin.Horizontal;
                int thieu = Math.Max(0, can - dauXem.ClientSize.Width);
                oHinh.Width = rongHinh - Math.Min(thieu, 80); _chonHinh.Width = oHinh.Width - 2 * _chonHinh.Left;
                int hang = 1, x = 0;
                foreach (var c in ds.Where(c => c != nhanXem || nhanXem.Visible)) { int w = c.Width + c.Margin.Horizontal; if (x > 0 && x + w > dauXem.ClientSize.Width) { hang++; x = 0; } x += w; }
                dauXem.WrapContents = hang > 1; dauXem.Height = 42 * hang;
                dauXem.PerformLayout();
            }
            dauXem.SizeChanged += (_, _) => XepGoiY();
            _nutTraCua.VisibleChanged += (_, _) => XepGoiY();
            // Nút đổi chữ thì đổi rộng ngay giữa lúc đang xếp chỗ, xếp lại lúc đó không có tác dụng: đợi xếp xong.
            void XepSau(object? _, EventArgs __) { if (IsHandleCreated) BeginInvoke((Action)XepGoiY); else XepGoiY(); }
            _nutChonCua.SizeChanged += XepSau;
            _nutThemCua.SizeChanged += XepSau;
            _nutTrich.SizeChanged += XepSau;
            _chonHinh.SelectedIndexChanged += (_, _) => { if (!_dangNapHinh) VeXemTruoc(); };
            var khungXem = new TamTrang { Dock = DockStyle.Fill };
            khungXem.Controls.Add(_xem);
            khungXem.Controls.Add(dauXem);
            tachPhai.Panel1.Controls.Add(khungXem);

            _thongBao.Columns.Add("Mức", 80);
            _thongBao.Columns.Add("Ô", 170);
            _thongBao.Columns.Add("Nội dung", 900);
            _thongBao.DoubleClick += (_, _) => DenOLoi();
            KieuDang.Bang(_thongBao);
            var khungBao = new TamTrang { Dock = DockStyle.Fill, Padding = new Padding(10, 4, 10, 8) };
            khungBao.Controls.Add(_thongBao);
            khungBao.Controls.Add(_tomTat);
            tachPhai.Panel2.Controls.Add(khungBao);
            tach.Panel2.Controls.Add(tachPhai);

            // Trang "Nhập thông số thiết kế" (khối nhà) luôn đứng đầu, chữ đỏ và được mở sẵn; sau đó "Mẫu & mô tả" và các trang còn lại.
            // Thêm theo đúng thứ tự (không Remove/Insert: TabPages.Insert bị bỏ qua khi TabControl chưa có handle).
            var cacTrang = new List<TabPage>();
            foreach (var t in PhuongAn.Nhan.Trang)
            {
                var p = new TabPage(t.Ten) { BackColor = KieuDang.Nen };
                _trang[p] = t;
                _canDung.Add(p);
                if (_trangChinh == null && t.Nhom.Any(n => n.DuongDan == "khoiNha")) _trangChinh = p;
                cacTrang.Add(p);
            }
            if (_trangChinh != null)
                _tab.TabPages.Add(_trangChinh);
            _tab.TabPages.Add(DungTrangMau());
            foreach (var p in cacTrang) if (p != _trangChinh) _tab.TabPages.Add(p);
            _tab.SelectedIndex = 0;
            ThemCacThe();
            _tab.SelectedIndexChanged += (_, _) => { if (_tab.SelectedTab != null && _canDung.Contains(_tab.SelectedTab)) DungTrang(_tab.SelectedTab); };

            Controls.Add(tach);
            Controls.Add(_khungTuyChon = DungKhungTuyChon());
            SizeChanged += (_, _) => DatCaoKhungTuyChon();
            var ss = new StatusStrip { BackColor = KieuDang.Nen, ForeColor = KieuDang.ChuPhu, RenderMode = ToolStripRenderMode.System, SizingGrip = false };
            ss.Items.Add(_trangThai);
            Controls.Add(ss);
            CapNhatTrangThai();
        }

        private TabPage? _trangChinh;

        // Các trang của giao diện đầy đủ: hàng thẻ bo góc ở trên, TabControl nằm dưới và bị che phần đầu thẻ gốc.
        private readonly TableLayoutPanel _khungDayDu = new() { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        private readonly FlowLayoutPanel _hangThe = new() { Dock = DockStyle.Top, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Margin = new Padding(0, 0, 0, 4) };
        private readonly Panel _cheTab = new() { Dock = DockStyle.Fill, Margin = new Padding(0) };

        private void DungHangThe()
        {
            _khungDayDu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            _khungDayDu.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            _khungDayDu.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _tab.Dock = DockStyle.None;
            _tab.TabStop = false;
            _cheTab.Controls.Add(_tab);
            _khungDayDu.Controls.Add(_hangThe, 0, 0);
            _khungDayDu.Controls.Add(_cheTab, 0, 1);
            void Dat()
            {
                if (_cheTab.ClientSize.Width < 20 || _cheTab.ClientSize.Height < 20) return;
                var r = _tab.DisplayRectangle;
                _tab.Bounds = new Rectangle(-r.X, -r.Y, _cheTab.ClientSize.Width + _tab.Width - r.Width, _cheTab.ClientSize.Height + _tab.Height - r.Height);
            }
            _cheTab.Resize += (_, _) => Dat();
            _tab.HandleCreated += (_, _) => Dat();
            _cheTab.VisibleChanged += (_, _) => Dat();
        }

        private void ThemCacThe()
        {
            foreach (TabPage p in _tab.TabPages)
            {
                var n = new NutBo(p.Text) { Font = KieuDang.Phong(9f, true), Margin = new Padding(0, 0, 5, 5) };
                n.Click += (_, _) => _tab.SelectedTab = p;
                _hangThe.Controls.Add(n);
            }
            void DanhDau() { for (int i = 0; i < _hangThe.Controls.Count; i++) ((NutBo)_hangThe.Controls[i]).DangChon = i == _tab.SelectedIndex; }
            _tab.SelectedIndexChanged += (_, _) => DanhDau();
            DanhDau();
        }

        private TabPage DungTrangMau()
        {
            var p = new TabPage("Mẫu & mô tả") { Padding = new Padding(2, 2, 2, 8), BackColor = KieuDang.Nen };
            var luoi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4 };
            luoi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 42));
            luoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            luoi.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            luoi.RowStyles.Add(new RowStyle(SizeType.Percent, 58));

            var nhomMau = new KhungThe("1. Chọn mẫu nhà (nhấp đúp để nạp)") { Dock = DockStyle.Fill };
            _dsMau.Font = KieuDang.Phong(9.5f);
            _dsMau.Columns.Add("Mã", 150); _dsMau.Columns.Add("Tên", 300); _dsMau.Columns.Add("Mô tả", 600);
            foreach (var g in PhuongAn.ThuVien.Mau.GroupBy(m => m.Nhom))
            {
                var nhom = new ListViewGroup(g.Key, g.Key);
                _dsMau.Groups.Add(nhom);
                foreach (var m in g) _dsMau.Items.Add(new ListViewItem(new[] { m.Ma, m.Ten, m.MoTa }, nhom) { Tag = m.Ma });
            }
            if (_dsMau.Items.Count > 0) _dsMau.Items[0].Selected = true;
            KieuDang.Bang(_dsMau);
            _dsMau.DoubleClick += (_, _) => NapMau();
            var nutMau = new NutBo("Nạp mẫu đã chọn");
            var hangMau = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 40, WrapContents = false, Padding = new Padding(0, 5, 0, 0) };
            hangMau.Controls.Add(nutMau);
            nutMau.Click += (_, _) => NapMau();
            nhomMau.Controls.Add(_dsMau);
            nhomMau.Controls.Add(hangMau);

            var nhanMoTa = new Label
            {
                Text = "2. Hoặc viết mô tả bằng chữ (có dấu hay không dấu), ví dụ: xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi; hoặc: nhà văn phòng 4 tầng 16x42m",
                Dock = DockStyle.Fill, Font = KieuDang.Phong(9.5f, true), Margin = new Padding(3, 10, 3, 3),
            };
            nhanMoTa.Height = nhanMoTa.Font.Height * 2 + 6;
            var hangMoTa = new Panel { Dock = DockStyle.Fill, Height = 126 };
            var nutMoTa = new NutBo("Đọc mô tả → điền các ô");
            nutMoTa.Click += (_, _) => ApMoTa();
            var duoi = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 42, WrapContents = false };
            duoi.Controls.Add(nutMoTa); duoi.Controls.Add(_tuMau);
            _tuMau.Margin = new Padding(10, 10, 3, 3);
            duoi.Padding = new Padding(0, 5, 0, 0);
            hangMoTa.Controls.Add(KieuDang.BocKhoi(_moTa, 5)); hangMoTa.Controls.Add(duoi);
            _moTa.Text = "xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục 10T văn phòng 2 tầng đầu hồi";

            var nhomKq = new KhungThe("Kết quả đọc (ô ← đoạn chữ gốc; nguồn của từng ô). Sau đó sửa tiếp ở các trang bên cạnh.") { Dock = DockStyle.Fill };
            nhomKq.Controls.Add(KieuDang.BocKhoi(_ketQuaMoTa, 5));

            luoi.Controls.Add(nhomMau, 0, 0);
            luoi.Controls.Add(nhanMoTa, 0, 1);
            luoi.Controls.Add(hangMoTa, 0, 2);
            luoi.Controls.Add(nhomKq, 0, 3);
            p.Controls.Add(luoi);
            return p;
        }

        private readonly ComboBox _kho = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 70 };
        private readonly TextBox _tepChuan = new() { Width = 150 };
        private readonly TextBox _tepCua = new() { Width = 140 };

        private FlowLayoutPanel DungKhungTuyChon()
        {
            var k = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 76, Padding = new Padding(0, 6, 0, 2), BackColor = KieuDang.Nen, WrapContents = true };
            CheckBox O(string chu, bool gt, Action<bool> dat, string tip)
            {
                var c = new ODau { Text = chu, Checked = gt, Font = KieuDang.Phong(9.5f), Margin = new Padding(3, 9, 12, 3) };
                c.CheckedChanged += (_, _) => dat(c.Checked);
                _tip.SetToolTip(c, tip);
                k.Controls.Add(c);
                return c;
            }
            T An<T>(T c) where T : Control { _chiDayDu.Add(c); return c; } // chỉ hiện ở chế độ đầy đủ
            k.Controls.Add(new Label { Text = "Vẽ:", AutoSize = true, Font = KieuDang.Phong(9.5f, true), Margin = new Padding(3, 10, 3, 3) });
            O("Bộ kiến trúc", TuyChon.BoKienTruc, v => TuyChon.BoKienTruc = v, "Bìa, danh mục, ghi chú chung, mặt bằng, mặt đứng, mặt cắt, chi tiết thang, thống kê cửa (KT-01…)");
            O("Bộ kết cấu", TuyChon.BoKetCau, v => TuyChon.BoKetCau = v, "MB móng, chi tiết móng, định vị cột, khung ngang, kết cấu mái, giằng, liên kết, thép BTCT (KC-01…)");
            An(O("Thiết kế tiết diện trước (TCVN 5575/5574)", TuyChon.ThietKeTietDien, v => TuyChon.ThietKeTietDien = v, "Bộ kết cấu vẽ theo tiết diện đã tính (như lệnh hosokc). Tắt: tiết diện sơ bộ, nhanh hơn."));
            k.Controls.Add(An(new Label { Text = "Khổ giấy:", AutoSize = true, Margin = new Padding(8, 10, 3, 3) }));
            foreach (var kg in _chuan.KhoGiay.Keys) _kho.Items.Add(kg);
            _kho.SelectedItem = _kho.Items.Contains(TuyChon.KhoGiay) ? TuyChon.KhoGiay : _kho.Items.Count > 0 ? _kho.Items[0] : null;
            _kho.SelectedIndexChanged += (_, _) => TuyChon.KhoGiay = (string)_kho.SelectedItem!;
            k.Controls.Add(An(KieuDang.Boc(_kho)));
            An(O("Mỗi tờ một layout", TuyChon.TaoLayout, v => TuyChon.TaoLayout = v, "Mỗi tờ một layout khổ giấy thật, khung tên ở paper space, viewport đúng tỷ lệ. Tắt: chỉ vẽ hình vào model space."));
            const string tipSongNgu = "Chữ tiếng Việt ở trên, bản dịch ở dòng dưới, nằm trên layer riêng (DICH-TRUNG, DICH-ANH, DICH-HAN) nên tắt mở được.";
            k.Controls.Add(new Label { Text = "Ngôn ngữ:", AutoSize = true, Margin = new Padding(8, 10, 3, 3) });
            var ngonNgu = ChonNgonNgu.Tao(TuyChon.SongNgu, n => TuyChon.SongNgu = n);
            _tip.SetToolTip(ngonNgu, tipSongNgu);
            k.Controls.Add(KieuDang.Boc(ngonNgu));
            O("In đen trắng", TuyChon.InDenTrang, v => TuyChon.InDenTrang = v, "Bật khi cần bản đen trắng để nộp hồ sơ. Tắt: in và xuất PDF có màu theo layer, màu nhạt được đậm lại cho rõ trên giấy trắng.");
            if (CheDoAutoCad)
            {
                An(O("Giữ layer / kiểu chữ / kiểu dim / block có sẵn", TuyChon.GiuDinhNghiaCoSan, v => TuyChon.GiuDinhNghiaCoSan = v,
                    "Bản vẽ đang mở tạo từ mẫu DWT của công ty: định nghĩa trùng tên trong bản vẽ được giữ nguyên, phần mềm chỉ thêm cái còn thiếu."));
                An(O("Ghi đè layout trùng tên", TuyChon.GhiDeLayout, v => TuyChon.GhiDeLayout = v, "Tắt: layout mới thêm hậu tố (2) nếu đã có layout cùng tên."));
            }
            k.SetFlowBreak(k.Controls[k.Controls.Count - 1], true);
            k.Controls.Add(An(new Label { Text = "Chuẩn trình bày công ty (.json):", AutoSize = true, Margin = new Padding(3, 10, 3, 3) }));
            _tepChuan.Text = TuyChon.TepChuanBanVe ?? "";
            _tip.SetToolTip(_tepChuan, "Layer, kiểu nét, kiểu chữ, kiểu kích thước, khung tên. Để trống = chuẩn mặc định của phần mềm.");
            k.Controls.Add(An(KieuDang.Boc(_tepChuan)));
            void NutChon(TextBox o)
            {
                var chon = new NutBo("…");
                chon.Click += (_, _) =>
                {
                    using var d = new OpenFileDialog { Filter = "Tệp cấu hình (*.json)|*.json|Mọi tệp|*.*" };
                    if (d.ShowDialog(this) == DialogResult.OK) o.Text = d.FileName;
                };
                k.Controls.Add(An(chon));
            }
            NutChon(_tepChuan);
            k.Controls.Add(An(new Label { Text = "Thư viện block cửa (.json):", AutoSize = true, Margin = new Padding(8, 10, 3, 3) }));
            _tepCua.Text = TuyChon.TepThuVienCua ?? "";
            _tip.SetToolTip(_tepCua, "Thư viện block cửa của công ty (thu_vien_cua.json trỏ tới tệp DWG / DXF chứa block). Để trống = block mặc định.");
            k.Controls.Add(An(KieuDang.Boc(_tepCua)));
            NutChon(_tepCua);
            k.Controls.Add(An(new Label { Text = "Bảng giá (.csv):", AutoSize = true, Margin = new Padding(8, 10, 3, 3) }));
            _tepBangGia.Text = TuyChon.TepBangGia ?? "";
            _tip.SetToolTip(_tepBangGia, "Bảng giá vật liệu cho nút Xuất khối lượng (bang_gia_chung.csv của lệnh 'nhaxuong gia'). Để trống = tìm du_lieu\\gia\\bang_gia_chung.csv; không có thì vật liệu lấy GIÁ MẪU nhúng sẵn (ô tô vàng trong Excel, không phải công bố giá, sửa được).");
            _tepBangGia.TextChanged += (_, _) => TuyChon.TepBangGia = string.IsNullOrWhiteSpace(_tepBangGia.Text) ? null : _tepBangGia.Text.Trim();
            k.Controls.Add(An(KieuDang.Boc(_tepBangGia)));
            var chonGia = new NutBo("…");
            chonGia.Click += (_, _) =>
            {
                using var d = new OpenFileDialog { Filter = "Bảng giá (*.csv)|*.csv|Mọi tệp|*.*" };
                if (d.ShowDialog(this) == DialogResult.OK) _tepBangGia.Text = d.FileName;
            };
            k.Controls.Add(An(chonGia));
            var dem = new Label { AutoSize = true, Width = 40 };
            k.Controls.Add(An(dem));
            _nutVe.Click += (_, _) => Ve();
            var dong = new NutBo("Đóng");
            dong.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
            k.Controls.Add(_nutVe);
            k.Controls.Add(DungNutSketchUp());
            k.Controls.Add(DungNutEtabs());
            k.Controls.Add(DungNutRevit());
            k.Controls.Add(DungNutDuToan());
            k.Controls.Add(DungNutTienDo());
            k.Controls.Add(DungNutThuyetMinh());
            k.Controls.Add(DungNutVideo());
            k.Controls.Add(DungNutNhapCad());
            k.Controls.Add(DungNutDiaChat());
            k.Controls.Add(dong);
            k.Controls.Add(DungNutCheDo());
            CancelButton = dong;
            return k;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.Control && e.KeyCode == Keys.S) { LuuTep(false); e.Handled = true; }
            else if (e.Control && e.KeyCode == Keys.O) { MoTep(); e.Handled = true; }
            else if (e.KeyCode == Keys.F5) { ValidateChildren(); KiemTraVaXemTruoc(); e.Handled = true; }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (DialogResult != DialogResult.OK && PhuongAn.DaSua && !HoiLuu()) e.Cancel = true;
            else if (!DungQuayVideoDeDong()) e.Cancel = true;
        }

        // ---------------- Trang thông số ----------------

        private void DungLaiTatCa()
        {
            foreach (var p in _trang.Keys) _canDung.Add(p);
            _dung.OTheoDuongDan.Clear();
            if (_cheDoGon) DungTrangGon();
            else if (_tab.SelectedTab != null && _canDung.Contains(_tab.SelectedTab)) DungTrang(_tab.SelectedTab);
            PhuongAn.ThuNapPhanTuDien();
            CapNhatTrangThai();
        }

        private void DungTrang(TabPage p)
        {
            int cuon = p.Controls.Count > 0 && p.Controls[0] is ScrollableControl sc ? -sc.AutoScrollPosition.Y : 0;
            p.SuspendLayout();
            foreach (Control c in p.Controls) c.Dispose();
            p.Controls.Clear();
            var noiDung = _dung.DungTrang(_trang[p]);
            p.Controls.Add(noiDung);
            p.ResumeLayout();
            if (noiDung is ScrollableControl s2 && cuon > 0) s2.AutoScrollPosition = new Point(0, cuon);
            _canDung.Remove(p);
            ToLoiTrenO();
        }

        // ---------------- Mẫu, mô tả ----------------

        private void NapMau()
        {
            if (_dsMau.SelectedItems.Count == 0) return;
            var ma = (string)_dsMau.SelectedItems[0].Tag;
            if (PhuongAn.DaSua && MessageBox.Show(this, $"Nạp mẫu {ma} sẽ thay toàn bộ thông số đang nhập. Tiếp tục?", Text, MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK) return;
            var kq = PhuongAn.NapMau(ma);
            _ketQuaMoTa.Text = $"ĐÃ NẠP MẪU {ma}\r\n" + kq.InRa().Replace("\n", "\r\n");
            DungLaiTatCa();
        }

        private void ApMoTa()
        {
            string? ma = _tuMau.Checked && _dsMau.SelectedItems.Count > 0 ? (string)_dsMau.SelectedItems[0].Tag : null;
            try
            {
                var kq = PhuongAn.ApMoTa(_moTa.Text, ma);
                _ketQuaMoTa.Text = (ma != null ? $"BẮT ĐẦU TỪ MẪU {ma}\r\n" : "") + kq.InRa().Replace("\n", "\r\n");
                DungLaiTatCa();
            }
            catch (ArgumentException ex) { MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        // ---------------- Tệp phương án ----------------

        private const string LocTep = "Phương án nhà xưởng (*.json)|*.json|Mọi tệp|*.*";

        private void MoTep()
        {
            if (!HoiLuu()) return;
            using var d = new OpenFileDialog { Filter = LocTep };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            var tb = PhuongAn.Mo(d.FileName);
            if (tb.CoLoi) MessageBox.Show(this, "Không mở được tệp:\n" + string.Join("\n", tb.Select(t => t.ToString())), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            DungLaiTatCa();
        }

        public bool LuuTep(bool hoiTen)
        {
            ValidateChildren();
            string? tep = PhuongAn.DuongDanTep;
            if (hoiTen || tep == null)
            {
                using var d = new SaveFileDialog { Filter = LocTep, FileName = tep != null ? Path.GetFileName(tep) : (PhuongAn.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "phuong_an") + ".json" };
                if (d.ShowDialog(this) != DialogResult.OK) return false;
                tep = d.FileName;
            }
            PhuongAn.Luu(tep!);
            return true;
        }

        /// <summary>Hỏi lưu nếu có thay đổi. Trả false nếu người dùng huỷ.</summary>
        private bool HoiLuu()
        {
            if (!PhuongAn.DaSua) return true;
            var r = MessageBox.Show(this, "Phương án có thay đổi chưa lưu. Lưu lại?", Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            return r == DialogResult.No || (r == DialogResult.Yes && LuuTep(false));
        }

        /// <summary>Tên mặc định tự đổi theo kích thước nhà: ghi lại vào ô Tên đang hiện, tránh rời ô thì tên cũ bị ghi ngược.</summary>
        private void CapNhatOTen()
        {
            if (_dung.OTheoDuongDan.TryGetValue("thongTin.ten", out var o) && o is TextBox { IsDisposed: false } tb && tb.Text != PhuongAn.CongTrinh.ThongTin.Ten)
                tb.Text = PhuongAn.CongTrinh.ThongTin.Ten;
        }

        private void CapNhatTrangThai()
        {
            string tep = PhuongAn.DuongDanTep != null ? Path.GetFileName(PhuongAn.DuongDanTep) : "(phương án chưa lưu)";
            _nutQuayLai.Enabled = PhuongAn.CoQuayLai; _nutLamLai.Enabled = PhuongAn.CoLamLai;
            _trangThai.Text = $"{tep}{(PhuongAn.DaSua ? "  •  có thay đổi chưa lưu" : "")}" + (PhuongAn.MauDangChon != null ? $"  •  mẫu gốc: {PhuongAn.MauDangChon.Ma}" : "");
        }

        // ---------------- Kiểm tra, xem trước ----------------

        public void KiemTraVaXemTruoc()
        {
            var dongHo = System.Diagnostics.Stopwatch.StartNew();
            var tbCua = new DanhSachThongBao();
            BlockCua.DienKichThuoc(PhuongAn.CongTrinh, tbCua);
            if (_cheDoGon) _dung.CapNhatCauTruc();
            KetQuaKiemTra = PhuongAn.KiemTra();
            KetQuaKiemTra.ThongBao.AddRange(tbCua);
            _thongBao.BeginUpdate();
            _thongBao.Items.Clear();
            foreach (var t in KetQuaKiemTra.ThongBao.OrderByDescending(t => t.MucDo))
            {
                if (_cheDoGon && t.MucDo == MucDo.ThongTin) continue; // giao diện gọn chỉ nêu lỗi và cảnh báo
                var it = new ListViewItem(new[] { t.MucDo switch { MucDo.Loi => "LỖI", MucDo.CanhBao => "Cảnh báo", _ => "Thông tin" }, t.DuongDan, t.NoiDung }) { Tag = t.DuongDan };
                it.ForeColor = t.MucDo == MucDo.Loi ? KieuDang.Loi : t.MucDo == MucDo.CanhBao ? KieuDang.Nhac : KieuDang.ChuPhu;
                _thongBao.Items.Add(it);
            }
            _thongBao.EndUpdate();
            if (KetQuaKiemTra.ThanhCong)
            {
                _tomTat.Text = "✔ Mô hình dựng được: " + PhuongAnNhap.TomTat(KetQuaKiemTra.MoHinh!);
                _tomTat.ForeColor = KieuDang.Tot;
                string? chon = _chonHinh.SelectedItem as string;
                _dangNapHinh = true; // đổi danh sách không tự vẽ, vẽ một lần ở cuối
                _chonHinh.BeginUpdate();
                _chonHinh.Items.Clear();
                foreach (var h in XemTruoc.CacHinh(KetQuaKiemTra.MoHinh!)) _chonHinh.Items.Add(h);
                _chonHinh.EndUpdate();
                _chonHinh.SelectedItem = chon != null && _chonHinh.Items.Contains(chon) ? chon
                    : chon != null && XemTruoc.LaTongHop(chon) || _cheDoGon ? _chonHinh.Items[0] : XemTruoc.HinhKienTruc;
                _dangNapHinh = false;
                VeXemTruoc();
            }
            else
            {
                int n = KetQuaKiemTra.ThongBao.Count(t => t.MucDo == MucDo.Loi);
                _tomTat.Text = $"✖ Dữ liệu có {n} lỗi – nhấp đúp vào dòng lỗi bên dưới để tới ô cần sửa.";
                _tomTat.ForeColor = KieuDang.Loi;
                _xem.ThongDiep = "Chưa vẽ được: dữ liệu nhập còn lỗi.";
                // Trang gọn vẽ theo từng phím gõ: số đang gõ dở thì giữ hình cũ, dòng đỏ bên dưới báo lỗi.
                if (!_cheDoGon) _xem.Hien(null, _chuan);
            }
            _nutVe.Enabled = KetQuaKiemTra.ThanhCong;
            CapNhatGon();
            ToLoiTrenO();
            PhuongAn.ThuNapPhanTuDien();
            _tinhMat = dongHo.ElapsedMilliseconds;
        }

        private void VeXemTruoc()
        {
            if (KetQuaKiemTra?.ThanhCong != true || _chonHinh.SelectedItem is not string ten) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                _toMatBang = null;
                if (XemTruoc.LaTongHop(ten))
                {
                    var cac = XemTruoc.TaoTongHop(KetQuaKiemTra.MoHinh!, _chuan, ten);
                    _toMatBang = cac[0];
                    _xem.HienTongHop(cac, _chuan, ten == _hinhDangXem);
                }
                else _xem.Hien(_toMatBang = XemTruoc.Tao(KetQuaKiemTra.MoHinh!, _chuan, ten, TuyChon.KhoGiay), _chuan);
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                _xem.ThongDiep = "Không dựng được hình: " + ex.Message;
                _xem.Hien(null, _chuan);
            }
            finally { Cursor = Cursors.Default; }
            GanKeoCua(ten);
            _hinhDangXem = ten;
        }
        private string? _hinhDangXem;
        /// <summary>Tờ mặt bằng đang hiện, để biết ký hiệu mặt cắt nằm ở đâu.</summary>
        private ToBanVe? _toMatBang;
        private bool _dangNapHinh;

        private readonly Dictionary<Control, Color> _mauGoc = new();

        /// <summary>Tô ô lỗi: biểu tượng lỗi (ErrorProvider) + nền hồng, để thấy rõ cả khi biểu tượng bị khuất.</summary>
        private void ToLoiTrenO()
        {
            foreach (var kv in _mauGoc.ToList())
            {
                if (!kv.Key.IsDisposed) kv.Key.BackColor = kv.Value;
                _mauGoc.Remove(kv.Key);
            }
            foreach (var o in _dung.OTheoDuongDan.Values) _loi.SetError(o, "");
            if (KetQuaKiemTra == null) return;
            foreach (var t in KetQuaKiemTra.ThongBao.Where(t => t.MucDo == MucDo.Loi))
                if (TimO(t.DuongDan) is Control o)
                {
                    _loi.SetError(o, t.NoiDung);
                    if (o is TextBox or ComboBox)
                    {
                        if (!_mauGoc.ContainsKey(o)) _mauGoc[o] = o.BackColor;
                        o.BackColor = Color.FromArgb(255, 222, 222);
                    }
                }
        }

        private Control? TimO(string duongDan)
        {
            // khoiNha.nhip[1] → ô khoiNha.nhip; cauTruc[0].caoDoDinhRay → ô của mục đang hiện, hoặc khung danh sách.
            string d = duongDan;
            // Trang gọn không có ô danh sách nhịp / bước: lỗi của chúng chỉ về ô chiều rộng / bước cột.
            if (_cheDoGon && d.StartsWith("khoiNha.nhip[", StringComparison.Ordinal)) d = KichThuocCoBan.Rong;
            else if (_cheDoGon && d.StartsWith("khoiNha.buocCot", StringComparison.Ordinal)) d = KichThuocCoBan.BuocCot;
            while (d.Length > 0)
            {
                if (_dung.OTheoDuongDan.TryGetValue(d, out var o)) return o;
                int cat = Math.Max(d.LastIndexOf('.'), d.LastIndexOf('['));
                if (cat <= 0) break;
                d = d.Substring(0, cat);
            }
            return null;
        }

        private void DenOLoi()
        {
            if (_thongBao.SelectedItems.Count == 0 || _thongBao.SelectedItems[0].Tag is not string duong || duong == "") return;
            if (_cheDoGon)
            {
                if (TimO(duong) is Control og) { og.Focus(); return; }
                DatCheDoGon(false); // ô cần sửa không có trên trang gọn
                KiemTraVaXemTruoc();
            }
            string goc = duong.Split('.', '[')[0];
            // Chọn mục trong danh sách (cauTruc[1] → mục 2) trước khi dựng trang.
            var m = System.Text.RegularExpressions.Regex.Match(duong, @"^(.*?)\[(\d+)\]");
            if (m.Success) TrinhDungO.ChonNho[m.Groups[1].Value] = int.Parse(m.Groups[2].Value);
            foreach (var kv in _trang)
                if (kv.Value.Nhom.Any(n => n.DuongDan == goc && (n.ChiGom == null || n.ChiGom.Contains(duong.Split('.', '[').Skip(1).FirstOrDefault() ?? "")) && (n.BoQua == null || !n.BoQua.Contains(duong.Split('.', '[').Skip(1).FirstOrDefault() ?? ""))))
                {
                    _canDung.Add(kv.Key);
                    _tab.SelectedTab = kv.Key;
                    DungTrang(kv.Key);
                    if (TimO(duong) is Control o) { kv.Key.Controls[0].Focus(); o.Focus(); if (kv.Key.Controls[0] is ScrollableControl sc) sc.ScrollControlIntoView(o); }
                    break;
                }
        }

        // ---------------- Vẽ ----------------

        private void Ve()
        {
            ValidateChildren();
            TuyChon.TepChuanBanVe = string.IsNullOrWhiteSpace(_tepChuan.Text) ? null : _tepChuan.Text.Trim();
            TuyChon.TepThuVienCua = string.IsNullOrWhiteSpace(_tepCua.Text) ? null : _tepCua.Text.Trim();
            if (TuyChon.TepThuVienCua != null && !File.Exists(TuyChon.TepThuVienCua)) { MessageBox.Show(this, "Không thấy tệp thư viện block cửa: " + TuyChon.TepThuVienCua, Text); return; }
            KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) { MessageBox.Show(this, "Dữ liệu còn lỗi, hãy sửa trước khi vẽ.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (!TuyChon.BoKienTruc && !TuyChon.BoKetCau) { MessageBox.Show(this, "Chọn ít nhất một bộ bản vẽ (kiến trúc / kết cấu).", Text); return; }
            if (TuyChon.TepChuanBanVe != null && !File.Exists(TuyChon.TepChuanBanVe)) { MessageBox.Show(this, "Không thấy tệp chuẩn trình bày: " + TuyChon.TepChuanBanVe, Text); return; }
            DialogResult = DialogResult.OK;
            Close();
        }

        /// <summary>Chọn trang theo chỉ số (dùng khi chụp ảnh demo).</summary>
        public void ChonTrang(int i) { if (i >= 0 && i < _tab.TabPages.Count) _tab.SelectedIndex = i; }
        public void ChonHinhXemTruoc(string ten) { if (_chonHinh.Items.Contains(ten)) _chonHinh.SelectedItem = ten; }
        public void GhiMoTa(string moTa, bool tuMau) { _moTa.Text = moTa; _tuMau.Checked = tuMau; ApMoTa(); }
    }
}
