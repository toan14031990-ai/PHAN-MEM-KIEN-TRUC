using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using NhaXuong.Core.SongNgu;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.BoGhi;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.TrungGian;

namespace NhaXuong.Cli
{
    /// <summary>Mã thoát: 0 thành công; 1 sai cú pháp lệnh; 2 dữ liệu nhập có lỗi; 3 đã xuất nhưng tự kiểm tra bản vẽ còn vấn đề.</summary>
    public static class Program
    {
        private const string HuongDan = @"NHÀ XƯỞNG – công cụ dòng lệnh

Cách dùng:
  nhaxuong mau [<MA>] [-o <tep.json>]               Thư viện mẫu xưởng: liệt kê, hoặc nạp một mẫu (điền sẵn thông số)
                                                   và ghi tệp mô hình (xem: nhaxuong mau --help)
  nhaxuong mota ""<mô tả>"" [-o <tep.json>] [--mau <MA>]
                                                   Đọc mô tả bằng chữ (vd ""xưởng 48x96m nhịp 24 bước 8 cao 9m cầu trục
                                                   10T văn phòng 2 tầng đầu hồi""), điền các ô, ghi tệp mô hình + kiểm tra
  nhaxuong diachat <bao_cao.pdf|docx> --vao <tep.json>
                                                   Đọc báo cáo khảo sát địa chất (hoặc --mau: nền đất mẫu Bắc Ninh, Hải Phòng),
                                                   tính sức chịu tải nền, cọc (xem: nhaxuong diachat --help)
  nhaxuong ve <tep.json> -o <thu_muc> [tuỳ chọn]   Kiểm tra dữ liệu, dựng mô hình, xuất bộ bản vẽ DXF:
                                                   MB định vị, MB kiến trúc, MB từng tầng văn phòng, mái,
                                                   mặt đứng, mặt cắt, chi tiết cầu thang, thống kê cửa
                                                   --gop: tất cả vào một tệp <ten>_BAN-VE.dxf
                                                   --chi MB-KIEN-TRUC,MB-TANG,MB-MAI: chỉ xuất các tờ có mã bắt đầu như vậy
  nhaxuong xuat <tep.json> --pdf <ten.pdf> [tuỳ chọn]
                                                   Xuất BỘ HỒ SƠ KIẾN TRÚC: bìa, danh mục, ghi chú chung, các tờ
                                                   bản vẽ đã xếp khổ (tự chọn tỷ lệ, xếp nhiều hình / tách tờ),
                                                   khung tên đánh số KT-01…; ra 1 tệp PDF nhiều trang + DXF theo tờ
  nhaxuong ketcau <tep.json> -o <thu_muc> [tuỳ chọn]
                                                   Dựng mô hình kết cấu (khung, cầu trục, xà gồ, giằng, móng,
                                                   văn phòng BTCT) và xuất BỘ BẢN VẼ KẾT CẤU DXF KC-01…: MB móng,
                                                   chi tiết móng, MB định vị cột, sơ đồ khung ngang, MB kết cấu
                                                   mái, hệ giằng cột, chi tiết liên kết, thép BTCT, thống kê
                                                   (chỉ DXF; muốn hồ sơ PDF thì dùng lệnh hosokc)
  nhaxuong dongbo <tep.json> --cad <ban_ve.dwg|dxf>  Nhập lại bản vẽ đã SỬA TAY trong AutoCAD: đọc chỗ dời / thêm / bớt cửa, cột, vách,
                                                   trục, cao độ trên mặt bằng, mặt đứng, mặt cắt rồi cập nhật mô hình
                                                   (xem: nhaxuong dongbo --help)
  nhaxuong kiemtra <tep.json> [tuỳ chọn]           Chỉ kiểm tra dữ liệu nhập (in tóm tắt kết cấu)
  nhaxuong trich <tep.json> --vung <x0,y0,x1,y1> | --tron <x,y,r> [--hinh 'Mặt bằng kiến trúc'] --pdf <ten.pdf> --dxf <ten.dxf>
                                                    TRÍCH CHI TIẾT vùng khoanh: mặt bằng, mặt đứng, mặt cắt; --luu <tep.json> ghi vùng khoanh vào phương án
  nhaxuong taitrong <tep.json> --xuat <tep.xlsx|thu_muc>  Lập tải trọng + tổ hợp (TCVN 2737:2023), xuất Excel + CSV
                                                   (xem: nhaxuong taitrong --help)
  nhaxuong noiluc <tep.json> --xuat <bang_noi_luc.xlsx> --bieudo <M,N,V>  Giải nội lực khung ngang phẳng,
                                                   bảng nội lực + biểu đồ M/N/V (xem: nhaxuong noiluc --help)
  nhaxuong thietke-btct <tep.json> --xuat <thu_muc>  Thiết kế cột/dầm/sàn BTCT + móng (TCVN 5574, 9362, 10304),
                                                   tự chọn tiết diện, thuyết minh Word/PDF, Excel, cập nhật mô hình
  nhaxuong thietke <tep.json> --xuat <thu_muc>      Thiết kế kết cấu thép TCVN 5575: kiểm tra, tự chọn tiết diện,
                                                   thuyết minh Word/PDF, bảng tiết diện (xem: nhaxuong thietke --help)
  nhaxuong etabs <tep.json> --xuat <ten.e2k>         Xuất mô hình kết cấu ra ETABS .e2k (lưới, nút, thanh, tiết diện, gối, tải, tổ hợp)
                                                   + giá trị kỳ vọng để kiểm chứng chéo (xem: nhaxuong etabs --help)
  nhaxuong etabs-run <tep.json>                      Mở ETABS qua API, dựng mô hình, chạy phân tích + thiết kế, đọc kết quả về,
                                                   so nội lực / tiết diện với phần mềm, cập nhật tiết diện (xem: nhaxuong etabs-run --help)
  nhaxuong hosokc <tep.json> --pdf <ten.pdf>        BỘ HỒ SƠ KẾT CẤU theo tiết diện đã tính: thiết kế thép → BTCT + móng,
                                                   bản vẽ KC PDF + DXF (bìa, danh mục, ghi chú, cảnh báo), thuyết minh
                                                   một tập có mục lục (xem: nhaxuong hosokc --help)
  nhaxuong rasoat <tep.json> --xuat <thu_muc>       RÀ SOÁT THEO TIÊU CHUẨN: thoát nạn, cửa, cầu thang, lan can, PCCC cơ bản
                                                   (QCVN 06:2022), tĩnh không cầu trục; báo cáo PDF/Word/MD/CSV + mặt bằng
                                                   rà soát DXF (xem: nhaxuong rasoat --help)
  nhaxuong chamdiem <thu_muc_dxf|tep.dxf> [--do-loi] [--json <kq.json>]
                                                   CHẤM ĐIỂM độ chi tiết bản vẽ KC so với bộ mẫu KC1 (kích thước, bu lông,
                                                   quy cách, hình, ghi chú, độ phủ tờ chi tiết cấu kiện) + DÒ LỖI (chữ chồng,
                                                   chữ nhỏ, hình trùng, kích thước trùng/bằng 0, cấu kiện thiếu tờ chi tiết)
  nhaxuong gia nhap|tim|chon …                      Công bố giá vật liệu của tỉnh (xem: nhaxuong gia --help)
  nhaxuong dutoan <tep.json> --toanbo --xuat <ten.xlsx>   DỰ TOÁN TỔNG HỢP kiểu G8 (kết cấu + kiến trúc + mái, bao che):
                                                   tổng hợp kinh phí, chi tiết, phân tích/tổng hợp vật tư, bù giá, tệp nhập G8
                                                   (--phan kientruc: chỉ kiến trúc như mốc 5; xem: nhaxuong dutoan --help)
  nhaxuong tiendo <tep.json> --xuat <ten.xlsx>      TIẾN ĐỘ THI CÔNG từ khối lượng: Excel (sửa là tự tính lại) + .xml cho Microsoft Project
                                                   [--khoi-cong dd/MM/yyyy] [--lam-chu-nhat] (xem: nhaxuong tiendo --help)
  nhaxuong thuyetminh <tep.json> --xuat <goc>       THUYẾT MINH kiến trúc, kết cấu, biện pháp thi công ra Word và PDF
                                                   [--phan kt,kc,tc] (xem: nhaxuong thuyetminh --help)
  nhaxuong video <tep.json> --xuat <ten.mp4>        VIDEO TRÌNH TỰ THI CÔNG: tự dựng cảnh có máy, cẩu, dàn giáo theo tiến độ, tự quay
                                                   bằng Google Chrome, lưu MP4 (xem: nhaxuong video --help)
  nhaxuong ifc <tep.json> --xuat <ten.ifc>          Xuất mô hình kiến trúc + kết cấu ra IFC4 (lưới trục, cao độ, cột, dầm,
                                                   kèo, xà gồ, giằng, tường, cửa, sàn, mái, móng, cọc) để mở bằng Revit,
                                                   Tekla, BIM viewer (xem: nhaxuong ifc --help)
  nhaxuong sketchup <tep.json> --xuat <ten>         Mô hình cho SketchUp: cửa có khung, cánh, kính; tôn sóng; cầu thang; cấu kiện
                                                   lặp lại là component dùng chung (xem: nhaxuong sketchup --help)
  nhaxuong revit <tep.json> --xuat <ke_hoach.json>  Lập kế hoạch dựng Revit (level, trục, family, phần tử) + tự kiểm tra; add-in
                                                   NhaXuong.Revit đọc tệp này (xem: nhaxuong revit --help)

Tuỳ chọn:
  --ty-le <100|200|…>        Cố định tỷ lệ (mặc định: tự chọn 1:100 hoặc 1:200)
  --kho <A1|A0|…>            Khổ giấy (mặc định A1)
  --chuan-ban-ve <tep.json>  Tệp chuẩn trình bày (layer, chữ, dim, khung tên) thay cho mặc định
  --song-ngu <trung|anh|han> Ghi thêm bản dịch dưới chữ Việt, layer riêng (lệnh xuat, hosokc, thuyetminh, tiendo, trich)
  --quy-tac <tep.json>       Tệp quy tắc thiết kế thay cho mặc định
  --quy-tac-kien-truc <tep.json>  Tệp quy tắc kiến trúc (tường, cửa, văn phòng, nền) thay cho mặc định
  --thu-vien-cua <tep.json>  Thư viện block cửa (thay block mặc định bằng block công ty)
  --quy-tac-ket-cau <tep.json>  Quy tắc kết cấu sơ bộ (xà gồ, giằng, liên kết, móng, cốt thép) thay cho mặc định
  --png                      Sau khi xuất DXF, gọi tools/ve_png.py để render ảnh PNG kiểm tra
  --ngay <dd/MM/yyyy>        Ngày ghi trong khung tên

Tuỳ chọn riêng của lệnh xuat:
  --kho <A1|A3|…>            Khổ giấy của cả bộ (mặc định theo cấu hình hồ sơ, A1)
  --pdf <ten.pdf>            Tệp PDF đầu ra (bắt buộc)
  --dxf <thu_muc|tep.dxf>    Nơi ghi DXF (mặc định: thư mục <ten>_DXF cạnh tệp PDF)
  --den-trang                PDF và layout in đen trắng để nộp hồ sơ (mặc định: in màu theo layer)
  --dxf-gop                  Gộp mọi tờ vào một tệp DXF nhiều layout (mặc định: mỗi tờ một tệp)
  --ho-so <tep.json>         Cấu hình bộ hồ sơ (bìa, ghi chú chung, đánh số, nhóm xếp tờ) thay cho mặc định
  --png <thu_muc>            Render PNG từng trang PDF để soát bố cục (cần python3 + pymupdf)";

