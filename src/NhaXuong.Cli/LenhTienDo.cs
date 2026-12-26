using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.SongNgu;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.DuToan.MoHinh.CauHinh;
using NhaXuong.DuToan.MoHinh.TienDo;

namespace NhaXuong.Cli
{
    /// <summary>Lệnh <c>nhaxuong tiendo &lt;tệp.json&gt; --xuat &lt;tên.xlsx&gt;</c>: tiến độ thi công từ khối lượng của mô hình, ra Excel và Microsoft Project.</summary>
    public static class LenhTienDo
    {
        public const string HuongDan = @"Tiến độ thi công từ mô hình:
  nhaxuong tiendo <tệp.json> --xuat <tên.xlsx> [tuỳ chọn]
      Bóc khối lượng, xếp vào trình tự thi công, tính số ngày theo định mức và tổ đội, tìm đường găng. Ghi:
        <tên>.xlsx   Biểu đồ ngang + nhân lực, tổ đội và năng suất (sửa được, tự tính lại), máy móc, ngày nghỉ
        <tên>.xml    Tệp trao đổi của Microsoft Project: trong Project chọn File > Open, mở tệp này
  nhaxuong tiendo --xuat-cau-hinh <thư mục>   Xuất tien_do.json (trình tự, tổ đội, máy, ngày nghỉ) để sửa

Tuỳ chọn:
  --khoi-cong <dd/MM/yyyy>   Ngày khởi công (mặc định thứ Hai tuần sau)
  --song-ngu <trung|anh|han> Ghi thêm bản dịch dưới chữ Việt
  --lam-chu-nhat             Làm cả chủ nhật
  --cau-hinh <tệp.json>      Trình tự và tổ đội đã sửa (mặc định tien_do.json nhúng sẵn)";

        public static int Chay(string[] args)
        {
            if (args.Length == 0 || args[0] is "-h" or "--help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            string? tep = null, xuat = null, cauHinh = null, xch = null;
            DateTime? khoiCong = null;
            bool chuNhat = false;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i];
                string GiaTri() => i + 1 < args.Length ? args[++i] : throw new ArgumentException($"Tuỳ chọn {a} cần một giá trị.");
                switch (a)
                {
                    case "--xuat": xuat = GiaTri(); break;
                    case "--cau-hinh": cauHinh = GiaTri(); break;
                    case "--xuat-cau-hinh": xch = GiaTri(); break;
                    case "--lam-chu-nhat": chuNhat = true; break;
                    case "--khoi-cong":
                        var s = GiaTri();
                        khoiCong = DateTime.TryParseExact(s, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d
                            : throw new ArgumentException($"Ngày khởi công '{s}' phải viết dạng ngày/tháng/năm, ví dụ 01/03/2027.");
                        break;
                    default:
                        if (a.StartsWith("-") || tep != null) throw new ArgumentException($"Không hiểu '{a}'.\n\n" + HuongDan);
                        tep = a; break;
                }
            }
            if (xch != null)
            {
                Directory.CreateDirectory(xch);
                File.WriteAllText(Path.Combine(xch, CauHinhTienDo.TenTep), CauHinhDuToanKt.DocTaiNguyen(CauHinhTienDo.TenTep), new UTF8Encoding(false));
                Console.WriteLine($"=> Đã xuất {CauHinhTienDo.TenTep} vào {xch}.");
                return 0;
            }
            if (tep == null || xuat == null) throw new ArgumentException("Cách dùng: nhaxuong tiendo <tệp.json> --xuat <tên.xlsx>");
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var doc = DocGhiMoHinh.DocTep(tep);
            var dung = doc.CongTrinh != null ? DungMoHinh.Dung(doc.CongTrinh) : null;
            foreach (var t in doc.ThongBao.Concat(dung?.ThongBao ?? Enumerable.Empty<ThongBao>()).Where(t => t.MucDo == MucDo.Loi)) Console.WriteLine(t);
            if (dung?.ThanhCong != true) { Console.WriteLine("=> Dữ liệu nhập có lỗi, không lập tiến độ."); return 2; }
            var m = dung.MoHinh!;

            var ch = cauHinh != null ? CauHinhTienDo.DocTep(cauHinh) : CauHinhTienDo.MacDinh();
            if (chuNhat) ch.LamChuNhat = true;
            var tc = new TuyChonXuatTienDo { KhoiCong = khoiCong, CauHinh = ch, SongNgu = NgonNgu.DangDung };
            tc.MatTien.AddRange(NhaXuong.Drawing.BanVe.KhoiLuongNgoaiThat.MatTienMaiDon(m, NhaXuong.Drawing.CauHinh.ChuanBanVe.MacDinh()));
            tc.SanDuong.AddRange(NhaXuong.Drawing.BanVe.KhoiLuongNgoaiThat.SanDuong(m));
            var kq = XuatTienDo.Xuat(m, xuat, tc);
            foreach (var cb in kq.TienDo.CanhBao) Console.WriteLine("[CẢNH BÁO] " + cb);
            foreach (var v in kq.TienDo.CongViec)
                Console.WriteLine($"{v.Stt,3}. {(v.Gang ? "*" : " ")} {v.NgayBatDau:dd/MM/yyyy} - {v.NgayKetThuc:dd/MM/yyyy} {v.SoNgay,4} ngày {v.Nguoi,4} người  {v.Ten}");
            Console.WriteLine(kq.TomTat);
            Console.WriteLine($"=> Đã ghi {string.Join(", ", kq.Tep.Select(Path.GetFileName))}");
            return 0;
        }
    }
}
