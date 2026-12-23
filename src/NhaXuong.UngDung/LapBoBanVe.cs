using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using NhaXuong.Core.CauHinh;
using NhaXuong.Core.KiemTra;
using NhaXuong.Core.LuuTru;
using NhaXuong.Core.MoHinh;
using NhaXuong.Core.QuyTac;
using NhaXuong.Drawing.BanVe;
using NhaXuong.Drawing.BoCuc;
using NhaXuong.Drawing.CauHinh;
using NhaXuong.Drawing.HoSo;
using NhaXuong.Drawing.TrungGian;
using NhaXuong.Structural.HoSo;

namespace NhaXuong.UngDung
{
    /// <summary>Tuỳ chọn vẽ chọn trên hộp thoại (phần dưới cùng).</summary>
    public sealed class TuyChonVe
    {
        public bool BoKienTruc { get; set; } = true;
        public bool BoKetCau { get; set; }
        /// <summary>Bộ kết cấu: chạy thiết kế tiết diện (TCVN 5575 / 5574, móng) trước khi vẽ, như lệnh hosokc. Tắt: vẽ theo tiết diện sơ bộ.</summary>
        public bool ThietKeTietDien { get; set; } = true;
        /// <summary>Khổ của bộ kiến trúc. Bộ kết cấu chưa có cách trình bày khổ nhỏ nên khi chọn A3 vẫn xuất A1.</summary>
        public string KhoGiay { get; set; } = "A3";
        /// <summary>Ngày ghi trong khung tên (dd/MM/yyyy); trống = hôm nay.</summary>
        public string? Ngay { get; set; }
        /// <summary>Mỗi tờ một layout khổ giấy thật có viewport (mặc định). Tắt: chỉ vẽ hình vào model space.</summary>
        public bool TaoLayout { get; set; } = true;
        /// <summary>Tệp chuẩn trình bày của công ty (layer, kiểu chữ, kiểu dim, khung tên). Trống = chuẩn mặc định.</summary>
        public string? TepChuanBanVe { get; set; }
        public string? TepThuVienCua { get; set; }
        public string? TepCauHinhHoSo { get; set; }
        /// <summary>Layer / kiểu chữ / kiểu dim / block đã có trong bản vẽ đang mở (bản vẽ tạo từ mẫu DWT công ty) thì giữ nguyên định nghĩa đó.</summary>
        public bool GiuDinhNghiaCoSan { get; set; } = true;
        /// <summary>Layout trùng tên đã có trong bản vẽ: true = xoá layout cũ rồi tạo lại; false = tạo layout mới thêm hậu tố "(2)".</summary>
        public bool GhiDeLayout { get; set; }