        private static readonly string[] LenhSongNgu = { "xuat", "hosokc", "thuyetminh", "tiendo", "trich" };

        public static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int i = Array.IndexOf(args, "--song-ngu");
            if (i < 0) return Chay(args);
            if (!LenhSongNgu.Contains(args[0])) { Console.Error.WriteLine($"--song-ngu chỉ dùng với lệnh {string.Join(", ", LenhSongNgu)}."); return 1; }
            if (i + 1 >= args.Length) { Console.Error.WriteLine("Tuỳ chọn --song-ngu cần một giá trị: trung, anh hoặc han."); return 1; }
            NgonNguDich n;
            try { n = NgonNgu.Doc(args[i + 1]); }
            catch (ArgumentException ex) { Console.Error.WriteLine(ex.Message); return 1; }
            using (NgonNgu.Dung(n)) return Chay(args.Where((_, k) => k != i && k != i + 1).ToArray());
        }

        private static int Chay(string[] args)
        {
            NhaXuong.UngDung.DongBo.DocDwg.CaiDat();
            if (args.Length == 0 || args[0] is "-h" or "--help" or "help") { Console.WriteLine(HuongDan); return args.Length == 0 ? 1 : 0; }
            if (args[0] == "taitrong") return LenhTaiTrong.Chay(args.Skip(1).ToArray());
            if (args[0] == "noiluc") return LenhNoiLuc.Chay(args.Skip(1).ToArray());
            if (args[0] == "thietke-btct") return LenhThietKeBtct.Chay(args.Skip(1).ToArray());
            if (args[0] == "thietke") return LenhThietKe.Chay(args.Skip(1).ToArray());
            if (args[0] == "etabs-run") return LenhEtabsRun.Chay(args.Skip(1).ToArray());
            if (args[0] == "etabs") return LenhEtabs.Chay(args.Skip(1).ToArray());
            if (args[0] == "hosokc") return LenhHoSoKetCau.Chay(args.Skip(1).ToArray());
            if (args[0] == "rasoat") return LenhRaSoat.Chay(args.Skip(1).ToArray());
            if (args[0] == "chamdiem") return ChamDiem(args.Skip(1).ToArray());
            try
            {
                if (args[0] == "mau") return LenhNhapNhanh.ChayMau(args.Skip(1).ToArray());
                if (args[0] == "mota") return LenhNhapNhanh.ChayMoTa(args.Skip(1).ToArray());
            }
            catch (ArgumentException ex) { Console.Error.WriteLine(ex.Message); return 1; }
            if (args[0] == "dongbo") return LenhDongBo.Chay(args.Skip(1).ToArray());
            if (args[0] == "ifc") return LenhIfc.Chay(args.Skip(1).ToArray());
            if (args[0] == "sketchup") return LenhSketchUp.Chay(args.Skip(1).ToArray());
            if (args[0] == "revit") return LenhRevit.Chay(args.Skip(1).ToArray());
            try
            {
                var lenh = args[0];
                if (lenh == "gia") return LenhGia.Chay(args.Skip(1).ToArray());
                if (lenh == "dinhmuc") return LenhDinhMuc.Chay(args.Skip(1).ToArray());
                if (lenh == "dutoan") return LenhDuToan.Chay(args.Skip(1).ToArray());
                if (lenh == "diachat") return LenhDiaChat.Chay(args.Skip(1).ToArray());
                if (lenh == "tiendo") return LenhTienDo.Chay(args.Skip(1).ToArray());
                if (lenh == "thuyetminh") return LenhThuyetMinh.Chay(args.Skip(1).ToArray());
                if (lenh == "video") return LenhVideo.Chay(args.Skip(1).ToArray());
                var tuyChon = DocTuyChon(args.Skip(1).ToArray(), out var viTri);
                if (viTri.Count != 1) { Console.Error.WriteLine("Thiếu đường dẫn tệp mô hình .json.\n\n" + HuongDan); return 1; }
                // Lệnh chỉ xuất DXF: báo ngay thay vì lặng lẽ bỏ qua tuỳ chọn hồ sơ PDF.
                if (lenh is "ve" or "ketcau" && new[] { "pdf", "dxf", "ho-so" }.FirstOrDefault(tuyChon.ContainsKey) is string sai)
                {
                    Console.Error.WriteLine($"Lệnh {lenh} chỉ xuất bản vẽ DXF vào thư mục -o, không dùng được --{sai}. Muốn ra hồ sơ PDF{(lenh == "ketcau" ? " kết cấu" : "")} thì dùng: nhaxuong {(lenh == "ketcau" ? "hosokc" : "xuat")} \"{viTri[0]}\" --pdf <ten.pdf>");
                    return 1;
                }
                return lenh switch
                {
                    "ve" => Ve(viTri[0], tuyChon),
                    "kiemtra" => KiemTra(viTri[0], tuyChon),
                    "xuat" => Xuat(viTri[0], tuyChon),
                    "trich" => LenhTrich.Chay(viTri[0], tuyChon),
                    "ketcau" => KetCau(viTri[0], tuyChon),
                    _ => SaiLenh(lenh),
                };
            }
            catch (ArgumentException ex) { Console.Error.WriteLine(ex.Message); return 1; }
        }

