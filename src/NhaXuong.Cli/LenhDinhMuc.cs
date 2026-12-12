using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.DuToan.DinhMuc;
using NhaXuong.DuToan.Gia;

namespace NhaXuong.Cli
{
    /// <summary>Nhóm lệnh <c>nhaxuong dinhmuc …</c>: tra và gán mã hiệu định mức, kiểm tra vật tư chưa có giá, đối chiếu dự toán G8.</summary>
    public static class LenhDinhMuc
    {
        public const string HuongDan = @"Lệnh định mức (bảng tra công việc → mã hiệu định mức, TT 38/2026/TT-BXD):
  nhaxuong dinhmuc tim <từ khoá hoặc mô tả công việc> [--chi-tiet]
                                    Tìm mã trong bảng tra; mô tả đủ thông tin thì gán luôn và in hao phí, đơn giá vật liệu
  nhaxuong dinhmuc kiemtra [--ra <tệp.csv>]
                                    Liệt kê vật tư trong định mức chưa có giá trong bảng giá, mã thiếu hao phí, lỗi bảng tra
  nhaxuong dinhmuc gan <tệp công việc .csv/.xlsx> [-o <thư mục>]
                                    Gán mã cho cả danh sách: ghi <tên>_dinh_muc.csv, <tên>_can_chon.csv, <tên>_bao_cao.txt
  nhaxuong dinhmuc chon <tệp _can_chon.csv>
                                    Lưu mã người dùng điền ở cột chon_ma vào từ điển ('-' = xoá lựa chọn cũ)
  nhaxuong dinhmuc doichieu <tệp dự toán G8 .xlsx/.csv> [--hoc]
                                    So mã phần mềm gán với mã trong dự toán mẫu; --hoc ghi mã G8 vào từ điển
  nhaxuong dinhmuc nhap <tệp định mức .xlsx/.csv>
                                    Thay hao phí bằng số liệu từ tệp định mức thật (ghi vào thư mục --bang-tra)
  nhaxuong dinhmuc xuat <thư mục>   Xuất 3 tệp bảng tra mặc định để sửa (dùng lại bằng --bang-tra <thư mục>)

Tuỳ chọn chung:
  --bang-tra <thư mục>     Bảng tra đã sửa (mặc định du_lieu/dinh_muc/bang_tra nếu có, không thì bản nhúng sẵn)
  --du-lieu <thư mục>      Nơi lưu từ điển lựa chọn (mặc định du_lieu/dinh_muc)
  --bang-gia <tệp.csv>     Bảng giá chung (mặc định du_lieu/gia/bang_gia_chung.csv)
  --tinh <tên>  --khu-vuc <tên>   Lọc giá theo tỉnh / khu vực
  --danh-muc <tệp.csv>     Danh mục vật tư thay cho mặc định";

        private sealed class NguCanh
        {
            public BangTraDinhMuc Bang = null!;
            public string DuLieu = "";
            public string ThuMucBangTra = "";
            public BangGiaVatTu Gia = BangGiaVatTu.Rong();
            public DanhMucVatTu Dm = null!;
            public Dictionary<string, string?> Tc = new Dictionary<string, string?>();
            public GanMaDinhMuc TaoGan() => new GanMaDinhMuc(Bang, GanMaDinhMuc.DocTuDien(DuLieu));
        }

