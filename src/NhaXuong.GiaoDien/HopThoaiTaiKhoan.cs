using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using NhaXuong.UngDung;
using NhaXuong.UngDung.TaiKhoan;
using NhaXuong.Core;

namespace NhaXuong.GiaoDien
{
    /// <summary>Cửa vào phần mềm: hỏi tài khoản trước khi chạy lệnh, chưa được dùng thì mở hộp thoại đăng nhập.</summary>
    public static class CongTaiKhoan
    {
        private static KiemSoatTaiKhoan? _kiemSoat;
        internal static Action<string> MoTrinhDuyet = TrinhDuyet.MoBangChrome;
        internal static KiemSoatTaiKhoan KiemSoat => _kiemSoat ??= new KiemSoatTaiKhoan(
#if DEBUG
            new MayChuTaiKhoan(Environment.GetEnvironmentVariable("NHAXUONG_MAY_CHU")), // chạy thử với máy chủ giả, bản phát hành không có
#else
            new MayChuTaiKhoan(),
#endif
            new KhoPhien());

        /// <param name="hien">Cách mở hộp thoại (AutoCAD: Application.ShowModalDialog; chạy độc lập: ShowDialog).</param>
        public static bool ChoPhep(Func<Form, DialogResult> hien)
        {
            if (KiemSoat.VuaXacNhan) return true;
            // Task.Run: không chờ trên luồng giao diện của AutoCAD (tránh treo).
            var kq = Task.Run(() => KiemSoat.KiemTraAsync()).GetAwaiter().GetResult();
            if (kq.DuocDung) return true;
            using var f = new HopThoaiTaiKhoan(kq, chiXem: false);
            return hien(f) == DialogResult.OK;
        }

        /// <summary>Xem tài khoản đang dùng, hạn dùng, đổi tài khoản, đăng xuất.</summary>
        public static void XemTaiKhoan(Func<Form, DialogResult> hien)
        {
            var kq = Task.Run(() => KiemSoat.KiemTraAsync()).GetAwaiter().GetResult();
            using var f = new HopThoaiTaiKhoan(kq, chiXem: true);
            hien(f);
        }
    }

    /// <summary>Hộp thoại đăng nhập Google và xem tài khoản.</summary>
    public sealed class HopThoaiTaiKhoan : Form
    {
        private readonly bool _chiXem;
        private readonly Label _tieuDe = new() { AutoSize = false, Font = KieuDang.Phong(15f, true), ForeColor = KieuDang.Chu };
        private readonly Label _noiDung = new() { AutoSize = false, Font = KieuDang.Phong(10f), ForeColor = KieuDang.ChuPhu };
        private readonly FlowLayoutPanel _nut = new() { FlowDirection = FlowDirection.LeftToRight, WrapContents = false, BackColor = Color.White };
        private CancellationTokenSource? _huy;