        /// <summary>Vẽ lại bộ bản vẽ kiến trúc, dùng sau khi nhập bản vẽ sửa tay.</summary>
        internal static int VeLai(string tep, string thuMuc) => Ve(tep, new Dictionary<string, string?> { ["o"] = thuMuc, ["gop"] = null });

        private static int SaiLenh(string l) { Console.Error.WriteLine($"Không có lệnh '{l}'.\n\n" + HuongDan); return 1; }

        private static Dictionary<string, string?> DocTuyChon(string[] a, out List<string> viTri)
        {
            var d = new Dictionary<string, string?>();
            viTri = new List<string>();
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == "--png" && (i + 1 >= a.Length || a[i + 1].StartsWith("-") || a[i + 1].EndsWith(".json"))) d["png"] = null;
                else if (a[i] is "--dxf-gop" or "--gop" or "--den-trang") d[a[i].Substring(2)] = null;
                else if (a[i] is "-o" or "--ra" or "--chi" or "--ty-le" or "--kho" or "--chuan-ban-ve" or "--quy-tac" or "--ngay" or "--quy-tac-kien-truc" or "--thu-vien-cua"
                         or "--pdf" or "--dxf" or "--ho-so" or "--png" or "--quy-tac-ket-cau" or "--vung" or "--tron" or "--hinh" or "--ten" or "--luu")
                {
                    if (i + 1 >= a.Length) throw new ArgumentException($"Tuỳ chọn {a[i]} cần một giá trị.");
                    d[a[i].TrimStart('-')] = a[++i];
                }
                else if (a[i].StartsWith("-")) throw new ArgumentException($"Không hiểu tuỳ chọn '{a[i]}'.");
                else viTri.Add(a[i]);
            }
            return d;
        }

        internal static (KetQuaDung? Kq, string Ten) DocVaDung(string tep, Dictionary<string, string?> tc)
        {
            if (!File.Exists(tep)) { Console.Error.WriteLine($"Không tìm thấy tệp '{tep}'."); return (null, ""); }
            var doc = DocGhiMoHinh.DocTep(tep);
            InThongBao(doc.ThongBao);
            if (doc.CongTrinh == null) return (null, "");
            var qt = tc.TryGetValue("quy-tac", out var q) && q != null ? QuyTacThietKe.DocTep(q) : QuyTacThietKe.MacDinh();
            var qkt = tc.TryGetValue("quy-tac-kien-truc", out var qk) && qk != null ? QuyTacKienTruc.DocTep(qk) : QuyTacKienTruc.MacDinh();
            var qkc = tc.TryGetValue("quy-tac-ket-cau", out var qc) && qc != null ? QuyTacKetCau.DocTep(qc) : QuyTacKetCau.MacDinh();
            var tbCua = new NhaXuong.Core.KiemTra.DanhSachThongBao();
            BlockCua.DienKichThuoc(doc.CongTrinh, tbCua);
            InThongBao(tbCua);
            var kq = DungMoHinh.Dung(doc.CongTrinh, qt, qkt, qkc);
            InThongBao(kq.ThongBao);
            return (kq, Path.GetFileNameWithoutExtension(tep));
        }

        private static int KiemTra(string tep, Dictionary<string, string?> tc)
        {
            var (kq, _) = DocVaDung(tep, tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Dữ liệu nhập có lỗi, hãy sửa các ô được nêu ở trên."); return 2; }
            var kt = kq.MoHinh!.KienTruc;
            TomTatKetCau.In(kq.MoHinh);
            Console.WriteLine($"=> Dữ liệu hợp lệ: {kq.MoHinh.LuoiTruc.TrucNgang.Count} trục ngang, {kq.MoHinh.LuoiTruc.TrucDoc.Count} trục dọc, {kq.MoHinh.Cot.Count} cột, {kt.Tuong.Count} đoạn tường, {kt.Cua.Count} cửa ({kt.ThongKeCua.Count} mã), {kt.Phong.Count} phòng.");
            return 0;
        }

        private static int Ve(string tep, Dictionary<string, string?> tc)
        {
            if (!tc.TryGetValue("o", out var thuMuc) || thuMuc == null) throw new ArgumentException("Thiếu thư mục đầu ra: -o <thu_muc>.");
            var (kq, ten) = DocVaDung(tep, tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Không xuất bản vẽ vì dữ liệu nhập có lỗi."); return 2; }
            var chuan = tc.TryGetValue("chuan-ban-ve", out var cb) && cb != null ? ChuanBanVe.DocTep(cb) : ChuanBanVe.MacDinh();
            var tuyChon = new TuyChonMatBang { KhoGiay = tc.TryGetValue("kho", out var k) && k != null ? k : "A1" };
            // Không chọn khổ: mọi tờ khổ A3 như bản vẽ mẫu.
            string khoHinh = k ?? (chuan.KhoGon.ContainsKey("A3") ? "A3" : "A1");
            if (tc.TryGetValue("ty-le", out var tl) && tl != null)
                tuyChon.TyLe = int.TryParse(tl, out var t) && t > 0 ? t : throw new ArgumentException($"Tỷ lệ '{tl}' không hợp lệ, ví dụ: --ty-le 200.");
            if (tc.TryGetValue("ngay", out var ng) && ng != null) tuyChon.Ngay = ng;

            Directory.CreateDirectory(thuMuc);
            var m = kq.MoHinh!;
            var tv = tc.TryGetValue("thu-vien-cua", out var tvp) && tvp != null ? ThuVienCua.DocTep(tvp) : ThuVienCua.MacDinh();
            string tienTo = string.IsNullOrWhiteSpace(m.CongTrinh.ThongTin.MaHoSo) ? "" : m.CongTrinh.ThongTin.MaHoSo + "-";
            int soTangVp = m.CongTrinh.KhoiVanPhong?.SoTang ?? 0;
            int soMatDung = m.KienTruc.MatDung.Count, soMatCat = m.KienTruc.MatCat.Count;
            var maThang = m.KienTruc.CauThang.Select(c => c.Ma).Distinct().ToList();
            int nTx = Math.Max(0, (m.KienTruc.NhieuTang?.SoTang ?? 1) - 1);  // mặt bằng các tầng trên của xưởng nhiều tầng
            int tong = 3 + nTx + soTangVp + 1 + soMatDung + soMatCat + maThang.Count;
            string KyHieu(int i) => $"{tienTo}KT-{i:00}";
            TuyChonMatBang TuyChon(int i) => new()
            {
                KhoGiay = khoHinh, TyLe = i <= 2 + nTx || i > 2 + nTx + soTangVp && i < tong - maThang.Count ? tuyChon.TyLe : null, Ngay = tuyChon.Ngay, SoTo = $"{i:00}/{tong:00}", KyHieu = KyHieu(i),
            };
            string toTk = KyHieu(tong);
            // Tờ chi tiết cầu thang đánh số ngay trước tờ thống kê cửa.
            var toThang = maThang.Select((ma, i) => (ma, i)).ToDictionary(x => x.ma, x => KyHieu(tong - maThang.Count + x.i));
            var bo = new List<(string Duoi, Func<List<ToBanVe>> Tao)>
            {
                ("MB-DINH-VI", () => new MatBangDinhVi(m, chuan, TuyChon(1)).Tao().MotTo()),
                ("MB-KIEN-TRUC", () => new MatBangKienTruc(m, chuan, TuyChon(2), tv, null, toTk) { ToChiTietThang = toThang }.Tao().MotTo()),
            };
            // Tờ tổng thể đánh số 00 để số các tờ khác không đổi khi bật, tắt phần cảnh quan.
            if (MatBangTongThe.CanLap(m)) bo.Insert(0, ("MB-TONG-THE", () => { var tcTt = TuyChon(0); tcTt.TyLe = null; return new MatBangTongThe(m, chuan, tcTt).Tao().MotTo(); }));
            for (int t = 2; t <= nTx + 1; t++) { int tt = t; bo.Add(($"MB-TANG-{tt}", () => new MatBangKienTruc(m, chuan, TuyChon(1 + tt), tv, null, toTk) { ToChiTietThang = toThang, TangXuong = tt }.Tao().MotTo())); }
            for (int t = 1; t <= soTangVp; t++) { int tt = t; bo.Add(($"MB-VP-TANG-{tt}", () => new MatBangKienTruc(m, chuan, TuyChon(2 + nTx + tt), tv, tt, toTk) { ToChiTietThang = toThang }.Tao().MotTo())); }
            int so = 2 + nTx + soTangVp;
            int soMai = ++so;
            bo.Add(("MB-MAI", () => new MatBangMai(m, chuan, TuyChon(soMai)).Tao().MotTo()));
            for (int i = 0; i < soMatDung; i++)
            {
                int ii = i, s2 = ++so;
                bo.Add(($"MAT-DUNG-{i + 1}", () => new MatDung(m, chuan, TuyChon(s2), ii, toTk).Tao().MotTo()));
            }
            foreach (var (canh, tenMd) in MatDungVanPhong.CacMat(m))
            {
                int s2 = ++so;
                bo.Add(($"MAT-DUNG-VP-{canh + 1}", () => new MatDungVanPhong(m, chuan, TuyChon(s2), canh, tenMd).Tao().MotTo()));
            }
            for (int i = 0; i < soMatCat; i++)
            {
                int ii = i, s2 = ++so;
                string tenMc = m.KienTruc.MatCat[i].Ten;
                bo.Add(($"MAT-CAT-{tenMc}", () => new MatCat(m, chuan, TuyChon(s2), ii).Tao().MotTo()));
            }
            foreach (var ma in maThang)
            {
                var lq = new Dictionary<string, string>();
                var ds = m.KienTruc.CauThang.Where(c => c.Ma == ma).ToList();
                if (ds.Any(c => c.TrongVanPhong))
                    foreach (var t in ds.SelectMany(c => new[] { c.TangChan, c.TangDinh }).Distinct().OrderBy(x => x)) lq[$"MB tầng {t} văn phòng"] = KyHieu(2 + nTx + t);
                else
                {
                    lq["MB kiến trúc"] = KyHieu(2);
                    foreach (var t in ds.SelectMany(c => new[] { c.TangChan, c.TangDinh }).Distinct().Where(t => t >= 2).OrderBy(x => x)) lq[$"MB tầng {t}"] = KyHieu(1 + t);
                }
                string kh = toThang[ma]; int so2 = int.Parse(kh.Substring(kh.Length - 2));
                bo.Add(($"CT-THANG-{ma}", () => new ChiTietCauThang(m, chuan, TuyChon(so2), ma, lq).TaoNhieuTo()));
            }
            bo.Add(("THONG-KE-CUA", () => new BangThongKeCua(m, chuan, TuyChon(tong), tv).TaoNhieuTo()));

            if (tc.TryGetValue("chi", out var chi) && chi != null)
            {
                var ma = chi.Split(',').Select(x => x.Trim()).Where(x => x != "").ToList();
                bo = bo.Where(b => ma.Any(x => b.Item1.StartsWith(x, StringComparison.OrdinalIgnoreCase))).ToList();
                if (bo.Count == 0) throw new ArgumentException($"--chi \"{chi}\" không khớp tờ nào.");
            }
            bool gop = tc.ContainsKey("gop");
            var daVe = new List<(string Duoi, ToBanVe To)>();
            int tongLoi = 0;
            foreach (var (duoiTo, tao) in bo)
            {
              var ds = tao();
              for (int iTo = 0; iTo < ds.Count; iTo++)
              {
                var to = ds[iTo];
                string duoi = ds.Count == 1 ? duoiTo : $"{duoiTo}-{iTo + 1}";
                if (to.QuaKho && k == null && khoHinh == "A3")
                {
                    // Nhà lớn: khổ A3 phải thu quá nhỏ, tự chuyển riêng tờ này sang A1 (muốn giữ A3 thì ghi rõ --kho A3).
                    khoHinh = "A1"; to = tao()[iTo]; khoHinh = "A3";
                    to.GhiChuBoCuc.Add($"{to.Ten}: hình lớn, khổ A3 không đủ ở tỷ lệ 1:300 nên chuyển sang khổ {to.KhoGiay}.");
                }
                var duong = Path.Combine(thuMuc, gop ? $"{ten}_BAN-VE.dxf" : $"{ten}_{duoi}.dxf");
                if (gop) daVe.Add((duoi, to)); else new BoGhiDxf().Ghi(to, chuan, duong);
                foreach (var g in to.GhiChuBoCuc) Console.WriteLine("[CẢNH BÁO] " + g);
                Console.WriteLine($"=> Đã xuất {duong} ({to.KyHieu}: {to.Ten}, khổ {to.KhoGiay}, tỷ lệ {(to.TyLe == 1 ? "—" : "1:" + to.TyLe)}).");
                var loi = KiemTraBanVe.KiemTra(to, chuan);
                tongLoi += loi.Count;
                if (loi.Count > 0)
                {
                    Console.WriteLine($"[TỰ KIỂM TRA] {loi.Count} vấn đề trình bày:");
                    foreach (var l in loi.Take(30)) Console.WriteLine("  - " + l);
                }
                else Console.WriteLine("[TỰ KIỂM TRA] Không phát hiện chữ chồng chữ, chữ đè đường kích thước, hatch hỏng hay tràn khung.");
                if (tc.ContainsKey("png") && !gop) VePng(duong, to.KhoGiay);
              }
            }
            if (gop)
            {
                // Mặt bằng một hàng, mặt đứng một hàng, mặt cắt một hàng, chi tiết và thống kê hàng cuối.
                var hang = daVe.GroupBy(d => d.Duoi.StartsWith("MB-") ? 0 : d.Duoi.StartsWith("MAT-DUNG") ? 1 : d.Duoi.StartsWith("MAT-CAT") ? 2 : 3)
                    .OrderBy(g => g.Key).Select(g => (IReadOnlyList<ToBanVe>)g.Select(d => d.To).ToList()).ToList();
                new BoGhiDxf().GhiGop(hang, chuan, Path.Combine(thuMuc, $"{ten}_BAN-VE.dxf"));
            }
            Console.WriteLine($"=> Bộ bản vẽ {bo.Count} tờ; {m.Cot.Count} cột, {m.KienTruc.Cua.Count} cửa ({m.KienTruc.ThongKeCua.Count} mã).");
            return tongLoi > 0 ? 3 : 0;
        }

        private static List<ToBanVe> MotTo(this ToBanVe to) => new() { to };

        private static int KetCau(string tep, Dictionary<string, string?> tc)
        {
            if (!tc.TryGetValue("o", out var thuMuc) || thuMuc == null) throw new ArgumentException("Thiếu thư mục đầu ra: -o <thu_muc>.");
            var (kq, ten) = DocVaDung(tep, tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Không xuất bản vẽ vì dữ liệu nhập có lỗi."); return 2; }
            var chuan = tc.TryGetValue("chuan-ban-ve", out var cb) && cb != null ? ChuanBanVe.DocTep(cb) : ChuanBanVe.MacDinh();
            var tuyChon = new TuyChonMatBang { KhoGiay = tc.TryGetValue("kho", out var k) && k != null ? k : "A1" };
            if (tc.TryGetValue("ty-le", out var tl) && tl != null)
                tuyChon.TyLe = int.TryParse(tl, out var t) && t > 0 ? t : throw new ArgumentException($"Tỷ lệ '{tl}' không hợp lệ, ví dụ: --ty-le 200.");
            if (tc.TryGetValue("ngay", out var ng) && ng != null) tuyChon.Ngay = ng;
            Directory.CreateDirectory(thuMuc);
            var m = kq.MoHinh!;
            TomTatKetCau.In(m);
            var bo = NhaXuong.Drawing.BanVe.KetCau.BoBanVeKetCau.Lap(m, chuan, tuyChon);
            int tongLoi = 0;
            foreach (var muc in bo)
            {
                var to = muc.Tao();
                var duong = Path.Combine(thuMuc, $"{ten}_{muc.Duoi}.dxf");
                new BoGhiDxf().Ghi(to, chuan, duong);
                foreach (var g in to.GhiChuBoCuc) Console.WriteLine("[CẢNH BÁO] " + g);
                Console.WriteLine($"=> Đã xuất {duong} ({to.KyHieu}: {to.Ten}, khổ {to.KhoGiay}, tỷ lệ {(to.TyLe == 1 ? "—" : "1:" + to.TyLe)}).");
                var loi = KiemTraBanVe.KiemTra(to, chuan);
                tongLoi += loi.Count;
                if (loi.Count > 0)
                {
                    Console.WriteLine($"[TỰ KIỂM TRA] {loi.Count} vấn đề trình bày:");
                    foreach (var l in loi.Take(30)) Console.WriteLine("  - " + l);
                }
                else Console.WriteLine("[TỰ KIỂM TRA] Không phát hiện chữ chồng chữ, chữ đè đường kích thước, hatch hỏng hay tràn khung.");
                if (tc.ContainsKey("png")) VePng(duong, to.KhoGiay);
            }
            Console.WriteLine($"=> Bộ bản vẽ kết cấu {bo.Count} tờ.");
            return tongLoi > 0 ? 3 : 0;
        }

        private static int Xuat(string tep, Dictionary<string, string?> tc)
        {
            if (!tc.TryGetValue("pdf", out var pdf) || pdf == null) throw new ArgumentException("Thiếu tệp PDF đầu ra: --pdf <ten.pdf>.");
            var (kq, ten) = DocVaDung(tep, tc);
            if (kq == null || !kq.ThanhCong) { Console.WriteLine("=> Không xuất hồ sơ vì dữ liệu nhập có lỗi."); return 2; }
            var chuan = tc.TryGetValue("chuan-ban-ve", out var cb) && cb != null ? ChuanBanVe.DocTep(cb) : ChuanBanVe.MacDinh();
            var ch = tc.TryGetValue("ho-so", out var hs) && hs != null ? CauHinhHoSo.DocTep(hs) : CauHinhHoSo.MacDinh();
            if (tc.TryGetValue("kho", out var k) && k != null)
            {
                chuan.LayKhoGiay(k); // báo lỗi nếu khổ không có trong cấu hình
                ch.KhoGiay = k;
            }
            if (tc.ContainsKey("dxf-gop")) ch.Dxf.Gop = true;
            var tv = tc.TryGetValue("thu-vien-cua", out var tvp) && tvp != null ? ThuVienCua.DocTep(tvp) : ThuVienCua.MacDinh();
            string? ngay = tc.TryGetValue("ngay", out var ng) ? ng : null;
            var m = kq.MoHinh!;

            var xep = new NhaXuong.Drawing.HoSo.XepHoSo(m, chuan, ch, tv, ngay);
            NhaXuong.UngDung.LapBoBanVe.ThemTrich(xep, m, chuan, tv, g => Console.WriteLine("[CẢNH BÁO] " + g));
            var bo = xep.Tao();
            foreach (var g in bo.CanhBao) Console.WriteLine("[CẢNH BÁO] " + g);
            Console.WriteLine($"=> Bộ hồ sơ {bo.To.Count} trang (bìa + {bo.ToDanhSo.Count()} tờ đánh số), khổ {bo.KhoGiay}:");
            foreach (var t in bo.To)
                Console.WriteLine($"   {(t.KyHieu == "" ? "(bìa)" : t.KyHieu),-12} {t.SoTo,-6} {t.TyLe,-9} {t.Ten}" + (t.KhungNhin.Count > 1 ? $"  [{t.KhungNhin.Count} hình]" : ""));

            bool denTrang = tc.ContainsKey("den-trang");
            var boPdf = new BoGhiPdf { InDenTrang = denTrang };
            boPdf.Ghi(bo, chuan, pdf, $"{m.CongTrinh.ThongTin.Ten} – {ch.Phan}");
            foreach (var g in boPdf.CanhBao) Console.WriteLine("[CẢNH BÁO] " + g);
            Console.WriteLine($"=> Đã xuất PDF {pdf} ({bo.To.Count} trang, font {Path.GetFileName(FontNhaXuong.TepThuong)} / {Path.GetFileName(FontNhaXuong.TepDam)}).");

            string goc = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(pdf)) ?? ".", Path.GetFileNameWithoutExtension(pdf));
            string dxf = tc.TryGetValue("dxf", out var dx) && dx != null ? dx : (ch.Dxf.Gop ? goc + ".dxf" : goc + "_DXF");
            var tepDxf = new BoGhiHoSoDxf { InDenTrang = denTrang }.Ghi(bo, chuan, dxf, ch.Dxf.Gop, ch.Dxf.Gop ? "" : ten);
            Console.WriteLine(ch.Dxf.Gop ? $"=> Đã xuất DXF {dxf} ({bo.To.Count} layout)." : $"=> Đã xuất {tepDxf.Count} tệp DXF (mỗi tờ một layout) vào {dxf}.");

            var loi = KiemTraHoSo.KiemTra(bo, chuan, xep.VungDung, xep.OKhungTen);
            if (loi.Count > 0)
            {
                Console.WriteLine($"[TỰ KIỂM TRA] {loi.Count} vấn đề trình bày:");
                foreach (var l in loi.Take(40)) Console.WriteLine("  - " + l);
            }
            else Console.WriteLine("[TỰ KIỂM TRA] Khung nhìn trong khung, không đè khung tên, không chồng nhau; chữ in ≥ " + (chuan.KhoGon.TryGetValue(bo.KhoGiay, out var gonIn) ? gonIn.Chu : chuan.KhungTen.CoChuNhoNhat) + " mm; số tờ liên tục; danh mục đủ tờ; không chữ chồng chữ.");

            if (tc.TryGetValue("png", out var png) && png != null) PdfRaPng(pdf, png);
            return loi.Count > 0 ? 3 : 0;
        }

        public static void PdfRaPngCong(string pdf, string thuMuc) => PdfRaPng(pdf, thuMuc);

        private static void PdfRaPng(string pdf, string thuMuc)
        {
            var script = TimScript("pdf_png.py");
            if (script == null) { Console.WriteLine("[PNG] Không tìm thấy tools/pdf_png.py, bỏ qua bước render."); return; }
            try
            {
                var p = Process.Start(new ProcessStartInfo("python3", $"-I \"{script}\" \"{pdf}\" \"{thuMuc}\"") { UseShellExecute = false })!;
                p.WaitForExit();
                Console.WriteLine(p.ExitCode == 0 ? $"[PNG] Đã render từng trang vào {thuMuc}" : "[PNG] Render thất bại (cần python3 + pymupdf).");
            }
            catch (Exception ex) { Console.WriteLine("[PNG] Không chạy được python3: " + ex.Message); }
        }

        public static void VePngCong(string dxf, string kho = "A1") => VePng(dxf, kho);

        private static void VePng(string dxf, string kho = "A1")
        {
            var script = TimScript();
            if (script == null) { Console.WriteLine("[PNG] Không tìm thấy tools/ve_png.py, bỏ qua bước render."); return; }
            var png = Path.ChangeExtension(dxf, ".png");
            try
            {
                var p = Process.Start(new ProcessStartInfo("python3", $"-I \"{script}\" \"{dxf}\" \"{png}\" --kho {kho}") { UseShellExecute = false })!;
                p.WaitForExit();
                Console.WriteLine(p.ExitCode == 0 ? $"[PNG] Đã render {png}" : "[PNG] Render thất bại (cần python3 + ezdxf + matplotlib).");
            }
            catch (Exception ex) { Console.WriteLine("[PNG] Không chạy được python3: " + ex.Message); }
        }

        /// <summary>Gọi tools/cham_diem_ban_ve.py; mã thoát 3 khi bộ dò lỗi còn LỖI.</summary>
        private static int ChamDiem(string[] a)
        {
            if (a.Length == 0 || a[0] is "-h" or "--help") { Console.WriteLine("nhaxuong chamdiem <thu_muc_dxf|tep.dxf> [--do-loi] [--json <kq.json>] [--chi KC-]"); return a.Length == 0 ? 1 : 0; }
            var script = TimScript("cham_diem_ban_ve.py");
            if (script == null) { Console.WriteLine("Không tìm thấy tools/cham_diem_ban_ve.py."); return 1; }
            try
            {
                var psi = new ProcessStartInfo("python3") { UseShellExecute = false };
                psi.ArgumentList.Add("-I"); psi.ArgumentList.Add(script);
                foreach (var x in a) psi.ArgumentList.Add(x);
                var p = Process.Start(psi)!;
                p.WaitForExit();
                return p.ExitCode;
            }
            catch (Exception ex) { Console.WriteLine("Không chạy được python3 (cần python3 + ezdxf): " + ex.Message); return 1; }
        }

        internal static string? TimScript(string ten = "ve_png.py")
        {
            var d = new DirectoryInfo(AppContext.BaseDirectory);
            while (d != null)
            {
                var f = Path.Combine(d.FullName, "tools", ten);
                if (File.Exists(f)) return f;
                d = d.Parent;
            }
            return null;
        }

        private static void InThongBao(DanhSachThongBao tb)
        {
            foreach (var t in tb) Console.WriteLine(t);
        }
    }
}
