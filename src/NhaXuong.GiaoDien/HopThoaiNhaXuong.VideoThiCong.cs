using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.UngDung;
using NhaXuong.VideoThiCong;

namespace NhaXuong.GiaoDien
{
    public sealed partial class HopThoaiNhaXuong
    {
        private CuaSoQuayVideo? _dangQuay;

        private Button DungNutVideo()
        {
            var b = new NutBo("Video thi công…");
            _tip.SetToolTip(b, "Tự dựng và tự quay video trình tự thi công của phương án đang nhập, từ đào móng tới hoàn thiện: máy đào, bơm bê tông, cẩu, dàn giáo, thợ.\n" +
                "Ngày và tên việc lấy từ tiến độ thi công. Quay bằng Google Chrome, lưu tệp MP4; trong lúc quay vẫn làm việc khác được.");
            b.Click += (_, _) => HoiQuayVideo();
            return b;
        }

        private void HoiQuayVideo()
        {
            if (_dangQuay is { IsDisposed: false, DangChay: true }) { _dangQuay.Activate(); return; }
            ValidateChildren();
            KiemTraVaXemTruoc();
            if (KetQuaKiemTra?.ThanhCong != true) { MessageBox.Show(this, "Dữ liệu còn lỗi, hãy sửa trước khi quay video.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            using var hoi = new HopThoaiVideo();
            if (hoi.ShowDialog(this) != DialogResult.OK) return;
            string goiY = PhuongAn.DuongDanTep != null ? Path.GetFileNameWithoutExtension(PhuongAn.DuongDanTep) : PhuongAn.CongTrinh.ThongTin.MaHoSo is { Length: > 0 } m ? m : "nha_xuong";
            using var d = new SaveFileDialog { Filter = "Video MP4 (*.mp4)|*.mp4", FileName = goiY + "_THI-CONG.mp4", Title = "Lưu video thi công" };
            if (d.ShowDialog(this) != DialogResult.OK) return;
            MayChuVideo may;
            try
            {
                Cursor = Cursors.WaitCursor;
                may = ChuanBiVideo(d.FileName, hoi.TuyChon, hoi.KhoiCong, hoi.LamChuNhat);
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException or FormatException or SocketException or System.Text.Json.JsonException)
            {
                MessageBox.Show(this, "Không quay được video: " + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally { Cursor = Cursors.Default; }
            _dangQuay = new CuaSoQuayVideo(may);
            _dangQuay.Show(this);
        }

        /// <summary>Đóng hộp thoại chính là phần mềm thôi nhận video, nên hỏi khi đang quay dở.</summary>
        private bool DungQuayVideoDeDong() => _dangQuay is not { IsDisposed: false, DangChay: true } ||
            MessageBox.Show(this, "Video thi công chưa quay xong, đóng hộp thoại này là dừng quay. Vẫn đóng?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>Dựng cảnh thi công của phương án đang nhập (đã kiểm tra không lỗi) và mở máy chủ trên máy này; chưa mở Chrome.</summary>
        public MayChuVideo ChuanBiVideo(string tepMp4, TuyChonVideo tc, DateTime khoiCong, bool lamChuNhat = false)
        {
            var m = KetQuaKiemTra!.MoHinh!;
            var chuan = ChuanDangChon();
            return new MayChuVideo(GhiCanh.Ghi(m, chuan, XuatTienDo.Lap(m, TuyChonTienDo(khoiCong, lamChuNhat, chuan)), tc), tepMp4, tc.TepNhac);
        }
    }

    /// <summary>Hỏi độ dài, có chữ, có sân vườn không, ngày khởi công, nhạc nền.</summary>
    public sealed class HopThoaiVideo : Form
    {
        private static readonly int[] DoDai = { 30, 60, 90, 120 };
        private readonly ComboBox _dai = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly DateTimePicker _ngay = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 140 };
        private readonly CheckBox _chuNhat = new() { Text = "Làm cả chủ nhật", AutoSize = true };
        private readonly CheckBox _chu = new() { Text = "Ghi ngày tháng, số ngày còn lại, tên việc lên hình", AutoSize = true, Checked = true };
        private readonly CheckBox _mua = new() { Text = "Có nắng có mưa (minh hoạ, tiến độ không tính ngày mưa)", AutoSize = true, Checked = true };
        private readonly CheckBox _canhQuan = new() { Text = "Có sân, hàng rào, đường trước nhà ở đoạn cuối", AutoSize = true, Checked = true };
        private readonly CheckBox _lanCan = new() { Text = "Có khu nhà xưởng, đường, xe chạy xung quanh", AutoSize = true, Checked = true };

        private readonly TextBox _nhac = new() { Width = 178, ReadOnly = true, BackColor = Color.White };
        private string? _tepNhac = NhacNen.Doc();

        public TuyChonVideo TuyChon => new() { TepNhac = _tepNhac, ThoiLuong = DoDai[_dai.SelectedIndex], CoChu = _chu.Checked, CoMua = _mua.Checked, CanhQuan = _canhQuan.Checked, LanCan = _lanCan.Checked };
        public DateTime KhoiCong => _ngay.Value.Date;
        public bool LamChuNhat => _chuNhat.Checked;

        public HopThoaiVideo()
        {
            Text = "Video thi công";
            Font = KieuDang.Phong(9.5f);
            BackColor = Color.White;
            ForeColor = KieuDang.Chu;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(430, 382);
            foreach (int g in DoDai) _dai.Items.Add($"{g} giây");
            _dai.SelectedIndex = 1;
            _dai.Location = new Point(150, 20);
            _ngay.Value = XuatTienDo.KhoiCongMacDinh(DateTime.Today);
            _ngay.Location = new Point(150, 54);
            _nhac.Location = new Point(150, 88);
            var chonNhac = new NutBo("Chọn…") { Location = new Point(334, 84), Width = 78 };
            var boNhac = new NutBo("Bỏ nhạc") { Location = new Point(334, 118), Width = 78 };
            HienNhac();
            chonNhac.Click += (_, _) => ChonNhac();
            boNhac.Click += (_, _) => { _tepNhac = null; HienNhac(); };
            _chuNhat.Location = new Point(22, 124);
            _chu.Location = new Point(22, 152);
            _mua.Location = new Point(22, 180);
            _canhQuan.Location = new Point(22, 208);
            _lanCan.Location = new Point(22, 236);
            var ghiChu = new Label
            {
                Text = "Phần mềm mở một trang Google Chrome để quay. Để trang đó mở tới khi quay xong, trong lúc đó vẫn làm việc khác được.",
                ForeColor = KieuDang.ChuPhu, Bounds = new Rectangle(22, 268, 390, 44),
            };
            var quay = new NutBo("Quay video…", true) { DialogResult = DialogResult.OK, Location = new Point(22, 326) };
            var huy = new NutBo("Huỷ") { DialogResult = DialogResult.Cancel, Location = new Point(150, 326) };
            Controls.AddRange(new Control[]
            {
                new Label { Text = "Độ dài", AutoSize = true, Location = new Point(22, 24) }, _dai,
                new Label { Text = "Ngày khởi công", AutoSize = true, Location = new Point(22, 58) }, _ngay,
                new Label { Text = "Nhạc nền", AutoSize = true, Location = new Point(22, 92) }, _nhac, chonNhac, boNhac, _chuNhat, _chu, _mua, _canhQuan, _lanCan, ghiChu, quay, huy,
            });
            AcceptButton = quay;
            CancelButton = huy;
        }

        private void HienNhac() => _nhac.Text = _tepNhac == null ? "Không có nhạc" : Path.GetFileName(_tepNhac);

        private void ChonNhac()
        {
            using var d = new OpenFileDialog { Filter = "Tệp nhạc (*.mp3;*.m4a;*.wav;*.aac;*.ogg;*.flac)|*.mp3;*.m4a;*.wav;*.aac;*.ogg;*.flac", Title = "Chọn nhạc nền cho video" };
            if (_tepNhac != null) { d.InitialDirectory = Path.GetDirectoryName(_tepNhac); d.FileName = Path.GetFileName(_tepNhac); }
            if (d.ShowDialog(this) != DialogResult.OK) return;
            _tepNhac = d.FileName;
            HienNhac();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (DialogResult == DialogResult.OK) NhacNen.Ghi(_tepNhac);
            base.OnFormClosed(e);
        }
    }

    /// <summary>Nhớ tệp nhạc nền dùng lần trước trên máy này, để lần sau khỏi chọn lại.</summary>
    internal static class NhacNen
    {
        private static readonly string _tep = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NhaXuong", "nhac_nen_video.txt");

        /// <summary>null khi chưa chọn, đã bỏ nhạc, hoặc tệp không còn ở chỗ cũ.</summary>
        public static string? Doc()
        {
            try { return File.Exists(_tep) && File.ReadAllText(_tep).Trim() is { Length: > 0 } t && File.Exists(t) ? t : null; }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return null; }
        }

        public static void Ghi(string? tepNhac)
        {
            try { Directory.CreateDirectory(Path.GetDirectoryName(_tep)!); File.WriteAllText(_tep, tepNhac ?? ""); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException) { /* không nhớ được thì lần sau chọn lại */ }
        }
    }

    /// <summary>Theo dõi việc quay đang chạy trong Chrome. Không khoá hộp thoại chính; đóng cửa sổ này là dừng nhận video.</summary>
    public sealed class CuaSoQuayVideo : Form
    {
        private readonly MayChuVideo _may;
        private readonly Label _tieuDe = new() { Bounds = new Rectangle(22, 18, 400, 26) };
        private readonly Label _noiDung = new() { Bounds = new Rectangle(22, 48, 400, 62), ForeColor = KieuDang.ChuPhu };
        private readonly ProgressBar _thanh = new() { Bounds = new Rectangle(22, 116, 400, 12) };
        private readonly FlowLayoutPanel _nut = new() { Bounds = new Rectangle(18, 140, 408, 44) };
        private readonly Timer _dongHo = new() { Interval = 1000 };
        private readonly Stopwatch _chay = new();
        private readonly bool _tuMo;
        private int _phanTram;

        public bool DangChay { get; private set; } = true;

        /// <param name="tuMo">false: không tự mở Chrome khi hiện cửa sổ (dùng khi thử).</param>
        public CuaSoQuayVideo(MayChuVideo may, bool tuMo = true)
        {
            _may = may;
            _tuMo = tuMo;
            Text = "Video thi công";
            Font = KieuDang.Phong(9.5f);
            _tieuDe.Font = KieuDang.Phong(11f, true);
            BackColor = Color.White;
            ForeColor = KieuDang.Chu;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(444, 196);
            Controls.AddRange(new Control[] { _tieuDe, _noiDung, _thanh, _nut });
            may.TienDo += p => TrenGiaoDien(() =>
            {
                if (!DangChay) return;
                if (!_chay.IsRunning) { _chay.Start(); _dongHo.Start(); }
                if (p < _phanTram) _chay.Restart(); // trang quay được mở lại, tính từ đầu
                _phanTram = p;
                _tieuDe.Text = $"Đang quay {p}%";
                _thanh.Value = p;
                HienThoiGian();
            });
            _dongHo.Tick += (_, _) => HienThoiGian();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _tieuDe.Text = "Đang dựng cảnh…";
            _noiDung.Text = "Đang quay trong Google Chrome. Để trang đó mở tới khi quay xong.";
            DatNut(("Mở lại trang quay", false, MoTrang), ("Dừng", false, Close));
            if (_tuMo) MoTrang();
            string tep;
            try { tep = await _may.ChoAsync(); }
            catch (OperationCanceledException) { return; }
            catch (InvalidOperationException ex) { Xong("Không quay được video", ex.Message); return; }
            _thanh.Value = 100;
            Xong("Đã lưu video", tep, ("Mở thư mục", true, () => MoThuMuc(tep)));
        }

        private void HienThoiGian()
        {
            double daQuay = _chay.Elapsed.TotalSeconds;
            _noiDung.Text = $"Đã quay {PhutGiay(daQuay)}" + (_phanTram >= 2 ? $", còn khoảng {PhutGiay(daQuay / _phanTram * (100 - _phanTram))}" : "") +
                ".\nĐể trang Google Chrome mở tới khi quay xong.";
        }

        private static string PhutGiay(double s) => $"{(int)s / 60}:{(int)s % 60:00}";

        private void Xong(string tieuDe, string noiDung, params (string Chu, bool Chinh, Action Lam)[] nut)
        {
            if (IsDisposed) return;
            DangChay = false;
            _dongHo.Stop();
            _may.Dispose();
            _tieuDe.Text = tieuDe;
            _noiDung.Text = noiDung;
            DatNut(nut);
            ThemNut("Đóng", false, Close);
            Activate();
        }

        private void MoTrang()
        {
            try { TrinhDuyet.MoBangChrome(_may.DiaChi); }
            catch (KhongCoChromeException)
            {
                // Không tự mở trình duyệt khác thay Chrome: người dùng cài Chrome hoặc tự chọn.
                _tieuDe.Text = "Máy này chưa có Google Chrome";
                _noiDung.Text = "Cài Google Chrome rồi bấm Thử lại. Không cài được thì quay bằng trình duyệt có sẵn của máy (Microsoft Edge).";
                DatNut(("Thử lại", true, MoTrang), ("Tải Chrome", false, () => MoCuaMay(TrinhDuyet.TrangTaiChrome)), ("Trình duyệt khác", false, () => MoCuaMay(_may.DiaChi)));
            }
            catch (Win32Exception ex) { _noiDung.Text = "Không mở được Google Chrome: " + ex.Message; }
        }

        private void MoCuaMay(string u)
        {
            try { TrinhDuyet.MoBangTrinhDuyetCuaMay(u); }
            catch (Win32Exception ex) { _noiDung.Text = "Không mở được trang: " + ex.Message; }
        }

        private void MoThuMuc(string tep)
        {
            try { Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{tep}\"") { UseShellExecute = false })?.Dispose(); }
            catch (Win32Exception ex) { _noiDung.Text = "Không mở được thư mục: " + ex.Message; }
        }

        private void DatNut(params (string Chu, bool Chinh, Action Lam)[] nut)
        {
            foreach (Control c in _nut.Controls) c.Enabled = false; // nút vừa bấm chưa xử lý xong, để hệ thống tự dọn
            _nut.Controls.Clear();
            foreach (var (chu, chinh, lam) in nut) ThemNut(chu, chinh, lam);
        }

        private void ThemNut(string chu, bool chinh, Action lam)
        {
            var b = new NutBo(chu, chinh);
            b.Click += (_, _) => lam();
            _nut.Controls.Add(b);
        }

        private void TrenGiaoDien(Action viec)
        {
            try { if (IsHandleCreated && !IsDisposed) BeginInvoke(viec); }
            catch (InvalidOperationException) { /* cửa sổ vừa đóng */ }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (DangChay && e.CloseReason == CloseReason.UserClosing && MessageBox.Show(this, "Video chưa quay xong. Dừng quay?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) e.Cancel = true;
            base.OnFormClosing(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { DangChay = false; _dongHo.Dispose(); _may.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
