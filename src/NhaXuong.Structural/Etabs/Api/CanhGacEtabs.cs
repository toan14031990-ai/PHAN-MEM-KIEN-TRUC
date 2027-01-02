using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

namespace NhaXuong.Structural.Etabs.Api
{
    /// <summary>Canh các bước ETABS chạy lâu (phân tích, thiết kế). ETABS 22 treo ở "Refreshing Window" khi cửa sổ bị thu nhỏ lúc thiết kế
    /// (gặp 25/12/2026, nhà 24 × 72 m): trong lúc chờ, cứ 2 giây mở lại cửa sổ ETABS bị thu nhỏ (không cướp tiêu điểm của người dùng).
    /// Quá giới hạn thời gian: nếu phần mềm tự mở ETABS thì đóng tiến trình đó để lời gọi API trả về và báo lỗi rõ; nếu gắn vào ETABS
    /// người dùng đang mở thì không đóng, chỉ ghi cảnh báo và chờ tiếp.</summary>
    public sealed class CanhGacEtabs
    {
        private readonly int? _pid;
        private readonly bool _duocDong;
        private readonly Action<string>? _ghi;

        /// <summary>Mở lại cửa sổ ETABS bị thu nhỏ, trả về số cửa sổ đã mở. Thay được khi kiểm thử.</summary>
        public Func<int> MoLaiCuaSo { get; set; }
        /// <summary>Đóng tiến trình ETABS (chỉ gọi khi phần mềm tự mở). Thay được khi kiểm thử.</summary>
        public Action DongTienTrinh { get; set; }
        /// <summary>Chu kỳ canh (mặc định 2 s).</summary>
        public TimeSpan ChuKy { get; set; } = TimeSpan.FromSeconds(2);
        public List<string> CanhBao { get; } = new();

        public CanhGacEtabs(int? pid, bool duocDong, Action<string>? ghi = null)
        {
            _pid = pid; _duocDong = duocDong && pid.HasValue; _ghi = ghi;
            MoLaiCuaSo = () => MoLaiCuaSoThuNho(_pid);
            DongTienTrinh = () => { if (_pid.HasValue) try { Process.GetProcessById(_pid.Value).Kill(); } catch (Exception) { } };
        }

        /// <summary>Chạy <paramref name="f"/> (lời gọi API, chạy trên luồng hiện tại) dưới sự canh gác. <paramref name="gioiHanPhut"/> ≤ 0: không giới hạn.</summary>
        public T Chay<T>(string viec, double gioiHanPhut, Func<T> f)
        {
            var batDau = DateTime.UtcNow;
            int daDong = 0, daBao = 0;
            using var hen = new Timer(_ =>
            {
                try
                {
                    int n = MoLaiCuaSo();
                    if (n > 0) Ghi($"  Cửa sổ ETABS đang thu nhỏ trong lúc {viec}: đã mở lại để ETABS chạy tiếp.");
                }
                catch (Exception) { }
                if (gioiHanPhut > 0 && DateTime.UtcNow - batDau > TimeSpan.FromMinutes(gioiHanPhut))
                {
                    if (_duocDong) { if (Interlocked.Exchange(ref daDong, 1) == 0) { Ghi($"  [LỖI] {viec} quá {gioiHanPhut:0.#} phút: đóng ETABS do phần mềm mở."); DongTienTrinh(); } }
                    else if (Interlocked.Exchange(ref daBao, 1) == 0)
                    {
                        string s = $"{viec} đã quá {gioiHanPhut:0.#} phút. ETABS là phiên người dùng đang mở nên phần mềm không đóng: xem cửa sổ ETABS (có hộp thoại đang chờ? cửa sổ bị ẩn?).";
                        lock (CanhBao) CanhBao.Add(s);
                        Ghi("  [CẢNH BÁO] " + s);
                    }
                }
            }, null, ChuKy, ChuKy);
            T kq;
            try { kq = f(); }
            catch (Exception ex) when (Volatile.Read(ref daDong) == 1)
            {
                throw new EtabsException(ThongBaoQuaGio(viec, gioiHanPhut), ex);
            }
            if (Volatile.Read(ref daDong) == 1) throw new EtabsException(ThongBaoQuaGio(viec, gioiHanPhut));
            return kq;
        }

        public void Chay(string viec, double gioiHanPhut, Action f) => Chay(viec, gioiHanPhut, () => { f(); return 0; });

        private static string ThongBaoQuaGio(string viec, double phut) =>
            $"{viec} không xong sau {phut:0.#} phút nên phần mềm đã đóng ETABS do nó mở. Mô hình đã lưu trước bước này vẫn còn trong tệp .EDB. " +
            "Thường do cửa sổ ETABS bị thu nhỏ hoặc có hộp thoại ETABS đang chờ bấm. Chạy lại và để cửa sổ ETABS mở; nếu mô hình lớn thật sự cần lâu hơn thì tăng gioiHanThietKePhut / gioiHanPhanTichPhut trong etabs.json.";

        private void Ghi(string s) { try { _ghi?.Invoke(s); } catch (Exception) { } }

        // ───────────────────────── Win32 ─────────────────────────

        /// <summary>Các tiến trình ETABS đang chạy (để biết tiến trình nào do phần mềm vừa mở).</summary>
        public static HashSet<int> TienTrinhEtabs()
        {
            try { return new HashSet<int>(Process.GetProcessesByName("ETABS").Select(p => p.Id)); }
            catch (Exception) { return new HashSet<int>(); }
        }

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc cb, IntPtr lParam);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint pid);
        [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);
        private const int SW_SHOWNOACTIVATE = 4;

        /// <summary>Mở lại (không kích hoạt) các cửa sổ chính đang thu nhỏ của tiến trình <paramref name="pid"/>; null: mọi tiến trình ETABS.
        /// Cửa sổ đã ẩn bằng cOAPI.Hide (hienCuaSo = false) thì không đụng tới.</summary>
        public static int MoLaiCuaSoThuNho(int? pid)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) return 0;
            var ds = pid.HasValue ? new HashSet<int> { pid.Value } : TienTrinhEtabs();
            if (ds.Count == 0) return 0;
            int n = 0;
            EnumWindows((h, _) =>
            {
                GetWindowThreadProcessId(h, out uint p);
                if (ds.Contains((int)p) && IsWindowVisible(h) && IsIconic(h)) { ShowWindowAsync(h, SW_SHOWNOACTIVATE); n++; }
                return true;
            }, IntPtr.Zero);
            return n;
        }
    }
}