        public HopThoaiTaiKhoan(KetQuaTaiKhoan kq, bool chiXem)
        {
            _chiXem = chiXem;
            Text = TenPhanMem.Ten + " – Tài khoản";
            Font = KieuDang.Phong(9.5f);
            BackColor = KieuDang.Nen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(480, 326);
            var tam = new TamTrang { Location = new Point(14, 14), Size = new Size(452, 298), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            _tieuDe.SetBounds(22, 20, 408, 32);
            _noiDung.SetBounds(22, 58, 408, 78);
            _nut.SetBounds(19, 146, 414, 44);
            var lienHe = new Label { Text = TenPhanMem.LienHe, Font = KieuDang.Phong(10f), ForeColor = KieuDang.ChuPhu, Bounds = new Rectangle(22, 198, 408, 24) };
            var nhanHieu = new Label { Text = TenPhanMem.NhanHieu, Font = KieuDang.Phong(8f), ForeColor = KieuDang.ChuPhu, Bounds = new Rectangle(22, 228, 408, 60) };
            tam.Controls.AddRange(new Control[] { _tieuDe, _noiDung, _nut, lienHe, nhanHieu });
            Controls.Add(tam);
            Hien(kq);
        }

        private void Hien(KetQuaTaiKhoan kq)
        {
            if (kq.DuocDung && !_chiXem) { DialogResult = DialogResult.OK; return; }
            _tieuDe.Text = kq.TrangThai switch
            {
                TrangThaiTaiKhoan.DuocDung => kq.TaiKhoan?.Email ?? "Đang dùng không có mạng",
                TrangThaiTaiKhoan.BiKhoa => "Tài khoản bị khoá",
                TrangThaiTaiKhoan.HetHan => "Hết hạn dùng",
                TrangThaiTaiKhoan.KhongCoMang => "Chưa kiểm tra được tài khoản",
                _ => "Đăng nhập để dùng phần mềm",
            };
            _noiDung.Text = kq.ThongBao;
            switch (kq.TrangThai)
            {
                case TrangThaiTaiKhoan.DuocDung: DatNut(("Đóng", true, Close), ("Đăng xuất", false, DangXuat)); break;
                case TrangThaiTaiKhoan.HetHan: DatNut(("Kiểm tra lại", true, KiemTraLai), ("Đổi tài khoản", false, DangNhap)); break;
                case TrangThaiTaiKhoan.KhongCoMang: DatNut(("Thử lại", true, KiemTraLai), ("Đăng nhập bằng Google", false, DangNhap)); break;
                case TrangThaiTaiKhoan.BiKhoa: DatNut(("Đổi tài khoản", true, DangNhap), ("Kiểm tra lại", false, KiemTraLai)); break;
                default: DatNut(("Đăng nhập bằng Google", true, DangNhap), ("Đóng", false, Close)); break;
            }
        }

        private void DatNut(params (string Chu, bool Chinh, Action Lam)[] ds)
        {
            // Dispose trì hoãn: nút cũ có thể đang chạy chính sự kiện Click này.
            var cu = new Control[_nut.Controls.Count];
            _nut.Controls.CopyTo(cu, 0);
            _nut.Controls.Clear();
            if (IsHandleCreated) BeginInvoke(new Action(() => { foreach (var c in cu) c.Dispose(); }));
            foreach (var (chu, chinh, lam) in ds)
            {
                var n = new NutBo(chu, chinh);
                n.Click += (_, _) => lam();
                _nut.Controls.Add(n);
            }
        }

        private void DangNhap() => DangNhap(CongTaiKhoan.MoTrinhDuyet);

        private async void DangNhap(Action<string> mo)
        {
            string? duongDan = null;
            _tieuDe.Text = "Đang chờ đăng nhập";
            _noiDung.Text = "Chọn tài khoản Google trong trang vừa mở. Xong thì cửa sổ này tự chạy tiếp.\nKhông thấy trang? Bấm Chép đường dẫn rồi dán vào Google Chrome.";
            await Chay(TimeSpan.FromMinutes(5), h => CongTaiKhoan.KiemSoat.DangNhapAsync(u => { duongDan = u; mo(u); }, h),
                ("Chép đường dẫn", false, () => { if (duongDan != null) ChepDuongDan(duongDan); }));
        }

        private void ChepDuongDan(string u)
        {
            try { Clipboard.SetText(u); _noiDung.Text = "Đã chép đường dẫn. Mở Google Chrome trên máy này, dán vào ô địa chỉ rồi chọn tài khoản."; }
            catch (System.Runtime.InteropServices.ExternalException) { _noiDung.Text = "Chưa chép được đường dẫn. Bấm lại lần nữa."; }
        }

        /// <summary>Không tự mở trình duyệt khác thay Chrome: người dùng cài Chrome hoặc tự chọn.</summary>
        private void HienKhongCoChrome()
        {
            _tieuDe.Text = "Máy này chưa có Google Chrome";
            _noiDung.Text = "Cài Google Chrome rồi bấm Thử lại. Không cài được thì đăng nhập bằng trình duyệt có sẵn của máy.";
            DatNut(("Thử lại", true, DangNhap),
                ("Tải Chrome", false, () => MoCuaMay(TrinhDuyet.TrangTaiChrome)),
                ("Trình duyệt khác", false, () => DangNhap(TrinhDuyet.MoBangTrinhDuyetCuaMay)));
        }

        private void MoCuaMay(string u)
        {
            try { TrinhDuyet.MoBangTrinhDuyetCuaMay(u); }
            catch (System.ComponentModel.Win32Exception e) { _noiDung.Text = "Không mở được trang: " + e.Message; }
        }

        private async void KiemTraLai()
        {
            _noiDung.Text = "Đang kiểm tra…";
            await Chay(TimeSpan.FromSeconds(20), h => CongTaiKhoan.KiemSoat.KiemTraAsync(h));
        }

        private async void DangXuat()
        {
            _noiDung.Text = "Đang đăng xuất…";
            await Chay(TimeSpan.FromSeconds(20), async h => { await CongTaiKhoan.KiemSoat.DangXuatAsync(); return await CongTaiKhoan.KiemSoat.KiemTraAsync(h); });
        }

        private async Task Chay(TimeSpan toiDa, Func<CancellationToken, Task<KetQuaTaiKhoan>> viec, params (string Chu, bool Chinh, Action Lam)[] nutThem)
        {
            using var huy = new CancellationTokenSource(toiDa);
            _huy = huy;
            var nut = new (string, bool, Action)[nutThem.Length + 1];
            nutThem.CopyTo(nut, 0);
            nut[nutThem.Length] = ("Huỷ", false, () => huy.Cancel());
            DatNut(nut);
            KetQuaTaiKhoan kq;
            try { kq = await viec(huy.Token); }
            catch (KhongCoChromeException) { if (!IsDisposed) HienKhongCoChrome(); return; }
            catch (OperationCanceledException) { kq = new(TrangThaiTaiKhoan.ChuaDangNhap, null, "Chưa đăng nhập xong. Bấm đăng nhập để thử lại."); }
            catch (Exception e) when (e is System.ComponentModel.Win32Exception or System.Net.Sockets.SocketException) { kq = new(TrangThaiTaiKhoan.ChuaDangNhap, null, "Không mở được trình duyệt để đăng nhập: " + e.Message); }
            finally { _huy = null; }
            if (IsDisposed) return;
            Hien(kq);
            Activate();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _huy?.Cancel();
            base.OnFormClosing(e);
        }
    }
}
