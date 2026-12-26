using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.UngDung.DiaChat;

namespace NhaXuong.GiaoDien
{
    /// <summary>
    /// Nhập khảo sát địa chất: đọc báo cáo PDF / Word hoặc lấy nền đất mẫu, cho người dùng đối chiếu và sửa từng số, xem ngay
    /// sức chịu tải nền và kết luận móng nông hay cọc, rồi mới áp dụng vào phương án.
    /// </summary>
    public sealed class HopThoaiDiaChat : Form
    {
        /// <summary>Số liệu sau khi bấm Áp dụng; null khi xoá số liệu địa chất.</summary>
        public DiaChatKhaiBao? DiaChat { get; private set; }
        /// <summary>Bỏ sức chịu tải và cọc nhập tay trước đây để phần mềm tính theo các lớp đất.</summary>
        public bool TuTinh => _tuTinh.Checked;

        private static readonly Color NenVang = Color.FromArgb(255, 242, 190);
        private const int CotMa = 0, CotLoai = 1, CotMoTa = 2, CotSo = 3;
        private static readonly (string Ten, string Tip, ChiTieu C)[] CacCot =
        {
            ("Đáy lớp (m)", "Độ sâu đáy lớp, tính từ miệng hố khoan", ChiTieu.DayLop), ("N", "Số búa SPT trung bình của lớp", ChiTieu.N), ("γ (kN/m³)", "Trọng lượng riêng tự nhiên. Báo cáo ghi g/cm³ thì nhân 9,81", ChiTieu.Gamma),
            ("e", "Hệ số rỗng tự nhiên", ChiTieu.HeSoRong), ("Độ sệt", "Độ sệt B (IL), chỉ có ở đất dính", ChiTieu.DoSet), ("c (kPa)", "Lực dính. Báo cáo ghi kG/cm² thì nhân 98,1", ChiTieu.LucDinh),
            ("φ (độ)", "Góc ma sát trong", ChiTieu.GocMaSat), ("E0 (MPa)", "Mô đun biến dạng. Báo cáo ghi kG/cm² thì chia 10,2", ChiTieu.E0), ("R0 (kPa)", "Sức chịu tải quy ước ghi trong báo cáo. Báo cáo ghi kG/cm² thì nhân 98,1", ChiTieu.R0),
        };
        private static readonly LoaiDat[] CacLoai = (LoaiDat[])Enum.GetValues(typeof(LoaiDat));

        private readonly double _sauMacDinh;
        private readonly LoaiMong _loaiMong;
        private string? _nguon; private bool? _laMau; private string _moTa = "";
        private bool _dangNap;