        public static int Chay(string[] args)
        {
            if (args.Length == 0 || args[0] is "-h" or "--help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            var tc = new Dictionary<string, string?>();
            var viTri = new List<string>();
            for (int i = 1; i < args.Length; i++)
            {
                var a = args[i];
                if (a is "--hoc" or "--chi-tiet") tc[a.TrimStart('-')] = null;
                else if (a is "--bang-tra" or "--du-lieu" or "--bang-gia" or "--tinh" or "--khu-vuc" or "--danh-muc" or "--ra" or "-o")
                {
                    if (i + 1 >= args.Length) throw new ArgumentException($"Tuỳ chọn {a} cần một giá trị.");
                    tc[a.TrimStart('-')] = args[++i];
                }
                else if (a.StartsWith("-")) throw new ArgumentException($"Không hiểu tuỳ chọn '{a}'.");
                else viTri.Add(a);
            }
            if (args[0] == "xuat")
            {
                if (viTri.Count != 1) throw new ArgumentException("Cách dùng: nhaxuong dinhmuc xuat <thư mục>");
                BangTraDinhMuc.XuatMacDinh(viTri[0]);
                Console.WriteLine($"=> Đã xuất {string.Join(", ", BangTraDinhMuc.CacTep)} vào {viTri[0]}. Sửa rồi chạy kèm --bang-tra {viTri[0]}.");
                return 0;
            }
            var nc = TaoNguCanh(tc);
            foreach (var cb in nc.Bang.CanhBao.Take(20)) Console.WriteLine("[BẢNG TRA] " + cb);
            switch (args[0])
            {
                case "tim":
                    if (viTri.Count == 0) throw new ArgumentException("Cách dùng: nhaxuong dinhmuc tim <từ khoá>");
                    return Tim(string.Join(" ", viTri), nc);
                case "kiemtra":
                    return KiemTra(nc);
                case "gan":
                    if (viTri.Count != 1) throw new ArgumentException("Cách dùng: nhaxuong dinhmuc gan <tệp công việc>");
                    return Gan(viTri[0], nc);
                case "chon":
                    if (viTri.Count != 1) throw new ArgumentException("Cách dùng: nhaxuong dinhmuc chon <tệp _can_chon.csv>");
                    return Chon(viTri[0], nc);
                case "doichieu":
                    if (viTri.Count != 1) throw new ArgumentException("Cách dùng: nhaxuong dinhmuc doichieu <tệp dự toán G8>");
                    return DoiChieu(viTri[0], nc);
                case "nhap":
                    if (viTri.Count != 1) throw new ArgumentException("Cách dùng: nhaxuong dinhmuc nhap <tệp định mức>");
                    return Nhap(viTri[0], nc);
                default:
                    Console.Error.WriteLine($"Không có lệnh 'dinhmuc {args[0]}'.\n\n" + HuongDan);
                    return 1;
            }
        }

        private static NguCanh TaoNguCanh(Dictionary<string, string?> tc)
        {
            var nc = new NguCanh { Tc = tc };
            nc.DuLieu = tc.TryGetValue("du-lieu", out var dl) && dl != null ? dl : Path.Combine("du_lieu", "dinh_muc");
            nc.ThuMucBangTra = tc.TryGetValue("bang-tra", out var bt) && bt != null ? bt : Path.Combine(nc.DuLieu, "bang_tra");
            nc.Bang = Directory.Exists(nc.ThuMucBangTra) ? BangTraDinhMuc.DocThuMuc(nc.ThuMucBangTra)
                : tc.ContainsKey("bang-tra") ? throw new ArgumentException($"Không có thư mục bảng tra '{nc.ThuMucBangTra}'.") : BangTraDinhMuc.MacDinh();
            nc.Dm = tc.TryGetValue("danh-muc", out var d) && d != null ? DanhMucVatTu.DocTep(d) : DanhMucVatTu.MacDinh();
            var bg = tc.TryGetValue("bang-gia", out var g) && g != null ? g : Path.Combine("du_lieu", "gia", KhoGia.TenBangChung);
            tc.TryGetValue("tinh", out var tinh);
            tc.TryGetValue("khu-vuc", out var kv);
            if (File.Exists(bg)) nc.Gia = BangGiaVatTu.Doc(bg, tinh, kv);
            else if (tc.ContainsKey("bang-gia")) throw new ArgumentException($"Không tìm thấy bảng giá '{bg}'.");
            return nc;
        }

        private static int Tim(string tuKhoa, NguCanh nc)
        {
            var gan = nc.TaoGan();
            var kq = gan.Gan(new CongViec { MoTa = tuKhoa });
            var ds = nc.Bang.Tim(tuKhoa);
            if (kq.Ma != null || kq.GoiY.Count > 0)
            {
                Console.WriteLine($"Gán theo mô tả: {XuLyDanhSach.TenTrangThai(kq.TrangThai)}" + (kq.Ma != null ? $" → {kq.Ma.MaHieu} {kq.Ma.Ten} ({kq.Ma.DonVi})" : "")
                                  + (kq.LyDo.Length > 0 ? $" – {kq.LyDo}" : ""));
                if (kq.ThuocTinh.So.Count + kq.ThuocTinh.Chu.Count > 0) Console.WriteLine("  Thuộc tính đọc được: " + kq.ThuocTinh);
                foreach (var g in kq.GoiY) Console.WriteLine("  gợi ý: " + g);
                if (kq.Ma != null) InChiTiet(kq.Ma, kq.ThuocTinh, nc);
                Console.WriteLine();
            }
            if (ds.Count == 0)
            {
                if (kq.Ma == null && kq.GoiY.Count == 0) Console.WriteLine($"Không tìm thấy '{tuKhoa}' trong bảng tra ({nc.Bang.NguonDoc}).");
                return 0;
            }
            var bang = new List<string[]> { new[] { "Mã hiệu", "Tên công việc", "ĐVT", "Đối chiếu", "Điều kiện" } };
            foreach (var m in ds.Take(60))
                bang.Add(new[] { m.MaHieu, Cat(m.Ten, 70), m.DonVi, XuLyDanhSach.TenDoiChieu(m.DoiChieu), string.Join("; ", m.DieuKien) });
            InBang(bang);
            if (ds.Count > 60) Console.WriteLine($"… còn {ds.Count - 60} mã.");
            if (ds.Count == 1 || nc.Tc.ContainsKey("chi-tiet")) foreach (var m in ds.Take(10)) { Console.WriteLine(); Console.WriteLine($"{m.MaHieu} {m.Ten}"); InChiTiet(m, null, nc); }
            Console.WriteLine($"=> {ds.Count} mã.");
            return 0;
        }

        private static void InChiTiet(MaDinhMuc m, ThuocTinhCongViec? tt, NguCanh nc)
        {
            Console.WriteLine($"  Nguồn: {m.Nguon} [{XuLyDanhSach.TenDoiChieu(m.DoiChieu)}]" + (m.GhiChu.Length > 0 ? $" · {m.GhiChu}" : ""));
            var hp = PhanTichVatTu.CuTheHoa(m, tt, nc.Bang);
            if (hp.Count == 0) { Console.WriteLine("  (chưa có hao phí)"); return; }
            Console.WriteLine($"  Hao phí cho 1 {m.DonVi}:");
            foreach (var h in hp)
            {
                var g = h.Loai == LoaiHaoPhi.VL && !h.LaPhanTram ? nc.Gia.TimGia(h.Ma) : null;
                var gia = h.Loai != LoaiHaoPhi.VL || h.LaPhanTram ? "" : g != null ? $"  giá {Tien(g.Gia)}/{g.DonVi}" : "  CHƯA CÓ GIÁ";
                Console.WriteLine($"    {h.Loai,-2} {h.Ma,-16} {h.HaoPhi.ToString("0.####", CultureInfo.InvariantCulture),10} {h.DonVi,-6} {Cat(h.Ten, 40)}"
                                  + (h.TuVua.Length > 0 ? $" (từ {h.TuVua})" : "") + gia + (h.GhiChu.Length > 0 ? $"  [{h.GhiChu}]" : ""));
            }
            var (dg, thieu) = PhanTichVatTu.DonGiaVatLieu(hp, nc.Gia);
            Console.WriteLine($"  Đơn giá vật liệu: {Tien(dg)} đ/{m.DonVi}" + (thieu.Count > 0 ? $" (thiếu giá: {string.Join(", ", thieu)})" : "") + $" · bảng giá: {nc.Gia.Nguon}");
        }

        private static int KiemTra(NguCanh nc)
        {
            var kq = KetQuaKiemTra.Chay(nc.Bang, nc.Dm, nc.Gia);
            Console.WriteLine(VanBanKiemTra(kq, nc));
            if (nc.Tc.TryGetValue("ra", out var ra) && ra != null)
            {
                var sb = new StringBuilder("ma_vat_tu,ten,don_vi,co_trong_danh_muc,dung_boi_ma\n");
                foreach (var kv in kq.ChuaCoGia)
                {
                    var muc = nc.Dm.TheoMa(kv.Key);
                    sb.AppendLine(string.Join(",", new[] { kv.Key, muc?.TenChuan ?? "", muc?.DonVi ?? "", muc != null ? "co" : "khong", string.Join(" ", kv.Value) }.Select(KhoGia.Csv)));
                }
                KhoGia.GhiUtf8Bom(ra, sb.ToString());
                Console.WriteLine($"=> Đã ghi {ra}.");
            }
            return 0;
        }

        public static string VanBanKiemTra(KetQuaKiemTra kq, BangTraDinhMuc bang, DanhMucVatTu dm, BangGiaVatTu gia)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"KIỂM TRA BẢNG TRA ĐỊNH MỨC ({bang.NguonDoc}) · bảng giá: {gia.Nguon}");
            sb.AppendLine($"Mã định mức                      : {kq.SoMa} (đã trích văn bản {kq.SoTrich}, CHƯA đối chiếu {kq.SoChua}, tạm tính {kq.SoTamTinh})");
            sb.AppendLine($"Dòng hao phí                     : {kq.SoDongHaoPhi} (số ước tính cần đối chiếu: {kq.SoDongHaoPhiUoc})");
            sb.AppendLine($"Mã chưa có hao phí               : {kq.MaThieuHaoPhi.Count}" + (kq.MaThieuHaoPhi.Count > 0 ? " – " + string.Join(", ", kq.MaThieuHaoPhi) : ""));
            sb.AppendLine($"Vật tư dùng trong định mức       : {kq.SoVatTu} (có giá {kq.CoGia.Count}, CHƯA CÓ GIÁ {kq.ChuaCoGia.Count})");
            if (kq.ChuaCoGia.Count > 0)
            {
                sb.AppendLine("Vật tư chưa có giá:");
                foreach (var kv in kq.ChuaCoGia)
                {
                    var muc = dm.TheoMa(kv.Key);
                    var ds = kv.Value.Count > 6 ? string.Join(", ", kv.Value.Take(6)) + $" … (+{kv.Value.Count - 6})" : string.Join(", ", kv.Value);
                    sb.AppendLine($"  - {kv.Key,-16} {(muc != null ? $"{muc.TenChuan} ({muc.DonVi})" : "KHÔNG CÓ TRONG DANH MỤC VẬT TƯ")} – dùng bởi {ds}");
                }
            }
            if (kq.LoiKhac.Count > 0)
            {
                sb.AppendLine($"Lỗi / cảnh báo bảng tra ({kq.LoiKhac.Count}):");
                foreach (var l in kq.LoiKhac.Take(40)) sb.AppendLine("  - " + l);
            }
            return sb.ToString();
        }

