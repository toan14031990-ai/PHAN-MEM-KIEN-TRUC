using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CapPhep.Core.BaoCao;
using CapPhep.Core.CauHinh;
using CapPhep.Core.ChinhTa;
using CapPhep.Core.DocTep;
using CapPhep.Core.MoHinh;
using CapPhep.Core.QuyTac;
using CapPhep.TepTin;

namespace CapPhep.UngDung
{
    /// <summary>
    /// Cửa sổ chính: 3 trang
    ///  1. Giấy chứng nhận: mở tệp GCN (PDF scan thì OCR), sửa thông tin dự án.
    ///  2. Công trình: bảng công trình + gian phòng của công trình đang chọn.
    ///  3. Kết quả: hạng cháy nổ, cấp công trình, nhóm dự án, loại báo cáo, thẩm định, giấy phép, PCCC, danh mục hồ sơ.
    /// </summary>
    internal sealed class FormChinh : Form
    {
        private static readonly CultureInfo Vi = CultureInfo.GetCultureInfo("vi-VN");
        private readonly CauHinhCapPhep _ch;
        private HoSoDuAn _hs = new HoSoDuAn();
        private KetQuaPhanLoai? _kq;
        private string? _tepHoSo;

        // Trang GCN
        private readonly RichTextBox _txtChu = new RichTextBox { ScrollBars = RichTextBoxScrollBars.Both, WordWrap = false, Dock = DockStyle.Fill, Font = new Font("Consolas", 9.5f), DetectUrls = false, HideSelection = false };
        private readonly ToolTip _goiY = new ToolTip { AutoPopDelay = 15000 };
        private static readonly Color MauNghiNgo = Color.FromArgb(255, 242, 204);
        private readonly TextBox _txtMa = new TextBox(), _txtTen = new TextBox(), _txtNhaDauTu = new TextBox(), _txtDiaDiem = new TextBox(), _txtTenKhu = new TextBox();
        private readonly TextBox _txtMsdn = new TextBox(), _txtDiaChi = new TextBox(), _txtDaiDien = new TextBox(), _txtChucVu = new TextBox(), _txtDienThoai = new TextBox();
        private readonly TextBox _txtNgayGcn = new TextBox();
        private readonly TextBox _txtCoQuanGcn = new TextBox(), _txtTienDo = new TextBox(), _txtThoiHan = new TextBox(), _txtTuVan = new TextBox();
        private readonly TextBox _txtDienTichDat = new TextBox(), _txtVon = new TextBox(), _txtChiPhiDat = new TextBox(), _txtTongMuc = new TextBox(), _txtNganhChinh = new TextBox(), _txtSoSan = new TextBox();
        private readonly ComboBox _cboKhuVuc = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cboHinhThuc = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cboCongViec = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckBox _chkQuocHoi = new CheckBox { Text = "Quốc hội / Thủ tướng chấp thuận chủ trương đầu tư", AutoSize = true };
        private readonly CheckBox _chkHaTangKcn = new CheckBox { Text = "Dự án hạ tầng khu công nghiệp, khu chế xuất", AutoSize = true };
        private readonly CheckBox _chkDocHai = new CheckBox { Text = "Sản xuất chất độc hại, chất nổ", AutoSize = true };
        private readonly CheckBox _chkDacBiet = new CheckBox { Text = "Công trình bí mật nhà nước, khẩn cấp, tạm, đất quốc phòng an ninh (miễn phép điểm a)", AutoSize = true };
        private readonly CheckBox _chkThueXuong = new CheckBox { Text = "Thuê nhà xưởng có sẵn", AutoSize = true };
        private readonly DataGridView _luoiMucTieu = TaoLuoi();

        // Trang công trình
        private readonly DataGridView _luoiCongTrinh = TaoLuoi();
        private readonly DataGridView _luoiGianPhong = TaoLuoi();
        private readonly Label _lblGianPhong = new Label { Dock = DockStyle.Top, Height = 22, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        private BindingList<CongTrinh> _dsCongTrinh = new BindingList<CongTrinh>();
        private BindingList<MucTieu> _dsMucTieu = new BindingList<MucTieu>();

        // Trang kết quả
        private readonly TextBox _txtTomTat = new TextBox { Multiline = true, ReadOnly = true, Dock = DockStyle.Top, Height = 150, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), BackColor = Color.FromArgb(240, 246, 255), ScrollBars = ScrollBars.Vertical };
        private readonly DataGridView _luoiKetQua = TaoLuoi();
        /// <summary>Danh mục hồ sơ từng bộ (STT | Tên hồ sơ | Phiên bản | Ghi chú) theo mẫu anh Toản.</summary>
        private readonly DataGridView _luoiHoSo = new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false,
            BackgroundColor = SystemColors.Window, AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize, Font = new Font("Segoe UI", 9f),
        };

