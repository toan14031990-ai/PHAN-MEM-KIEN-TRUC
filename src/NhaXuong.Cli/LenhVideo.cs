using System;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.DuToan.MoHinh.TienDo;
using NhaXuong.UngDung;
using NhaXuong.VideoThiCong;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong video &lt;tệp.json&gt; --xuat &lt;tên.mp4&gt;</c>: tự dựng cảnh thi công từ mô hình và tiến độ, quay bằng Chrome, lưu MP4.</summary>
    public static class LenhVideo
    {
        public const string HuongDan = @"Video trình tự thi công từ mô hình:
  nhaxuong video <tệp.json> --xuat <tên.mp4> [tuỳ chọn]
      Dựng cảnh từ móng tới hoàn thiện có máy đào, xe ben, bơm bê tông, cẩu, dàn giáo, thợ; ngày và tên việc lấy từ tiến độ thi công.
      Mở một trang trong Google Chrome để quay rồi tự lưu tệp MP4; để trang đó mở tới khi quay xong.

Tuỳ chọn:
  --giay <20..180>           Độ dài video (mặc định 60)
  --nhac <tệp>               Nhạc nền MP3, M4A, WAV; ngắn hơn video thì phát lại, nhỏ dần ở cuối (mặc định không nhạc)
  --khong-chu                Không ghi ngày, tên việc lên hình
  --khong-mua                Trời nắng suốt, không có đợt mưa minh hoạ
  --khong-lan-can            Không dựng khu công nghiệp xung quanh
  --khong-canh-quan          Không dựng sân, hàng rào, đường, xe trước nhà
  --co <1080|1440|2160>      Số dòng của hình 16:9 (mặc định 1080)
  --khoi-cong <dd/MM/yyyy>   Ngày khởi công, ảnh hưởng ngày nghỉ (mặc định thứ Hai tuần sau)
  --lam-chu-nhat             Làm cả chủ nhật
  --khong-mo                 Chỉ in địa chỉ trang quay, không mở Chrome";

        public static int Chay(string[] args)
        {
            if (args.Length == 0 || args[0] is "-h" or "--help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            string? tep = null, xuat = null;
            var tc = new TuyChonVideo();
            var ttd = new TuyChonXuatTienDo { CauHinh = CauHinhTienDo.MacDinh() };
            bool mo = true;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                string GiaTri() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"Tuỳ chọn {a} cần một giá trị.");
                switch (a)
                {
                    case "--xuat": xuat = GiaTri(); break;
                    case "--giay": tc.ThoiLuong = int.TryParse(GiaTri(), out int g) && g is >= 20 and <= 180 ? g : throw new ArgumentException("--giay phải từ 20 tới 180."); break;
                    case "--nhac":
                        tc.TepNhac = Path.GetFullPath(GiaTri());
                        if (!File.Exists(tc.TepNhac)) throw new ArgumentException($"Không tìm thấy tệp nhạc '{tc.TepNhac}'.");
                        break;
                    case "--khong-chu": tc.CoChu = false; break;
                    case "--khong-mua": tc.CoMua = false; break;
                    case "--khong-lan-can": tc.LanCan = false; break;
                    case "--khong-canh-quan": tc.CanhQuan = false; break;
                    case "--co": tc.Cao = GiaTri() switch { "1080" => 1080, "1440" => 1440, "2160" => 2160, _ => throw new ArgumentException("--co phải là 1080, 1440 hoặc 2160.") }; tc.Rong = tc.Cao * 16 / 9; break;
                    case "--lam-chu-nhat": ttd.CauHinh.LamChuNhat = true; break;
                    case "--khong-mo": mo = false; break;
                    case "--khoi-cong":
                        var s = GiaTri();
                        ttd.KhoiCong = DateTime.TryParseExact(s, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d
                            : throw new ArgumentException($"Ngày khởi công '{s}' phải viết dạng ngày/tháng/năm, ví dụ 01/03/2027.");
                        break;
                    default:
                        if (a.StartsWith("-") || tep != null) throw new ArgumentException($"Không hiểu '{a}'.\n\n" + HuongDan);
                        tep = a; break;
                }
            }
            if (tep == null || xuat == null) throw new ArgumentException("Cách dùng: nhaxuong video <tệp.json> --xuat <tên.mp4>");
            if (!xuat.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase)) xuat += ".mp4";
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var doc = DocGhiMoHinh.DocTep(tep);
            var dung = doc.CongTrinh != null ? DungMoHinh.Dung(doc.CongTrinh) : null;
            foreach (var t in doc.ThongBao.Concat(dung?.ThongBao ?? Enumerable.Empty<ThongBao>()).Where(t => t.MucDo == MucDo.Loi)) Console.WriteLine(t);
            if (dung?.ThanhCong != true) { Console.WriteLine("=> Dữ liệu nhập có lỗi, không quay video."); return 2; }

            var m = dung.MoHinh!;
            var chuan = ChuanBanVe.MacDinh();
            ttd.MatTien.AddRange(KhoiLuongNgoaiThat.MatTienMaiDon(m, chuan));
            ttd.SanDuong.AddRange(KhoiLuongNgoaiThat.SanDuong(m));
            var tienDo = XuatTienDo.Lap(m, ttd);
            foreach (var cb in tienDo.CanhBao) Console.WriteLine("[CẢNH BÁO] " + cb);

            using var may = new MayChuVideo(GhiCanh.Ghi(m, chuan, tienDo, tc), xuat, tc.TepNhac);
            may.TienDo += p => { if (p % 10 == 0) Console.WriteLine($"Đang quay {p}%"); };
            Console.WriteLine($"Trang quay video: {may.DiaChi}");
            if (mo)
                try { TrinhDuyet.MoBangChrome(may.DiaChi); }
                catch (KhongCoChromeException ex) { Console.Error.WriteLine($"{ex.Message} Cài Chrome ở {TrinhDuyet.TrangTaiChrome} rồi chạy lại."); return 2; }
            try { Console.WriteLine($"=> Đã ghi {may.ChoAsync().GetAwaiter().GetResult()}"); return 0; }
            catch (InvalidOperationException ex) { Console.Error.WriteLine("Không quay được video: " + ex.Message); return 2; }
        }
    }
}