        private static string VanBanKiemTra(KetQuaKiemTra kq, NguCanh nc) => VanBanKiemTra(kq, nc.Bang, nc.Dm, nc.Gia);

        private static int Gan(string tep, NguCanh nc)
        {
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            List<CongViec> ds;
            try { ds = DanhSachCongViec.Doc(tep); }
            catch (Exception ex) when (ex is FormatException or NotSupportedException or IOException) { Console.Error.WriteLine("[LỖI] " + ex.Message); return 2; }
            var gan = nc.TaoGan();
            var kq = ds.Select(gan.Gan).ToList();
            var thuMuc = nc.Tc.TryGetValue("o", out var o) && o != null ? o : Path.GetDirectoryName(Path.GetFullPath(tep))!;
            Directory.CreateDirectory(thuMuc);
            var ten = Path.GetFileNameWithoutExtension(tep);
            var pKq = Path.Combine(thuMuc, ten + "_dinh_muc.csv");
            KhoGia.GhiUtf8Bom(pKq, XuLyDanhSach.CsvKetQua(kq, nc.Bang, nc.Gia));
            var tk = XuLyDanhSach.Dem(kq, nc.Bang, nc.Gia);
            var pChon = Path.Combine(thuMuc, ten + "_can_chon.csv");
            if (tk.CanChon + tk.KhongCo > 0) KhoGia.GhiUtf8Bom(pChon, XuLyDanhSach.CsvCanChon(kq));
            else if (File.Exists(pChon)) File.Delete(pChon);
            var bc = BaoCaoGan(tep, kq, tk, nc);
            File.WriteAllText(Path.Combine(thuMuc, ten + "_bao_cao.txt"), bc, new UTF8Encoding(false));
            Console.WriteLine(bc.TrimEnd());
            Console.WriteLine($"=> Đã ghi {pKq}" + (tk.CanChon + tk.KhongCo > 0 ? $"; điền cột chon_ma trong {pChon} rồi chạy 'nhaxuong dinhmuc chon <tệp>'." : "."));
            return 0;
        }