        public string NgayKy => string.IsNullOrWhiteSpace(Ngay) ? DateTime.Today.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) : Ngay!;
    }

    public sealed class BoBanVeDaLap
    {
        public string Ten { get; set; } = "";
        public string Phan { get; set; } = "";
        public BoHoSo Bo { get; set; } = null!;
        public List<string> LoiTuKiemTra { get; } = new();
    }

    public sealed class KetQuaLapBo
    {
        public MoHinhDaDung? MoHinh { get; set; }
        public ChuanBanVe Chuan { get; set; } = null!;
        public List<BoBanVeDaLap> Bo { get; } = new();
        public DanhSachThongBao ThongBao { get; } = new();
        public List<string> NhatKy { get; } = new();
        public bool ThanhCong => MoHinh != null && !ThongBao.CoLoi && Bo.Count > 0;
    }

    /// <summary>
    /// Từ phương án (mô hình .json) lập các bộ hồ sơ cần vẽ – dùng chung cho plugin AutoCAD và chương trình hộp thoại độc lập.
    /// Bộ kiến trúc: như lệnh <c>xuat</c>; bộ kết cấu: như lệnh <c>hosokc</c> (thiết kế tiết diện rồi vẽ theo mô hình đã thiết kế).
    /// </summary>
    public static class LapBoBanVe
    {
        public static ChuanBanVe DocChuan(TuyChonVe tc) =>
            string.IsNullOrWhiteSpace(tc.TepChuanBanVe) ? ChuanBanVe.MacDinh() : ChuanBanVe.DocTep(tc.TepChuanBanVe!);

        /// <summary>Lần thiết kế gần nhất trong phiên làm việc (phương án → phương án mang tiết diện đã tính): nhập lại bản vẽ vừa xuất khỏi phải tính lại.</summary>
        internal static (string PhuongAn, string DaThietKe)? ThietKeGanNhat { get; private set; }

        public static KetQuaLapBo Lap(CongTrinh ct, TuyChonVe tc, Action<string>? log = null)
        {
            log ??= _ => { };
            var kq = new KetQuaLapBo { Chuan = DocChuan(tc) };
            void Ghi(string s) { kq.NhatKy.Add(s); log!(s); }
            kq.Chuan.LayKhoGiay(tc.KhoGiay);

            BlockCua.DienKichThuoc(ct, kq.ThongBao);
            var dung = DungMoHinh.Dung(ct);
            kq.ThongBao.AddRange(dung.ThongBao);
            if (!dung.ThanhCong) { Ghi("Dữ liệu nhập có lỗi, không vẽ."); return kq; }
            kq.MoHinh = dung.MoHinh;
            var tv = string.IsNullOrWhiteSpace(tc.TepThuVienCua) ? ThuVienCua.MacDinh() : ThuVienCua.DocTep(tc.TepThuVienCua!);

            MoHinhDaDung mHoSo = dung.MoHinh!;
            if (tc.BoKetCau)
            {
                MoHinhDaDung m = dung.MoHinh!;
                var chKc = CauHinhHoSo.MacDinhKetCau();
                chKc.KhoGiay = kq.Chuan.KhoGon.ContainsKey(tc.KhoGiay) ? "A1" : tc.KhoGiay;
                if (chKc.KhoGiay != tc.KhoGiay) Ghi($"Bộ kết cấu xuất khổ {chKc.KhoGiay} (chưa có cách trình bày cho khổ {tc.KhoGiay}).");
                var bangThem = new List<BangThemHoSo>();
                if (tc.ThietKeTietDien)
                {
                    string tam = Path.Combine(Path.GetTempPath(), "nhaxuong_hopthoai_" + Guid.NewGuid().ToString("N") + ".json");
                    try
                    {
                        DocGhiMoHinh.GhiTep(ct, tam);
                        Ghi("Đang thiết kế tiết diện (TCVN 5575 / 5574, móng)…");
                        var tk = ThietKeTongHop.Chay(tam, tc.NgayKy, "THUYET-MINH.pdf", Ghi);
                        Ghi(tk.Dat ? "Thiết kế xong: mọi cấu kiện ĐẠT." : "Thiết kế xong: CÒN CẤU KIỆN KHÔNG ĐẠT (xem bảng cảnh báo trên bản vẽ).");
                        foreach (var d in tk.DieuChinh) kq.ThongBao.ThongTin("cauTruc", d);
                        foreach (var d in tk.CanhBaoKheHo) kq.ThongBao.CanhBao("cauTruc", "Khe hở cầu trục với tiết diện đã tính: " + d);
                        ThietKeGanNhat = (JsonTuyChon.Ghi(ct), tk.JsonDaThietKe);
                        var doc = DocGhiMoHinh.DocChuoi(tk.JsonDaThietKe);
                        if (doc.CongTrinh != null) BlockCua.DienKichThuoc(doc.CongTrinh, new DanhSachThongBao()); // số cánh đo từ block không đi qua JSON
                        var d2 = doc.CongTrinh == null ? null : DungMoHinh.Dung(doc.CongTrinh);
                        if (d2?.ThanhCong == true) m = d2.MoHinh!;
                        else kq.ThongBao.CanhBao("ketCau", "Không đọc lại được mô hình đã thiết kế; vẽ kết cấu theo tiết diện sơ bộ.");
                        foreach (var b in tk.BangGhiChu) bangThem.Add(new BangThemHoSo { TieuDe = b.TieuDe, Cot = b.Cot, Rong = b.Rong, Hang = b.Hang });
                    }
                    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or System.Text.Json.JsonException)
                    {
                        kq.ThongBao.CanhBao("ketCau", "Thiết kế tiết diện không chạy được (" + ex.Message + "); vẽ kết cấu theo tiết diện sơ bộ.");
                    }
                    finally { try { File.Delete(tam); } catch (IOException) { } }
                }
                var xep = new XepHoSo(m, kq.Chuan, chKc, null, tc.NgayKy, ketCau: true);
                xep.BangThem.AddRange(bangThem);
                var bo = xep.Tao();
                var muc = new BoBanVeDaLap { Ten = "KC", Phan = chKc.Phan, Bo = bo };
                muc.LoiTuKiemTra.AddRange(KiemTraHoSo.KiemTra(bo, kq.Chuan, xep.VungDung, xep.OKhungTen));
                foreach (var g in bo.CanhBao) kq.ThongBao.CanhBao("", g);
                kq.Bo.Add(muc);
                Ghi($"Bộ hồ sơ kết cấu: {bo.To.Count} tờ, khổ {bo.KhoGiay}.");
                mHoSo = m;
            }
            // Bộ kiến trúc vẽ SAU khi thiết kế, từ cùng mô hình cuối: nếu thiết kế phải điều chỉnh (vd hạ ray cầu trục)
            // thì mặt cắt kiến trúc và bản vẽ kết cấu vẫn khớp nhau.
            if (tc.BoKienTruc)
            {
                var ch = string.IsNullOrWhiteSpace(tc.TepCauHinhHoSo) ? CauHinhHoSo.MacDinh() : CauHinhHoSo.DocTep(tc.TepCauHinhHoSo!);
                ch.KhoGiay = tc.KhoGiay;
                var xep = new XepHoSo(mHoSo, kq.Chuan, ch, tv, tc.NgayKy);
                var bo = xep.Tao();
                var muc = new BoBanVeDaLap { Ten = "KT", Phan = ch.Phan, Bo = bo };
                muc.LoiTuKiemTra.AddRange(KiemTraHoSo.KiemTra(bo, kq.Chuan, xep.VungDung, xep.OKhungTen));
                foreach (var g in bo.CanhBao) kq.ThongBao.CanhBao("", g);
                kq.Bo.Insert(0, muc);
                Ghi($"Bộ hồ sơ kiến trúc: {bo.To.Count} tờ (bìa + {bo.ToDanhSo.Count()} tờ đánh số), khổ {bo.KhoGiay}.");
            }

            return kq;
        }
    }

    /// <summary>Các hình xem trước trên hộp thoại (vẽ nhanh một tờ, không xếp hồ sơ).</summary>
    public static class XemTruoc
    {
        public const string HinhKienTruc = "Mặt bằng kiến trúc";
        public static IReadOnlyList<string> CacHinh(MoHinhDaDung m)
        {
            var ds = new List<string> { "Mặt bằng định vị", HinhKienTruc };
            for (int t = 2; t <= (m.KienTruc.NhieuTang?.SoTang ?? 1); t++) ds.Add($"Mặt bằng tầng {t}");
            for (int t = 1; t <= (m.CongTrinh.KhoiVanPhong?.SoTang ?? 0); t++) ds.Add($"Mặt bằng văn phòng tầng {t}");
            ds.Add("Mặt bằng mái");
            for (int i = 0; i < m.KienTruc.MatDung.Count; i++) ds.Add($"Mặt đứng {i + 1}");
            foreach (var (_, tenMd) in MatDungVanPhong.CacMat(m)) ds.Add(tenMd[0] + tenMd.Substring(1).ToLowerInvariant());
            foreach (var mc in m.KienTruc.MatCat) ds.Add($"Mặt cắt {mc.Ten}");
            return ds;
        }

        /// <summary>Dựng tờ xem trước theo tên trong <see cref="CacHinh"/>.</summary>
        public static ToBanVe Tao(MoHinhDaDung m, ChuanBanVe c, string ten, string khoGiay = "A3")
        {
            var tc = new TuyChonMatBang { KhoGiay = khoGiay };
            if (ten == "Mặt bằng kiến trúc") return new MatBangKienTruc(m, c, tc).Tao();
            if (ten.StartsWith("Mặt bằng tầng ", StringComparison.Ordinal))
                return new MatBangKienTruc(m, c, tc) { TangXuong = int.Parse(ten.Substring("Mặt bằng tầng ".Length), CultureInfo.InvariantCulture) }.Tao();
            if (ten.StartsWith("Mặt bằng văn phòng tầng ", StringComparison.Ordinal))
                return new MatBangKienTruc(m, c, tc, null, int.Parse(ten.Substring("Mặt bằng văn phòng tầng ".Length), CultureInfo.InvariantCulture)).Tao();
            if (ten == "Mặt bằng mái") return new MatBangMai(m, c, tc).Tao();
            foreach (var (canh, tenMd) in MatDungVanPhong.CacMat(m))
                if (string.Equals(ten, tenMd, StringComparison.OrdinalIgnoreCase)) return new MatDungVanPhong(m, c, tc, canh, tenMd).Tao();
            if (ten.StartsWith("Mặt đứng ", StringComparison.Ordinal))
                return new MatDung(m, c, tc, int.Parse(ten.Substring("Mặt đứng ".Length), CultureInfo.InvariantCulture) - 1).Tao();
            if (ten.StartsWith("Mặt cắt ", StringComparison.Ordinal))
            {
                var i = m.KienTruc.MatCat.FindIndex(x => x.Ten == ten.Substring("Mặt cắt ".Length));
                if (i >= 0) return new MatCat(m, c, tc, i).Tao();
            }
            return new MatBangDinhVi(m, c, tc).Tao();
        }
    }
}