        // Khung xem trước văn bản dưới bảng danh mục (bấm dòng nào xem văn bản đó).
        private readonly RichTextBox _xemVanBan = new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, BackColor = Color.White, BorderStyle = BorderStyle.None, DetectUrls = false };
        private readonly Label _lblXemVanBan = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true,
            Text = "XEM TRƯỚC: bấm vào một dòng trong danh mục ở trên" };
        private readonly Label _lblDanhMuc = new Label { Dock = DockStyle.Top, Height = 40, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), Padding = new Padding(4, 2, 4, 2), Text = "DANH MỤC HỒ SƠ CẦN CHUẨN BỊ" };
        private KetQuaXuatBoHoSo? _boTam;      // bộ hồ sơ lập tạm để xem trước; null khi số liệu đã đổi
        private string? _tepDangXem;

        private readonly TabControl _tab = new TabControl { Dock = DockStyle.Fill };
        private readonly LinkLabel _lblThieu = new LinkLabel
        {
            Dock = DockStyle.Top, Height = 46, Visible = false, Padding = new Padding(8, 6, 8, 6),
            BackColor = Color.FromArgb(255, 235, 156), Font = new Font("Segoe UI", 10f, FontStyle.Bold),
            Text = "CHƯA NHẬP CÔNG TRÌNH → bấm vào đây sang trang 2 nhập nhà xưởng, kho, văn phòng… (loại, số tầng, chiều cao, diện tích sàn, nhịp) " +
                   "để ra cấp công trình, hạng nguy hiểm cháy nổ và diện thẩm định PCCC. Kết quả dưới đây mới dựa trên Giấy chứng nhận.",
        };
        private bool _dangPhanLoai;
        // Ô đang giữ số liệu mẫu (tô cam): công trình → tên thuộc tính. Người dùng sửa ô nào thì ô đó hết tô.
        private readonly Dictionary<CongTrinh, HashSet<string>> _oMau = new Dictionary<CongTrinh, HashSet<string>>();
        private static readonly Color MauOMau = Color.FromArgb(255, 199, 128);
        /// <summary>Gian phòng do phần mềm gợi ý (tô cam đến khi sửa) và ghi chú căn cứ của từng gian.</summary>
        private readonly HashSet<GianPhong> _gpMau = new HashSet<GianPhong>();
        private readonly Dictionary<GianPhong, string> _gpGhiChu = new Dictionary<GianPhong, string>();
        private const string DuoiGoiY = " (gợi ý)", DuoiTinh = " (tính từ gian phòng)";
        private readonly ToolStripStatusLabel _trangThai = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft };

        public FormChinh(string? tepMo)
        {
            _ch = CauHinhCapPhep.Doc(Path.Combine(AppContext.BaseDirectory, "CauHinh"));
            var th = ThuongHieu.Doc();
            Text = th.Ten + (th.LienHe != "" ? " – " + th.LienHe : "") + "   |   NĐ 217/2026, Luật XD 135/2025, TT 34/2026, NĐ 105/2025";
            Font = new Font("Segoe UI", 9.5f);
            Size = new Size(1350, 860);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            Controls.Add(_tab);
            Controls.Add(TaoThanhCongCu());
            Controls.Add(TaoBangTen(th));
            var tt = new StatusStrip();
            tt.Items.Add(_trangThai);
            Controls.Add(tt);

            _tab.TabPages.Add(TaoTrangGcn());
            _tab.TabPages.Add(TaoTrangCongTrinh());
            _tab.TabPages.Add(TaoTrangKetQua());
            // Sang trang Kết quả là tự phân loại lại theo số liệu đang nhập (không cần nhớ bấm F5).
            _tab.Selected += (s, e) => { if (_tab.SelectedIndex == 2 && !_dangPhanLoai) PhanLoai(); };
            _lblThieu.LinkClicked += (s, e) => _tab.SelectedIndex = 1;

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F5) { PhanLoai(); e.Handled = true; }
                else if (e.Control && e.KeyCode == Keys.S) { LuuHoSo(nhanh: true); e.Handled = true; e.SuppressKeyPress = true; }
                else if (e.Control && e.KeyCode == Keys.O) { MoHopThoai(); e.Handled = true; e.SuppressKeyPress = true; }
            };
            // Kéo thả GCN (PDF, Word, ảnh) hoặc hồ sơ .json vào cửa sổ là mở luôn.
            AllowDrop = true;
            DragEnter += (s, e) => { if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true) e.Effect = DragDropEffects.Copy; };
            DragDrop += async (s, e) => { if (e.Data?.GetData(DataFormats.FileDrop) is string[] tep && tep.Length > 0) await MoTepAsync(tep[0]); };
            NapHoSo(new HoSoDuAn());
            _trangThai.Text = "Sẵn sàng. Mở Giấy chứng nhận đăng ký đầu tư (PDF, Word, ảnh) hoặc hồ sơ đã lưu (.json). Nhận dạng chữ: " + NhanDangChu.MoTa + ".";
            if (tepMo != null) Shown += async (s, e) => await MoTepAsync(tepMo);
            FormClosing += (s, e) => { try { LayHoSo(); } catch (Exception) { } TuLuu(); };
        }

        // ================================================================ dựng giao diện
        /// <summary>Dải tên phần mềm trên cùng (chữ to, màu nổi); tên và liên hệ đọc từ thuong_hieu.json cạnh CapPhep.exe.</summary>
        private static Control TaoBangTen(ThuongHieu th)
        {
            var p = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(31, 78, 121), Padding = new Padding(12, 0, 12, 0) };
            var ten = new Label { Text = th.Ten.ToUpper(Vi), AutoSize = true, Dock = DockStyle.Left, Font = new Font("Segoe UI", 16f, FontStyle.Bold), ForeColor = Color.FromArgb(255, 192, 0), TextAlign = ContentAlignment.MiddleLeft };
            var lh = new Label { Text = th.LienHe, AutoSize = true, Dock = DockStyle.Right, Font = new Font("Segoe UI", 12f, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleRight };
            ten.AutoSize = false; ten.Width = 700; lh.AutoSize = false; lh.Width = 520;
            p.Controls.Add(ten);
            p.Controls.Add(lh);
            return p;
        }

        /// <summary>Đặt vạch chia theo tỉ lệ sau khi cửa sổ đã có kích thước (đặt sớm WinForms báo lỗi vì SplitContainer còn 150×100).</summary>
        private void DatVachChia(SplitContainer tach, double tiLe)
        {
            void Dat()
            {
                int tong = tach.Orientation == Orientation.Vertical ? tach.Width : tach.Height;
                int d = (int)(tong * tiLe);
                if (d > tach.Panel1MinSize && d < tong - tach.Panel2MinSize) tach.SplitterDistance = d;
            }
            Load += (s, e) => Dat();
            tach.VisibleChanged += (s, e) => { if (tach.Visible && tach.Tag == null) { tach.Tag = 1; Dat(); } };
        }

        private static DataGridView TaoLuoi() => new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AllowUserToAddRows = true,
            AllowUserToDeleteRows = true,
            RowHeadersWidth = 28,
            BackgroundColor = SystemColors.Window,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
            EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2,
        };

        private ToolStrip TaoThanhCongCu()
        {
            var ts = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, Padding = new Padding(4), ImageScalingSize = new Size(16, 16) };
            ToolStripButton Nut(string t, EventHandler h) { var b = new ToolStripButton(t) { DisplayStyle = ToolStripItemDisplayStyle.Text }; b.Click += h; ts.Items.Add(b); return b; }
            Nut("Mở GCN / hồ sơ… (Ctrl+O)", (s, e) => MoHopThoai());
            var ganDay = new ToolStripDropDownButton("🕘 Gần đây") { DisplayStyle = ToolStripItemDisplayStyle.Text, ToolTipText = "Hồ sơ mở/lưu gần đây (kể cả bản tự lưu)" };
            ganDay.DropDownOpening += (s, e) =>
            {
                ganDay.DropDownItems.Clear();
                var ds = DocGanDay().Where(File.Exists).ToList();
                if (ds.Count == 0) ganDay.DropDownItems.Add(new ToolStripMenuItem("(chưa có)") { Enabled = false });
                foreach (var t in ds)
                {
                    var tu = t.StartsWith(ThuMucRieng, StringComparison.OrdinalIgnoreCase);
                    var mi = new ToolStripMenuItem(Path.GetFileNameWithoutExtension(t) + (tu ? "   (tự lưu)" : "") + "   –   " + File.GetLastWriteTime(t).ToString("dd/MM HH:mm")) { ToolTipText = t };
                    mi.Click += async (s2, e2) => await MoTepAsync(t);
                    ganDay.DropDownItems.Add(mi);
                }
            };
            ganDay.DropDownItems.Add("(chưa có)");
            ts.Items.Add(ganDay);
            Nut("Hồ sơ mới", (s, e) => { _tepHoSo = null; _txtChu.Clear(); NapHoSo(new HoSoDuAn()); });
            Nut("Lưu hồ sơ (Ctrl+S)", (s, e) => LuuHoSo(nhanh: true));
            ts.Items.Add(new ToolStripSeparator());
            Nut("👁 Xem trước bộ hồ sơ", (s, e) => XemTruocBoHoSo());
            var bo = Nut("📁 Xuất bộ hồ sơ Word…", (s, e) => XuatBoHoSoWord());
            bo.Font = new Font(bo.Font, FontStyle.Bold);
            bo.ToolTipText = "Theo kết quả phân loại, lập đủ đơn, tờ trình, khung báo cáo, thông báo khởi công, PC11 vào một thư mục. Chữ đỏ = phần mềm tự điền, nền vàng = còn thiếu.";
            ts.Items.Add(new ToolStripSeparator());
            var tg = new ToolStripDropDownButton("Trợ giúp") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            tg.DropDownItems.Add("Mở thư mục cấu hình ngưỡng (JSON)…", null, (s, e) => MoThuMucCauHinh());
            tg.DropDownItems.Add("Căn cứ pháp lý…", null, (s, e) => MessageBox.Show(this,
                "Nghị định 217/2026/NĐ-CP (dự án, thẩm định, giấy phép)\nLuật Xây dựng 135/2025/QH15\nThông tư 34/2026/TT-BXD (cấp công trình)\n" +
                "Luật Đầu tư công 58/2024/QH15 (nhóm dự án)\nNghị định 105/2025/NĐ-CP, Phụ lục III thay bởi NĐ 347/2026/NĐ-CP (thẩm định PCCC)\n" +
                "QCVN 06:2022/BXD sửa đổi 1:2023 (hạng nguy hiểm cháy nổ)\nQCVN 01:2021/BXD (mật độ xây dựng)\n\n" +
                "Kết quả là gợi ý để kỹ sư kiểm tra, không thay văn bản của cơ quan có thẩm quyền.", "Căn cứ pháp lý"));
            ts.Items.Add(tg);
            return ts;
        }

        private TabPage TaoTrangGcn()
        {
            var trang = new TabPage("1. Giấy chứng nhận đầu tư");
            var tach = new SplitContainer { Dock = DockStyle.Fill };
            DatVachChia(tach, 0.40);
            trang.Controls.Add(tach);

            var nutDoc = new Button { Text = "Đọc lại thông tin từ chữ bên dưới →", Dock = DockStyle.Top, Height = 32 };
            nutDoc.Click += (s, e) => DocTuChu(_txtChu.Text, giuCongTrinh: true);
            var ghiChu = new Label
            {
                Dock = DockStyle.Top, Height = 38, ForeColor = Color.DimGray,
                Text = "Chữ lấy từ tệp GCN (bản scan: nhận dạng tiếng Việt). Nền xanh: chữ đã tự sửa chính tả; chữ đỏ gạch chân: nghi ngờ, anh sửa tay rồi bấm Đọc lại.",
            };
            tach.Panel1.Controls.Add(_txtChu);
            tach.Panel1.Controls.Add(nutDoc);
            tach.Panel1.Controls.Add(ghiChu);

            var bang = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, AutoScroll = true, Padding = new Padding(6) };
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 230));
            bang.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            void Dong(string nhan, Control c, int cao = 0)
            {
                bang.RowCount++;
                bang.RowStyles.Add(cao > 0 ? new RowStyle(SizeType.Absolute, cao) : new RowStyle(SizeType.AutoSize));
                var l = new Label { Text = nhan, AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
                c.Dock = DockStyle.Fill;
                bang.Controls.Add(l);
                bang.Controls.Add(c);
            }
            void DongDon(Control c) { bang.RowCount++; bang.RowStyles.Add(new RowStyle(SizeType.AutoSize)); bang.Controls.Add(new Label()); bang.Controls.Add(c); }

            foreach (var k in (KhuVuc[])Enum.GetValues(typeof(KhuVuc))) _cboKhuVuc.Items.Add(new MucChon<KhuVuc>(k, PhanLoaiDuAn.TenKhuVuc(k)));
            foreach (var h in (HinhThucDauTu[])Enum.GetValues(typeof(HinhThucDauTu))) _cboHinhThuc.Items.Add(new MucChon<HinhThucDauTu>(h, PhanLoaiDuAn.TenHinhThuc(h)));
            foreach (var c in (LoaiCongViec[])Enum.GetValues(typeof(LoaiCongViec))) _cboCongViec.Items.Add(new MucChon<LoaiCongViec>(c, TenCongViec(c)));

            Dong("Mã số dự án", _txtMa);
            Dong("Tên dự án", _txtTen);
            Dong("Nhà đầu tư (chủ đầu tư)", _txtNhaDauTu);
            Dong("Mã số doanh nghiệp", _txtMsdn);
            Dong("Địa chỉ trụ sở", _txtDiaChi);
            Dong("Người đại diện", _txtDaiDien);
            Dong("Chức vụ người đại diện", _txtChucVu);
            Dong("Điện thoại", _txtDienThoai);
            Dong("Cơ quan cấp GCN", _txtCoQuanGcn);
            Dong("Ngày cấp GCN (lần đầu, thay đổi)", _txtNgayGcn);
            Dong("Địa điểm", _txtDiaDiem);
            Dong("Khu vực xây dựng", _cboKhuVuc);
            Dong("Tên khu / cụm công nghiệp", _txtTenKhu);
            _luoiMucTieu.Columns.Add(CotChu("NoiDung", "Mục tiêu (nội dung)", 360));
            _luoiMucTieu.Columns.Add(CotChu("MaVSIC", "Mã VSIC", 80));
            Dong("Mục tiêu dự án", _luoiMucTieu, 130);
            Dong("Mã ngành chính (nếu muốn chọn)", _txtNganhChinh);
            Dong("Diện tích lô đất của dự án (m²)", _txtDienTichDat);
            Dong("Tổng vốn đầu tư (đồng)", _txtVon);
            Dong("Tổng mức đầu tư xây dựng (đồng)", _txtTongMuc);
            Dong("Chi phí bồi thường, GPMB, tiền đất (đồng)", _txtChiPhiDat);
            Dong("Hình thức đầu tư", _cboHinhThuc);
            Dong("Loại công việc", _cboCongViec);
            Dong("Số sàn sản xuất (xét mật độ)", _txtSoSan);
            Dong("Tiến độ thực hiện dự án", _txtTienDo);
            Dong("Thời hạn hoạt động", _txtThoiHan);
            Dong("Đơn vị tư vấn thiết kế (để điền đơn)", _txtTuVan);
            DongDon(_chkThueXuong);
            DongDon(_chkQuocHoi);
            DongDon(_chkHaTangKcn);
            DongDon(_chkDocHai);
            DongDon(_chkDacBiet);
            bang.RowCount++; bang.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            tach.Panel2.Controls.Add(bang);
            foreach (var o in new[] { _txtTen, _txtNhaDauTu, _txtDiaDiem, _txtTenKhu, _txtDiaChi, _txtDaiDien, _txtCoQuanGcn })
                o.TextChanged += (s, e) => DanhDauO((TextBox)s!);
            _luoiMucTieu.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex != 0 || e.Value is not string v || v.Length == 0) return;
                var nghi = KiemTraChinhTa.MacDinh.Sua(v).NghiNgo;
                e.CellStyle!.BackColor = nghi.Count > 0 ? MauNghiNgo : SystemColors.Window;
                _luoiMucTieu.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = nghi.Count > 0 ? "Chữ nghi ngờ: " + string.Join(", ", nghi.Select(n => n.Goc)) : "";
            };
            return trang;
        }

        private TabPage TaoTrangCongTrinh()
        {
            var trang = new TabPage("2. Công trình");
            var tach = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
            DatVachChia(tach, 0.58);
            trang.Controls.Add(tach);

            var ghiChu = new Label
            {
                Dock = DockStyle.Top, Height = 58, ForeColor = Color.DimGray,
                Text = "MỖI DÒNG LÀ MỘT NHÀ (xưởng 1, xưởng 2, kho, văn phòng, nhà bảo vệ…). Rộng nhà × Dài nhà là kích thước mặt bằng của CHÍNH NHÀ ĐÓ, không phải lô đất " +
                       "(diện tích lô đất nhập ở trang 1). Dự án nhiều nhà: bấm Thêm nhà; phần mềm tính cấp từng nhà, cấp để xin phép lấy theo nhà có cấp cao nhất, " +
                       "cấp để thẩm định lấy theo nhà được đánh dấu Công trình chính. Để trống Hạng cháy nổ thì phần mềm tính từ gian phòng hoặc gợi ý theo ngành.",
            };
            var thanhNut = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(2), WrapContents = false };
            Button NutNha(string chu, EventHandler h) { var b = new Button { Text = chu, AutoSize = true, Height = 28 }; b.Click += h; thanhNut.Controls.Add(b); return b; }
            NutNha("➕ Thêm nhà xưởng", (s, e) => ThemNha(new CongTrinh { Ten = $"Nhà xưởng {_dsCongTrinh.Count(c => c.Loai == "NhaSanXuat") + 1}", Loai = "NhaSanXuat", SoTang = 1 }));
            NutNha("➕ Thêm kho", (s, e) => ThemNha(new CongTrinh { Ten = $"Nhà kho {_dsCongTrinh.Count(c => c.Loai == "NhaKho") + 1}", Loai = "NhaKho", SoTang = 1 }));
            NutNha("➕ Thêm văn phòng", (s, e) => ThemNha(new CongTrinh { Ten = "Nhà văn phòng", Loai = "VanPhong", SoTang = 3 }));
            NutNha("➕ Thêm nhà khác", (s, e) => ThemNha(new CongTrinh { Ten = "Công trình phụ trợ", Loai = "NhaBaoVe", SoTang = 1 }));
            NutNha("⧉ Nhân bản nhà đang chọn", (s, e) =>
            {
                if (_luoiCongTrinh.CurrentRow?.DataBoundItem is not CongTrinh ct) return;
                var json = System.Text.Json.JsonSerializer.Serialize(ct, BaoCaoVanBan.TuyChonJson);
                var moi = System.Text.Json.JsonSerializer.Deserialize<CongTrinh>(json, BaoCaoVanBan.TuyChonJson)!;
                moi.Ten = ct.Ten + " (bản sao)"; moi.LaCongTrinhChinh = false;
                ThemNha(moi);
            });
            NutNha("✖ Xóa nhà đang chọn", (s, e) =>
            {
                if (_luoiCongTrinh.CurrentRow?.DataBoundItem is not CongTrinh ct) return;
                if (MessageBox.Show(this, $"Xóa \"{ct.Ten}\" khỏi dự án?", "Xóa nhà", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                _oMau.Remove(ct);
                _dsCongTrinh.Remove(ct);
                HienGianPhong();
            });
            var g = _luoiCongTrinh;
            g.Columns.Add(CotChu(nameof(CongTrinh.Ten), "Tên công trình", 200));
            var cotLoai = new DataGridViewComboBoxColumn
            {
                DataPropertyName = nameof(CongTrinh.Loai), HeaderText = "Loại công trình", Width = 220,
                DataSource = _ch.LoaiCongTrinh.ToList(), DisplayMember = nameof(LoaiCongTrinhCauHinh.Ten), ValueMember = nameof(LoaiCongTrinhCauHinh.Ma),
                FlatStyle = FlatStyle.Flat,
            };
            g.Columns.Add(cotLoai);
            g.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(CongTrinh.LaCongTrinhChinh), HeaderText = "Công trình chính", Width = 70 });
            g.Columns.Add(CotSo(nameof(CongTrinh.SoTang), "Số tầng nổi", "0"));
            g.Columns.Add(CotSo(nameof(CongTrinh.ChieuCao), "Chiều cao (m)"));
            g.Columns.Add(CotSo(nameof(CongTrinh.TongDienTichSan), "Tổng DT sàn (m²)"));
            g.Columns.Add(CotSo(nameof(CongTrinh.ChieuRong), "Rộng nhà (m)"));
            g.Columns.Add(CotSo(nameof(CongTrinh.ChieuDai), "Dài nhà (m)"));
            foreach (DataGridViewColumn c in g.Columns)
                if (c.DataPropertyName is nameof(CongTrinh.ChieuRong) or nameof(CongTrinh.ChieuDai))
                    c.ToolTipText = "Kích thước mặt bằng của NHÀ này (không phải lô đất). Nhập rộng, dài → tự tính DT xây dựng, tổng sàn, khối tích.";
            g.Columns.Add(CotSo(nameof(CongTrinh.DienTichXayDung), "DT xây dựng (m²)"));
            g.Columns.Add(CotSo(nameof(CongTrinh.NhipLonNhat), "Nhịp lớn nhất (m)"));
            g.Columns.Add(CotSo(nameof(CongTrinh.SoTangHam), "Số tầng hầm", "0"));
            g.Columns.Add(CotSo(nameof(CongTrinh.DoSauNgam), "Độ sâu ngầm (m)"));
            g.Columns.Add(CotSo(nameof(CongTrinh.KhoiTich), "Khối tích (m³)"));
            g.Columns.Add(CotChu(nameof(CongTrinh.HangChayNo), "Hạng cháy nổ (A–E)", 70));
            g.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(CongTrinh.CoChuaChayTuDong), HeaderText = "Chữa cháy tự động", Width = 70 });
            g.Columns.Add(CotChu(nameof(CongTrinh.MaPhuLucI), "Mã Phụ lục I TT34 (nếu có)", 90));
            g.Columns.Add(CotSo(nameof(CongTrinh.CongSuat), "Công suất (theo PL I)"));
            g.Columns.Add(CotSo(nameof(CongTrinh.DienApKV), "Điện áp (kV)"));
            g.SelectionChanged += (s, e) => HienGianPhong();
            g.DataError += (s, e) => { _trangThai.Text = "Giá trị không hợp lệ: " + e.Exception?.Message; e.ThrowException = false; };
            g.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= _dsCongTrinh.Count) return;
                var ct = _dsCongTrinh[e.RowIndex];
                var tt = g.Columns[e.ColumnIndex].DataPropertyName;
                bool laMau = _oMau.TryGetValue(ct, out var ds) && ds.Contains(tt);
                e.CellStyle!.BackColor = laMau ? MauOMau : SystemColors.Window;
                if (laMau) e.CellStyle.Font = new Font(g.Font, FontStyle.Bold);
                g.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = laMau ? "Số liệu MẪU – thay bằng số liệu thật của dự án" : "";
                if (tt == nameof(CongTrinh.HangChayNo) && string.IsNullOrWhiteSpace(ct.HangChayNo))
                {
                    // Chưa nhập hạng: hiện hạng phần mềm tính (từ gian phòng) hoặc gợi ý theo ngành, tô cam để kiểm tra.
                    var (h, goiY, dg) = TinhHang(ct);
                    e.Value = h == null ? "không phân hạng" : h + (goiY ? DuoiGoiY : DuoiTinh);
                    e.FormattingApplied = true;
                    e.CellStyle.BackColor = h == null ? SystemColors.Window : MauOMau;
                    e.CellStyle.ForeColor = h == null ? Color.Gray : Color.Black;
                    e.CellStyle.Font = new Font(g.Font, h == null ? FontStyle.Italic : FontStyle.Bold);
                    g.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = dg + "\nGõ hạng (A, B, C, D, E) để thay, hoặc nhập gian phòng ở bảng dưới để phần mềm tính.";
                }
            };
            g.CellParsing += (s, e) =>
            {
                if (g.Columns[e.ColumnIndex].DataPropertyName != nameof(CongTrinh.HangChayNo) || e.Value is not string v) return;
                v = v.Replace(DuoiGoiY, "").Replace(DuoiTinh, "").Trim();
                if (v == "không phân hạng") v = "";
                e.Value = v.Length == 0 ? null : v.ToUpperInvariant();
                e.ParsingApplied = true;
            };
            g.CellValueChanged += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= _dsCongTrinh.Count) return;
                var ct = _dsCongTrinh[e.RowIndex];
                var tt = g.Columns[e.ColumnIndex].DataPropertyName;
                if (_oMau.TryGetValue(ct, out var ds)) ds.Remove(tt);
                // Rộng × dài → diện tích xây dựng; × số tầng → tổng diện tích sàn; × chiều cao → khối tích (ô người dùng tự nhập thì không đè).
                if (tt is nameof(CongTrinh.ChieuRong) or nameof(CongTrinh.ChieuDai) or nameof(CongTrinh.SoTang) or nameof(CongTrinh.ChieuCao))
                {
                    if (ct.ChieuRong > 0 && ct.ChieuDai > 0) ct.DienTichXayDung = Math.Round(ct.ChieuRong * ct.ChieuDai, 2);
                    if (ct.DienTichXayDung > 0) ct.TongDienTichSan = Math.Round(ct.DienTichXayDung * Math.Max(1, ct.SoTang), 2);
                    if (ct.DienTichXayDung > 0 && ct.ChieuCao > 0) ct.KhoiTich = Math.Round(ct.DienTichXayDung * ct.ChieuCao, 0);
                    if (_oMau.TryGetValue(ct, out ds))
                        foreach (var x in new[] { nameof(CongTrinh.DienTichXayDung), nameof(CongTrinh.TongDienTichSan), nameof(CongTrinh.KhoiTich) }) ds.Remove(x);
                }
                g.InvalidateRow(e.RowIndex);
            };
            tach.Panel1.Controls.Add(g);
            tach.Panel1.Controls.Add(thanhNut);
            tach.Panel1.Controls.Add(ghiChu);

            var p = _luoiGianPhong;
            p.Columns.Add(CotChu(nameof(GianPhong.Ten), "Gian phòng / khu vực", 260));
            p.Columns.Add(CotSo(nameof(GianPhong.DienTich), "Diện tích (m²)"));
            p.Columns.Add(CotChu(nameof(GianPhong.Hang), "Hạng (A, B, C1–C4, D, E)", 90));
            p.Columns.Add(CotSo(nameof(GianPhong.TaiTrongChay), "Tải trọng cháy (MJ/m²)"));
            p.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = nameof(GianPhong.CoChuaChayTuDong), HeaderText = "Chữa cháy tự động", Width = 70 });
            p.Columns.Add(new DataGridViewTextBoxColumn { Name = "HangTinh", HeaderText = "Hạng phần mềm tính", Width = 110, ReadOnly = true });
            p.Columns.Add(new DataGridViewTextBoxColumn { Name = "GhiChu", HeaderText = "Căn cứ / ghi chú", Width = 520, ReadOnly = true });
            p.DataError += (s, e) => { _trangThai.Text = "Giá trị không hợp lệ: " + e.Exception?.Message; e.ThrowException = false; };
            p.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || p.Rows[e.RowIndex].DataBoundItem is not GianPhong gp || _luoiCongTrinh.CurrentRow?.DataBoundItem is not CongTrinh ct) return;
                var ten = p.Columns[e.ColumnIndex].Name;
                if (ten == "HangTinh")
                {
                    var h = new PhanLoaiDuAn(_ch).HangGianPhong(HoSoTamThoi(), ct, gp);
                    e.Value = h == "KPH" ? "không phân hạng" : h + (gp.TaiTrongChay != null && string.IsNullOrWhiteSpace(gp.Hang) ? $" (q = {gp.TaiTrongChay:#,##0} MJ/m²)" : "");
                    e.FormattingApplied = true;
                    e.CellStyle!.BackColor = Color.FromArgb(242, 242, 242);
                    e.CellStyle.Font = new Font(p.Font, FontStyle.Bold);
                    return;
                }
                if (ten == "GhiChu")
                {
                    e.Value = _gpGhiChu.TryGetValue(gp, out var gc) ? gc : (gp.VatLieu?.Count > 0 ? "Tải trọng cháy tính từ " + gp.VatLieu.Count + " vật liệu (bấm Tính tải trọng cháy để xem, sửa)" : "");
                    e.FormattingApplied = true;
                    e.CellStyle!.ForeColor = Color.DimGray;
                    return;
                }
                if (_gpMau.Contains(gp)) { e.CellStyle!.BackColor = MauOMau; e.CellStyle.Font = new Font(p.Font, FontStyle.Bold); }
            };
            p.CellValueChanged += (s, e) =>
            {
                if (e.RowIndex < 0 || p.Rows[e.RowIndex].DataBoundItem is not GianPhong gp) return;
                _gpMau.Remove(gp);
                p.InvalidateRow(e.RowIndex);
                _luoiCongTrinh.Invalidate();
            };
            p.UserDeletedRow += (s, e) => _luoiCongTrinh.Invalidate();
            p.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && p.Columns[e.ColumnIndex].DataPropertyName == nameof(GianPhong.TaiTrongChay)) MoTinhTaiTrong(); };

            var thanhGp = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, Padding = new Padding(2), WrapContents = false };
            Button NutGp(string chu, EventHandler h) { var b = new Button { Text = chu, AutoSize = true, Height = 28 }; b.Click += h; thanhGp.Controls.Add(b); return b; }
            NutGp("✨ Tạo gian phòng gợi ý theo ngành nghề GCN", (s, e) => TaoGianPhongGoiY());
            NutGp("🔥 Tính tải trọng cháy cho gian phòng đang chọn…", (s, e) => MoTinhTaiTrong());
            NutGp("✖ Xóa gian phòng đang chọn", (s, e) =>
            {
                if (p.CurrentRow?.DataBoundItem is GianPhong gp && p.DataSource is BindingList<GianPhong> bl) { bl.Remove(gp); _luoiCongTrinh.Invalidate(); }
            });
            tach.Panel2.Controls.Add(p);
            tach.Panel2.Controls.Add(thanhGp);
            tach.Panel2.Controls.Add(_lblGianPhong);
            return trang;
        }

        private TabPage TaoTrangKetQua()
        {
            var trang = new TabPage("3. Kết quả");
            var tach = new SplitContainer { Dock = DockStyle.Fill };
            DatVachChia(tach, 0.52);
            trang.Controls.Add(tach);
            var r = _luoiKetQua;
            r.AllowUserToAddRows = false; r.AllowUserToDeleteRows = false; r.ReadOnly = true;
            r.RowHeadersVisible = false;
            r.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            r.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            r.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Nội dung", Width = 210 });
            r.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Kết quả", Width = 260 });
            r.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Căn cứ", Width = 220 });
            r.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Giải thích", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            tach.Panel1.Controls.Add(r);
            var nutBo = new Button
            {
                Text = "📁  XUẤT BỘ HỒ SƠ WORD (đơn, tờ trình, khung báo cáo, thông báo khởi công, PC11…)", Dock = DockStyle.Top, Height = 40,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold), BackColor = Color.FromArgb(198, 224, 180), FlatStyle = FlatStyle.Flat,
            };
            nutBo.Click += (s, e) => XuatBoHoSoWord();
            var nutXem = new Button
            {
                Text = "👁  XEM TRƯỚC BỘ HỒ SƠ (bấm từng văn bản để kiểm tra, chưa cần lưu)", Dock = DockStyle.Top, Height = 34,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold), BackColor = Color.FromArgb(221, 235, 247), FlatStyle = FlatStyle.Flat,
            };
            nutXem.Click += (s, e) => XemTruocBoHoSo();
            tach.Panel1.Controls.Add(nutXem);
            tach.Panel1.Controls.Add(nutBo);
            tach.Panel1.Controls.Add(_txtTomTat);
            tach.Panel1.Controls.Add(_lblThieu);
            var l = _luoiHoSo;
            l.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            l.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "STT", Width = 52, DefaultCellStyle = { Alignment = DataGridViewContentAlignment.TopCenter } });
            l.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "TÊN HỒ SƠ", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 200 });
            l.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "PHIÊN BẢN", Width = 110 });
            l.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "GHI CHÚ", Width = 130 });
            l.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "Đã có", Width = 50 });
            l.ReadOnly = false;
            for (int c = 0; c < 4; c++) l.Columns[c].ReadOnly = true;
            l.CurrentCellDirtyStateChanged += (s, e) => { if (l.IsCurrentCellDirty && l.CurrentCell?.ColumnIndex == 4) l.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            l.CellValueChanged += (s, e) =>
            {
                if (_dangNapDanhMuc || e.RowIndex < 0 || e.ColumnIndex != 4 || l.Rows[e.RowIndex].Tag is not DongHoSo d || d.Ma == null) return;
                bool da = l.Rows[e.RowIndex].Cells[4].Value is true;
                _hs.DaCo.Remove(d.Ma);
                if (da) _hs.DaCo.Add(d.Ma);
                CapNhatDaCo();
                TuLuu();
            };
            var phai = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
            tach.Panel2.Controls.Add(phai);
            phai.Panel1.Controls.Add(l);
            phai.Panel1.Controls.Add(_lblDanhMuc);
            phai.Panel1.Controls.Add(new Label { Text = "Chữ đỏ: lấy từ GCN đầu tư; nền vàng: còn thiếu. Bấm dòng có 👁 để xem văn bản ở dưới; tích \"Đã có\" khi đã chuẩn bị xong giấy tờ.", Dock = DockStyle.Top, Height = 20, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.DimGray });
            var thanh = new TableLayoutPanel { Dock = DockStyle.Top, Height = 32, ColumnCount = 3, BackColor = Color.FromArgb(221, 235, 247) };
            thanh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            thanh.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            thanh.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            var nutWord = new Button { Text = "📝 Mở bằng Word", AutoSize = true, Height = 26 };
            nutWord.Click += (s, e) => { if (_tepDangXem != null) MoTep(_tepDangXem); };
            var nutLon = new Button { Text = "🔍 Xem cả bộ", AutoSize = true, Height = 26 };
            nutLon.Click += (s, e) => XemTruocBoHoSo();
            thanh.Controls.Add(_lblXemVanBan, 0, 0);
            thanh.Controls.Add(nutWord, 1, 0);
            thanh.Controls.Add(nutLon, 2, 0);
            phai.Panel2.Controls.Add(_xemVanBan);
            phai.Panel2.Controls.Add(thanh);
            bool daChia = false;
            phai.SizeChanged += (s, e) =>
            {
                if (daChia || phai.Height < 300) return;
                try { phai.SplitterDistance = phai.Height * 55 / 100; daChia = true; } catch (Exception) { }
            };
            l.SelectionChanged += (s, e) => { if (l.Focused && l.CurrentRow != null) XemDongDanhMuc(l.CurrentRow); };
            l.CellClick += (s, e) => { if (e.RowIndex >= 0) XemDongDanhMuc(l.Rows[e.RowIndex]); };
            return trang;
        }

        private static DataGridViewTextBoxColumn CotChu(string thuocTinh, string tieuDe, int rong) =>
            new DataGridViewTextBoxColumn { DataPropertyName = thuocTinh, HeaderText = tieuDe, Width = rong };

        private static DataGridViewTextBoxColumn CotSo(string thuocTinh, string tieuDe, string dang = "#,##0.##") => new DataGridViewTextBoxColumn
        {
            DataPropertyName = thuocTinh, HeaderText = tieuDe, Width = 85,
            DefaultCellStyle = { Format = dang, FormatProvider = Vi, Alignment = DataGridViewContentAlignment.MiddleRight },
        };

        private static string TenCongViec(LoaiCongViec c) => c switch
        {
            LoaiCongViec.XayMoi => "Xây dựng mới",
            LoaiCongViec.SuaChuaCaiTao => "Sửa chữa, cải tạo (thay đổi kết cấu, công năng, quy mô)",
            LoaiCongViec.SuaChuaBenTrong => "Sửa chữa, cải tạo bên trong (không đổi kết cấu chịu lực, công năng)",
            LoaiCongViec.DiDoi => "Di dời công trình",
            LoaiCongViec.CoThoiHan => "Xây dựng có thời hạn",
            _ => c.ToString(),
        };

        private sealed class MucChon<T>
        {
            public MucChon(T giaTri, string ten) { GiaTri = giaTri; Ten = ten; }
            public T GiaTri { get; }
            public string Ten { get; }
            public override string ToString() => Ten;
        }

        private static void Chon<T>(ComboBox c, T giaTri)
        {
            foreach (var m in c.Items)
                if (m is MucChon<T> mc && EqualityComparer<T>.Default.Equals(mc.GiaTri, giaTri)) { c.SelectedItem = m; return; }
        }

        private static T LayChon<T>(ComboBox c, T macDinh) => c.SelectedItem is MucChon<T> m ? m.GiaTri : macDinh;

        // ================================================================ dữ liệu ↔ giao diện
        private static string So(double v) => v == 0 ? "" : v.ToString("#,##0.##", Vi);
        private static double DocSo(TextBox t) => string.IsNullOrWhiteSpace(t.Text) ? 0 : DocGiayChungNhan.DocSo(t.Text);

        /// <summary>Nhà xưởng mẫu điền sẵn để ra kết quả ngay; mọi ô tô cam cho đến khi người dùng nhập số liệu thật.</summary>
        private CongTrinh TaoXuongMau()
        {
            var ct = new CongTrinh
            {
                Ten = "Nhà xưởng sản xuất (số liệu mẫu)", Loai = "NhaSanXuat", LaCongTrinhChinh = true,
                SoTang = 3, ChieuCao = 25, ChieuRong = 80, ChieuDai = 150, NhipLonNhat = 24,
                SoTangHam = 0, DoSauNgam = 0,
            };
            ct.DienTichXayDung = ct.ChieuRong * ct.ChieuDai;           // 12.000 m²
            ct.TongDienTichSan = ct.DienTichXayDung * ct.SoTang;       // 36.000 m²
            ct.KhoiTich = ct.DienTichXayDung * ct.ChieuCao;            // 300.000 m³
            _oMau[ct] = new HashSet<string>
            {
                nameof(CongTrinh.Ten), nameof(CongTrinh.SoTang), nameof(CongTrinh.ChieuCao), nameof(CongTrinh.ChieuRong), nameof(CongTrinh.ChieuDai),
                nameof(CongTrinh.DienTichXayDung), nameof(CongTrinh.TongDienTichSan), nameof(CongTrinh.NhipLonNhat), nameof(CongTrinh.KhoiTich),
                nameof(CongTrinh.SoTangHam), nameof(CongTrinh.DoSauNgam),
            };
            return ct;
        }

        private void ThemNha(CongTrinh ct)
        {
            _luoiCongTrinh.EndEdit();
            if (_dsCongTrinh.Count == 0) ct.LaCongTrinhChinh = true;
            _dsCongTrinh.Add(ct);
            int i = _dsCongTrinh.IndexOf(ct);
            _luoiCongTrinh.CurrentCell = _luoiCongTrinh.Rows[i].Cells[0];
            HienGianPhong();
            _trangThai.Text = $"Đã thêm \"{ct.Ten}\". Nhập rộng, dài, số tầng, chiều cao, nhịp của nhà này.";
        }

        private bool ConSoLieuMau => _hs.CongTrinh.Any(c => _oMau.TryGetValue(c, out var ds) && ds.Count > 0);

        private void NapHoSo(HoSoDuAn hs)
        {
            // Hồ sơ chưa có công trình (hoặc chỉ có dòng trống): điền sẵn nhà xưởng mẫu.
            hs.CongTrinh.RemoveAll(c => c.TongDienTichSan <= 0 && c.ChieuCao <= 0 && c.DienTichXayDung <= 0 && c.GianPhong.Count == 0 && !_oMau.ContainsKey(c));
            if (hs.CongTrinh.Count == 0) hs.CongTrinh.Add(TaoXuongMau());
            _hs = hs;
            _txtMsdn.Text = hs.MaSoDoanhNghiep; _txtDiaChi.Text = hs.DiaChiTruSo; _txtDaiDien.Text = hs.NguoiDaiDien; _txtChucVu.Text = hs.ChucVuNguoiDaiDien;
            _txtDienThoai.Text = hs.SoDienThoai; _txtCoQuanGcn.Text = hs.CoQuanCapGcn; _txtNgayGcn.Text = hs.NgayCapGcn; _txtTienDo.Text = hs.TienDoThucHien; _txtThoiHan.Text = hs.ThoiHanHoatDong; _txtTuVan.Text = hs.DonViTuVan;
            _txtMa.Text = hs.MaSoDuAn; _txtTen.Text = hs.TenDuAn; _txtNhaDauTu.Text = hs.NhaDauTu; _txtDiaDiem.Text = hs.DiaDiem; _txtTenKhu.Text = hs.TenKhu;
            _txtDienTichDat.Text = So(hs.DienTichDat); _txtVon.Text = So(hs.TongVonDauTu); _txtChiPhiDat.Text = So(hs.ChiPhiBoiThuongVaTienDat);
            _txtTongMuc.Text = hs.TongMucDauTuXayDung == null ? "" : So(hs.TongMucDauTuXayDung.Value);
            _txtNganhChinh.Text = hs.MaNganhChinh ?? "";
            _txtSoSan.Text = hs.SoSanSanXuat?.ToString(Vi) ?? "";
            Chon(_cboKhuVuc, hs.KhuVuc); Chon(_cboHinhThuc, hs.HinhThucDauTu); Chon(_cboCongViec, hs.LoaiCongViec);
            _chkQuocHoi.Checked = hs.QuocHoiThuTuongChapThuan; _chkHaTangKcn.Checked = hs.LaHaTangKhuCongNghiep; _chkDocHai.Checked = hs.SanXuatChatDocHaiChatNo;
            _chkDacBiet.Checked = hs.TruongHopDacBietMienPhep; _chkThueXuong.Checked = hs.ThueNhaXuongCoSan;

            _dsMucTieu = new BindingList<MucTieu>(hs.MucTieu);
            _luoiMucTieu.DataSource = _dsMucTieu;
            _dsCongTrinh = new BindingList<CongTrinh>(hs.CongTrinh);
            _luoiCongTrinh.DataSource = _dsCongTrinh;
            HienGianPhong();
        }

        private HoSoDuAn LayHoSo()
        {
            _luoiCongTrinh.EndEdit(); _luoiGianPhong.EndEdit(); _luoiMucTieu.EndEdit();
            var hs = _hs;
            hs.MaSoDoanhNghiep = _txtMsdn.Text.Trim(); hs.DiaChiTruSo = _txtDiaChi.Text.Trim(); hs.NguoiDaiDien = _txtDaiDien.Text.Trim(); hs.ChucVuNguoiDaiDien = _txtChucVu.Text.Trim();
            hs.SoDienThoai = _txtDienThoai.Text.Trim(); hs.CoQuanCapGcn = _txtCoQuanGcn.Text.Trim(); hs.NgayCapGcn = _txtNgayGcn.Text.Trim(); hs.TienDoThucHien = _txtTienDo.Text.Trim(); hs.ThoiHanHoatDong = _txtThoiHan.Text.Trim(); hs.DonViTuVan = _txtTuVan.Text.Trim();
            hs.MaSoDuAn = _txtMa.Text.Trim(); hs.TenDuAn = _txtTen.Text.Trim(); hs.NhaDauTu = _txtNhaDauTu.Text.Trim(); hs.DiaDiem = _txtDiaDiem.Text.Trim(); hs.TenKhu = _txtTenKhu.Text.Trim();
            hs.DienTichDat = DocSo(_txtDienTichDat); hs.TongVonDauTu = DocSo(_txtVon); hs.ChiPhiBoiThuongVaTienDat = DocSo(_txtChiPhiDat);
            hs.TongMucDauTuXayDung = string.IsNullOrWhiteSpace(_txtTongMuc.Text) ? (double?)null : DocSo(_txtTongMuc);
            hs.MaNganhChinh = string.IsNullOrWhiteSpace(_txtNganhChinh.Text) ? null : _txtNganhChinh.Text.Trim();
            hs.SoSanSanXuat = int.TryParse(_txtSoSan.Text.Trim(), out var ss) ? ss : (int?)null;
            hs.KhuVuc = LayChon(_cboKhuVuc, KhuVuc.KhuCongNghiep); hs.HinhThucDauTu = LayChon(_cboHinhThuc, HinhThucDauTu.DauTuKinhDoanh); hs.LoaiCongViec = LayChon(_cboCongViec, LoaiCongViec.XayMoi);
            hs.QuocHoiThuTuongChapThuan = _chkQuocHoi.Checked; hs.LaHaTangKhuCongNghiep = _chkHaTangKcn.Checked; hs.SanXuatChatDocHaiChatNo = _chkDocHai.Checked;
            hs.TruongHopDacBietMienPhep = _chkDacBiet.Checked; hs.ThueNhaXuongCoSan = _chkThueXuong.Checked;
            hs.MucTieu.RemoveAll(m => string.IsNullOrWhiteSpace(m.MaVSIC) && string.IsNullOrWhiteSpace(m.NoiDung));
            hs.CongTrinh.RemoveAll(c => string.IsNullOrWhiteSpace(c.Ten) && c.TongDienTichSan == 0);
            foreach (var c in hs.CongTrinh)
            {
                if (string.IsNullOrWhiteSpace(c.Loai)) c.Loai = "NhaSanXuat";
                if (string.IsNullOrWhiteSpace(c.HangChayNo)) c.HangChayNo = null;
                c.GianPhong.RemoveAll(g => string.IsNullOrWhiteSpace(g.Ten) && g.DienTich == 0);
            }
            return hs;
        }

        /// <summary>Hồ sơ tạm (mục tiêu + mã ngành chính đang nhập ở trang 1) để tra ngành khi gợi ý hạng.</summary>
        private HoSoDuAn HoSoTamThoi() => new HoSoDuAn
        {
            MucTieu = _hs.MucTieu,
            MaNganhChinh = string.IsNullOrWhiteSpace(_txtNganhChinh.Text) ? null : _txtNganhChinh.Text.Trim(),
        };

        private (string? hang, bool goiY, string dienGiai) TinhHang(CongTrinh ct)
        {
            try { return new PhanLoaiDuAn(_ch).HangChayNoCongTrinh(HoSoTamThoi(), ct); }
            catch (Exception ex) { return (null, true, ex.Message); }
        }

        private void TaoGianPhongGoiY()
        {
            _luoiCongTrinh.EndEdit();
            if (_luoiCongTrinh.CurrentRow?.DataBoundItem is not CongTrinh ct) { _trangThai.Text = "Chọn một nhà ở bảng trên trước."; return; }
            if (!_ch.Loai(ct.Loai).PhanHangChayNo)
            {
                MessageBox.Show(this, "Nhà này (" + _ch.Loai(ct.Loai).Ten + ") không phải nhà sản xuất, kho nên không phân hạng nguy hiểm cháy nổ (QCVN 06 mục 2.5.6.2.2).", "Gian phòng gợi ý");
                return;
            }
            if (ct.GianPhong.Count > 0 && MessageBox.Show(this, "Nhà này đã có gian phòng. Thêm các gian phòng gợi ý vào cuối danh sách?", "Gian phòng gợi ý", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var ds = new PhanLoaiDuAn(_ch).GianPhongGoiY(HoSoTamThoi(), ct);
            foreach (var (gp, gc) in ds) { ct.GianPhong.Add(gp); _gpMau.Add(gp); _gpGhiChu[gp] = gc; }
            HienGianPhong();
            _luoiCongTrinh.Invalidate();
            _trangThai.Text = $"Đã thêm {ds.Count} gian phòng gợi ý (tô cam). Sửa diện tích từng khu; khu có vật liệu cháy bấm \"Tính tải trọng cháy\".";
        }

        private void MoTinhTaiTrong()
        {
            _luoiGianPhong.EndEdit();
            if (_luoiGianPhong.CurrentRow?.DataBoundItem is not GianPhong gp) { _trangThai.Text = "Chọn (hoặc thêm) một gian phòng ở bảng dưới trước."; return; }
            using var f = new FormTaiTrongChay(gp, _ch);
            if (f.ShowDialog(this) != DialogResult.OK) return;
            _gpMau.Remove(gp);
            _luoiGianPhong.Refresh();
            _luoiCongTrinh.Invalidate();
            _trangThai.Text = $"Gian \"{gp.Ten}\": tải trọng cháy {gp.TaiTrongChay:#,##0.#} MJ/m².";
        }

        private void HienGianPhong()
        {
            var ct = _luoiCongTrinh.CurrentRow?.DataBoundItem as CongTrinh;
            if (ct == null)
            {
                _luoiGianPhong.DataSource = null;
                _luoiGianPhong.Enabled = false;
                _lblGianPhong.Text = "Gian phòng: chọn một công trình ở bảng trên";
                return;
            }
            _luoiGianPhong.Enabled = true;
            _luoiGianPhong.DataSource = new BindingList<GianPhong>(ct.GianPhong);
            _lblGianPhong.Text = $"Gian phòng của: {(ct.Ten == "" ? "(chưa đặt tên)" : ct.Ten)} – hạng của nhà tính theo QCVN 06 mục C.2 từ diện tích và hạng các gian. Chưa có gian phòng: hạng nhà lấy gợi ý theo ngành nghề GCN.";
        }

        // ================================================================ mở, lưu
        private async System.Threading.Tasks.Task MoTepAsync(string duongDan)
        {
            var duoi = Path.GetExtension(duongDan).ToLowerInvariant();
            Cursor = Cursors.WaitCursor;
            try
            {
                if (duoi == ".json")
                {
                    NapHoSo(BaoCaoVanBan.DocHoSo(duongDan));
                    _tepHoSo = duongDan;
                    GhiGanDay(duongDan);
                    _txtChu.Clear();
                    _trangThai.Text = "Đã mở hồ sơ " + Path.GetFileName(duongDan);
                    PhanLoai();
                    return;
                }
                string chu = "";
                bool laAnh = duoi is ".jpg" or ".jpeg" or ".png" or ".tif" or ".tiff" or ".bmp";
                if (!laAnh) chu = DocChuTuTep.Doc(duongDan);
                if (laAnh || (duoi == ".pdf" && !DocChuTuTep.CoLopChu(chu)))
                {
                    var tienDo = new Progress<string>(t => _trangThai.Text = t);
                    var (ocr, ngonNgu) = await NhanDangChu.DocAsync(duongDan, tienDo);
                    chu = ocr;
                    _trangThai.Text = $"Đã nhận dạng chữ (OCR {ngonNgu}). Kiểm tra lại các ô thông tin.";
                }
                    DocTuChu(chu, giuCongTrinh: true);
                _tepHoSo = null;
                _tab.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Không mở được tệp", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { Cursor = Cursors.Default; }
        }

        private void DocTuChu(string chu, bool giuCongTrinh)
        {
            var cu = LayHoSo();
            // Kiểm soát chính tả trước khi tách thông tin.
            var ct = KiemTraChinhTa.MacDinh.Sua(chu.Replace("\r\n", "\n"));
            HienChinhTa(ct);
            var r = DocGiayChungNhan.Doc(ct.VanBan);
            if (giuCongTrinh && cu.CongTrinh.Count > 0) r.HoSo.CongTrinh = cu.CongTrinh;
            NapHoSo(r.HoSo);
            var tb = new StringBuilder();
            tb.Append($"Đọc được {r.DaDoc.Count} mục. Chính tả: tự sửa {ct.DaSua.Count} chữ (nền xanh), {ct.NghiNgo.Count} chữ nghi ngờ (chữ đỏ)");
            if (ct.SoKyTuRac > 0) tb.Append($", bỏ {ct.SoKyTuRac} ký tự rác");
            if (r.ChuaDoc.Count > 0) tb.Append(". Chưa đọc được, cần nhập tay: " + string.Join(", ", r.ChuaDoc));
            _trangThai.Text = tb.ToString();
        }

        /// <summary>Đưa chữ đã sửa vào khung bên trái: nền xanh chỗ đã tự sửa, chữ đỏ gạch chân chỗ nghi ngờ.</summary>
        private void HienChinhTa(KetQuaChinhTa ct)
        {
            _txtChu.SuspendLayout();
            _txtChu.Text = ct.VanBan;   // RichTextBox dùng \n, vị trí khớp với ct.VanBan
            var gach = new Font(_txtChu.Font, FontStyle.Underline | FontStyle.Bold);
            foreach (var c in ct.DaSua)
            {
                _txtChu.Select(c.ViTri, c.DoDai);
                _txtChu.SelectionBackColor = Color.FromArgb(214, 245, 214);
            }
            foreach (var c in ct.NghiNgo)
            {
                _txtChu.Select(c.ViTri, c.DoDai);
                _txtChu.SelectionColor = Color.Red;
                _txtChu.SelectionFont = gach;
            }
            _txtChu.Select(0, 0);
            _txtChu.ResumeLayout();
            _goiY.SetToolTip(_txtChu, ct.DaSua.Count == 0 ? "" :
                "Đã tự sửa:\n" + string.Join("\n", ct.DaSua.Take(25).Select(x => $"{x.Goc} → {x.Moi}   ({x.NgCanh})")) + (ct.DaSua.Count > 25 ? "\n…" : ""));
        }

        /// <summary>Ô thông tin có chữ nghi ngờ sai chính tả: tô vàng, rê chuột xem chữ nào.</summary>
        private void DanhDauO(TextBox o)
        {
            var nghi = string.IsNullOrWhiteSpace(o.Text) ? new List<ChoChinhTa>() : KiemTraChinhTa.MacDinh.Sua(o.Text).NghiNgo;
            o.BackColor = nghi.Count > 0 ? MauNghiNgo : SystemColors.Window;
            _goiY.SetToolTip(o, nghi.Count > 0 ? "Chữ nghi ngờ sai chính tả: " + string.Join(", ", nghi.Select(n => n.Goc)) : "");
        }

        private async void MoHopThoai()
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Giấy chứng nhận hoặc hồ sơ|*.pdf;*.docx;*.txt;*.jpg;*.jpeg;*.png;*.tif;*.tiff;*.json|Tất cả|*.*",
                Title = "Mở Giấy chứng nhận đăng ký đầu tư hoặc hồ sơ đã lưu (có thể kéo thả tệp vào cửa sổ)",
            };
            if (dlg.ShowDialog(this) == DialogResult.OK) await MoTepAsync(dlg.FileName);
        }

        /// <param name="nhanh">true: hồ sơ đã có tệp .json thì ghi đè luôn, không hỏi lại.</param>
        private void LuuHoSo(bool nhanh = false)
        {
            var hs = LayHoSo();
            if (nhanh && _tepHoSo != null && _tepHoSo.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            {
                BaoCaoVanBan.GhiHoSo(hs, _tepHoSo);
                _trangThai.Text = "Đã lưu " + _tepHoSo + " lúc " + DateTime.Now.ToString("HH:mm");
                return;
            }
            using var dlg = new SaveFileDialog { Filter = "Hồ sơ dự án (*.json)|*.json", FileName = _tepHoSo != null ? Path.GetFileName(_tepHoSo) : TenTep(hs) + ".json" };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            BaoCaoVanBan.GhiHoSo(hs, dlg.FileName);
            _tepHoSo = dlg.FileName;
            GhiGanDay(dlg.FileName);
            _trangThai.Text = "Đã lưu " + dlg.FileName;
        }

        private static string TenTep(HoSoDuAn hs)
        {
            var ten = string.IsNullOrWhiteSpace(hs.TenDuAn) ? "ho_so_du_an" : hs.TenDuAn;
            foreach (var c in Path.GetInvalidFileNameChars()) ten = ten.Replace(c, '_');
            return ten.Length > 80 ? ten.Substring(0, 80) : ten;
        }

        // ================================================================ phân loại, xuất
        private void PhanLoai()
        {
            if (_dangPhanLoai) return;
            _dangPhanLoai = true;
            try
            {
                var hs = LayHoSo();
                _kq = new PhanLoaiDuAn(_ch).PhanLoai(hs);
                _boTam = null;
                NapHoSo(hs);
                HienKetQua(_kq);
                _tab.SelectedIndex = 2;
                _trangThai.Text = $"Đã phân loại lúc {DateTime.Now:HH:mm:ss}. " +
                    (hs.CongTrinh.Count == 0 ? "Chưa có công trình: nhập ở trang 2 để ra cấp công trình, hạng cháy nổ, PCCC. " : "") +
                    (_kq.CanhBao.Count > 0 ? _kq.CanhBao.Count + " cảnh báo." : "");
            }
            catch (Exception ex)
            {
                _trangThai.Text = "Lỗi phân loại: " + ex.Message;
                MessageBox.Show(this, ex.Message + "\n\nChi tiết (gửi Claude để sửa):\n" + ex, "Lỗi phân loại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { _dangPhanLoai = false; }
            TuLuu();
        }

        // ================================================================ tự lưu, gần đây
        private static readonly string ThuMucRieng = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "CapPhep");
        private static string TepGanDay => Path.Combine(ThuMucRieng, "gan_day.json");

        /// <summary>Tự lưu hồ sơ (không hỏi): đang mở tệp .json thì ghi đè tệp đó; chưa có thì lưu vào %AppData%\CapPhep\tu_luu.</summary>
        private void TuLuu()
        {
            try
            {
                var hs = _hs;
                if (string.IsNullOrWhiteSpace(hs.TenDuAn) && string.IsNullOrWhiteSpace(hs.NhaDauTu)) return;
                string tep;
                if (_tepHoSo != null && _tepHoSo.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) tep = _tepHoSo;
                else
                {
                    var tm = Path.Combine(ThuMucRieng, "tu_luu");
                    Directory.CreateDirectory(tm);
                    tep = Path.Combine(tm, TenTep(hs) + ".json");
                }
                BaoCaoVanBan.GhiHoSo(hs, tep);
                GhiGanDay(tep);
            }
            catch (Exception) { /* tự lưu không được thì bỏ qua, không làm phiền */ }
        }

        private static List<string> DocGanDay()
        {
            try { return File.Exists(TepGanDay) ? System.Text.Json.JsonSerializer.Deserialize<List<string>>(File.ReadAllText(TepGanDay)) ?? new List<string>() : new List<string>(); }
            catch (Exception) { return new List<string>(); }
        }

        private static void GhiGanDay(string tep)
        {
            var ds = DocGanDay();
            ds.RemoveAll(t => string.Equals(t, tep, StringComparison.OrdinalIgnoreCase));
            ds.Insert(0, tep);
            if (ds.Count > 12) ds.RemoveRange(12, ds.Count - 12);
            Directory.CreateDirectory(ThuMucRieng);
            File.WriteAllText(TepGanDay, System.Text.Json.JsonSerializer.Serialize(ds));
        }

        private void HienKetQua(KetQuaPhanLoai kq)
        {
            _txtTomTat.Text = string.Join(Environment.NewLine, BaoCaoVanBan.TomTat(kq).Concat(kq.CanhBao.Select(c => "⚠ " + c)));
            var r = _luoiKetQua;
            r.Rows.Clear();
            var dam = new Font(r.Font, FontStyle.Bold);
            foreach (var n in kq.Nhom)
            {
                int i = r.Rows.Add(n.Ten, "", "", "");
                var dong = r.Rows[i];
                dong.DefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
                dong.DefaultCellStyle.ForeColor = Color.White;
                dong.DefaultCellStyle.Font = dam;
                foreach (var d in n.Dong)
                {
                    i = r.Rows.Add(d.TieuDe, d.GiaTri, d.CanCu, d.GiaiThich);
                    if (d.MucDo == MucDo.CanhBao) r.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 228, 225);
                    else if (d.MucDo == MucDo.LuuY) r.Rows[i].DefaultCellStyle.BackColor = Color.FromArgb(255, 248, 220);
                }
            }
            HienDanhMucHoSo(kq);
            var thieuSo = kq.CongTrinh.Where(c => c.CongTrinh.TongDienTichSan <= 0 || c.CongTrinh.ChieuCao <= 0).Select(c => c.CongTrinh.Ten == "" ? "(chưa đặt tên)" : c.CongTrinh.Ten).ToList();
            if (ConSoLieuMau)
            {
                _lblThieu.Text = "ĐANG DÙNG SỐ LIỆU MẪU (nhà xưởng 3 tầng, cao 25 m, 80 × 150 m – các ô tô cam ở trang 2). " +
                                 "Bấm vào đây sang trang 2 thay bằng số liệu thật của dự án; kết quả dưới đây chỉ để tham khảo.";
                _lblThieu.BackColor = MauOMau;
                _lblThieu.Visible = true;
            }
            else if (kq.CongTrinh.Count == 0)
            {
                _lblThieu.Text = "CHƯA NHẬP CÔNG TRÌNH → bấm vào đây sang trang 2 nhập nhà xưởng, kho, văn phòng… (loại, số tầng, chiều cao, diện tích sàn, nhịp) " +
                                 "để ra cấp công trình, hạng nguy hiểm cháy nổ và diện thẩm định PCCC. Kết quả dưới đây mới dựa trên Giấy chứng nhận.";
                _lblThieu.Visible = true;
            }
            else if (thieuSo.Count > 0)
            {
                _lblThieu.Text = $"CÔNG TRÌNH CHƯA CÓ SỐ LIỆU: {string.Join(", ", thieuSo)} – chiều cao / tổng diện tích sàn đang bằng 0. " +
                                 "Bấm vào đây sang trang 2 nhập đủ thì cấp công trình và diện thẩm định PCCC mới đúng.";
                _lblThieu.Visible = true;
            }
            else _lblThieu.Visible = false;
            if (!ConSoLieuMau) _lblThieu.BackColor = Color.FromArgb(255, 235, 156);
        }

        /// <summary>Điền bảng danh mục hồ sơ: mỗi bộ một dòng tiêu đề; chữ đỏ = thông tin lấy từ GCN, nền vàng = còn thiếu.</summary>
        private sealed class DongHoSo { public string? VanBan; public string? Ma; public bool TheoLuat; public string Ten = ""; }

        /// <summary>Đếm mục đã có / còn thiếu, ghi lên tiêu đề bảng danh mục; tô xanh dòng đã có.</summary>
        private void CapNhatDaCo()
        {
            int tong = 0, co = 0, thieuLuat = 0;
            var thieu = new List<string>();
            foreach (DataGridViewRow r in _luoiHoSo.Rows)
            {
                if (r.Tag is not DongHoSo d || d.Ma == null) continue;
                tong++;
                bool da = r.Cells[4].Value is true;
                if (da) co++;
                else { if (d.TheoLuat) thieuLuat++; if (thieu.Count < 4) thieu.Add(d.Ten.Length > 40 ? d.Ten.Substring(0, 40) + "…" : d.Ten); }
                r.DefaultCellStyle.BackColor = da ? Color.FromArgb(226, 239, 218) : Color.Empty;
            }
            _lblDanhMuc.Text = tong == 0 ? "DANH MỤC HỒ SƠ CẦN CHUẨN BỊ"
                : $"DANH MỤC HỒ SƠ – ĐÃ CÓ {co}/{tong}" + (co < tong ? $", còn thiếu {tong - co} (theo luật: {thieuLuat}): " + string.Join("; ", thieu) + (tong - co > thieu.Count ? "…" : "") : " ✓ ĐỦ");
            _lblDanhMuc.BackColor = co == tong && tong > 0 ? Color.FromArgb(198, 224, 180) : Color.FromArgb(255, 242, 204);
        }

        private bool _dangNapDanhMuc;

        private void HienDanhMucHoSo(KetQuaPhanLoai kq)
        {
            _dangNapDanhMuc = true;
            try { NapDanhMuc(kq); } finally { _dangNapDanhMuc = false; }
            CapNhatDaCo();
        }

        private void NapDanhMuc(KetQuaPhanLoai kq)
        {
            var l = _luoiHoSo;
            l.Rows.Clear();
            foreach (var bo in DanhMucHoSoChiTiet.Lap(kq, _ch))
            {
                int i = l.Rows.Add("", bo.Ten + "\nNộp tại: " + DanhMucHoSoChiTiet.ChuTron(bo.NopTai) + "  (" + bo.CanCu + ")", "", "");
                var r = l.Rows[i];
                r.DefaultCellStyle.BackColor = Color.FromArgb(31, 78, 121);
                r.DefaultCellStyle.ForeColor = Color.White;
                r.DefaultCellStyle.Font = new Font(l.Font, FontStyle.Bold);
                r.Tag = new DongHoSo { VanBan = "DM_" + bo.Ma };
                r.Cells[4].ReadOnly = true;
                foreach (var m in bo.Muc)
                {
                    int j = l.Rows.Add(m.Stt.ToString(), DanhMucHoSoChiTiet.ChuTron(m.Ten), m.PhienBan, m.GhiChu);
                    var c = l.Rows[j].Cells[1];
                    l.Rows[j].Tag = new DongHoSo { VanBan = m.VanBan, Ma = m.Ma, TheoLuat = m.TheoLuat, Ten = DanhMucHoSoChiTiet.ChuTron(m.Ten) };
                    l.Rows[j].Cells[4].Value = _hs.DaCo.Contains(m.Ma);
                    if (m.VanBan != null) l.Rows[j].Cells[0].Value = m.Stt + " 👁";
                    if (m.Ten.Contains("«")) { c.Style.ForeColor = Color.FromArgb(192, 0, 0); c.ToolTipText = "Chữ đỏ: thông tin lấy từ Giấy chứng nhận đầu tư – kiểm tra lại"; }
                    if (m.Ten.Contains("‹")) { c.Style.BackColor = Color.FromArgb(255, 242, 0); c.ToolTipText = "Còn thiếu thông tin (mã số, cơ quan cấp, ngày cấp…) – điền ở trang 1"; }
                    if (!m.TheoLuat) l.Rows[j].Cells[3].Style.ForeColor = Color.DimGray;
                }
            }
        }

        /// <summary>Bấm một dòng danh mục: nếu phần mềm lập được văn bản đó thì hiện bản xem ở khung dưới.</summary>
        private void XemDongDanhMuc(DataGridViewRow dong)
        {
            if (_kq == null) return;
            var ma = (dong.Tag as DongHoSo)?.VanBan;
            var ten = Convert.ToString(dong.Cells[1].Value) ?? "";
            if (ma == null)
            {
                _tepDangXem = null;
                _lblXemVanBan.Text = "Mục này anh chuẩn bị ngoài phần mềm (không có mẫu Word)";
                _xemVanBan.Clear();
                _xemVanBan.SelectionFont = new Font("Segoe UI", 10f);
                _xemVanBan.AppendText(ten + "\n\nPhần mềm không lập văn bản này. Các dòng có biểu tượng 👁 ở cột STT là văn bản phần mềm lập được – bấm vào để xem.");
                return;
            }
            try
            {
                Cursor = Cursors.WaitCursor;
                if (_boTam == null)
                {
                    var tam = Path.Combine(Path.GetTempPath(), "CapPhep_XemNhanh");
                    try { if (Directory.Exists(tam)) Directory.Delete(tam, true); } catch (IOException) { tam += "_" + DateTime.Now.Ticks; }
                    _boTam = XuatBoHoSo.Xuat(_kq, tam, ConSoLieuMau, _ch);
                }
                var vb = _boTam.VanBan.FirstOrDefault(v => v.Ma == ma);
                if (vb == null)
                {
                    _tepDangXem = null;
                    _lblXemVanBan.Text = "Văn bản này không thuộc bộ hồ sơ của dự án hiện tại";
                    _xemVanBan.Clear();
                    return;
                }
                _tepDangXem = vb.DuongDan;
                _lblXemVanBan.Text = "XEM TRƯỚC: " + vb.TenTep.Replace(".docx", "");
                _xemVanBan.Rtf = XemTruocWord.Rtf(vb.DuongDan);
                try { _xemVanBan.ZoomFactor = 1f; _xemVanBan.ZoomFactor = 0.85f; } catch (ArgumentException) { }
                _xemVanBan.SelectionStart = 0;
                _xemVanBan.ScrollToCaret();
            }
            catch (Exception ex)
            {
                _xemVanBan.Text = "Không xem trước được: " + ex.Message;
            }
            finally { Cursor = Cursors.Default; }
        }

        private void MoTep(string duongDan)
        {
            try { System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(duongDan) { UseShellExecute = true }); }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Không mở được", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        /// <summary>Sau khi sửa trong cửa sổ xem: nạp lại trang 1–2 từ hồ sơ, phân loại lại, lập lại bộ hồ sơ vào đúng thư mục cũ.</summary>
        private KetQuaXuatBoHoSo? LapLai(string thuMuc)
        {
            NapHoSo(_hs);
            PhanLoai();
            if (_kq == null) return null;
            _boTam = null;
            var x = XuatBoHoSo.XuatVao(_kq, thuMuc, ConSoLieuMau, _ch);
            TuLuu();
            return x;
        }

        private void XuatBoHoSoWord()
        {
            PhanLoai();
            if (_kq == null) return;
            using var dlg = new FolderBrowserDialog
            {
                Description = "Chọn nơi lưu. Phần mềm tạo thư mục \"Bộ hồ sơ - <tên dự án>\" chứa các văn bản Word.",
                UseDescriptionForTitle = true, ShowNewFolderButton = true,
                SelectedPath = _tepHoSo != null ? Path.GetDirectoryName(_tepHoSo)! : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                var x = XuatBoHoSo.Xuat(_kq, dlg.SelectedPath, ConSoLieuMau, _ch);
                TuLuu();
                Cursor = Cursors.Default;
                _trangThai.Text = $"Đã xuất {x.VanBan.Count} văn bản vào {x.ThuMuc}";
                using var f = new FormXemBoHoSo(x, _hs, GhiChuXuat(), false, null, () => LapLai(x.ThuMuc));
                f.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show(this, ex.Message + (ex.InnerException != null ? "\n" + ex.InnerException.Message : ""), "Không xuất được bộ hồ sơ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string GhiChuXuat()
        {
            var nhac = new List<string>();
            if (_kq != null && (string.IsNullOrWhiteSpace(_kq.HoSo.NguoiDaiDien) || string.IsNullOrWhiteSpace(_kq.HoSo.DiaChiTruSo)))
                nhac.Add("Trang 1 còn thiếu người đại diện / địa chỉ trụ sở (đang tô vàng trong đơn): điền ở trang 1 rồi xuất lại.");
            if (ConSoLieuMau) nhac.Add("⚠ Số liệu công trình vẫn là SỐ LIỆU MẪU – nhập số thật ở trang 2 rồi xuất lại.");
            return string.Join(" ", nhac);
        }

        /// <summary>Lập bộ hồ sơ vào thư mục tạm và mở khung xem trước; muốn giữ thì bấm Lưu (lập lại vào thư mục anh chọn).</summary>
        private void XemTruocBoHoSo()
        {
            PhanLoai();
            if (_kq == null) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                var tam = Path.Combine(Path.GetTempPath(), "CapPhep_XemTruoc");
                try { if (Directory.Exists(tam)) Directory.Delete(tam, true); } catch (IOException) { tam += "_" + DateTime.Now.Ticks; }
                var x = XuatBoHoSo.Xuat(_kq, tam, ConSoLieuMau, _ch);
                Cursor = Cursors.Default;
                using var f = new FormXemBoHoSo(x, _hs, GhiChuXuat(), true, () => BeginInvoke(new Action(XuatBoHoSoWord)), () => LapLai(x.ThuMuc));
                f.ShowDialog(this);
            }
            catch (Exception ex)
            {
                Cursor = Cursors.Default;
                MessageBox.Show(this, ex.Message, "Không xem trước được", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ================================================================ trợ giúp
        private void MoThuMucCauHinh()
        {
            var thuMuc = Path.Combine(AppContext.BaseDirectory, "CauHinh");
            Directory.CreateDirectory(thuMuc);
            MessageBox.Show(this,
                "Các ngưỡng theo luật (cấp công trình, nhóm dự án, diện thẩm định PCCC, ngành VSIC…) nằm trong tệp JSON có ghi nguồn.\n\n" +
                "Muốn sửa: chép tệp JSON tương ứng (cap_cong_trinh.json, loai_cong_trinh.json, nganh_vsic.json, quy_tac.json) vào thư mục:\n" + thuMuc +
                "\nrồi sửa; khởi động lại chương trình để dùng tệp mới. Thư mục trống thì dùng bản cài sẵn.", "Cấu hình ngưỡng");
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(thuMuc) { UseShellExecute = true });
        }
    }
}