        public static string BaoCaoGan(string tep, List<KetQuaGan> kq, XuLyDanhSach.ThongKe tk, BangTraDinhMuc bang, BangGiaVatTu gia)
        {
            string pt(int n) => tk.Tong == 0 ? "0%" : (100.0 * n / tk.Tong).ToString("0.#", CultureInfo.InvariantCulture) + "%";
            var sb = new StringBuilder();
            sb.AppendLine($"GÁN MÃ HIỆU ĐỊNH MỨC: {Path.GetFileName(tep)} · bảng tra: {bang.NguonDoc} · bảng giá: {gia.Nguon}");
            sb.AppendLine($"Công việc                    : {tk.Tong}");
            sb.AppendLine($"  - đã gán mã (chắc)          : {tk.ChacChan} ({pt(tk.ChacChan)})");
            sb.AppendLine($"  - theo lựa chọn người dùng  : {tk.NguoiDungChon} ({pt(tk.NguoiDungChon)})");
            sb.AppendLine($"  - CẦN CHỌN (có gợi ý)       : {tk.CanChon} ({pt(tk.CanChon)})");
            sb.AppendLine($"  - không có mã               : {tk.KhongCo} ({pt(tk.KhongCo)})");
            sb.AppendLine($"Mã khác nhau đã dùng         : {tk.MaDaDung.Count} (CHƯA đối chiếu văn bản: {tk.MaDaDung.Count(m => bang.TheoMa(m)?.DoiChieu == MucDoiChieu.Chua)})");
            sb.AppendLine($"Dòng đủ giá vật liệu         : {tk.CoDonGiaVL}/{tk.DaGan}");
            sb.AppendLine($"Vật tư chưa có giá           : {tk.VatTuChuaCoGia.Count}" + (tk.VatTuChuaCoGia.Count > 0 ? " – " + string.Join(", ", tk.VatTuChuaCoGia) : ""));
            var cc = kq.Where(k => k.TrangThai is TrangThaiGan.CanChon or TrangThaiGan.KhongCo).ToList();
            if (cc.Count > 0)
            {
                sb.AppendLine("Dòng cần chọn:");
                foreach (var k in cc)
                    sb.AppendLine($"  - [{k.CongViec.Stt}] {k.CongViec.MoTa} – {k.LyDo}" + (k.GoiY.Count > 0 ? " – gợi ý: " + string.Join(" | ", k.GoiY.Select(g => g.MaHieu)) : ""));
            }
            return sb.ToString();
        }

