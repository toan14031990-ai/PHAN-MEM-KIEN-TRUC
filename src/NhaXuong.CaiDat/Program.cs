using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using NhaXuong.Core;
using NhaXuong.UngDung.CapNhat;

namespace NhaXuong.CaiDat
{
    internal static class Program
    {
        /// <summary>NhaXuong_CaiDat.exe [/go] [/im]: /go gỡ, /im làm không hỏi (mã thoát 0 là xong, 1 là lỗi).</summary>
        [STAThread]
        private static int Main(string[] args)
        {
            bool go = args.Contains("/go"), im = args.Contains("/im");
            NhatKy.Ghi($"mở bộ cài {ViecCai.PhienBan}, tham số [{string.Join(" ", args)}], AutoCAD {(ViecCai.AutoCadDangMo ? "đang mở" : "không mở")}, Revit 2026 {(AddinRevit.CoRevit() ? "có" : "không")}");
            if (im)
            {
                try { if (go) ViecCai.Go(); else ViecCai.Cai(); return 0; }
                catch (Exception e) { Console.Error.WriteLine(e.Message); return 1; }
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.AddMessageFilter(new NhatKy.LocThongDiep());
            Application.Run(new CuaSoCai(go));
            return 0;
        }
    }

    internal sealed class CuaSoCai : Form
    {
        private readonly bool _go;
        private readonly Label _tieuDe = new() { Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.FromArgb(22, 45, 61) };
        private readonly Label _noiDung = new() { Font = new Font("Segoe UI", 10f), ForeColor = Color.FromArgb(91, 107, 120) };
        private readonly Button _lam = new() { Font = new Font("Segoe UI", 10f, FontStyle.Bold), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(0, 122, 102), ForeColor = Color.White };
        private readonly Button _dong = new() { Font = new Font("Segoe UI", 10f), FlatStyle = FlatStyle.Flat, Text = "Đóng", BackColor = Color.White };

        public CuaSoCai(bool go)
        {
            _go = go;
            Text = TenPhanMem.Ten;
            BackColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleDimensions = new SizeF(96f, 96f);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(500, 376);
            _tieuDe.SetBounds(28, 24, 444, 34);
            _noiDung.SetBounds(28, 66, 444, 146);
            _lam.SetBounds(28, 226, 150, 40);
            _dong.SetBounds(190, 226, 100, 40);
            _lam.FlatAppearance.BorderSize = 0;
            _dong.FlatAppearance.BorderColor = Color.FromArgb(196, 206, 214);
            var lienHe = new Label { Text = TenPhanMem.LienHe, Font = _noiDung.Font, ForeColor = _noiDung.ForeColor, Bounds = new Rectangle(28, 280, 444, 24) };
            var nhanHieu = new Label { Text = TenPhanMem.NhanHieu, Font = new Font("Segoe UI", 8f), ForeColor = _noiDung.ForeColor, Bounds = new Rectangle(28, 310, 444, 54) };
            Controls.AddRange(new Control[] { _tieuDe, _noiDung, _lam, _dong, lienHe, nhanHieu });
            CancelButton = _dong;
            _dong.Click += (_, _) => Close();
            Shown += (_, _) => NhatKy.Ghi("hiện màn hình có nút " + _lam.Text);
            _lam.Click += async (_, e) =>
            {
                NhatKy.Ghi($"nút {_lam.Text} được bấm bằng {(e is MouseEventArgs ? "chuột" : "phím hoặc chương trình")}");
                await Lam();
            };

            if (go)
            {
                _tieuDe.Text = "Gỡ " + TenPhanMem.Ten;
                _noiDung.Text = "Đóng AutoCAD và Revit trước khi gỡ. Bản vẽ và phương án anh/chị đã lưu vẫn còn nguyên.";
                _lam.Text = "Gỡ";
            }
            else
            {
                _tieuDe.Text = $"Cài {TenPhanMem.Ten} {ViecCai.PhienBan}";
                _noiDung.Text = (ViecCai.CoAutoCad() ? "" : "Không thấy AutoCAD 2017–2027 trong máy này. Phần vẽ cần AutoCAD bản đầy đủ, không chạy với AutoCAD LT.\n\n")
                    + $"Phần mềm chạy trong AutoCAD{(AddinRevit.CoRevit() ? ", kèm add-in cho Revit 2026," : "")} và tự cập nhật khi có bản mới. Bộ cài thêm thư mục của phần mềm vào danh sách tin cậy của AutoCAD.\n\n"
                    + "Đây là công cụ hỗ trợ thiết kế: bản vẽ phải có kỹ sư kiểm tra và ký.";
                _lam.Text = "Cài đặt";
            }
        }

        // Bỏ qua phím Enter: người mở bộ cài bằng Enter mà giữ phím hơi lâu sẽ cài luôn, chưa kịp đọc. Bàn phím vẫn dùng được Tab, phím cách, Esc.
        protected override bool ProcessDialogKey(Keys phim) => (phim & Keys.KeyCode) == Keys.Enter || base.ProcessDialogKey(phim);

        private async Task Lam()
        {
            _lam.Enabled = _dong.Enabled = false;
            _noiDung.Text = _go ? "Đang gỡ…" : "Đang cài…";
            try
            {
                await Task.Run(() => { if (_go) ViecCai.Go(); else ViecCai.Cai(); });
                _tieuDe.Text = _go ? "Đã gỡ xong" : "Đã cài xong";
                _noiDung.Text = _go ? "" : (ViecCai.AutoCadDangMo ? "Đóng AutoCAD rồi mở lại" : "Mở AutoCAD") + ", gõ NHAXUONG và đăng nhập bằng tài khoản Google."
                    + (AddinRevit.CoRevit() ? $"\n\nTrong Revit 2026: đóng mở lại Revit, dùng tab {TenPhanMem.Ten}." : "")
                    + "\n\nNếu máy hỏi về tệp chưa tin cậy, chọn \"Always Load\".";
                NhatKy.Ghi(_tieuDe.Text);
                _lam.Visible = false;
                _dong.Left = _lam.Left;
            }
            catch (Exception e)
            {
                NhatKy.Ghi("lỗi: " + e);
                _tieuDe.Text = _go ? "Chưa gỡ được" : "Chưa cài được";
                _noiDung.Text = e.Message;
                _lam.Text = "Thử lại";
                _lam.Enabled = true;
            }
            _dong.Enabled = true;
        }
    }
}