        private readonly ToolTip _tip = new() { AutoPopDelay = 20000 };
        private readonly DataGridView _luoi = new() { Dock = DockStyle.Fill };
        private readonly ComboBox _mau = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 330, Margin = new Padding(3, 7, 3, 3) };
        private readonly Label _lbNguon = new() { Dock = DockStyle.Fill, AutoEllipsis = true, Padding = new Padding(8, 4, 8, 0) };
        private readonly ComboBox _loaiCoc = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 130 }, _coCoc = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 80 };
        private readonly TextBox _nuoc = new() { Width = 60 }, _mieng = new() { Width = 60 }, _sau = new() { Width = 60 };
        private readonly ODau _tuTinh = new() { Text = "Tự tính sức chịu tải và cọc theo các lớp đất", Checked = true, Margin = new Padding(14, 9, 3, 3) };
        private readonly RichTextBox _kq = new() { Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White, DetectUrls = false };
        private readonly RichTextBox _goc = new() { Dock = DockStyle.Fill, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Color.White, HideSelection = false, DetectUrls = false, WordWrap = true };
        private readonly Button _ap = new NutBo("Áp dụng vào phương án", chinh: true);
        private List<string> _canhBaoDoc = new();

        public HopThoaiDiaChat(DiaChatKhaiBao? dangCo, bool coNhapTay, double sauMacDinh, double canhCoc, LoaiMong loaiMong, LoaiCoc loaiCoc)
        {
            _sauMacDinh = sauMacDinh; _loaiMong = loaiMong;
            Text = "Khảo sát địa chất";
            Font = KieuDang.Phong(9.5f);
            BackColor = KieuDang.Nen; ForeColor = KieuDang.Chu;
            Size = new Size(1180, 760);
            MinimumSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterParent;

            var tren = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6, 4, 6, 0) };
            var chon = new NutBo("Chọn báo cáo PDF / Word…");
            chon.Click += (_, _) =>
            {
                using var d = new OpenFileDialog { Filter = "Báo cáo khảo sát (*.pdf;*.docx;*.doc;*.rtf)|*.pdf;*.docx;*.doc;*.rtf|Mọi tệp|*.*", Title = "Chọn báo cáo khảo sát địa chất" };
                if (d.ShowDialog(this) == DialogResult.OK) NapTep(d.FileName);
            };
            _mau.Items.Add("Chọn địa chất tham khảo…");
            foreach (var m in NenDatMau.DanhSach()) _mau.Items.Add(m);
            _mau.DisplayMember = nameof(NenDatMau.Ten);
            _mau.Format += (_, e) => { if (e.ListItem is NenDatMau m) e.Value = m.Ten; };
            _mau.SelectedIndex = 0;
            _mau.SelectedIndexChanged += (_, _) => { if (_mau.SelectedItem is NenDatMau m) NapMau(m); };
            tren.Controls.Add(chon);
            tren.Controls.Add(new Label { Text = "hoặc khi chưa có khảo sát:", AutoSize = true, Margin = new Padding(12, 11, 3, 3) });
            tren.Controls.Add(KieuDang.Boc(_mau));

            DungLuoi();
            var nhomLop = new KhungThe("Các lớp đất từ trên xuống (ô vàng: phần mềm phải suy đoán, cần đối chiếu báo cáo)") { Dock = DockStyle.Fill };
            nhomLop.Controls.Add(_luoi);

            var giua = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, Padding = new Padding(6, 0, 6, 0) };
            void O(string ten, TextBox o, string tip)
            {
                giua.Controls.Add(new Label { Text = ten, AutoSize = true, Margin = new Padding(8, 10, 3, 3) });
                giua.Controls.Add(KieuDang.Boc(o));
                _tip.SetToolTip(o, tip);
                o.TextChanged += (_, _) => TinhLai();
            }
            O("Mực nước ngầm (m):", _nuoc, "Độ sâu tính từ miệng hố khoan. Để trống = tính như đất ngập nước từ mặt đất.");
            O("Miệng hố khoan so với nền nhà (m):", _mieng, "Cao độ miệng hố khoan so với nền hoàn thiện ±0,000; thấp hơn thì ghi số âm. Để trống = 0.");
            O("Đáy móng sâu (m):", _sau, "Độ sâu đáy móng dưới nền nhà. Để trống = phần mềm tự chọn, tự hạ qua lớp đất lấp.");
            _loaiCoc.Items.AddRange(new object[] { "Cọc tròn ly tâm", "Cọc vuông BTCT" });
            _loaiCoc.SelectedIndex = loaiCoc == LoaiCoc.LyTam ? 0 : 1;
            DienCoCoc(canhCoc);
            _loaiCoc.SelectedIndexChanged += (_, _) =>
            {
                // Đang để cỡ điền sẵn của loại kia thì đổi sang cỡ điền sẵn của loại vừa chọn; cỡ người dùng đã chọn thì giữ.
                var q = QuyTacKetCau.MacDinh().Mong; var kia = LoaiCoc == LoaiCoc.LyTam ? LoaiCoc.Vuong : LoaiCoc.LyTam;
                DienCoCoc(CanhCoc == q.CoCocMoi(kia) ? q.CoCocMoi(LoaiCoc) : CanhCoc); TinhLai();
            };
            _coCoc.SelectedIndexChanged += (_, _) => TinhLai();
            _tip.SetToolTip(_loaiCoc, "Cọc tròn bê tông ly tâm ứng suất trước (PHC loại A), hoặc cọc vuông BTCT đúc sẵn.");
            _tip.SetToolTip(_coCoc, "Đường kính cọc tròn hoặc cạnh cọc vuông, mm. Chiều dài và sức chịu tải phần mềm tính theo các lớp đất.");
            giua.Controls.Add(new Label { Text = "Cọc:", AutoSize = true, Margin = new Padding(8, 10, 3, 3) });
            giua.Controls.Add(KieuDang.Boc(_loaiCoc)); giua.Controls.Add(KieuDang.Boc(_coCoc));
            _tuTinh.Visible = coNhapTay;
            _tip.SetToolTip(_tuTinh, "Phương án đang có sức chịu tải nền hoặc cọc nhập tay. Bỏ dấu: giữ số nhập tay.");
            giua.Controls.Add(_tuTinh);

            var duoiTrai = new KhungThe("Kết quả tính nền móng") { Dock = DockStyle.Fill }; duoiTrai.Controls.Add(_kq);
            var duoiPhai = new KhungThe("Chữ gốc của báo cáo (bấm vào một ô số để tới chỗ đã đọc)") { Dock = DockStyle.Fill }; duoiPhai.Controls.Add(_goc);
            _kq.Font = _goc.Font = _luoi.Font = KieuDang.Phong(9.5f);
            var doi = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
            doi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50)); doi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            doi.Controls.Add(duoiTrai, 0, 0); doi.Controls.Add(duoiPhai, 1, 0);

            var khung = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 5, Padding = new Padding(6) };
            khung.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khung.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            khung.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            khung.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
            khung.Controls.Add(tren, 0, 0); khung.Controls.Add(_lbNguon, 0, 1); khung.Controls.Add(nhomLop, 0, 2); khung.Controls.Add(giua, 0, 3); khung.Controls.Add(doi, 0, 4);

            var duoi = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 50, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(8, 6, 8, 6) };
            var dong = new NutBo("Bỏ qua") { DialogResult = DialogResult.Cancel };
            _ap.Click += (_, _) => ApDung();
            duoi.Controls.Add(dong); duoi.Controls.Add(_ap);
            if (dangCo?.Lop is { Count: > 0 })
            {
                var xoa = new NutBo("Xoá số liệu địa chất");
                xoa.Click += (_, _) => { DiaChat = null; DialogResult = DialogResult.OK; Close(); };
                duoi.Controls.Add(xoa);
            }
            Controls.Add(khung); Controls.Add(duoi);
            CancelButton = dong;
            Dien(dangCo ?? new DiaChatKhaiBao(), null);
            if (dangCo?.Lop is not { Count: > 0 }) _lbNguon.Text = "Chọn báo cáo khảo sát của công trình, chọn địa chất tham khảo, hoặc nhập tay các lớp đất vào bảng.";
        }

        public LoaiCoc LoaiCoc => _loaiCoc.SelectedIndex == 1 ? LoaiCoc.Vuong : LoaiCoc.LyTam;
        public double CanhCoc => _coCoc.SelectedItem is double d ? d : 300;

        private void DienCoCoc(double canh)
        {
            bool cu = _dangNap;
            _dangNap = true;
            var co = LoaiCoc == LoaiCoc.LyTam ? CocLyTam.CacCo.Select(c => c.D).ToList() : new List<double> { 200, 250, 300, 350, 400 };
            if (LoaiCoc == LoaiCoc.LyTam) canh = CocLyTam.Chon(canh).D;
            else if (!co.Contains(canh)) co = co.Append(canh).OrderBy(x => x).ToList();
            _coCoc.Items.Clear();
            foreach (var d in co) _coCoc.Items.Add(d);
            _coCoc.SelectedItem = canh;
            _dangNap = cu;
        }

        private void DungLuoi()
        {
            _luoi.BackgroundColor = Color.White; _luoi.BorderStyle = BorderStyle.None; _luoi.GridColor = KieuDang.Vien;
            _luoi.RowHeadersWidth = 26; _luoi.AllowUserToResizeRows = false; _luoi.EnableHeadersVisualStyles = false;
            _luoi.ColumnHeadersDefaultCellStyle.BackColor = KieuDang.NenPhu; _luoi.ColumnHeadersDefaultCellStyle.ForeColor = KieuDang.Chu;
            _luoi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; _luoi.ColumnHeadersHeight = 30;
            _luoi.DefaultCellStyle.SelectionBackColor = KieuDang.Xanh; _luoi.DefaultCellStyle.SelectionForeColor = Color.White;
            _luoi.EditMode = DataGridViewEditMode.EditOnKeystrokeOrF2;
            _luoi.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Lớp", Width = 64 });
            var loai = new DataGridViewComboBoxColumn { HeaderText = "Loại đất", Width = 120, FlatStyle = FlatStyle.Flat };
            foreach (var l in CacLoai) loai.Items.Add(NenDat.TenLoai(l));
            _luoi.Columns.Add(loai);
            _luoi.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mô tả trong báo cáo", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, MinimumWidth = 160 });
            foreach (var c in CacCot)
            {
                var cot = new DataGridViewTextBoxColumn { HeaderText = c.Ten, Width = c.C == ChiTieu.DayLop ? 86 : c.C is ChiTieu.N or ChiTieu.HeSoRong ? 56 : 74, ToolTipText = c.Tip };
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                _luoi.Columns.Add(cot);
            }
            foreach (DataGridViewColumn c in _luoi.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            _luoi.DefaultValuesNeeded += (_, e) => { e.Row.Cells[CotLoai].Value = NenDat.TenLoai(LoaiDat.SetPha); e.Row.Cells[CotMa].Value = (e.Row.Index + 1).ToString(CultureInfo.InvariantCulture); };
            _luoi.DataError += (_, e) => e.ThrowException = false;
            _luoi.CellValueChanged += (_, e) =>
            {
                if (_dangNap || e.RowIndex < 0) return;
                var o = _luoi[e.ColumnIndex, e.RowIndex];
                // Người dùng đã sửa ô này: coi như đã xem.
                o.Style.BackColor = Color.Empty; o.ToolTipText = "";
                if (e.ColumnIndex >= CotSo) o.ErrorText = So(o.Value, out double? bo) ? "" : "Không phải số";
                TinhLai();
            };
            _luoi.CurrentCellDirtyStateChanged += (_, _) => { if (_luoi.IsCurrentCellDirty && _luoi.CurrentCell is DataGridViewComboBoxCell) _luoi.CommitEdit(DataGridViewDataErrorContexts.Commit); };
            _luoi.RowsRemoved += (_, _) => { if (!_dangNap) TinhLai(); };
            _luoi.CurrentCellChanged += (_, _) => { if (!_dangNap && _luoi.CurrentCell?.Tag is SoDoc s) ToiCho(s.CauGoc); };
        }

        // ---------------- Nạp số liệu ----------------

        /// <summary>Đọc báo cáo và điền vào bảng; không đọc được thì báo lý do, bảng giữ nguyên.</summary>
        public void NapTep(string tep)
        {
            KetQuaDocBaoCao kq;
            try { Cursor = Cursors.WaitCursor; kq = DocBaoCaoDiaChat.DocTep(tep); }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally { Cursor = Cursors.Default; }
            _goc.Text = kq.VanBan.ToanVan;
            _canhBaoDoc = kq.CanhBao;
            Dien(kq.DiaChat, kq);
            int vang = kq.Lop.Sum(l => l.So.Count(s => s.Value.CanXem != null && CacCot.Any(c => c.C == s.Key)));
            _lbNguon.Text = kq.Lop.Count == 0 ? $"Chưa đọc được lớp đất nào từ {Path.GetFileName(tep)}. Xem lý do ở khung kết quả."
                : $"Đọc được {kq.Lop.Count} lớp từ {Path.GetFileName(tep)}. " + (vang > 0 ? $"Có {vang} ô vàng cần đối chiếu; " : "") + "ô trống là chỗ báo cáo không có hoặc phần mềm không chắc.";
            _mau.SelectedIndex = 0;
        }

        /// <summary>Điền nền đất mẫu của một khu vực.</summary>
        public void NapMau(NenDatMau m)
        {
            _goc.Text = "ĐỊA CHẤT THAM KHẢO: " + m.Ten + "\n\n" + m.GhiChu + "\n\nNguồn: " + m.DiaChat.Nguon;
            _canhBaoDoc = new List<string>();
            Dien(m.DiaChat, null);
            _lbNguon.Text = "Địa chất tham khảo của khu vực, thay bằng khảo sát tại công trình trước khi thi công. " + m.GhiChu;
        }

        private void Dien(DiaChatKhaiBao d, KetQuaDocBaoCao? doc)
        {
            _dangNap = true;
            _nguon = d.Nguon; _laMau = d.LaMau; _moTa = d.MoTa;
            _luoi.CancelEdit();
            _luoi.Rows.Clear();
            for (int i = 0; i < (d.Lop?.Count ?? 0); i++)
            {
                var l = d.Lop![i];
                var h = _luoi.Rows[_luoi.Rows.Add()];
                h.Cells[CotMa].Value = l.Ma; h.Cells[CotLoai].Value = NenDat.TenLoai(l.Loai); h.Cells[CotMoTa].Value = l.MoTa;
                for (int c = 0; c < CacCot.Length; c++)
                {
                    var o = h.Cells[CotSo + c];
                    o.Value = S(Lay(l, CacCot[c].C));
                    if (doc == null || !doc.Lop[i].So.TryGetValue(CacCot[c].C, out var s) || (string)o.Value == "") continue;
                    o.Tag = s;
                    if (s.CanXem != null) o.Style.BackColor = NenVang;
                    o.ToolTipText = (s.CanXem != null ? "Cần xem lại: " + s.CanXem + ".\n" : "") + (s.Trang > 0 ? $"Trang {s.Trang}: " : "Báo cáo: ") + s.CauGoc;
                }
            }
            _nuoc.Text = S(d.MucNuocNgam / 1000);
            if (doc == null || d.CaoDoMiengHo != null) _mieng.Text = S(d.CaoDoMiengHo / 1000);
            if (doc == null || d.ChieuSauChonMong != null) _sau.Text = S(d.ChieuSauChonMong / 1000);
            _luoi.ClearSelection();
            _dangNap = false;
            TinhLai();
        }

        private void ToiCho(string cau)
        {
            string tim = cau.TrimEnd('…');
            int i = _goc.Text.IndexOf(tim, StringComparison.Ordinal);
            if (i < 0) return;
            _goc.Select(i, tim.Length);
            _goc.ScrollToCaret();
        }

        // ---------------- Lấy số từ bảng ----------------

        private static double? Lay(LopDatKhaiBao l, ChiTieu c) => c switch
        {
            ChiTieu.DayLop => l.DayLop / 1000, ChiTieu.N => l.N, ChiTieu.Gamma => l.Gamma, ChiTieu.HeSoRong => l.HeSoRong, ChiTieu.DoSet => l.DoSet, ChiTieu.LucDinh => l.LucDinh, ChiTieu.GocMaSat => l.GocMaSat, ChiTieu.E0 => l.E0, _ => l.R0,
        };

        private static void Dat(LopDatKhaiBao l, ChiTieu c, double? v)
        {
            switch (c)
            {
                case ChiTieu.DayLop: l.DayLop = v is double m ? Math.Round(m * 1000) : null; break;
                case ChiTieu.N: l.N = v; break;
                case ChiTieu.Gamma: l.Gamma = v; break;
                case ChiTieu.HeSoRong: l.HeSoRong = v; break;
                case ChiTieu.DoSet: l.DoSet = v; break;
                case ChiTieu.LucDinh: l.LucDinh = v; break;
                case ChiTieu.GocMaSat: l.GocMaSat = v; break;
                case ChiTieu.E0: l.E0 = v; break;
                default: l.R0 = v; break;
            }
        }

        private static string S(double? v) => v is double x ? x.ToString("0.###", CultureInfo.InvariantCulture).Replace('.', ',') : "";

        /// <summary>Nhận dấu phẩy hoặc dấu chấm thập phân; ô trống là không có số.</summary>
        private static bool So(object? chu, out double? v)
        {
            v = null;
            string s = (chu?.ToString() ?? "").Trim().Replace('−', '-').Replace(',', '.');
            if (s == "") return true;
            if (!double.TryParse(s, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out double x)) return false;
            v = x; return true;
        }

        private DiaChatKhaiBao DocBang(List<string> loi)
        {
            var d = new DiaChatKhaiBao { Nguon = _nguon ?? "người dùng nhập", LaMau = _laMau, MoTa = _moTa, Lop = new List<LopDatKhaiBao>() };
            double? O(TextBox o, string ten) { if (!So(o.Text, out var v)) loi.Add($"{ten}: \"{o.Text}\" không phải số."); return v * 1000; }
            d.MucNuocNgam = O(_nuoc, "Mực nước ngầm"); d.CaoDoMiengHo = O(_mieng, "Miệng hố khoan"); d.ChieuSauChonMong = O(_sau, "Đáy móng sâu");
            if (d.ChieuSauChonMong is <= 0) loi.Add("Đáy móng sâu phải lớn hơn 0.");
            foreach (DataGridViewRow h in _luoi.Rows)
            {
                if (h.IsNewRow) continue;
                var l = new LopDatKhaiBao { Ma = h.Cells[CotMa].Value?.ToString()?.Trim() ?? "", MoTa = h.Cells[CotMoTa].Value?.ToString()?.Trim() ?? "" };
                string ten = h.Cells[CotLoai].Value?.ToString() ?? "";
                l.Loai = CacLoai.FirstOrDefault(x => NenDat.TenLoai(x) == ten);
                for (int c = 0; c < CacCot.Length; c++)
                {
                    if (!So(h.Cells[CotSo + c].Value, out var v)) loi.Add($"Lớp {l.Ma}, {CacCot[c].Ten}: \"{h.Cells[CotSo + c].Value}\" không phải số.");
                    Dat(l, CacCot[c].C, v);
                }
                d.Lop.Add(l);
            }
            return d;
        }

        // ---------------- Kết quả ----------------

        private void TinhLai()
        {
            if (_dangNap) return;
            var loi = new List<string>();
            var d = DocBang(loi);
            loi.AddRange(NenDat.KiemTra(d));
            _kq.Clear();
            void Dong(string s, Color mau, bool dam = false)
            {
                _kq.SelectionStart = _kq.TextLength; _kq.SelectionLength = 0;
                _kq.SelectionColor = mau; _kq.SelectionFont = KieuDang.Phong(dam ? 10f : 9.5f, dam);
                _kq.AppendText(s + "\n");
            }
            var nen = loi.Count == 0 ? NenDat.Tinh(d, _sauMacDinh, CanhCoc, _loaiMong, LoaiCoc) : null;
            _ap.Enabled = nen != null;
            if (nen == null) { if (d.Lop!.Count > 0) { Dong("Chưa tính được, cần bổ sung:", KieuDang.Loi, true); foreach (var l in loi) Dong("• " + l, KieuDang.Loi); } }
            else
            {
                if (nen.NenDungCoc) Dong("Dùng móng cọc", KieuDang.Tot, true); else Dong("Dùng được móng nông", KieuDang.Tot, true);
                if (nen.NenDungCoc) Dong("Lý do: " + nen.LyDo + ".", KieuDang.Chu);
                if (nen.R is double r) Dong($"Sức chịu tải nền R = {S(r)} kPa tại độ sâu {S(nen.SauDayMong)} m ({nen.CanCuR}).", KieuDang.Chu);
                if (nen.Coc is { } c) Dong($"{(nen.NenDungCoc ? "Dùng" : "Nếu dùng cọc:")} {c.Ten}, dài {S(c.ChieuDai / 1000)} m, mũi trong {c.LopMui}, sức chịu tải {S(c.SucChiuTai)} kN.", KieuDang.Chu);
                if (_loaiMong != LoaiMong.TuDong) Dong($"Phương án đang chọn sẵn loại móng ở trang Kết cấu, phần mềm giữ lựa chọn đó.", KieuDang.ChuPhu);
            }
            var cb = _canhBaoDoc.Concat(nen?.CanhBao ?? new List<string>()).ToList();
            if (cb.Count > 0) { Dong("Cần chú ý", KieuDang.Nhac, true); foreach (var x in cb) Dong("• " + x, KieuDang.Nhac); }
            if (nen != null && nen.DienGiai.Count + (nen.Coc?.DienGiai.Count ?? 0) > 0)
            {
                Dong("Cách tính", KieuDang.ChuPhu, true);
                foreach (var x in nen.DienGiai.Concat(nen.Coc?.DienGiai ?? new List<string>())) Dong("• " + x, KieuDang.ChuPhu);
            }
            var dc = nen == null ? new List<string>() : nen.DoiChieu.Concat(nen.Coc?.DoiChieu ?? new List<string>()).ToList();
            if (dc.Count > 0) { Dong("Mức đối chiếu với tiêu chuẩn", KieuDang.Nhac, true); foreach (var x in dc) Dong("• " + x, KieuDang.Nhac); }
            _kq.SelectionStart = 0; _kq.ScrollToCaret();
        }

        private void ApDung()
        {
            if (!_luoi.EndEdit() || !ValidateChildren()) return;
            var loi = new List<string>();
            var d = DocBang(loi);
            loi.AddRange(NenDat.KiemTra(d));
            if (loi.Count > 0) { TinhLai(); return; }
            DiaChat = d;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