        private static string BaoCaoGan(string tep, List<KetQuaGan> kq, XuLyDanhSach.ThongKe tk, NguCanh nc) => BaoCaoGan(tep, kq, tk, nc.Bang, nc.Gia);

        private static int Chon(string tep, NguCanh nc)
        {
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var (n, loi) = XuLyDanhSach.ApDungChon(tep, nc.Bang, nc.DuLieu);
            foreach (var l in loi) Console.WriteLine("[LỖI] " + l);
            Console.WriteLine($"=> Đã lưu {n} lựa chọn vào {Path.Combine(nc.DuLieu, GanMaDinhMuc.TenTuDien)}; lần gán sau các mô tả này tự nhận mã đã chọn.");
            return loi.Count > 0 ? 2 : 0;
        }

        private static int DoiChieu(string tep, NguCanh nc)
        {
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var ds = DanhSachCongViec.Doc(tep);
            var kq = KetQuaDoiChieu.Chay(ds, nc.TaoGan());
            if (kq.Tong == 0) { Console.Error.WriteLine("[LỖI] Tệp không có cột mã hiệu hoặc không có dòng nào có mã hiệu."); return 2; }
            Console.WriteLine(kq.TaoVanBan(Path.GetFileName(tep)).TrimEnd());
            if (nc.Tc.ContainsKey("hoc"))
                Console.WriteLine($"=> Đã ghi {kq.HocVaoTuDien(nc.Bang, nc.DuLieu)} mã G8 vào từ điển {Path.Combine(nc.DuLieu, GanMaDinhMuc.TenTuDien)}.");
            return kq.Khac > 0 ? 3 : 0;
        }

        private static int Nhap(string tep, NguCanh nc)
        {
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return 2; }
            var kq = NhapDinhMuc.Doc(tep, nc.Dm);
            foreach (var c in kq.CanhBao) Console.WriteLine("[CẢNH BÁO] " + c);
            if (kq.HaoPhi.Count == 0) { Console.Error.WriteLine("[LỖI] Không đọc được mã định mức nào."); return 2; }
            var (n, khongCo) = NhapDinhMuc.GhiVaoBangTra(kq, nc.ThuMucBangTra);
            Console.WriteLine($"=> Đọc {kq.HaoPhi.Count} mã từ {Path.GetFileName(tep)}; đã thay hao phí {n} mã trong {Path.Combine(nc.ThuMucBangTra, BangTraDinhMuc.TepHaoPhi)}.");
            if (khongCo.Count > 0) Console.WriteLine($"   {khongCo.Count} mã chưa có trong bảng tra (thêm dòng vào {BangTraDinhMuc.TepMa} nếu cần): {string.Join(", ", khongCo.Take(30))}");
            if (kq.VatLieuChuaKhop.Count > 0)
            {
                Console.WriteLine($"   {kq.VatLieuChuaKhop.Count} vật liệu chưa khớp mã vật tư (ghi dạng '?tên', sửa tay trong tệp hao phí):");
                foreach (var v in kq.VatLieuChuaKhop.Take(30)) Console.WriteLine("     - " + v);
            }
            return 0;
        }

        private static string Tien(double v) => v.ToString("#,0", CultureInfo.InvariantCulture).Replace(',', '.');
        private static string Cat(string s, int n) => s.Length <= n ? s : s.Substring(0, n - 1) + "…";

        private static void InBang(List<string[]> bang)
        {
            int soCot = bang[0].Length;
            var rong = Enumerable.Range(0, soCot).Select(c => bang.Max(r => r[c].Length)).ToArray();
            foreach (var r in bang) Console.WriteLine(string.Join("  ", Enumerable.Range(0, soCot).Select(c => r[c].PadRight(rong[c]))).TrimEnd());
        }
    }
}
